using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Comment
    {
        public int CommentId { get; set; }
        public int TaskId { get; set; }
        public int UserId { get; set; }
        public string CommentText { get; set; } = string.Empty; 
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public TaskItem? Task { get; set; } // Navigation property to the Task
        public User? User { get; set; } // Navigation property to the User who made the comment
    }
}
