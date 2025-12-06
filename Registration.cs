namespace joshcw.Models
{
    public enum RegistrationType 
    {
        Audience,
        PaperPresenter
    }
    public class Registration
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty ;
        public string Phone {  get; set; } = string.Empty ;
        public string Affiliation {  get; set; } = string.Empty ; //University/Company
        public RegistrationType Type { get; set; }

        //For paper presenters only
        public string? PaperTitle { get; set; }
        public string? Abstract {  get; set; }

        public int EventId { get; set; }
        public Event Event { get; set; } = null!;
        public DateTime RegisteredOn { get; set; } = DateTime.Now;
    }
}
