using System.ComponentModel.DataAnnotations;

namespace TodoWebApp.Models;

public class TodoItem
{
    public int Id { get; set; }

    [Display(Name = "Created Time")]
    [DataType(DataType.Text)]
    public DateTime CreatedTime { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Description is required!")]
    [StringLength(25)]
    [Display(Name = "Task")]
    public string? Description { get; set; }

    public PriorityLevel Priority { get; set; } = PriorityLevel.Normal;

    public bool Completed { get; set; } = false;
}

public enum PriorityLevel
{
    Low, Normal, High
}