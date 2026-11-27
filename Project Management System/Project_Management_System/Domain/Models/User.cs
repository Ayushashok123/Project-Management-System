using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enums;

namespace Domain.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; }= string.Empty;
        public string Email { get; set; }= string.Empty;
        public string PasswordHash { get; set; }= string.Empty;
        public UserRole Role { get; set; }= UserRole.TeamMember; 
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public ICollection<ProjectMember> ProjectMembers { get; set; } = new List<ProjectMember>();
        public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
