using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SmartBuildHub1.Models
{
    public class ViewProject
    {
        public int HomeOwnerId { get; set; }
        public string ProjectName { get; set; }
        public int DurationDays { get; set; } // SQL के DurationDays से मैच होना चाहिए
        public decimal Budget { get; set; }
        public string Location { get; set; }
        public int ProgressPercent { get; set; }
        public string Status { get; set; }
        public string PlotSize { get; set; }
        public string HouseType { get; set; }
        public int NoOfFloor { get; set; }
        public string Basement { get; set; }
        public string Parking { get; set; }
        public int Bedrooms { get; set; }
        public int Bathrooms { get; set; }
        public string KitchenOnEachFloor { get; set; }
        public string AdditionalRooms { get; set; }
        public string OutdoorAreas { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}