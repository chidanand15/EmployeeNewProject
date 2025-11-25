    using EmployeeNewProject.Models;
    using EmployeeNewProject.Services;
    using Microsoft.AspNetCore.Mvc;

    namespace EmployeeNewProject.Controllers
    {
        [Route("api/[controller]")]
        [ApiController]
        public class EmployeesController : ControllerBase
        {
            private readonly EmployeeService _service;

            public EmployeesController(EmployeeService service)
            {
                _service = service;
            }

            [HttpGet]
            public ActionResult<List<Employee>> GetAll() => _service.GetAll();

            [HttpGet("{id}")]
            public ActionResult<Employee> GetById(string id)
            {
                var emp = _service.GetById(id);
                if (emp == null) return NotFound();
                return emp;
            }

            [HttpPost]
            public IActionResult Create([FromBody] Employee emp)
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);

                var created = _service.Create(emp);
                if (created == null) return BadRequest("Invalid or duplicate email/name");
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }

            [HttpPut("{id}")]
            public IActionResult Update(string id, [FromBody] Employee emp)
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);

                var success = _service.Update(id, emp);
                if (!success) return BadRequest("Employee not found or duplicate email");
                return NoContent();
            }

            [HttpDelete("{id}")]
            public IActionResult Delete(string id)
            {
                var success = _service.Delete(id);
                if (!success) return NotFound();
                return NoContent();
            }
        }
    }
