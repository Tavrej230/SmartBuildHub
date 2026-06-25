using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SmartBuildHub1.Models
{
    public class NewProjectModel
    {
        public int SNo { get; set; }
        public int Id { get; set; } // Map with Primary Key for Apply Action
        public string ProjectName { get; set; }
        public int DurationDays { get; set; } // Fixed name from DurationInDays
        public decimal Budget { get; set; }
        public string Location { get; set; }
        public string HomeownerName { get; set; }
        public string HomeownerPhone { get; set; }
        public string HomeownerImage { get; set; }
        public string Status { get; set; }
        public string PlotSize { get; set; }
        public string HouseType { get; set; }
        public string NoOfFloor { get; set; } // Fixed name from NoOfFloors
        public string Basement { get; set; }
        public string Parking { get; set; }
        public string Bedrooms { get; set; }
        public int Bathrooms { get; set; }
        public string KitchenOnEachFloor { get; set; }
        public string AdditionalRooms { get; set; }
        public string OutdoorAreas { get; set; }
    }
}