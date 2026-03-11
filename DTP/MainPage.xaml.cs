using System.Collections.ObjectModel;
using System.Text.Json;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;
using DTP.Models;

namespace DTP;

public partial class MainPage : ContentPage
{
    // Модели данных
    public class Participant
    {
        public string FullName { get; set; } = string.Empty;
        public string DriverLicenseNumber { get; set; } = string.Empty;
    }

    public class DtpRecord
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Classification { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Street { get; set; } = string.Empty;
        public string HouseNumber { get; set; } = string.Empty;
        public string RoadRow { get; set; } = string.Empty;
        public int LaneNumber { get; set; }
        public ObservableCollection<Participant> Participants { get; set; } = new();
        public ObservableCollection<Vehicle> Vehicles { get; set; } = new();
        public int InjuredCount { get; set; }
        public int FatalitiesCount { get; set; }
        public string Comments { get; set; } = string.Empty;
        public ObservableCollection<string> Photos { get; set; } = new();
        public string PlanPath { get; set; } = string.Empty;

        public string SeverityColor => FatalitiesCount > 0 ? "#FF0000" :
                                       (InjuredCount > 0 ? "#FFFF00" : "#00FF00");
        public int ParticipantsCount => Participants.Count + Vehicles.Count;
        public string DateFormatted => Date.ToString("dd.MM.yyyy HH:mm");
        public string Address => $"{Street}, д. {HouseNumber}";
    }

    // Поля класса
    private ObservableCollection<DtpRecord> _records = new();
    private DtpRecord _currentRecord = new();
    private int _currentStep = 1;
    private readonly string _recordsPath;
    private readonly string _photosPath;
    private readonly string _drawingsPath;
    private List<PointF> _drawingPoints = new();

    public MainPage()
    {
        InitializeComponent();

        // Инициализация путей
        var appDataPath = FileSystem.AppDataDirectory;
        _recordsPath = Path.Combine(appDataPath, "dtp_records.json");
        _photosPath = Path.Combine(appDataPath, "photos");
        _drawingsPath = Path.Combine(appDataPath, "drawings");

        Directory.CreateDirectory(_photosPath);
        Directory.CreateDirectory(_drawingsPath);

        // Загрузка данных
        LoadRecords();

        // Настройка холста для рисования
        SetupDrawingCanvas();

        // Установка текущей даты и времени
        IncidentDatePicker.Date = DateTime.Now;
        IncidentTimePicker.Time = DateTime.Now.TimeOfDay;
    }

    private void SetupDrawingCanvas()
    {
        DrawingCanvas.Drawable = new CanvasDrawable(_drawingPoints);

        var panGesture = new PanGestureRecognizer();
        panGesture.PanUpdated += OnCanvasPanUpdated;
        DrawingCanvas.GestureRecognizers.Add(panGesture);
    }

    private void OnCanvasPanUpdated(object sender, PanUpdatedEventArgs e)
    {
        switch (e.StatusType)
        {
            case GestureStatus.Started:
                _drawingPoints.Clear();
                break;
            case GestureStatus.Running:
                var point = new PointF((float)e.TotalX, (float)e.TotalY);
                _drawingPoints.Add(point);
                DrawingCanvas.Invalidate();
                break;
        }
    }

    private async void LoadRecords()
    {
        try
        {
            if (File.Exists(_recordsPath))
            {
                var json = await File.ReadAllTextAsync(_recordsPath);
                var records = JsonSerializer.Deserialize<ObservableCollection<DtpRecord>>(json);
                if (records != null)
                    _records = records;
            }

            DtpListView.ItemsSource = _records;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось загрузить записи: {ex.Message}", "OK");
        }
    }

    private async void SaveRecords()
    {
        try
        {
            var json = JsonSerializer.Serialize(_records);
            await File.WriteAllTextAsync(_recordsPath, json);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось сохранить записи: {ex.Message}", "OK");
        }
    }

    private void OnNewDtpClicked(object sender, EventArgs e)
    {
        _currentRecord = new DtpRecord
        {
            Date = DateTime.Now,
            Participants = new ObservableCollection<Participant>(),
            Vehicles = new ObservableCollection<Vehicle>(),
            Photos = new ObservableCollection<string>()
        };

        _currentStep = 1;
        UpdateStepVisibility();

        // Очистка полей
        StreetEntry.Text = string.Empty;
        HouseEntry.Text = string.Empty;
        RoadRowPicker.SelectedIndex = -1;
        LaneEntry.Text = string.Empty;
        CommentsEditor.Text = string.Empty;
        InjuredSlider.Value = 0;
        FatalitiesSlider.Value = 0;
        _drawingPoints.Clear();
        DrawingCanvas.Invalidate();

        ParticipantsCollection.ItemsSource = _currentRecord.Participants;
        VehiclesCollection.ItemsSource = _currentRecord.Vehicles;
        PhotosCollection.ItemsSource = _currentRecord.Photos;

        ConstructorFrame.IsVisible = true;
    }

