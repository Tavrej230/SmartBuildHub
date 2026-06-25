using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SmartBuildHub1.Models
{
    public class AssignedProjectViewModel
    {
        public int Id { get; set; }
        public string ProjectName { get; set; }
        public string FullName { get; set; }
        public int Status { get; set; } // Ise int rakhein
        public int ProgressPercent { get; set; }
        public DateTime StartDate { get; set; }
    }
}