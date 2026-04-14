namespace Tast_managemant.DTOs.Request
{
    public class UpdateTaskRequestDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        //public TaskStatus Status { get; set; }
        public string? Remarks { get; set; }

        public string CreatedByName { get; set; } = string.Empty;

    }
}
