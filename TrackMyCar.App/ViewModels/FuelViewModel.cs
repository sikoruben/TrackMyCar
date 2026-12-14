using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TrackMyCar.Core.Interfaces;
using TrackMyCar.Core.Models;

namespace TrackMyCar.App.ViewModels;

public partial class FuelViewModel : ObservableObject
{
    private readonly IFuelEntryService _fuelEntryService;
    private readonly ISettingsService _settingsService;
    private readonly IConfirmationService _confirmationService;

    public ObservableCollection<Car> Cars { get; } = [];

    public ObservableCollection<FuelEntry> FuelEntries { get; } = [];

    [ObservableProperty]
    private Car? selectedCar;

    [ObservableProperty]
    private FuelEntry? selectedFuelEntry;

    [ObservableProperty]
    private DateTime? entryDate = DateTime.Today;

    [ObservableProperty]
    private string mileage = string.Empty;

    [ObservableProperty]
    private string liters = string.Empty;

    [ObservableProperty]
    private string totalPrice = string.Empty;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    [ObservableProperty]
    private bool isEditing;

    [ObservableProperty]
    private bool isBusy;

    public string FormTitle =>
        IsEditing ? "Edit fuel entry" : "Add fuel entry";

    public string SaveButtonText =>
        IsEditing ? "Save changes" : "Add fuel entry";

    public FuelViewModel(
        IFuelEntryService fuelEntryService,
        ISettingsService settingsService,
        IConfirmationService confirmationService)
    {
        _fuelEntryService = fuelEntryService;
        _settingsService = settingsService;
        _confirmationService = confirmationService;
    }

    public async Task InitializeAsync(
        IEnumerable<Car> availableCars)
    {
        int? previousCarId = SelectedCar?.Id;

        Cars.Clear();

        foreach (Car car in availableCars)
        {
            Cars.Add(car);
        }

        if (Cars.Count == 0)
        {
            SelectedCar = null;
            FuelEntries.Clear();
            return;
        }

        SelectedCar =
            Cars.FirstOrDefault(
                car => car.Id == previousCarId)
            ?? Cars[0];

        await LoadFuelEntriesAsync();
    }

    async partial void OnSelectedCarChanged(Car? value)
    {
        ClearForm();

        if (value is null)
        {
            FuelEntries.Clear();
            return;
        }

        await LoadFuelEntriesAsync();
    }

    partial void OnSelectedFuelEntryChanged(FuelEntry? value)
    {
        if (value is null)
        {
            return;
        }

        EntryDate = value.Date;

        Mileage = value.Mileage.ToString(
            CultureInfo.InvariantCulture);

        Liters = value.Liters.ToString(
            "0.##",
            CultureInfo.InvariantCulture);

        TotalPrice = value.TotalPrice.ToString(
            "0.00",
            CultureInfo.InvariantCulture);

        ClearMessages();

        IsEditing = true;
    }

    partial void OnIsEditingChanged(bool value)
    {
        OnPropertyChanged(nameof(FormTitle));
        OnPropertyChanged(nameof(SaveButtonText));
    }

