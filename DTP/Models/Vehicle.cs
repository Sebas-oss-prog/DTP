namespace DTP.Models
{
    public class Vehicle
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string LicensePlate { get; set; } = string.Empty;
        public string RegistrationCertificate { get; set; } = string.Empty;
        public List<string> DamagePhotos { get; set; } = new();
    }
}