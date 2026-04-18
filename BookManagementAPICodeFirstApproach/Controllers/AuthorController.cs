using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BookManagementAPICodeFirstApproach.Service.Defination;
using BookManagementAPICodeFirstApproach.Entity.Model;
namespace BookManagementAPICodeFirstApproach.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly IAuthorService _authorService;

        public AuthorController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var authors = _authorService.GetAll();
            return Ok(authors);
        }

        [HttpGet("{id}")]

        public IActionResult GetById(int id)
        {
            var author = _authorService.GetById(id);
            if (author == null)
                return NotFound();
            return Ok(author);
        }

        [HttpPost]
        public IActionResult Add(Author obj)
        {
            var createdAuthor = _authorService.Add(obj);
            return CreatedAtAction(nameof(GetById), new { id = createdAuthor.Id }, createdAuthor);

        }
    }
}
