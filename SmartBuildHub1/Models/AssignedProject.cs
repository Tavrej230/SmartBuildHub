using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;

namespace SmartBuildHub1.Models
{
    public class AssignedProject
    {
        public int Id { get; set; }
        public string ProjectName { get; set; }
        public string Status { get; set; }
        public int Progress { get; set; }
        public DateTime StartDate { get; set; }
        public int HomeownerId { get; set; }
        public string HomeownerName { get; set; }


    }
}