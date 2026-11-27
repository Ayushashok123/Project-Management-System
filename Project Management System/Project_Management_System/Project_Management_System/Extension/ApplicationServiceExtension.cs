using Domain.Models;
using Domain.Services.Comments;
using Domain.Services.Comments.Interface;
using Domain.Services.Dashboard;
using Domain.Services.Projects;
using Domain.Services.Projects.Interface;
using Domain.Services.Tasks;
using Domain.Services.Tasks.Interface;
using Domain.Services.Users;
using Domain.Services.Users.Interface;
using Microsoft.EntityFrameworkCore;

namespace Project_Management_System.Extension
{
    public static class ApplicationServiceExtension
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddDbContext<ProjectManagementDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("defaultconnection")));

            services.AddScoped<IUserRepository,UserRepository>();
            services.AddScoped<IUserService, UserService>();
            
            services.AddScoped<IProjectRepository,ProjectRepository>();
            services.AddScoped<IprojectService,ProjectService>();

            services.AddScoped<ICommentRepository,CommentRepository>();
            services.AddScoped<ICommentService,CommentService>();

            services.AddScoped<ITaskRepository,TaskRepository>();
            services.AddScoped<ITaskService,TaskService>();

            services.AddScoped<IDashboardService,DashboardService>();   


            return services;
        }
    }
}
