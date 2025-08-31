using Microsoft.AspNetCore.Mvc;
using Organizer.Context;
using Organizer.Models;
using Organizer.Enums;

namespace Organizer.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly OrganizerContext _context;

        public TodoController(OrganizerContext context)
        {
            _context = context;
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var todoItem = _context.Tasks.Find(id);
            
            if (todoItem == null)
                return NotFound();

            return Ok(todoItem);
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var todoItems = _context.Tasks.ToList();
            return Ok(todoItems);
        }

        [HttpGet("GetByTitle")]
        public IActionResult GetByTitle(string title)
        {
            var todoItems = _context.Tasks.Where(x => x.Title.Contains(title)).ToList();
            return Ok(todoItems);
        }

        [HttpGet("GetByDate")]
        public IActionResult GetByDate(DateTime date)
        {
            var todoItems = _context.Tasks.Where(x => x.Date.Date == date.Date).ToList();
            return Ok(todoItems);
        }

        [HttpGet("GetByStatus")]
        public IActionResult GetByStatus(TodoStatus status)
        {
            var todoItems = _context.Tasks.Where(x => x.Status == status).ToList();
            return Ok(todoItems);
        }

        [HttpPost]
        public IActionResult Create(TodoItem todoItem)
        {
            _context.Add(todoItem);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetById), new { id = todoItem.Id }, todoItem);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, TodoItem todoItem)
        {
            var itemFromDb = _context.Tasks.Find(id);

            if (itemFromDb == null)
                return NotFound();

            itemFromDb.Title = todoItem.Title;
            itemFromDb.Description = todoItem.Description;
            itemFromDb.Date = todoItem.Date;
            itemFromDb.Status = todoItem.Status;

            _context.Tasks.Update(itemFromDb);
            _context.SaveChanges();

            return Ok(itemFromDb);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var itemFromDb = _context.Tasks.Find(id);

            if (itemFromDb == null)
                return NotFound();

            _context.Tasks.Remove(itemFromDb);
            _context.SaveChanges();

            return NoContent();
        }
    }
}