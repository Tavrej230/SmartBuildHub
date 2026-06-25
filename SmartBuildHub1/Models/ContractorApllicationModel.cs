using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SmartBuildHub1.Models
{
    public class ContractorApllicationModel
    {
        public string ProjectName { get; set; }
    public string HomeownerName { get; set; }
    public string DesignPath { get; set; }
    public decimal EstimatedBudget { get; set; }
    public string EstimatedDuration { get; set; }
    public string Status { get; set; }
    public DateTime? SubmittedAt { get; set; }
    }
}