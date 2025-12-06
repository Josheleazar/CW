namespace joshcw.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; } = "International Conference 2025";
        public string Description { get; set; } = string.Empty;
        public DateTime EventDate { get; set; } = DateTime.Now.AddMonths(3);
        public string Venue { get; set; } = "University Campus";
        public string OrganizedBy { get; set; } = "ISBAT University";
        public ICollection<Registration> Registrations { get; set; } = new List<Registration>(); 
    }
}
