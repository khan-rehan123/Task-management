using Tast_managemant.DTOs.Request;
using Tast_managemant.DTOs.Response;

namespace Tast_managemant.Sevices.Iservic
{
    public interface ITask
    {
        Task<TaskResponseDto> CreateTask(CreateTaskRequestDto requestDto);
        Task<List<TaskResponseDto>> GetAllTask();
        Task<TaskResponseDto> GetTaskById(int taskId);
        Task<TaskResponseDto?> UpdateTaskById(int taskId, UpdateTaskRequestDto requestDto);
        Task<bool> DeleteTaskById(int taskId);

    }
}
