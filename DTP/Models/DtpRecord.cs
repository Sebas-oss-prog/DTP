// Models/DtpRecord.cs
namespace DTP.Models
{
    public class DtpRecord
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        // Шаг 1: Классификация
        public DtpClassification Classification { get; set; }

        // Шаг 2: Краткая информация
        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }
        public string Street { get; set; } = string.Empty;
        public string HouseNumber { get; set; } = string.Empty;
        public RoadRow RoadRow { get; set; }
        public int LaneNumber { get; set; }

        // Участники
        public List<Participant> Participants { get; set; } = new();

        // Транспортные средства
        public List<Vehicle> Vehicles { get; set; } = new();

        // Другие объекты
        public List<OtherObject> OtherObjects { get; set; } = new();

        // Жертвы
        public int InjuredCount { get; set; }
        public int FatalitiesCount { get; set; }

        // Комментарии
        public string Comments { get; set; } = string.Empty;

        // Шаг 3: Фотографии
        public List<string> GeneralPhotos { get; set; } = new();

        // Шаг 4: План ДТП
        public string PlanDrawingPath { get; set; } = string.Empty;

        // Вычисляемые свойства
        public int TotalParticipants => Participants.Count + Vehicles.Count + OtherObjects.Count;
        public SeverityIndicator Severity
        {
            get
            {
                if (FatalitiesCount > 0) return SeverityIndicator.Red;
                if (InjuredCount > 0) return SeverityIndicator.Yellow;
                return SeverityIndicator.Green;
            }
        }
    }
}