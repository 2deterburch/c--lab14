using Microsoft.AspNetCore.Mvc;
using lab11.Application.DTOs;
using lab11.Application.Services;

namespace lab11.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly BookService _bookService;

        public BooksController(BookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var books = _bookService.GetAllBooks();

            return Ok(books);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0");

            var book = _bookService.GetBookById(id);

            if (book == null)
                return NotFound("Book not found");

            return Ok(book);
        }

        [HttpGet("search")]
        public IActionResult Search([FromQuery] string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return BadRequest("Title query parameter is required");

            var books = _bookService.SearchBooks(title);

            return Ok(books);
        }

        [HttpPost]
        public IActionResult CreateBook(CreateBookDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto.Title == "error")
            {
                throw new Exception("Test exception");
            }

            var createdBook = _bookService.AddBook(dto);

            return CreatedAtAction(nameof(GetById),
                new { id = createdBook.Id }, createdBook);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, UpdateBookDto dto)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedBook = _bookService.UpdateBook(id, dto);

            if (updatedBook == null)
                return NotFound("Book not found");

            return Ok(updatedBook);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0");

            var result = _bookService.DeleteBook(id);

            if (!result)
                return NotFound("Book not found");

            return Ok("Book deleted successfully");
        }
    }
}