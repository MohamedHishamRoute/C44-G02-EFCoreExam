using Exam.DataSeeders;
using Exam.DbContexts;
using Exam.Logic;
using Exam.Models;
using Exam.Models.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Exam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using LibraryDbContext dbContext = new LibraryDbContext();

            #region Data Seeding
            //bool IsSeeded = CategorySeed.DataSeeding(dbContext);
            //bool IsSeeded = AuthorSeed.DataSeeding(dbContext);
            //bool IsSeeded = MemberSeed.DataSeeding(dbContext);
            //bool IsSeeded = BookSeed.DataSeeding(dbContext);

            //if (IsSeeded) 
            //{
            //    Console.WriteLine("Successed");
            //}
            //else 
            //{
            //    Console.WriteLine("Failed");
            //}
            #endregion

            #region Q1
            //var books = dbContext.Books.Where(B => B.Price > 300)
            //                           .Select(B => new 
            //                           {
            //                               BookTitle = B.Title,
            //                               CategoryTitle = B.Category.Title,
            //                               AuthorName = B.Author.FirstName + " " +B.Author.LastName,
            //                           });

            //foreach (var book in books) 
            //{
            //    Console.WriteLine($"{book.BookTitle}\n{book.CategoryTitle}\n{book.AuthorName}\n\n\n");
            //}
            #endregion

            #region Q2
            //var authors = dbContext.Authors.Include(A => A.Books);

            //foreach(var author in authors) 
            //{
            //    Console.WriteLine(author.FirstName + " " + author.LastName);
            //    foreach(var book in author.Books) 
            //    {
            //        Console.WriteLine(book.Title);
            //    }
            //    Console.WriteLine("==========================");

            //}
            #endregion

            #region Q3
            //BorrowBooks.BorrowBook(dbContext , 1 , 2,5);
            #endregion

            #region Q4
            //BorrowBooks.ReturnBookAfter10Days_TEST(dbContext, 1,2);
            #endregion

            #region Q5
            //var members = dbContext.Members.Join(dbContext.MemberLoans, M => M.Id, M => M.MemberId, (M, ME) => new
            //{
            //    M,
            //    ME
            //}).Join(dbContext.Loans, A => A.ME.LoanId, l => l.Id, (A, A2) => new
            //{
            //    A,
            //    A2

            //}).Where(A2 => A2.A2.status != LoanStatus.Returned);

            //foreach (var member in members)
            //{
            //    Console.WriteLine($"Member Name: {member.A.M.Name}");
            //}

            #endregion

            #region Testing Paying Fine
            //BorrowBooks.PayFine(1,fineID: 1,dbContext);
            #endregion

            #region Testing if returned within due date
            //BorrowBooks.BorrowBook(dbContext, 8, 7, 15);
            //BorrowBooks.ReturnBook(dbContext, 8, 7);
            #endregion

            #region Testing if suspended user tried to borrow
            //BorrowBooks.BorrowBook(dbContext, 5, 2, 5); //System.Exception: Member is suspended
            #endregion

            #region Testing to return a returned book
            //BorrowBooks.ReturnBook(dbContext, 1, bookId: 2); //System.Exception: This Member Already Returned That Book
            #endregion

            #region Testing to pay a paied fine
            //BorrowBooks.PayFine(3, fineID: 1, dbContext); //This Fine Is Already Paied Before
            #endregion

            #region Testing another late return
            //BorrowBooks.BorrowBook(dbContext, 15, 8, 3);
            //BorrowBooks.ReturnBookAfter10Days_TEST(dbContext, 15, 8); //now suspended
            //BorrowBooks.BorrowBook(dbContext, 15, 5, amountOfDays: 3); //Member is suspended
            //BorrowBooks.PayFine(memberId: 15,2,dbContext); //Now Active Again
            #endregion

            #region Testing searches
            //var books = SearchBooks.searchByTitle(dbContext, "Love Across the Nile");
            //book id: 1 , book name: Love Across the Nile , book price: 180.00 , book available copies = 6





            //var books = SearchBooks.searchByTitle(dbContext, title: "Egypt");
            //book id: 3 , book name: Modern Egypt: A Political History , book price: 340.00 , book available copies = 6
            //book id: 4 , book name: Egyptian Kitchen Classics , book price: 180.00 , book available copies = 5





            //var books = SearchBooks.searchByAuthor(dbContext, "Sara Hassan");
            //book id: 1 , book name: Love Across the Nile, book price: 180.00 , book available copies = 6
            //book id: 8 , book name: Data Structures in Java , book price: 350.00 , book available copies = 6





            //var books = SearchBooks.searchByAuthor(dbContext, "Mona Gaber");
            //book id: 2 , book name: Cairo Hearts, book price: 150.00 , book available copies = 5
            //book id: 4 , book name: Egyptian Kitchen Classics , book price: 180.00 , book available copies = 5
            //book id: 7 , book name: Mastering.NET , book price: 450.00 , book available copies = 5





            //var books = SearchBooks.searchByCategory(dbContext, "Programming");
            //book id: 6 , book name: C# Fundamentals , book price: 320.00 , book available copies = 6
            //book id: 7 , book name: Mastering.NET , book price: 450.00 , book available copies = 5
            //book id: 8 , book name: Data Structures in Java , book price: 350.00 , book available copies = 6
            //book id: 9 , book name: Algorithms Explained, book price: 400.00 , book available copies = 5




            //var books = SearchBooks.searchByCategory(dbContext, "Romance");
            //book id: 1 , book name: Love Across the Nile, book price: 180.00 , book available copies = 6
            //book id: 2 , book name: Cairo Hearts, book price: 150.00 , book available copies = 5




            //foreach (var book in books)
            //{
            //    Console.WriteLine($"book id: {book.Id} , book name: {book.Title} , book price: {book.Price} , book available copies = {book.AvailableCopies}");
            //}
            #endregion
        }
    }
}
