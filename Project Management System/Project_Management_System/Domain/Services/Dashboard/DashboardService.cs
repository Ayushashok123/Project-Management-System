using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enums;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Domain.Services.Dashboard
{
    public class DashboardService : IDashboardService
    {
        private readonly ProjectManagementDbContext _context;

        public DashboardService(ProjectManagementDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardDto> GetSummaryAsync()
        {
            var totalprojects=await _context.Projects.CountAsync();

            var activateprojects=await _context.Projects.CountAsync(p=>p.Status==ProjectStatus.InProgress);

            var completedprojects=await _context.Projects.CountAsync(p=>p.Status==ProjectStatus.Completed);

            var totaltasks=await _context.Tasks.CountAsync();

            var pendingtasks=await _context.Tasks.CountAsync(t=>t.Status==TaskItemStatus.Pending);

            var completedtasks=await _context.Tasks.CountAsync(t=>t.Status==TaskItemStatus.Completed);

            return new DashboardDto
            {
                TotalProjects = totalprojects,
                ActiveProjects = activateprojects,
                CompletedProjects = completedprojects,
                TotalTasks = totaltasks,
                PendingTasks = pendingtasks,
                CompletedTasks = completedtasks

            };

        }
    }
}
