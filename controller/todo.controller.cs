using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
namespace todo.controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private readonly UserDBContext _context;


        public TodoController(UserDBContext context)
        {
            _context=context;
        }

        [HttpGet]
        [Route("todo")]
        [Authorize]
        public async Task <ActionResult <List <Todo>>> getAllTodo()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
             if (userId == null)
                return Unauthorized();
            var user = _context.Users
            .Include(u => u.todos)
            .FirstOrDefault(u => u.id == int.Parse(userId));
            if (user == null)
                return NotFound();

            return user.todos.ToList();
        }

        [HttpPost]
        [Route("add")]
        [Authorize]
        public IActionResult addTodo([FromBody] TodoDTO todos)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var todo=new Todo{title=todos.title,completed=todos.completed,userId=int.Parse(userId)};
            _context.todos.Add(todo);
            _context.SaveChanges();
            return Ok();
        }

        [HttpDelete("delete/{id}")]
        [Route("delete")]
        [Authorize]
        public IActionResult deleteTodo(int id)
        
        {
            var userId = int.Parse(User.FindFirst("id").Value);
            var todo = _context.todos.FirstOrDefault(t => t.id == id && t.userId == userId);
            if (todo == null)
                return NotFound(); 
            _context.todos.Remove(todo);
            _context.SaveChanges();
            return NoContent();
        }

        [HttpPut("update/{id}")]
        
        [Authorize]
        public IActionResult updateTodo(int id,[FromBody] Todo data)
        {
            var userId = int.Parse(User.FindFirst("id").Value);
            var todo = _context.todos.FirstOrDefault(t => t.id == id && t.userId == userId);
            if (todo == null)
                return NotFound();
                todo.title=data.title;
                todo.completed=data.completed;
            _context.SaveChanges();
            return Ok(todo);
        }
        }

        
    }
