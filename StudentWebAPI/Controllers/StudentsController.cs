using Microsoft.AspNetCore.Mvc;
using StudentWebAPI.Interfaces;
using StudentWebAPI.Models;

namespace StudentWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : Controller
    {
        private readonly IStudentService _service;
        private readonly ILogger<StudentsController> _logger;
        public StudentsController(IStudentService service, ILogger<StudentsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var student = _service.GetById(id);
                if (student == null)
                {
                    return NotFound();
                }
                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured while getting by id");
                return StatusCode(500,"Something went wrroong here");
            }
            
        }

        [HttpPost]
        public IActionResult Add(Student student)
        {
           if(!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var created = _service.Add(student);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured while adding student");
                return StatusCode(500,"Something went wrong here");
            }
        }
        [HttpPut("{id}")]
        public IActionResult Update(int id, Student student)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var updated = _service.Update(id, student);
                if (!updated)
                    return NotFound();
                return NoContent();
            }
            catch(Exception ex)
            {
                _logger.LogError($"Failed to update {id}: {ex}");
                return StatusCode(500, "Something went wrong while updating");
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var deleted = _service.Delete(id);
                if (!deleted)
                    return NotFound();
                return NoContent();
            }
            catch(Exception e) 
            {
                _logger.LogError(e, "Error occured while deleting student");
                return StatusCode(500, "Something went wrong while deleting");
            }
            
        }
    }
}
