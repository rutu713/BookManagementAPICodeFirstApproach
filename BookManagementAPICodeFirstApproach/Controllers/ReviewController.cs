using BookManagementAPICodeFirstApproach.Entity.Model;
using BookManagementAPICodeFirstApproach.Service.Defination;
using BookManagementAPICodeFirstApproach.Service.Implementation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookManagementAPICodeFirstApproach.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
       
            private readonly IReviewService _reviewService;

            public ReviewController(IReviewService reviewService)
            {
                 _reviewService = reviewService;
            }

            [HttpGet]
        public IActionResult GetAll()
            {
                var review = _reviewService.GetAll();
                return Ok(review);
            }

            [HttpGet("{id}")]

            public IActionResult GetById(int id)
            {
                var review = _reviewService.GetById(id);
                if (review == null)
                    return NotFound();
                return Ok(review);
            }

            [HttpPost]
            public IActionResult Add(Review obj)
            {
                var createdReview = _reviewService.Add(obj);
                return CreatedAtAction(nameof(GetById), new { id = createdReview.Id }, createdReview);

            }
        }
    }



