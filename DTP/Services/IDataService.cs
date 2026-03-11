// Services/IDataService.cs
using DTP.Models;

namespace DTP.Services
{
    public interface IDataService
    {
        Task<List<DtpRecord>> GetAllRecords();
        Task<DtpRecord> GetRecord(string id);
        Task SaveRecord(DtpRecord record);
        Task DeleteRecord(string id);
        Task<string> SavePhoto(byte[] photoData, string fileName);
        Task<string> SaveDrawing(Stream drawingStream, string fileName);
    }
}