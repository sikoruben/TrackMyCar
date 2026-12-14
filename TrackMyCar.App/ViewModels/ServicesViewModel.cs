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
    private readonly ISettingsService _settingsService;
    private readonly IConfirmationService _confirmationService;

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
        IServiceEntryService serviceEntryService,
        ISettingsService settingsService,
        IConfirmationService confirmationService)
    {
        _serviceEntryService = serviceEntryService;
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
            ServiceEntries.Clear();
            return;
        }

        SelectedCar =
            Cars.FirstOrDefault(
                car => car.Id == previousCarId)
            ?? Cars[0];

        await LoadServiceEntriesAsync();
    }

    async partial void OnSelectedCarChanged(Car? value)
    {
        ClearForm();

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
        if (SelectedCar is null)
        {
            ServiceEntries.Clear();
            return;
        }

        int carId = SelectedCar.Id;

        IsBusy = true;
        ClearMessages();

        try
        {
            IReadOnlyList<ServiceEntry> entries =
                await _serviceEntryService.GetByCarIdAsync(carId);

            if (SelectedCar?.Id != carId)
            {
                return;
            }

            ServiceEntries.Clear();

            foreach (ServiceEntry entry in entries)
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
                out int? parsedNextMileage))
        {
            return;
        }

        IsBusy = true;

        try
        {
            if (IsEditing && SelectedServiceEntry is not null)
            {
                await _serviceEntryService.UpdateAsync(
                    new ServiceEntry
                    {
                        Id = SelectedServiceEntry.Id,
                        CarId = SelectedCar.Id,
                        Date = parsedDate,
                        Mileage = parsedMileage,
                        Description = Description.Trim(),
                        Cost = parsedCost,
                        NextServiceMileage = parsedNextMileage
                    });

                await LoadServiceEntriesAsync();

                ClearForm();

                StatusMessage =
                    "Service entry updated successfully.";
            }
            else
            {
                await _serviceEntryService.AddAsync(
                    new ServiceEntry
                    {
                        CarId = SelectedCar.Id,
                        Date = parsedDate,
                        Mileage = parsedMileage,
                        Description = Description.Trim(),
                        Cost = parsedCost,
                        NextServiceMileage = parsedNextMileage
                    });

                await LoadServiceEntriesAsync();

                ClearForm();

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
        if (!IsBusy)
        {
            ClearForm();
        }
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

        ServiceEntry entryToDelete = SelectedServiceEntry;

        IsBusy = true;

        try
        {
            AppSettings settings =
                await _settingsService.LoadAsync();

            if (settings.ConfirmBeforeDelete)
            {
                bool confirmed =
                    await _confirmationService.ConfirmDeleteAsync(
                        $"service entry '{entryToDelete.Description}'");

                if (!confirmed)
                {
                    StatusMessage = "Deletion cancelled.";
                    return;
                }
            }

            await _serviceEntryService.DeleteAsync(entryToDelete.Id);

            await LoadServiceEntriesAsync();

            ClearForm();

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

    private bool TryValidateForm(
        out DateTime parsedDate,
        out int parsedMileage,
        out decimal parsedCost,
        out int? parsedNextMileage)
    {
        parsedDate = DateTime.Today;
        parsedMileage = 0;
        parsedCost = 0;
        parsedNextMileage = null;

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
                out parsedMileage) ||
            parsedMileage < 0)
        {
            ErrorMessage =
                "Mileage must be a non-negative whole number.";

            return false;
        }

        if (string.IsNullOrWhiteSpace(Description))
        {
            ErrorMessage = "Description is required.";
            return false;
        }

        if (Description.Trim().Length > 500)
        {
            ErrorMessage =
                "Description cannot exceed 500 characters.";

            return false;
        }

        if (!decimal.TryParse(
                Cost.Trim().Replace(',', '.'),
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out parsedCost) ||
            parsedCost < 0)
        {
            ErrorMessage =
                "Cost must be a non-negative number.";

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
                    "Next service mileage must be greater than current mileage.";

                return false;
            }

            parsedNextMileage = nextMileage;
        }

        return true;
    }

    private void ClearForm()
    {
        SelectedServiceEntry = null;
        ServiceDate = DateTime.Today;
        Mileage = string.Empty;
        Description = string.Empty;
        Cost = string.Empty;
        NextServiceMileage = string.Empty;

        ClearMessages();

        IsEditing = false;
    }

    private void ClearMessages()
    {
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;
    }
}