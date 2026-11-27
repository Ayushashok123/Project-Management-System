using AutoMapper;
using Domain.Models;
using Domain.Services.Comments.Dto;
using Domain.Services.Projects.DTO;
using Domain.Services.Tasks.Dto;
using Domain.Services.Users.DTO;

namespace Project_Management_System.AutoMapper
{
    public class AutoMapperProfile:Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<User, UserDto>();


            CreateMap<CreateProjectDto, Project>();
            CreateMap<UpdateProjectDto, Project>();
            CreateMap<Project, ProjectDto>();


            CreateMap<CreateTaskDto, TaskItem>();
            CreateMap<CreateTaskDto, TaskItem>();
            CreateMap<UpdateTaskDto, TaskItem>();
            CreateMap<TaskItem, TaskDto>()
                .ForMember(
                    dest => dest.AssignedUserName,
                    opt => opt.MapFrom(
                        src => src.AssignedUser != null
                            ? src.AssignedUser.Name
                            : string.Empty));


            CreateMap<Comment, CommentDto>()
               .ForMember(
                   dest => dest.UserName,
                   opt => opt.MapFrom(
                       src => src.User != null
                           ? src.User.Name
                           : string.Empty));




        }


    }
}