    public async Task LoadFuelEntriesAsync()
    {
        if (SelectedCar is null)
        {
            FuelEntries.Clear();
            return;
        }

        int carId = SelectedCar.Id;

        IsBusy = true;
        ClearMessages();

        try
        {
            IReadOnlyList<FuelEntry> entries =
                await _fuelEntryService.GetByCarIdAsync(carId);

            if (SelectedCar?.Id != carId)
            {
                return;
            }

            FuelEntries.Clear();

            foreach (FuelEntry entry in entries)
            {
                FuelEntries.Add(entry);
            }
        }
        catch (Exception exception)
        {
            ErrorMessage =
                $"Fuel entries could not be loaded: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SaveFuelEntryAsync()
    {
        if (IsBusy)
        {
            return;
        }

        ClearMessages();

        if (SelectedCar is null)
        {
            ErrorMessage =
                "Select a vehicle before adding a fuel entry.";

            return;
        }

        if (!TryValidateForm(
                out DateTime parsedDate,
                out int parsedMileage,
                out double parsedLiters,
                out decimal parsedPrice))
        {
            return;
        }

        IsBusy = true;

        try
        {
            if (IsEditing && SelectedFuelEntry is not null)
            {
                await _fuelEntryService.UpdateAsync(
                    new FuelEntry
                    {
                        Id = SelectedFuelEntry.Id,
                        CarId = SelectedCar.Id,
                        Date = parsedDate,
                        Mileage = parsedMileage,
                        Liters = parsedLiters,
                        TotalPrice = parsedPrice
                    });

                await LoadFuelEntriesAsync();

                ClearForm();

                StatusMessage =
                    "Fuel entry updated successfully.";
            }
            else
            {
                await _fuelEntryService.AddAsync(
                    new FuelEntry
                    {
                        CarId = SelectedCar.Id,
                        Date = parsedDate,
                        Mileage = parsedMileage,
                        Liters = parsedLiters,
                        TotalPrice = parsedPrice
                    });

                await LoadFuelEntriesAsync();

                ClearForm();

                StatusMessage =
                    "Fuel entry added successfully.";
            }
        }
        catch (Exception exception)
        {
            ErrorMessage =
                $"The fuel entry could not be saved: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void CreateNewFuelEntry()
    {
        if (!IsBusy)
        {
            ClearForm();
        }
    }

    [RelayCommand]
    private async Task DeleteSelectedFuelEntryAsync()
    {
        if (IsBusy)
        {
            return;
        }

        ClearMessages();

        if (SelectedFuelEntry is null)
        {
            ErrorMessage =
                "Select a fuel entry before deleting.";

            return;
        }

        FuelEntry entryToDelete = SelectedFuelEntry;

        IsBusy = true;

        try
        {
            AppSettings settings =
                await _settingsService.LoadAsync();

            if (settings.ConfirmBeforeDelete)
            {
                bool confirmed =
                    await _confirmationService.ConfirmDeleteAsync(
                        $"fuel entry from {entryToDelete.Date:yyyy-MM-dd}");

                if (!confirmed)
                {
                    StatusMessage = "Deletion cancelled.";
                    return;
                }
            }

            await _fuelEntryService.DeleteAsync(entryToDelete.Id);

            await LoadFuelEntriesAsync();

            ClearForm();

            StatusMessage =
                "Fuel entry deleted successfully.";
        }
        catch (Exception exception)
        {
            ErrorMessage =
                $"The fuel entry could not be deleted: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private bool TryValidateForm(
        out DateTime parsedDate,
        out int parsedMileage,
        out double parsedLiters,
        out decimal parsedPrice)
    {
        parsedDate = DateTime.Today;
        parsedMileage = 0;
        parsedLiters = 0;
        parsedPrice = 0;

        if (!EntryDate.HasValue)
        {
            ErrorMessage = "Date is required.";
            return false;
        }

        parsedDate = EntryDate.Value.Date;

        if (parsedDate > DateTime.Today)
        {
            ErrorMessage =
                "Fuel entry date cannot be in the future.";

            return false;
        }

        if (!int.TryParse(
                Mileage,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out parsedMileage) ||
            parsedMileage < 0)
        {
            ErrorMessage =
                "Mileage must be a non-negative whole number.";

            return false;
        }

        if (!double.TryParse(
                Liters.Trim().Replace(',', '.'),
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out parsedLiters) ||
            !double.IsFinite(parsedLiters) ||
            parsedLiters <= 0)
        {
            ErrorMessage =
                "Liters must be greater than zero.";

            return false;
        }

        if (!decimal.TryParse(
                TotalPrice.Trim().Replace(',', '.'),
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out parsedPrice) ||
            parsedPrice <= 0)
        {
            ErrorMessage =
                "Total price must be greater than zero.";

            return false;
        }

        return true;
    }

    private void ClearForm()
    {
        SelectedFuelEntry = null;
        EntryDate = DateTime.Today;
        Mileage = string.Empty;
        Liters = string.Empty;
        TotalPrice = string.Empty;

        ClearMessages();

        IsEditing = false;
    }

    private void ClearMessages()
    {
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;
    }
}