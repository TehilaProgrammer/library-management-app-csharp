using Library.Core.Models;
using Library.Core.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Data.Repository
{
    public class BookRepository:IBookRepository
    {
        private readonly DataContext _context;
        private readonly IClientRepository _clientRepository;

        public BookRepository(DataContext context, IClientRepository clientRepository)
        {
            _context = context;
            _clientRepository = clientRepository;
        }

        public List<Book> GetBooks()
        {
            return _context.Books.Include(b=>b.Category).Include(b=>b.node).Where(b => b.Id != 10).ToList();
        }

        public Book GetBookById(int id)
        {
            return _context.Books.FirstOrDefault(b=>b.Id== id);
        }

        public List<Book> GetBookByClientId(string email)
        {
            Client c=_clientRepository.GetClientByEmail(email);
            if (c == null)
            {
                return null;
            }
            return _context.Books.Where(b=>b.Order.ClientId==c.Id).ToList();
        }

        public void DeleteBook(int id)
        {
            Book b=GetBookById(id);
            _context.Books.Remove(b);
            _context.SaveChanges();
        }

        public Book updateBook(Book book,int id)
        {
            Book b = GetBookById(id);
            b.Name = book.Name;
            b.Description = book.Description;
            b.Author = book.Author;
            b.Category= book.Category;
            b.Status = book.Status;
            b.OrderId = book.OrderId;
            _context.Books.Update(b);
            _context.SaveChanges();
            return b;
        }

        public void updateBookByOrder(List<Book> books,int clientId)
        {
            Client c = _clientRepository.GetClientById(clientId);
            c.NumOfBook=c.NumOfBook + books.Count;
            _clientRepository.updateClient(c,c.Id);
            _context.SaveChanges();
            foreach (Book book in books)
            {
                Book b = GetBookById(book.Id);
                b.Order = null;
                b.OrderId = null;
                b.Status = false;
                _context.Books.Update(b);
                _context.SaveChanges();
            }
        }


        public Book addBook(Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
            return book;
        }

    }
}
