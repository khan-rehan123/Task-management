using System.ComponentModel.DataAnnotations;
using Tast_managemant.Enum;

namespace Tast_managemant.Models
{
    public class TaskItem
    {

        [Key]
        public int TaskId { get; set; }

        
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }

      
        public DateTime? DueDate { get; set; }
        public TaskManagementStatu Status { get; set; } = TaskManagementStatu.Pending;
        public string? Remarks { get; set; }

       
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public DateTime? LastUpdatedOn { get; set; }

       
        public string CreatedByName { get; set; } = string.Empty;
        public int CreatedById { get; set; }

        public string? LastUpdatedByName { get; set; }
        public int? LastUpdatedById { get; set; }
    }
}
