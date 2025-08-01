using TaskManagementApp.Domain.Common;

namespace TaskManagementApp.Domain.Entities
{
    public class User : BaseEntity
    {
        public string Username { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;

        public List<TaskItem> Tasks { get; set; } = new();
    }
}
