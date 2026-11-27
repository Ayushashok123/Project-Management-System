using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Services.Dashboard
{
    public class DashboardDto
    {
        public int TotalProjects { get; set; }

        public int ActiveProjects { get; set; }

        public int CompletedProjects { get; set; }

        public int TotalTasks { get; set; }

        public int PendingTasks { get; set; }

        public int CompletedTasks { get; set; }
    }
}
