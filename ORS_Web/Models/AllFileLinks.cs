namespace ORS_Web.Models
{
    public class AllFileLinks
    {
        public int Id { get; set; }

        public string FileLink { get; set; }
        
        public string? ActualPath { get; set; } 
        public string Source { get; set; }
    }
}
