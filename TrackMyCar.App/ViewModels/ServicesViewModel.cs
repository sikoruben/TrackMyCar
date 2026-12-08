using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TrackMyCar.Core.Interfaces;
using TrackMyCar.Core.Models;

namespace TrackMyCar.App.ViewModels;

public partial class ServicesViewModel : ObservableObject
{
    private readonly IServiceEntryService _serviceEntryService;

    public ObservableCollection<Car> Cars { get; } = [];

    public ObservableCollection<ServiceEntry> ServiceEntries { get; } = [];

    [ObservableProperty]
    private Car? selectedCar;

    [ObservableProperty]
    private ServiceEntry? selectedServiceEntry;

    [ObservableProperty]
    private DateTime? serviceDate = DateTime.Today;

    [ObservableProperty]
    private string mileage = string.Empty;

    [ObservableProperty]
    private string description = string.Empty;

    [ObservableProperty]
    private string cost = string.Empty;

    [ObservableProperty]
    private string nextServiceMileage = string.Empty;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    [ObservableProperty]
    private bool isEditing;

    [ObservableProperty]
    private bool isBusy;

    public string FormTitle =>
        IsEditing ? "Edit service entry" : "Add service entry";

    public string SaveButtonText =>
        IsEditing ? "Save changes" : "Add service entry";

    public ServicesViewModel(
        IServiceEntryService serviceEntryService)
    {
        _serviceEntryService = serviceEntryService;
    }

    public async Task InitializeAsync(
        IEnumerable<Car> availableCars)
    {
        int? previouslySelectedCarId = SelectedCar?.Id;

        Cars.Clear();

        foreach (Car car in availableCars)
        {
            Cars.Add(car);
        }

        if (Cars.Count == 0)
        {
            SelectedCar = null;
            ServiceEntries.Clear();
            return;
        }

        SelectedCar =
            Cars.FirstOrDefault(
                car => car.Id == previouslySelectedCarId)
            ?? Cars[0];

        await LoadServiceEntriesAsync();
    }

    async partial void OnSelectedCarChanged(Car? value)
    {
        ClearForm(clearSelectedCar: false);

        if (value is null)
        {
            ServiceEntries.Clear();
            return;
        }

        await LoadServiceEntriesAsync();
    }

    partial void OnSelectedServiceEntryChanged(
        ServiceEntry? value)
    {
        if (value is null)
        {
            return;
        }

        ServiceDate = value.Date;

        Mileage = value.Mileage.ToString(
            CultureInfo.InvariantCulture);

        Description = value.Description;

        Cost = value.Cost.ToString(
            "0.00",
            CultureInfo.InvariantCulture);

        NextServiceMileage =
            value.NextServiceMileage?.ToString(
                CultureInfo.InvariantCulture)
            ?? string.Empty;

        ClearMessages();
        IsEditing = true;
    }

    partial void OnIsEditingChanged(bool value)
    {
        OnPropertyChanged(nameof(FormTitle));
        OnPropertyChanged(nameof(SaveButtonText));
    }

