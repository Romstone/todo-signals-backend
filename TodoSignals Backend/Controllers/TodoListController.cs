using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoSignals_Backend.Models;
using TodoSignals_Backend.Repositories;

namespace TodoSignals_Backend.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TodoListController(ITodoListRepository todoListRepository, IUserRepository userRepository) : ControllerBase
    {
        [HttpGet("")]
        public async Task<IActionResult> GetTodoLists()
        {
            var userId = await GetCurrentUserIdAsync();
            if (userId == null)
                return AccountNotFound();

            var res = await todoListRepository.GetTodoListsAsync(userId);
            return Ok(res);
        }

        [HttpPost("")]
        public async Task<IActionResult> AddTodoList([FromBody] AddTodoListModel addTodoList)
        {
            var userId = await GetCurrentUserIdAsync();
            if (userId == null)
                return AccountNotFound();

            var createdList = await todoListRepository.AddTodoListAsync(userId, addTodoList);
            return StatusCode(StatusCodes.Status201Created, createdList);
        }

        [HttpPost("todo")]
        public async Task<IActionResult> AddTodo([FromBody] AddTodoTaskModel addTodoTask)
        {
            var userId = await GetCurrentUserIdAsync();
            if (userId == null)
                return AccountNotFound();

            var createdTodo = await todoListRepository.AddTodoAsync(userId, addTodoTask);
            if (createdTodo == null)
                return NotFound();

            return StatusCode(StatusCodes.Status201Created, createdTodo);
        }

        [HttpPatch("{id:int}")]
        public async Task<IActionResult> UpdateTodoList([FromRoute] int id, [FromBody] UpdateTodoListModel update)
        {
            var userId = await GetCurrentUserIdAsync();
            if (userId == null)
                return AccountNotFound();

            var updatedList = await todoListRepository.UpdateTodoListAsync(userId, id, update);
            if (updatedList == null)
                return NotFound();

            return Ok(updatedList);
        }

        [HttpPatch("todo/{id:int}")]
        public async Task<IActionResult> UpdateTodo([FromRoute] int id, [FromBody] UpdateTodoModel update)
        {
            var userId = await GetCurrentUserIdAsync();
            if (userId == null)
                return AccountNotFound();

            var updatedTodo = await todoListRepository.UpdateTodoAsync(userId, id, update);
            if (updatedTodo == null)
                return NotFound();

            return Ok(updatedTodo);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteTodoList([FromRoute] int id)
        {
            var userId = await GetCurrentUserIdAsync();
            if (userId == null)
                return AccountNotFound();

            var res = await todoListRepository.DeleteTodoListAsync(userId, id);
            if (!res)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("todo/{id:int}")]
        public async Task<IActionResult> DeleteTodo([FromRoute] int id)
        {
            var userId = await GetCurrentUserIdAsync();
            if (userId == null)
                return AccountNotFound();

            var deleted = await todoListRepository.DeleteTodoAsync(userId, id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }

        private async Task<string?> GetCurrentUserIdAsync()
        {
            var email = User.Identity?.Name;
            return email != null ? await userRepository.GetUserIdByEmail(email) : null;
        }

        private ObjectResult AccountNotFound() =>
            Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Your account no longer exists.");
    }
}