    private void OnConstructorBackClicked(object sender, EventArgs e)
    {
        if (_currentStep > 1)
        {
            _currentStep--;
            UpdateStepVisibility();
        }
        else
        {
            ConstructorFrame.IsVisible = false;
        }
    }

    private void OnConstructorCloseClicked(object sender, EventArgs e)
    {
        ConstructorFrame.IsVisible = false;
    }

    private void OnNavBackClicked(object sender, EventArgs e)
    {
        if (_currentStep > 1)
        {
            _currentStep--;
            UpdateStepVisibility();
        }
    }

    private void UpdateStepVisibility()
    {
        // Обновление индикаторов
        Step1Indicator.BackgroundColor = _currentStep >= 1 ? Color.FromArgb("#2196F3") : Color.FromArgb("#CCCCCC");
        Step2Indicator.BackgroundColor = _currentStep >= 2 ? Color.FromArgb("#2196F3") : Color.FromArgb("#CCCCCC");
        Step3Indicator.BackgroundColor = _currentStep >= 3 ? Color.FromArgb("#2196F3") : Color.FromArgb("#CCCCCC");
        Step4Indicator.BackgroundColor = _currentStep >= 4 ? Color.FromArgb("#2196F3") : Color.FromArgb("#CCCCCC");
        Step5Indicator.BackgroundColor = _currentStep >= 5 ? Color.FromArgb("#2196F3") : Color.FromArgb("#CCCCCC");

        // Обновление содержимого
        Step1Content.IsVisible = _currentStep == 1;
        Step2Content.IsVisible = _currentStep == 2;
        Step3Content.IsVisible = _currentStep == 3;
        Step4Content.IsVisible = _currentStep == 4;
        Step5Content.IsVisible = _currentStep == 5;

        NavBackButton.IsVisible = _currentStep > 1;

        // Обновление заголовка
        ConstructorTitleLabel.Text = _currentStep switch
        {
            1 => "Шаг 1: Классификация",
            2 => "Шаг 2: Информация",
            3 => "Шаг 3: Фотографии",
            4 => "Шаг 4: Схема",
            5 => "Шаг 5: Сохранение",
            _ => "Конструктор ДТП"
        };
    }

    private void OnStep1NextClicked(object sender, EventArgs e)
    {
        if (ClassificationCollision.IsChecked)
            _currentRecord.Classification = "Столкновение";
        else if (ClassificationOverturn.IsChecked)
            _currentRecord.Classification = "Опрокидывание";
        else if (ClassificationObstacle.IsChecked)
            _currentRecord.Classification = "Наезд на препятствие";
        else if (ClassificationPedestrian.IsChecked)
            _currentRecord.Classification = "Наезд на пешехода";
        else if (ClassificationAnimal.IsChecked)
            _currentRecord.Classification = "Наезд на животное";
        else if (ClassificationOther.IsChecked)
            _currentRecord.Classification = "Иное";

        _currentStep = 2;
        UpdateStepVisibility();
    }

    private void OnAddParticipantClicked(object sender, EventArgs e)
    {
        _currentRecord.Participants.Add(new Participant());
    }

