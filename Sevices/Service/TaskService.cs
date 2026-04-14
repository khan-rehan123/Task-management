using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Tast_managemant.Data;
using Tast_managemant.DTOs.Request;
using Tast_managemant.DTOs.Response;
using Tast_managemant.Enum;
using Tast_managemant.Models;
using Tast_managemant.Sevices.Iservic;

namespace Tast_managemant.Sevices
{
    public class TaskService : ITask
    {
        private readonly TaskManagementDBContext _context;

        public TaskService(TaskManagementDBContext context)
        {
            _context = context;
        }
        public async Task<TaskResponseDto> CreateTask(CreateTaskRequestDto requestDto)
        {
            var task = new TaskItem
            {
                Title = requestDto.Title,
                Description = requestDto.Description,

                DueDate = requestDto.DueDate,
                Remarks = requestDto.Remarks,
                CreatedOn = DateTime.UtcNow,
                CreatedByName = requestDto.CreatedByName,
                //CreatedById = requestDto.CreatedById,
                Status = TaskManagementStatu.Pending,

            };
            _context.Tasks.AddAsync(task);
            await _context.SaveChangesAsync();

            var response = new TaskResponseDto
            {
                TaskId = task.TaskId,
                Title = task.Title,
                Description = task.Description,
                DueDate = task.DueDate,
                Status = task.Status,
                Remarks = task.Remarks,
                CreatedOn = task.CreatedOn,
                LastUpdatedOn = task.LastUpdatedOn,
                CreatedByName = task.CreatedByName,
                CreatedById = task.CreatedById,
                LastUpdatedByName = task.LastUpdatedByName,
                LastUpdatedById = task.LastUpdatedById
            };

            return response;
        }

        public async Task<bool> DeleteTaskById(int taskId)
        {
           
            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.TaskId == taskId);
            if(task == null)
            {
                return false;
            }
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            return true;

        }

        public async Task<List<TaskResponseDto>> GetAllTask()
        {
            var tasks = await _context.Tasks.ToListAsync();
           var response = tasks.Select(task =>new TaskResponseDto {
               TaskId = task.TaskId,
               Title = task.Title,
               Description = task.Description,
               DueDate = task.DueDate,
               Status = task.Status,
               Remarks = task.Remarks,
               CreatedOn = task.CreatedOn,
               LastUpdatedOn = task.LastUpdatedOn,
               CreatedByName = task.CreatedByName,
               CreatedById = task.CreatedById,
               LastUpdatedByName = task.LastUpdatedByName,
               LastUpdatedById = task.LastUpdatedById
           }).ToList();
            return response;

        }

        public async Task<TaskResponseDto> GetTaskById(int taskId)
        {
            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.TaskId == taskId);
            if (task == null)
            {
                return null;                ;
            }
            var response = new TaskResponseDto
            {
                TaskId = task.TaskId,
                Title = task.Title,
                Description = task.Description,
                DueDate = task.DueDate,
                Status = task.Status,
                Remarks = task.Remarks,
                CreatedOn = task.CreatedOn,
                LastUpdatedOn = task.LastUpdatedOn,
                CreatedByName = task.CreatedByName,
                CreatedById = task.CreatedById,
                LastUpdatedByName = task.LastUpdatedByName,
                LastUpdatedById = task.LastUpdatedById
            };
            return response;
             
        }

        public async Task<TaskResponseDto?> UpdateTaskById(int taskId, UpdateTaskRequestDto requestDto)
        {
            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.TaskId == taskId);
            if(task == null)
            {
                return null;
            }
            task.Title = requestDto.Title;
            task.Status = TaskManagementStatu.Completed;
            task.DueDate = requestDto.DueDate;
            task.Description = requestDto.Description;
        
            task.CreatedByName = requestDto.CreatedByName;
            task.LastUpdatedOn = DateTime.UtcNow;

            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
            var response = new TaskResponseDto
            {
                TaskId = task.TaskId,
                Title = task.Title,
                Description = task.Description,
                DueDate = task.DueDate,
                Status = task.Status,
                Remarks = task.Remarks,
                CreatedOn = task.CreatedOn,
                LastUpdatedOn = task.LastUpdatedOn,
                CreatedByName = task.CreatedByName,
                CreatedById = task.CreatedById,
                LastUpdatedByName = task.LastUpdatedByName,
                LastUpdatedById = task.LastUpdatedById
            };
            return response;

        }
    }
}