    public async Task LoadServiceEntriesAsync()
    {
        ServiceEntries.Clear();

        if (SelectedCar is null)
        {
            return;
        }

        IsBusy = true;
        ClearMessages();

        try
        {
            IReadOnlyList<ServiceEntry> storedEntries =
                await _serviceEntryService.GetByCarIdAsync(
                    SelectedCar.Id);

            foreach (ServiceEntry entry in storedEntries)
            {
                ServiceEntries.Add(entry);
            }
        }
        catch (Exception exception)
        {
            ErrorMessage =
                $"Service entries could not be loaded: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SaveServiceEntryAsync()
    {
        if (IsBusy)
        {
            return;
        }

        ClearMessages();

        if (SelectedCar is null)
        {
            ErrorMessage =
                "Select a vehicle before adding a service entry.";

            return;
        }

        if (!TryValidateForm(
                out DateTime parsedDate,
                out int parsedMileage,
                out decimal parsedCost,
                out int? parsedNextServiceMileage))
        {
            return;
        }

        IsBusy = true;

        try
        {
            if (IsEditing &&
                SelectedServiceEntry is not null)
            {
                await UpdateExistingEntryAsync(
                    parsedDate,
                    parsedMileage,
                    parsedCost,
                    parsedNextServiceMileage);

                await LoadServiceEntriesAsync();

                ClearForm(clearSelectedCar: false);

                StatusMessage =
                    "Service entry updated successfully.";
            }
            else
            {
                await AddNewEntryAsync(
                    parsedDate,
                    parsedMileage,
                    parsedCost,
                    parsedNextServiceMileage);

                await LoadServiceEntriesAsync();

                ClearForm(clearSelectedCar: false);

                StatusMessage =
                    "Service entry added successfully.";
            }
        }
        catch (Exception exception)
        {
            ErrorMessage =
                $"The service entry could not be saved: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void CreateNewServiceEntry()
    {
        if (IsBusy)
        {
            return;
        }

        ClearForm(clearSelectedCar: false);
    }

    [RelayCommand]
    private async Task DeleteSelectedServiceEntryAsync()
    {
        if (IsBusy)
        {
            return;
        }

        ClearMessages();

        if (SelectedServiceEntry is null)
        {
            ErrorMessage =
                "Select a service entry before deleting.";

            return;
        }

        int entryId = SelectedServiceEntry.Id;

        IsBusy = true;

        try
        {
            await _serviceEntryService.DeleteAsync(entryId);

            await LoadServiceEntriesAsync();

            ClearForm(clearSelectedCar: false);

            StatusMessage =
                "Service entry deleted successfully.";
        }
        catch (Exception exception)
        {
            ErrorMessage =
                $"The service entry could not be deleted: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task AddNewEntryAsync(
        DateTime parsedDate,
        int parsedMileage,
        decimal parsedCost,
        int? parsedNextServiceMileage)
    {
        if (SelectedCar is null)
        {
            return;
        }

        var serviceEntry = new ServiceEntry
        {
            CarId = SelectedCar.Id,
            Date = parsedDate,
            Mileage = parsedMileage,
            Description = Description.Trim(),
            Cost = parsedCost,
            NextServiceMileage = parsedNextServiceMileage
        };

        await _serviceEntryService.AddAsync(serviceEntry);
    }

    private async Task UpdateExistingEntryAsync(
        DateTime parsedDate,
        int parsedMileage,
        decimal parsedCost,
        int? parsedNextServiceMileage)
    {
        if (SelectedCar is null ||
            SelectedServiceEntry is null)
        {
            return;
        }

        var updatedEntry = new ServiceEntry
        {
            Id = SelectedServiceEntry.Id,
            CarId = SelectedCar.Id,
            Date = parsedDate,
            Mileage = parsedMileage,
            Description = Description.Trim(),
            Cost = parsedCost,
            NextServiceMileage = parsedNextServiceMileage
        };

        await _serviceEntryService.UpdateAsync(updatedEntry);
    }

    private bool TryValidateForm(
        out DateTime parsedDate,
        out int parsedMileage,
        out decimal parsedCost,
        out int? parsedNextServiceMileage)
    {
        parsedDate = DateTime.Today;
        parsedMileage = 0;
        parsedCost = 0;
        parsedNextServiceMileage = null;

        if (!ServiceDate.HasValue)
        {
            ErrorMessage = "Date is required.";
            return false;
        }

        parsedDate = ServiceDate.Value.Date;

        if (parsedDate > DateTime.Today)
        {
            ErrorMessage =
                "Service date cannot be in the future.";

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

        if (string.IsNullOrWhiteSpace(Description))
        {
            ErrorMessage =
                "Description is required.";

            return false;
        }

        if (Description.Trim().Length > 500)
        {
            ErrorMessage =
                "Description cannot exceed 500 characters.";

            return false;
        }

        if (!TryParseDecimal(Cost, out parsedCost))
        {
            ErrorMessage =
                "Cost must be a valid number.";

            return false;
        }

        if (parsedCost < 0)
        {
            ErrorMessage =
                "Cost cannot be negative.";

            return false;
        }

        if (!string.IsNullOrWhiteSpace(NextServiceMileage))
        {
            if (!int.TryParse(
                    NextServiceMileage,
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out int nextMileage))
            {
                ErrorMessage =
                    "Next service mileage must be a whole number.";

                return false;
            }

            if (nextMileage <= parsedMileage)
            {
                ErrorMessage =
                    "Next service mileage must be greater than the current mileage.";

                return false;
            }

            parsedNextServiceMileage = nextMileage;
        }

        return true;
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
        SelectedServiceEntry = null;
        ServiceDate = DateTime.Today;
        Mileage = string.Empty;
        Description = string.Empty;
        Cost = string.Empty;
        NextServiceMileage = string.Empty;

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