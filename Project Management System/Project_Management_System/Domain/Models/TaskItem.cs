using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enums;

namespace Domain.Models
{
    public class TaskItem
    {
        public int TaskId { get; set; }
        public int ProjectId { get; set; }
        public int AssignedTo { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TaskPriority Priority { get; set; } = TaskPriority.Medium; // Default priority is Medium
        public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;
        public DateTime DueDate { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public Project? Project { get; set; } // Navigation property to the Project
        public User? AssignedUser { get; set; } // Navigation property to the User who is assigned the task
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
