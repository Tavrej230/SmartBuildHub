using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SmartBuildHub1.Models
{
    public class RecentProject
    {
        public string ProjectName { get; set; }
        public string Status { get; set; }
        public int ProgressPercent { get; set; }
    }
    public class HomeOwnerDshboardModel
    {
        public int TotalProjects { get; set; }
        public int RunningProjects { get; set; }
        public int CompletedProjects { get; set; }
        public List<RecentProject> RecentProjects { get; set; }
    }
}