namespace CMCS_MVC_Prototype.Models
{
    public class Claim
    {
        public int Id { get; set; }
        public string LecturerId { get; set; }
        public double HoursWorked { get; set; } // Matches the form input
        public double HourlyRate { get; set; }  // Matches the form input
        public string Notes { get; set; }
        public string DocumentPath { get; set; }
        public string Status { get; set; } = "Pending"; // Default status
    }
}