    private void OnRemoveParticipantClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is Participant participant)
        {
            _currentRecord.Participants.Remove(participant);
        }
    }

    private void OnAddVehicleClicked(object sender, EventArgs e)
    {
        _currentRecord.Vehicles.Add(new Vehicle());
    }

    private void OnRemoveVehicleClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is Vehicle vehicle)
        {
            _currentRecord.Vehicles.Remove(vehicle);
        }
    }

    private async void OnAddDamagePhotoClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is Vehicle vehicle)
        {
            try
            {
                var photo = await MediaPicker.CapturePhotoAsync();
                if (photo != null)
                {
                    using var stream = await photo.OpenReadAsync();
                    var bytes = new byte[stream.Length];
                    await stream.ReadAsync(bytes);

                    var fileName = $"damage_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";
                    var path = Path.Combine(_photosPath, fileName);
                    await File.WriteAllBytesAsync(path, bytes);

                    vehicle.DamagePhotos.Add(path);
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Ошибка", $"Не удалось сделать фото: {ex.Message}", "OK");
            }
        }
    }

    private void OnInjuredSliderChanged(object sender, ValueChangedEventArgs e)
    {
        _currentRecord.InjuredCount = (int)e.NewValue;
        InjuredCountLabel.Text = _currentRecord.InjuredCount.ToString();
    }

    private void OnFatalitiesSliderChanged(object sender, ValueChangedEventArgs e)
    {
        _currentRecord.FatalitiesCount = (int)e.NewValue;
        FatalitiesCountLabel.Text = _currentRecord.FatalitiesCount.ToString();
    }

    private bool ValidateStep2()
    {
        if (string.IsNullOrWhiteSpace(StreetEntry.Text))
        {
            DisplayAlert("Ошибка", "Введите улицу", "OK");
            return false;
        }

        if (string.IsNullOrWhiteSpace(HouseEntry.Text))
        {
            DisplayAlert("Ошибка", "Введите номер дома", "OK");
            return false;
        }

        if (RoadRowPicker.SelectedIndex == -1)
        {
            DisplayAlert("Ошибка", "Выберите ряд дороги", "OK");
            return false;
        }

        if (!int.TryParse(LaneEntry.Text, out int lane) || lane <= 0)
        {
            DisplayAlert("Ошибка", "Введите корректный номер полосы", "OK");
            return false;
        }

        foreach (var p in _currentRecord.Participants)
        {
            if (string.IsNullOrWhiteSpace(p.FullName) || string.IsNullOrWhiteSpace(p.DriverLicenseNumber))
            {
                DisplayAlert("Ошибка", "Заполните все поля участников", "OK");
                return false;
            }
        }

        foreach (var v in _currentRecord.Vehicles)
        {
            if (string.IsNullOrWhiteSpace(v.LicensePlate) || string.IsNullOrWhiteSpace(v.RegistrationCertificate))
            {
                DisplayAlert("Ошибка", "Заполните все поля ТС", "OK");
                return false;
            }
        }

        return true;
    }

    private void OnStep2NextClicked(object sender, EventArgs e)
    {
        if (!ValidateStep2()) return;

        _currentRecord.Street = StreetEntry.Text ?? string.Empty;
        _currentRecord.HouseNumber = HouseEntry.Text ?? string.Empty;
        _currentRecord.RoadRow = RoadRowPicker.SelectedItem?.ToString() ?? string.Empty;
        _currentRecord.LaneNumber = int.Parse(LaneEntry.Text ?? "1");
        _currentRecord.Date = IncidentDatePicker.Date.Add(IncidentTimePicker.Time);
        _currentRecord.Comments = CommentsEditor.Text ?? string.Empty;

        _currentStep = 3;
        UpdateStepVisibility();
    }

   

private async void OnTakePhotoClicked(object sender, EventArgs e)
{
    var status = await Permissions.CheckStatusAsync<Permissions.Camera>();

    if (status != PermissionStatus.Granted)
    {
        status = await Permissions.RequestAsync<Permissions.Camera>();
    }

    if (status != PermissionStatus.Granted)
    {
        await DisplayAlert("Ошибка", "Нет доступа к камере", "OK");
        return;
    }

    try
    {
        var photo = await MediaPicker.CapturePhotoAsync();
        if (photo != null)
        {
            using var stream = await photo.OpenReadAsync();
            var fileName = $"photo_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";
            var path = Path.Combine(FileSystem.AppDataDirectory, fileName);

            using var newStream = File.OpenWrite(path);
            await stream.CopyToAsync(newStream);

            _currentRecord.Photos.Add(path);
        }
    }
    catch (Exception ex)
    {
        await DisplayAlert("Ошибка", $"Не удалось сделать фото: {ex.Message}", "OK");
    }
}

