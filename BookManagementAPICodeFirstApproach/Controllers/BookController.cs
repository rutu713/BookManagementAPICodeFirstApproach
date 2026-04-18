using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BookManagementAPICodeFirstApproach.Service.Defination;
using BookManagementAPICodeFirstApproach.Entity.Model;
using BookManagementAPICodeFirstApproach.Service.Implementation;
namespace BookManagementAPICodeFirstApproach.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var authors = _bookService.GetAll();
            return Ok(authors);
        }

        [HttpGet("{id}")]

        public IActionResult GetById(int id)
        {
            var author = _bookService.GetById(id);
            if (author == null)
                return NotFound();
            return Ok(author);
        }

        [HttpPost]
        public IActionResult Add(Book obj)
        {
            var createdBook = _bookService.Add(obj);
            return CreatedAtAction(nameof(GetById), new { id = createdBook.Id }, createdBook);

        }
    }
}
