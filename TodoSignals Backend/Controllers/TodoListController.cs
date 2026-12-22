using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoSignals_Backend.Models;
using TodoSignals_Backend.Repositories;

namespace TodoSignals_Backend.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TodoListController(ITodoListRepository todoListRepository) : ControllerBase
    {
        [HttpGet("")]
        public async Task<IActionResult> GetTodoLists()
        {
            var email = User.Identity?.Name;
            var res = await todoListRepository.GetTodoListsAsync(email!);
            if (res.Count == 0) 
                return NotFound();

            return Ok(res);
        }

        [HttpPost("")]
        public async Task<IActionResult> AddTodoList([FromBody] AddTodoListModel addTodoList)
        {
            var email = User.Identity?.Name;
            var res = await todoListRepository.AddTodoListAsync(email!, addTodoList);
            if (!res)
                return BadRequest();

            return Ok(res);
        }

        [HttpPost("todo")]
        public async Task<IActionResult> AddTodo([FromBody] AddTodoTaskModel addTodoTask)
        {
            var email = User.Identity?.Name;
            var res = await todoListRepository.AddTodoAsync(email!, addTodoTask);
            if (!res)
                return NotFound();

            return Ok(res);
        }

        [HttpPatch("todo/{id}")]
        public async Task<IActionResult> UpdateTodo([FromRoute] int id, [FromBody] AddTodoTaskModel addTodoTask)
        {
            var email = User.Identity?.Name;
            var res = await todoListRepository.UpdateTodoAsync(email!, id, addTodoTask);
            if (!res)
                return NotFound();

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodoList([FromRoute] int id)
        {
            var email = User.Identity?.Name;
            var res = await todoListRepository.DeleteTodoListAsync(email!, id);
            if (!res)
                return NotFound();

            return Ok();
        }
    }
}
