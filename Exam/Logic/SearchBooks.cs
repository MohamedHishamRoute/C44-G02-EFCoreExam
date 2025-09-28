using Exam.DbContexts;
using Exam.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam.Logic
{
    internal static class SearchBooks
    {
        public static List<Book> searchByTitle(LibraryDbContext dbContext , string title) 
        {
            var Books = dbContext.Books.Where(B=>B.Title.Contains(title)).ToList();
            return Books;
        }
        public static List<Book> searchByAuthor(LibraryDbContext dbContext, string authorWithFirstAndLastName) 
        {
            var Books = dbContext.Books.Where(B => B.Author.FirstName+" "+ B.Author.LastName == authorWithFirstAndLastName)
                                       .ToList();
            return Books;
        }
        public static List<Book> searchByCategory(LibraryDbContext dbContext, string category) 
        {
            var Books = dbContext.Books.Where(B => B.Category.Title == category)
                                       .ToList();
            return Books;
        }
    }
}
