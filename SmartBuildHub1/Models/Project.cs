using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SmartBuildHub1.Models
{
    public class Project
    {
        // Properties...
        public string ProjectName { get; set; }
        public decimal Budget { get; set; }
        public int DurationDays { get; set; }
        public string Location { get; set; }
        public string PlotSize { get; set; }
        public string TypeOfHouse { get; set; }
        public int NumberOfFloors { get; set; }
        public string WantBasement { get; set; }
        public string ParkingRequired { get; set; }
        public string NumberOfBedrooms { get; set; }
        public int NumberOfBathrooms { get; set; }
        public string KitchenOnEachFloor { get; set; }
        public string PreferredMaterial { get; set; }
        public string PreferredStyle { get; set; }
        public bool IncludeSolarPanel { get; set; }
        public string DesignReferenceLink { get; set; }
        public string ProjectDescription { get; set; }
        public string AdditionalRooms { get; set; }
        public string OutdoorAreas { get; set; }

        // 💡 Constructor: Iska sequence ekdam dhyan se dekhein (Total 19 items hain)
        public Project(string projectName, decimal budget, int durationDays, string location,
                       string plotSize, string typeOfHouse, int numberOfFloors, string wantBasement,
                       string parkingRequired, string numberOfBedrooms, int numberOfBathrooms, string kitchenOnEachFloor,
                       string preferredMaterial, string preferredStyle, bool includeSolarPanel, string designReferenceLink,
                       string projectDescription, string additionalRooms, string outdoorAreas)
        {
            this.ProjectName = projectName;
            this.Budget = budget;
            this.DurationDays = durationDays;
            this.Location = location;
            this.PlotSize = plotSize;
            this.TypeOfHouse = typeOfHouse;
            this.NumberOfFloors = numberOfFloors;
            this.WantBasement = wantBasement;
            this.ParkingRequired = parkingRequired;
            this.NumberOfBedrooms = numberOfBedrooms;
            this.NumberOfBathrooms = numberOfBathrooms;
            this.KitchenOnEachFloor = kitchenOnEachFloor;
            this.PreferredMaterial = preferredMaterial;
            this.PreferredStyle = preferredStyle;
            this.IncludeSolarPanel = includeSolarPanel;
            this.DesignReferenceLink = designReferenceLink;
            this.ProjectDescription = projectDescription;
            this.AdditionalRooms = additionalRooms;
            this.OutdoorAreas = outdoorAreas;
        }
    }
}