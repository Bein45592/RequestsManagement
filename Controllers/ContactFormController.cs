using Microsoft.AspNetCore.Mvc;
using ContactFormApi.Model;
using ContactFormApi.Interface;

namespace RequestsManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactFormController : ControllerBase
    {
        private readonly IContactFormService _service;

        public ContactFormController(IContactFormService service)
        {
            _service = service;
        }

        [HttpGet("GetAllContacts")]
        public IActionResult GetAll() => Ok(_service.GetAll());

        [HttpGet("GetContact{id}")]
        public IActionResult Get(int id)
        {
            var form = _service.Get(id);
            return form == null ? NotFound() : Ok(form);
        }

        [HttpPost("CreateContact")]
        public IActionResult Create(BaseContactForm form)
        {
            var created = _service.Create(form);
            return Ok(created); 
        }

        [HttpPut("UpdateContact{id}")]
        public IActionResult Update(int id, ContactForm form)
        {
            if (_service.Get(id) == null) return NotFound();
            _service.Update(id, form);
            return Ok(); 
        }

        [HttpDelete("RemoveContact{id}")]
        public IActionResult Delete(int id)
        {
            if (_service.Get(id) == null) return NotFound();
            _service.Delete(id);
            return Ok(); 
        }
    }
}
