using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
namespace TodoApi.Controllers
{
    [Route("api/todos")]
    [ApiController]
    public class TodosController : ControllerBase
    {
        private static readonly List<Todo> todos = new();
        private static int nextId = 1;

        [HttpGet]

        public IActionResult GetTodos()
        {
            return Ok(todos);
        }

        [HttpGet("{id}")]

        public IActionResult GetTodoById(int id)
        {
            var todo = todos.FirstOrDefault(t => t.Id == id);
            if (todo == null)
            {
                return NotFound();
            }
            return Ok(todo);
        } 

        [HttpPost]
        public IActionResult CreateTodo([FromBody] CreateTodo input)
        {
            var todo = new Todo
            {
                Id = nextId++,
                Title = input.Title,
                IsDone = false
            };
            todos.Add(todo);
            return CreatedAtAction(nameof(GetTodoById), new { id = todo.Id }, todo);
        }
    }
}
