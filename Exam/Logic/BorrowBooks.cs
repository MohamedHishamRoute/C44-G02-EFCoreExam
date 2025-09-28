using Exam.DbContexts;
using Exam.Models;
using Exam.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Exam.Logic
{
    internal class BorrowBooks
    {
        public static void BorrowBook(LibraryDbContext dbContext , int memberId , int bookId , int amountOfDays) 
        {
            var transaction = dbContext.Database.BeginTransaction();
            try 
            { 
                #region check if member exists

                bool isMemberAvailable = dbContext.Members.Any(M=>M.Id==memberId);
                if (!isMemberAvailable) 
                {
                    throw new Exception("Member Not Found");
                }

                #endregion
              
                #region check if member is active and not suspended
                var member = dbContext.Members.FirstOrDefault(M=>M.Id==memberId);
                if (member!.Status != MemberStatus.Active) 
                {
                    throw new Exception("Member is suspended");
                }
                #endregion
                 
                #region check if book is available 
                bool isBookAvailable = dbContext.Books.Any(B => B.Id == bookId);
                
                if (!isBookAvailable) 
                {
                    throw new Exception("Book Not Found");
                }
                #endregion
               
                #region available copies -1 and if the book has available copies
                
                var book = dbContext.Books.FirstOrDefault(predicate: B => B.Id == bookId);
                if (book!.AvailableCopies == 0) 
                {
                    throw new Exception("No Available Copies For This Book");
                }
                book.AvailableCopies -= 1;
                #endregion

                #region Create A new loan
                Loan loan = new Loan(); // id we date we status hykhod default value
                dbContext.Loans.Add(loan); 
                dbContext.SaveChanges();

                #endregion

                #region assign a new member loan
                MemberLoans memberLoan = new MemberLoans()
                {
                    MemberId = memberId,
                    BookId = bookId,
                    LoanId = loan.Id,
                    DueDate = DateOnly.FromDateTime(DateTime.Now.AddDays(amountOfDays)),
                    ReturnDate = null
                };
                dbContext.MemberLoans.Add(memberLoan);
                dbContext.SaveChanges();
                #endregion

                transaction.Commit();
                Console.WriteLine("Book Borrowed Successfully");
            }
            catch (Exception e) 
            {
                transaction.Rollback();
                Console.WriteLine("Book Failed To Borrow");
                Console.WriteLine(e); 
            }

        }
        public static void ReturnBook(LibraryDbContext dbContext, int memberId, int bookId) 
        {
            var transaction = dbContext.Database.BeginTransaction();
            try 
            { 
                #region check if member exists

                bool isMemberAvailable = dbContext.Members.Any(M => M.Id == memberId);
                if (!isMemberAvailable)
                {
                    throw new Exception("Member Not Found");
                }

                #endregion

                #region check if book is available 
                bool isBookAvailable = dbContext.Books.Any(B => B.Id == bookId);

                if (!isBookAvailable)
                {
                    throw new Exception("Book Not Found");
                }
                #endregion

                #region check if book isnt returned yet
                var memberLoan = dbContext.MemberLoans.Include(M=>M.Loan)
                                                      .FirstOrDefault(M=>M.MemberId == memberId && M.BookId==bookId);
                if (memberLoan == null) 
                {
                    throw new Exception("This Book Is Not Borrowed By That Member On That Day");
                }
                if (memberLoan.Loan.status != LoanStatus.Borrowed) 
                {
                    throw new Exception("This Member Already Returned That Book");
                }

                #endregion

                #region assign the return date
                memberLoan.ReturnDate = DateOnly.FromDateTime(DateTime.Now);
                dbContext.SaveChanges();
                #endregion

                #region available copies +1
                var book = dbContext.Books.FirstOrDefault(B => B.Id == bookId);
                book!.AvailableCopies += 1;
                #endregion

                #region Check if day now exceded due date change to overdue and apply a fine and suspend member until he pays it if not just change to returned
                if (memberLoan.ReturnDate <= memberLoan.DueDate)
                {
                    memberLoan.Loan.status = LoanStatus.Returned;
                }
                else 
                {
                    memberLoan.Loan.status = LoanStatus.Overdue;
                    ApplyFine(memberLoan.LoanId , book.Price , dbContext , memberLoan);
                    var member = dbContext.Members.FirstOrDefault(M=>M.Id == memberId);
                    member!.Status = MemberStatus.Suspended;
                }
                dbContext.SaveChanges();
                #endregion
            
                transaction.Commit();
                Console.WriteLine("Book Returned Successfully");

            } 
            catch (Exception e) 
            {
                transaction.Rollback();
                Console.WriteLine("Failed To Return Book");
                Console.WriteLine(e);
            }

            
           

        }

        public static void ApplyFine(int loanID , decimal bookPrice , LibraryDbContext dbContext , MemberLoans memberLoan) 
        {
            #region Calc penalty (kol yom y3dy mn8er myrg3 elktab hydf3 3leh 2% zyada lkol yom mn s3r elktab)
            
            int OverDays = memberLoan.ReturnDate!.Value.Day - memberLoan.DueDate.Day;
            decimal penaltyPerDay = bookPrice * 0.02m;
            decimal totalPenalty = penaltyPerDay * OverDays;
            
            #endregion

            Fine fine = new Fine()
            {
                Amount = totalPenalty,  
                LoanId = loanID,
                Status = FineStatus.Pending,
                PaidDate = null,
                IssuedDate = DateOnly.FromDateTime(DateTime.Now)
            };

            dbContext.Fines.Add(fine);
            dbContext.SaveChanges();
        }

        public static void PayFine(int memberId , int fineID , LibraryDbContext dbContext)
        {
            try 
            {
                #region Get Fine

                var fine = dbContext.Fines.FirstOrDefault(F=>F.Id == fineID);
                if(fine == null) 
                {
                    throw new Exception("This Fine Does Not Exist");
                }

                #endregion
                
                #region Get Member

                var member = dbContext.Members.FirstOrDefault(M=>M.Id==memberId);
                if(member == null) 
                {
                    throw new Exception("Member Not Found");
                }

                #endregion

                #region Check if this fine is already paied
                if (fine.Status == FineStatus.Paid) 
                {
                    throw new Exception("This Fine Is Already Paied Before");
                }
                #endregion

                #region assign paied date for fine

                fine.PaidDate = DateOnly.FromDateTime(DateTime.Now);

                #endregion

                #region Fine Paid
                fine.Status = FineStatus.Paid;
                #endregion

                #region member returns to active
                member.Status = MemberStatus.Active;
                #endregion

                dbContext.SaveChanges();
                Console.WriteLine(value: "Fine Paied Successfully");

            }
            catch (Exception e) 
            {
                Console.WriteLine(value: "Failed To Pay Fine");
                Console.WriteLine(e);
            }
           
        }

        #region Only For 10 Days Test
        public static void ReturnBookAfter10Days_TEST(LibraryDbContext dbContext, int memberId, int bookId)
        {
            var transaction = dbContext.Database.BeginTransaction();
            try
            {
                #region check if member exists

                bool isMemberAvailable = dbContext.Members.Any(M => M.Id == memberId);
                if (!isMemberAvailable)
                {
                    throw new Exception("Member Not Found");
                }

                #endregion

                #region check if book is available 
                bool isBookAvailable = dbContext.Books.Any(B => B.Id == bookId);

                if (!isBookAvailable)
                {
                    throw new Exception("Book Not Found");
                }
                #endregion

                #region check if book isnt returned yet
                var memberLoan = dbContext.MemberLoans.Include(M=>M.Loan)
                                                      .FirstOrDefault(M => M.MemberId == memberId && M.BookId == bookId);
                if (memberLoan == null)
                {
                    throw new Exception("This Book Is Not Borrowed By That Member On That Day");
                }
                if (memberLoan.Loan.status != LoanStatus.Borrowed)
                {
                    throw new Exception("This Member Already Returned That Book");
                }

                #endregion

                #region assign the return date
                memberLoan.ReturnDate = DateOnly.FromDateTime(DateTime.Now.AddDays(10));
                dbContext.SaveChanges();
                #endregion

                #region available copies +1
                var book = dbContext.Books.FirstOrDefault(B => B.Id == bookId);
                book!.AvailableCopies += 1;
                #endregion

                #region Check if day now exceded due date change to overdue and apply a fine and suspend member until he pays it if not just change to returned
                if (memberLoan.ReturnDate <= memberLoan.DueDate)
                {
                    memberLoan.Loan.status = LoanStatus.Returned;
                }
                else
                {
                    memberLoan.Loan.status = LoanStatus.Overdue;
                    ApplyFine(memberLoan.LoanId, book.Price, dbContext, memberLoan);
                    var member = dbContext.Members.FirstOrDefault(M => M.Id == memberId);
                    member!.Status = MemberStatus.Suspended;
                }
                dbContext.SaveChanges();
                #endregion

                transaction.Commit();
                Console.WriteLine("Book Returned Successfully");

            }
            catch (Exception e)
            {
                transaction.Rollback();
                Console.WriteLine("Failed To Return Book");
                Console.WriteLine(e);
            }

            
            
            #endregion


        }
    }
}
