using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enums;

namespace Domain.Services.Tasks.Dto
{
    public class TaskDto
    {
        public int TaskId { get; set; }
        public int ProjectId { get; set; }
        public int AssignedTo { get; set; }
        public string AssignedUserName { get; set; } = string.Empty;

        public string Title { get; set; }  = string.Empty;

        public string Description { get; set; } = string.Empty;

        public TaskPriority Priority { get; set; }

        public TaskItemStatus Status { get; set; }

        public DateTime DueDate { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
