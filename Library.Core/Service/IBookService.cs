using Library.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Core.Service
{
    public interface IBookService
    {
        public List<Book> GetBooks();

        public Book GetBookById(int id);
        
        public List<Book> GetBookByClientId(string email);

        public void updateBookByOrder(List<Book> books, int clientId);


        public void DeleteBook(int id);

        public Book updateBook(Book book, int id);

        public Book addBook(Book book);
    }
}
