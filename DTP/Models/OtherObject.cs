// Models/OtherObject.cs
namespace DTP.Models
{
    public class OtherObject
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string ObjectType { get; set; } = string.Empty; // Препятствие, животное и т.д.
        public string Description { get; set; } = string.Empty;
        public List<string> Photos { get; set; } = new();
    }
}