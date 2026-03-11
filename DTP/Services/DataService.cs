// Services/DataService.cs

using DTP.Models;
using System.Text.Json;

namespace DTP.Services
{
    public class DataService : IDataService
    {
        private readonly string _recordsPath;
        private readonly string _photosPath;
        private readonly string _drawingsPath;

        public DataService()
        {
            var appDataPath = FileSystem.AppDataDirectory;
            _recordsPath = Path.Combine(appDataPath, "records.json");
            _photosPath = Path.Combine(appDataPath, "photos");
            _drawingsPath = Path.Combine(appDataPath, "drawings");

            Directory.CreateDirectory(_photosPath);
            Directory.CreateDirectory(_drawingsPath);
        }

        public async Task<List<DtpRecord>> GetAllRecords()
        {
            if (!File.Exists(_recordsPath))
                return new List<DtpRecord>();

            var json = await File.ReadAllTextAsync(_recordsPath);
            return JsonSerializer.Deserialize<List<DtpRecord>>(json) ?? new();
        }

        public async Task<DtpRecord> GetRecord(string id)
        {
            var records = await GetAllRecords();
            return records.FirstOrDefault(r => r.Id == id) ?? new DtpRecord();
        }

        public async Task SaveRecord(DtpRecord record)
        {
            var records = await GetAllRecords();
            var existingIndex = records.FindIndex(r => r.Id == record.Id);

            if (existingIndex >= 0)
                records[existingIndex] = record;
            else
                records.Add(record);

            var json = JsonSerializer.Serialize(records);
            await File.WriteAllTextAsync(_recordsPath, json);
        }

        public async Task DeleteRecord(string id)
        {
            var records = await GetAllRecords();
            var record = records.FirstOrDefault(r => r.Id == id);
            if (record != null)
            {
                // Удаляем связанные файлы
                foreach (var photo in record.GeneralPhotos)
                    TryDeleteFile(photo);

                foreach (var vehicle in record.Vehicles)
                    foreach (var photo in vehicle.DamagePhotos)
                        TryDeleteFile(photo);

                foreach (var obj in record.OtherObjects)
                    foreach (var photo in obj.Photos)
                        TryDeleteFile(photo);

                if (!string.IsNullOrEmpty(record.PlanDrawingPath))
                    TryDeleteFile(record.PlanDrawingPath);

                records.Remove(record);
                var json = JsonSerializer.Serialize(records);
                await File.WriteAllTextAsync(_recordsPath, json);
            }
        }

        public async Task<string> SavePhoto(byte[] photoData, string fileName)
        {
            var fullPath = Path.Combine(_photosPath, fileName);
            await File.WriteAllBytesAsync(fullPath, photoData);
            return fullPath;
        }

        public async Task<string> SaveDrawing(Stream drawingStream, string fileName)
        {
            var fullPath = Path.Combine(_drawingsPath, fileName);
            using var fileStream = File.Create(fullPath);
            await drawingStream.CopyToAsync(fileStream);
            return fullPath;
        }

        private void TryDeleteFile(string path)
        {
            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch { }
        }
    }
}