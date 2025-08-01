using TaskManagementApp.Domain.Common;

namespace TaskManagementApp.Domain.Entities;

public class TaskItem : BaseEntity
{
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? DueDate { get; set; }

    // Foreign Key
    public Guid UserId { get; set; }
    public User? User { get; set; }
}
