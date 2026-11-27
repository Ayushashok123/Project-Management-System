using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enums;

namespace Domain.Services.Projects.DTO
{
    public class CreateProjectDto
    {
        [Required]
        [StringLength(100)]
        public string ProjectName { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public DateTime EndDate { get; set; }
        
        public ProjectStatus status { get; set; } = ProjectStatus.Pending;
    }
}
