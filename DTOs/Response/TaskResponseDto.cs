using Tast_managemant.Enum;

namespace Tast_managemant.DTOs.Response
{
    public class TaskResponseDto
    {
        public int TaskId { get; set; }

        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }
        public TaskManagementStatu Status { get; set; }
        public string? Remarks { get; set; }

        public DateTime CreatedOn { get; set; }
        public DateTime? LastUpdatedOn { get; set; }

        public string CreatedByName { get; set; } = string.Empty;
        public int CreatedById { get; set; }

        public string? LastUpdatedByName { get; set; }
        public int? LastUpdatedById { get; set; }
      
    }
}
