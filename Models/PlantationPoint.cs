namespace ForestDeptNew.Models
{
    public class PlantationPoint
    {
        public int SiteId { get; set; }
        public int NoOfPlanationDone { get; set; }

        public string Direction { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public string ImageName { get; set; }


        public string SiteName { get; set; }
        public string PlantationDate { get; set; }
        public string Landmark { get; set; }
    }
}