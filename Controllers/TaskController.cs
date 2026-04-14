using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Tast_managemant.DTOs.Request;
using Tast_managemant.Sevices.Iservic;

namespace Tast_managemant.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
   
    public class TaskController : ControllerBase
    {
        private readonly ITask _task;

        public TaskController(ITask task)
        {
            _task = task;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateTaskAsync(CreateTaskRequestDto requestDto)
        {
            var result = await _task.CreateTask(requestDto);

            if (result == null)
                return BadRequest("Task creation failed");

            return Ok(result);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllTaskAsync()
        {
            var result = await _task.GetAllTask();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdTaskAsync(int id)
        {
            var result = await _task.GetTaskById(id);

            if (result == null)
                return NotFound("Task not found");

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTaskAsync(int id, UpdateTaskRequestDto dto)
        {
            var result = await _task.UpdateTaskById(id, dto);

            if (result == null)
                return NotFound("Task not found");

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTaskAsync(int id)
        {
            var result = await _task.DeleteTaskById(id);

            if (!result)
                return NotFound("Task not found");

            return Ok("Task deleted successfully");
        }
    }
}