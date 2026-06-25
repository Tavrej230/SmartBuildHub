using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SmartBuildHub1.Models
{
    public class ApplicationViewModel
    {
        public int SNo { get; set; }
        public string ContractorName { get; set; }
        public string DesignPath { get; set; } 
        public decimal EstimatedBudget { get; set; }
        public string EstimatedDuration { get; set; }
        public string Status { get; set; }
        public string SubmittedAt { get; set; }
    }
}