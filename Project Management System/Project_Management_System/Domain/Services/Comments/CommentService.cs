using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Domain.Models;
using Domain.Services.Comments.Dto;
using Domain.Services.Comments.Interface;
using Domain.Services.Tasks.Interface;

namespace Domain.Services.Comments
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepository;
        private readonly ITaskRepository _taskRepository;
        private readonly IMapper _mapper;

        public CommentService(ICommentRepository commentRepository,ITaskRepository taskRepository,IMapper mapper)
        {
            _commentRepository = commentRepository;
            _taskRepository = taskRepository;
            _mapper = mapper;
        }

        public async Task<List<CommentDto>> GetByTaskIdAsync(int taskId)
        {
            var comments=await _commentRepository.GetTaskByIdAsync(taskId);
            return _mapper.Map<List<CommentDto>>(comments);
        }
        public async Task<CommentDto?> CreateAsync(CreateCommentsDto dto, int UserId)
        {
            var task = await _taskRepository.GetByIdAsync(dto.TaskId);
            if(task==null)
                return null;

            var comment = new Comment
            {
                TaskId = dto.TaskId,
                UserId = UserId,
                CommentText = dto.CommentText,
                CreatedDate = DateTime.UtcNow
            };
            await _commentRepository.AddAsync(comment);
            return _mapper.Map<CommentDto>(comment);

        }
        public async Task<bool> DeleteAsync(int id, int UserId, string Role)
        {
            var comment=await _commentRepository.GetByIdAsync(id);
            if(comment==null)
                return false;

            if(comment.UserId!=UserId && Role!="Admin")
                return false;

            await _commentRepository.DeleteAsync(comment);
            return true;
        }
    }
}
