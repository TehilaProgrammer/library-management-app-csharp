using AutoMapper;
using Library.Core.DTOs;
using Library.Core.Models;
using Library.Core.Service;
using LibraryAPI.Models.Book;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Data;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace LibraryAPI.Controllers
{
    public class EmailModel
    {
        public string Email { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly IOrderService _orderService;
        private readonly IClientService _clientService;
        private readonly IMapper _mapper;

        public BookController(IBookService bookService, IMapper mapper, IOrderService orderService, IClientService clientService)
        {
            _bookService = bookService;
            _mapper = mapper;
            _orderService = orderService;
            _clientService = clientService;
        }


        // GET: api/<BookController>
        [HttpGet]
        //[Authorize]
        public ActionResult<List<BookDto>> Get()
        {
            var books = _bookService.GetBooks();
            if (books == null || !books.Any())
            {
                return NotFound(); 
            }
            var booksDto = _mapper.Map<List<BookDto>>(books);
            return Ok(booksDto); 
        }


        // GET api/<BookController>/5
        [HttpGet("{id}")]
        //[Authorize]
        public ActionResult<BookDto> Get(int id)
        {
            var book = _bookService.GetBookById(id);
            if (book == null)
            {
                return NotFound();
            }
            var bookDto = _mapper.Map<BookDto>(book);
            return Ok(bookDto); 
        }


        [HttpPost("byClient")]
        public ActionResult<List<BookDto>> PostBooksByClient([FromBody] EmailModel model)
        {
            var books = _bookService.GetBookByClientId(model.Email);
            if (books == null || !books.Any())
            {
                return NotFound();
            }
            var booksDto = _mapper.Map<List<BookDto>>(books);
            return Ok(booksDto);
        }


        // POST api/<BookController>
        [HttpPost]
        //[Authorize(Roles = "Laibrarian")]
        public ActionResult<BookDto> Post([FromForm] BookPostModel book)
        {
            if (book.File!=null)
            {
                var path = Path.Combine(Environment.CurrentDirectory, "Images/", book.File?.FileName);
                using (FileStream fs = new FileStream(path, FileMode.Create))
                {
                    book.File.CopyTo(fs);
                    fs.Close();
                }
            }
            book.ImageUrl = book.File?.FileName;
            var newBook = _bookService.addBook(_mapper.Map<Book>(book));
            if (newBook == null)
            {
                return BadRequest(); 
            }
            var bookDto = _mapper.Map<BookDto>(newBook);
            return CreatedAtAction(nameof(Get), new { id = bookDto.Id }, bookDto);
        }


        // PUT api/<BookController>/5
        [HttpPut("{id}")]
       //[Authorize(Roles = "Laibrarian")]
        public ActionResult<BookDto> Put([FromBody] BookPutModel book, int id)
        {
            var updatedBook = _bookService.updateBook(_mapper.Map<Book>(book), id);
            if (updatedBook == null)
            {
                return BadRequest();
            }
            return Ok(_mapper.Map<BookDto>(updatedBook)); 
        }


        [HttpPut("updateBooks")]
        public IActionResult updateBooksByOrder([FromBody] BookDto[] books)
        {
            Order o = _orderService.GetOrderById(books[0].OrderId);
            Client c = _clientService.GetClientById(o.ClientId);
            _bookService.updateBookByOrder(_mapper.Map<List<Book>>(books),c.Id);
            return Ok();
        }



        // DELETE api/<BookController>/5
        [HttpDelete("{id}")]
        //[Authorize(Roles = "Laibrarian")]
        public IActionResult Delete(int id)
        {
            var book = _bookService.GetBookById(id);
            if (book == null)
            {
                return NotFound(); 
            }
            _bookService.DeleteBook(id);
            return NoContent(); 
        }

    }
}
