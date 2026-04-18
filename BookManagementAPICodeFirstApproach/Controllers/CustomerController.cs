using BookManagementAPICodeFirstApproach.Entity.Model;
using BookManagementAPICodeFirstApproach.Service.Defination;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookManagementAPICodeFirstApproach.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var customers = _customerService.GetAll();
            return Ok(customers);
        }

        [HttpGet("{id}")]

        public IActionResult GetById(int id)
        {
            var customers = _customerService.GetById(id);
            if (customers == null)
                return NotFound();
            return Ok(customers);
        }

        [HttpPost]
        public IActionResult Add(Customer obj)
        {
            var createdCustomer = _customerService.Add(obj);
            return CreatedAtAction(nameof(GetById), new { id = createdCustomer.Id }, createdCustomer);

        }
    }
}


