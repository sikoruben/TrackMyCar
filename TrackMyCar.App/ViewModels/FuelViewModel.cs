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
        IFuelEntryService fuelEntryService)
    {
        _fuelEntryService = fuelEntryService;
    }

    public async Task InitializeAsync(
        IEnumerable<Car> availableCars)
    {
        Cars.Clear();

        foreach (Car car in availableCars)
        {
            Cars.Add(car);
        }

        if (Cars.Count > 0)
        {
            SelectedCar = Cars[0];
        }
    }

    partial void OnIsEditingChanged(bool value)
    {
        OnPropertyChanged(nameof(FormTitle));
        OnPropertyChanged(nameof(SaveButtonText));
    }

    async partial void OnSelectedCarChanged(Car? value)
    {
        ClearForm(clearSelectedCar: false);

        if (value is null)
        {
            FuelEntries.Clear();
            return;
        }

        await LoadFuelEntriesAsync();
    }

    partial void OnSelectedFuelEntryChanged(
        FuelEntry? value)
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

        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;
        IsEditing = true;
    }

    public async Task LoadFuelEntriesAsync()
    {
        FuelEntries.Clear();

        if (SelectedCar is null)
        {
            return;
        }

        IsBusy = true;
        ClearMessages();

        try
        {
            IReadOnlyList<FuelEntry> storedEntries =
                await _fuelEntryService.GetByCarIdAsync(
                    SelectedCar.Id);

            foreach (FuelEntry entry in storedEntries)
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
                out decimal parsedTotalPrice))
        {
            return;
        }

        IsBusy = true;

        try
        {
            if (IsEditing &&
                SelectedFuelEntry is not null)
            {
                await UpdateExistingEntryAsync(
                    parsedDate,
                    parsedMileage,
                    parsedLiters,
                    parsedTotalPrice);

                await LoadFuelEntriesAsync();

                ClearForm(clearSelectedCar: false);

                StatusMessage =
                    "Fuel entry updated successfully.";
            }
            else
            {
                await AddNewEntryAsync(
                    parsedDate,
                    parsedMileage,
                    parsedLiters,
                    parsedTotalPrice);

                await LoadFuelEntriesAsync();

                ClearForm(clearSelectedCar: false);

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
        if (IsBusy)
        {
            return;
        }

        ClearForm(clearSelectedCar: false);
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

        int entryId = SelectedFuelEntry.Id;

        IsBusy = true;

        try
        {
            await _fuelEntryService.DeleteAsync(entryId);

            await LoadFuelEntriesAsync();

            ClearForm(clearSelectedCar: false);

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

    private async Task AddNewEntryAsync(
        DateTime parsedDate,
        int parsedMileage,
        double parsedLiters,
        decimal parsedTotalPrice)
    {
        if (SelectedCar is null)
        {
            return;
        }

        var fuelEntry = new FuelEntry
        {
            CarId = SelectedCar.Id,
            Date = parsedDate,
            Mileage = parsedMileage,
            Liters = parsedLiters,
            TotalPrice = parsedTotalPrice
        };

        await _fuelEntryService.AddAsync(fuelEntry);
    }

    private async Task UpdateExistingEntryAsync(
        DateTime parsedDate,
        int parsedMileage,
        double parsedLiters,
        decimal parsedTotalPrice)
    {
        if (SelectedCar is null ||
            SelectedFuelEntry is null)
        {
            return;
        }

        var updatedEntry = new FuelEntry
        {
            Id = SelectedFuelEntry.Id,
            CarId = SelectedCar.Id,
            Date = parsedDate,
            Mileage = parsedMileage,
            Liters = parsedLiters,
            TotalPrice = parsedTotalPrice
        };

        await _fuelEntryService.UpdateAsync(updatedEntry);
    }

    private bool TryValidateForm(
        out DateTime parsedDate,
        out int parsedMileage,
        out double parsedLiters,
        out decimal parsedTotalPrice)
    {
        parsedDate = DateTime.Today;
        parsedMileage = 0;
        parsedLiters = 0;
        parsedTotalPrice = 0;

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
                out parsedMileage))
        {
            ErrorMessage =
                "Mileage must be a whole number.";

            return false;
        }

        if (parsedMileage < 0)
        {
            ErrorMessage =
                "Mileage cannot be negative.";

            return false;
        }

        if (!TryParseDouble(Liters, out parsedLiters))
        {
            ErrorMessage =
                "Liters must be a valid number.";

            return false;
        }

        if (parsedLiters <= 0)
        {
            ErrorMessage =
                "Liters must be greater than zero.";

            return false;
        }

        if (!TryParseDecimal(
                TotalPrice,
                out parsedTotalPrice))
        {
            ErrorMessage =
                "Total price must be a valid number.";

            return false;
        }

        if (parsedTotalPrice <= 0)
        {
            ErrorMessage =
                "Total price must be greater than zero.";

            return false;
        }

        return true;
    }

    private static bool TryParseDouble(
        string value,
        out double result)
    {
        string normalizedValue =
            value.Trim().Replace(',', '.');

        return double.TryParse(
            normalizedValue,
            NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out result);
    }

    private static bool TryParseDecimal(
        string value,
        out decimal result)
    {
        string normalizedValue =
            value.Trim().Replace(',', '.');

        return decimal.TryParse(
            normalizedValue,
            NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out result);
    }

    private void ClearForm(
        bool clearSelectedCar)
    {
        SelectedFuelEntry = null;
        EntryDate = DateTime.Today;
        Mileage = string.Empty;
        Liters = string.Empty;
        TotalPrice = string.Empty;

        if (clearSelectedCar)
        {
            SelectedCar = null;
        }

        ClearMessages();
        IsEditing = false;
    }

    private void ClearMessages()
    {
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;
    }
}