using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Services.Comments.Dto
{
    public class CreateCommentsDto
    {
        [Required]
        public int TaskId { get; set; }
        [Required]
        public string CommentText { get; set; }=string.Empty;
    }
}
