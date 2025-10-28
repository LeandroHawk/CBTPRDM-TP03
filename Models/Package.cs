using System;
using System.Collections.Generic;

namespace PackageTrackerApp.Models
{
    //lEANDRO FELIX E PEDRO XAVIER
    public class Package
    {
        public string Id { get; set; }
        public string Status { get; set; }
        public DateTime ShipmentDate { get; set; }
        public DateTime EstimatedDeliveryDate { get; set; }
        public string CurrentLocation { get; set; }
        public List<string> EventHistory { get; set; } = new List<string>();
    }
}