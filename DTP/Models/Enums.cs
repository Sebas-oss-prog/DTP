// Models/Enums.cs
namespace DTP.Models
{
    public enum DtpClassification
    {
        Столкновение,
        Опрокидывание,
        НаездНаПрепятствие,
        НаездНаПешехода,
        НаездНаЖивотное,
        Иное
    }

    public enum RoadRow
    {
        Первый,
        Второй,
        Третий,
        Четвертый,
        Пятый
    }

    public enum SeverityIndicator
    {
        Green,   // Нет жертв
        Yellow,  // Есть раненые
        Red      // Есть погибшие
    }
}