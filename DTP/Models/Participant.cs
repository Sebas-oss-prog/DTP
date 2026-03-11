// Models/Participant.cs
namespace DTP.Models
{
    public class Participant
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string FullName { get; set; } = string.Empty;
        public string DriverLicenseNumber { get; set; } = string.Empty;
    }
}