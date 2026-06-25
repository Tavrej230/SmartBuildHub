using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;

namespace SmartBuildHub1.Models
{
    public class RecentApplicationModel
    {
        public string ProjectName { get; set; }
        public decimal Budget { get; set; }
        public string Status { get; set; }
    }

    // Pure Dashboard page ke data ke liye
    public class ContractorDashboardModel
    {
        public int ProjectId { get; set; }    
        public int AvailableProjectsCount { get; set; }
        public int AppliedProjectsCount { get; set; }
        public int AssignedProjectsCount { get; set; }
        public List<RecentApplicationModel> RecentApplications { get; set; }
    }
}