private void OnRemovePhotoClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is string photoPath)
        {
            _currentRecord.Photos.Remove(photoPath);
            try { if (File.Exists(photoPath)) File.Delete(photoPath); } catch { }
        }
    }

    private void OnStep3NextClicked(object sender, EventArgs e)
    {
        _currentStep = 4;
        UpdateStepVisibility();
    }

    private void OnClearCanvasClicked(object sender, EventArgs e)
    {
        _drawingPoints.Clear();
        DrawingCanvas.Invalidate();
    }

    private async void OnSaveCanvasClicked(object sender, EventArgs e)
    {
        try
        {
            var fileName = $"plan_{DateTime.Now:yyyyMMdd_HHmmss}.json";
            var path = Path.Combine(_drawingsPath, fileName);

            var pointsData = _drawingPoints.Select(p => new { X = p.X, Y = p.Y }).ToList();
            var pointsJson = JsonSerializer.Serialize(pointsData);
            await File.WriteAllTextAsync(path, pointsJson);

            _currentRecord.PlanPath = path;
            await DisplayAlert("Успех", "Схема сохранена", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось сохранить схему: {ex.Message}", "OK");
        }
    }

    private void OnStep4NextClicked(object sender, EventArgs e)
    {
        _currentStep = 5;
        UpdateStepVisibility();
    }

    private async void OnSaveDtpClicked(object sender, EventArgs e)
    {
        try
        {
            _records.Add(_currentRecord);
            SaveRecords();

            ConstructorFrame.IsVisible = false;
            LoadRecords();

            await DisplayAlert("Успех", "Запись о ДТП сохранена", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось сохранить запись: {ex.Message}", "OK");
        }
    }

    private async void OnDtpTapped(object sender, TappedEventArgs e)
    {
        if (sender is Border border && border.BindingContext is DtpRecord record)
        {
            await ShowDetails(record);
        }
    }

    private async void OnDeleteDtpInvoked(object sender, EventArgs e)
    {
        if (sender is SwipeItem swipeItem && swipeItem.BindingContext is DtpRecord record)
        {
            var confirm = await DisplayAlert("Подтверждение",
                "Вы уверены, что хотите удалить запись?", "Да", "Нет");

            if (confirm)
            {
                _records.Remove(record);
                SaveRecords();
                LoadRecords();
            }
        }
    }

    private async Task ShowDetails(DtpRecord record)
    {
        DetailsContent.Children.Clear();

        // Заголовок
        DetailsContent.Children.Add(new Label
        {
            Text = $"ДТП от {record.DateFormatted}",
            FontSize = 20,
            FontAttributes = FontAttributes.Bold,
            Margin = new Thickness(0, 0, 0, 10)
        });

        // Классификация
        AddDetailSection("Классификация", record.Classification);

        // Место
        AddDetailSection("Место", $"{record.Street}, д. {record.HouseNumber}");
        AddDetailSection("Ряд дороги", record.RoadRow);
        AddDetailSection("Полоса", record.LaneNumber.ToString());

        // Участники
        if (record.Participants.Any())
        {
            AddDetailSection("Участники", "");
            foreach (var p in record.Participants)
            {
                DetailsContent.Children.Add(new Label
                {
                    Text = $"• {p.FullName} (ВУ: {p.DriverLicenseNumber})",
                    FontSize = 14,
                    Margin = new Thickness(20, 0, 0, 5)
                });
            }
        }

        // ТС
        if (record.Vehicles.Any())
        {
            AddDetailSection("Транспортные средства", "");
            foreach (var v in record.Vehicles)
            {
                DetailsContent.Children.Add(new Label
                {
                    Text = $"• {v.LicensePlate} (Свид: {v.RegistrationCertificate})",
                    FontSize = 14,
                    Margin = new Thickness(20, 0, 0, 5)
                });
            }
        }

        // Жертвы
        if (record.InjuredCount > 0 || record.FatalitiesCount > 0)
        {
            AddDetailSection("Жертвы", $"Раненых: {record.InjuredCount}, Погибших: {record.FatalitiesCount}");
        }

        // Комментарий
        if (!string.IsNullOrWhiteSpace(record.Comments))
        {
            AddDetailSection("Комментарий", record.Comments);
        }

        // Фото
        // Фото
        if (record.Photos.Any())
        {
            AddDetailSection("Фотографии", $"Всего: {record.Photos.Count}");

            foreach (var photoPath in record.Photos)
            {
                if (File.Exists(photoPath))
                {
                    DetailsContent.Children.Add(new Image
                    {
                        Source = ImageSource.FromFile(photoPath),
                        HeightRequest = 200,
                        Aspect = Aspect.AspectFill,
                        Margin = new Thickness(0, 5, 0, 10)
                    });
                }
            }
        }

        DetailsFrame.IsVisible = true;
    }

    private void AddDetailSection(string title, string content)
    {
        DetailsContent.Children.Add(new Label
        {
            Text = title,
            FontSize = 16,
            FontAttributes = FontAttributes.Bold,
            Margin = new Thickness(0, 10, 0, 5)
        });

        if (!string.IsNullOrWhiteSpace(content))
        {
            DetailsContent.Children.Add(new Label
            {
                Text = content,
                FontSize = 14,
                Margin = new Thickness(10, 0, 0, 5)
            });
        }
    }

    private void OnDetailsCloseClicked(object sender, EventArgs e)
    {
        DetailsFrame.IsVisible = false;
    }
}

// Класс для рисования на холсте
public class CanvasDrawable : IDrawable
{
    private List<PointF> _points;

    public CanvasDrawable(List<PointF> points)
    {
        _points = points;
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.StrokeColor = Colors.Black;
        canvas.StrokeSize = 3;

        if (_points.Count > 1)
        {
            for (int i = 0; i < _points.Count - 1; i++)
            {
                canvas.DrawLine(_points[i], _points[i + 1]);
            }
        }
    }
}