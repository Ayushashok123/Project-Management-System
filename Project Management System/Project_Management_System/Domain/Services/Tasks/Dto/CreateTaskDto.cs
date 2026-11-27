using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enums;

namespace Domain.Services.Tasks.Dto
{
    public class CreateTaskDto
    {
        [Required]
        public int ProjectId { get; set; }

        [Required]
        public int AssignedTo { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; }=string.Empty;

        public string Description { get; set; }=string.Empty;

        public TaskPriority Priority { get; set; } = TaskPriority.Medium;
        public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;

        [Required]
        public DateTime DueDate { get; set; }   
    }
}
