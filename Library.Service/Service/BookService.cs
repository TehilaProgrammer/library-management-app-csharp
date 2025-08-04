using Library.Core.Models;
using Library.Core.Repository;
using Library.Core.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Service.Service
{
    public class BookService:IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            this._bookRepository = bookRepository;
        }

        public List<Book> GetBooks()
        {
            return _bookRepository.GetBooks();
        }

        public Book GetBookById(int id)
        {
            return _bookRepository.GetBookById(id);
        }

        public List<Book> GetBookByClientId(string email)
        {
            return _bookRepository.GetBookByClientId(email);
        }
        public void DeleteBook(int id)
        {
            _bookRepository.DeleteBook(id);
        }

        public void updateBookByOrder(List<Book> books, int clientId)
        {
            _bookRepository.updateBookByOrder(books,clientId);
        }


        public Book updateBook(Book book, int id)
        {
          return  _bookRepository.updateBook(book, id);
        }

        public Book addBook(Book book)
        {
           
            return _bookRepository.addBook(book);
        }
    }
}
