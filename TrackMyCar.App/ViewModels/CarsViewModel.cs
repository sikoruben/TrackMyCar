using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TrackMyCar.Core.Interfaces;
using TrackMyCar.Core.Models;

namespace TrackMyCar.App.ViewModels;

public partial class CarsViewModel : ObservableObject
{
    private readonly ICarService _carService;
    private readonly ISettingsService _settingsService;
    private readonly IConfirmationService _confirmationService;

    public ObservableCollection<Car> Cars { get; } = [];

    [ObservableProperty]
    private Car? selectedCar;

    [ObservableProperty]
    private string brand = string.Empty;

    [ObservableProperty]
    private string model = string.Empty;

    [ObservableProperty]
    private string licensePlate = string.Empty;

    [ObservableProperty]
    private string productionYear = string.Empty;

    [ObservableProperty]
    private string currentMileage = string.Empty;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    [ObservableProperty]
    private bool isEditing;

    [ObservableProperty]
    private bool isBusy;

    public string FormTitle =>
        IsEditing ? "Edit vehicle" : "Add vehicle";

    public string SaveButtonText =>
        IsEditing ? "Save changes" : "Add vehicle";

    public CarsViewModel(
        ICarService carService,
        ISettingsService settingsService,
        IConfirmationService confirmationService)
    {
        _carService = carService;
        _settingsService = settingsService;
        _confirmationService = confirmationService;
    }

    public async Task LoadAsync()
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;
        ClearMessages();

        try
        {
            IReadOnlyList<Car> storedCars =
                await _carService.GetAllAsync();

            Cars.Clear();

            foreach (Car car in storedCars)
            {
                Cars.Add(car);
            }
        }
        catch (Exception exception)
        {
            ErrorMessage =
                $"Vehicles could not be loaded: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    partial void OnSelectedCarChanged(Car? value)
    {
        if (value is null)
        {
            return;
        }

        Brand = value.Brand;
        Model = value.Model;
        LicensePlate = value.LicensePlate;
        ProductionYear = value.ProductionYear.ToString();
        CurrentMileage = value.CurrentMileage.ToString();

        ClearMessages();
        IsEditing = true;
    }

    partial void OnIsEditingChanged(bool value)
    {
        OnPropertyChanged(nameof(FormTitle));
        OnPropertyChanged(nameof(SaveButtonText));
    }

    [RelayCommand]
    private async Task SaveCarAsync()
    {
        if (IsBusy)
        {
            return;
        }

        ClearMessages();

        if (!TryValidateForm(
                out int parsedProductionYear,
                out int parsedCurrentMileage))
        {
            return;
        }

        string normalizedBrand = Brand.Trim();
        string normalizedModel = Model.Trim();

        string normalizedLicensePlate =
            LicensePlate.Trim().ToUpperInvariant();

        IsBusy = true;

        try
        {
            int? excludedCarId =
                IsEditing ? SelectedCar?.Id : null;

            bool exists =
                await _carService.LicensePlateExistsAsync(
                    normalizedLicensePlate,
                    excludedCarId);

            if (exists)
            {
                ErrorMessage =
                    "A vehicle with this license plate already exists.";

                return;
            }

            if (IsEditing && SelectedCar is not null)
            {
                await UpdateExistingCarAsync(
                    normalizedBrand,
                    normalizedModel,
                    normalizedLicensePlate,
                    parsedProductionYear,
                    parsedCurrentMileage);

                ClearForm();

                StatusMessage =
                    "Vehicle updated successfully.";
            }
            else
            {
                await AddNewCarAsync(
                    normalizedBrand,
                    normalizedModel,
                    normalizedLicensePlate,
                    parsedProductionYear,
                    parsedCurrentMileage);

                ClearForm();

                StatusMessage =
                    "Vehicle added successfully.";
            }
        }
        catch (Exception exception)
        {
            ErrorMessage =
                $"The vehicle could not be saved: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void CreateNewCar()
    {
        if (!IsBusy)
        {
            ClearForm();
        }
    }

    [RelayCommand]
    private async Task DeleteSelectedCarAsync()
    {
        if (IsBusy)
        {
            return;
        }

        ClearMessages();

        if (SelectedCar is null)
        {
            ErrorMessage =
                "Select a vehicle before deleting.";

            return;
        }

        Car carToDelete = SelectedCar;

        IsBusy = true;

        try
        {
            AppSettings settings =
                await _settingsService.LoadAsync();

            if (settings.ConfirmBeforeDelete)
            {
                bool confirmed =
                    await _confirmationService.ConfirmDeleteAsync(
                        $"vehicle '{carToDelete.DisplayName}'");

                if (!confirmed)
                {
                    StatusMessage = "Deletion cancelled.";
                    return;
                }
            }

            await _carService.DeleteAsync(carToDelete.Id);

            Cars.Remove(carToDelete);
            ClearForm();

            StatusMessage =
                $"{carToDelete.DisplayName} was deleted successfully.";
        }
        catch (Exception exception)
        {
            ErrorMessage =
                $"The vehicle could not be deleted: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task AddNewCarAsync(
        string normalizedBrand,
        string normalizedModel,
        string normalizedLicensePlate,
        int parsedProductionYear,
        int parsedCurrentMileage)
    {
        var car = new Car
        {
            Brand = normalizedBrand,
            Model = normalizedModel,
            LicensePlate = normalizedLicensePlate,
            ProductionYear = parsedProductionYear,
            CurrentMileage = parsedCurrentMileage
        };

        Car storedCar = await _carService.AddAsync(car);

        Cars.Add(storedCar);
    }

    private async Task UpdateExistingCarAsync(
        string normalizedBrand,
        string normalizedModel,
        string normalizedLicensePlate,
        int parsedProductionYear,
        int parsedCurrentMileage)
    {
        if (SelectedCar is null)
        {
            return;
        }

        int selectedIndex = Cars.IndexOf(SelectedCar);

        if (selectedIndex < 0)
        {
            throw new InvalidOperationException(
                "The selected vehicle could not be found.");
        }

        var updatedCar = new Car
        {
            Id = SelectedCar.Id,
            Brand = normalizedBrand,
            Model = normalizedModel,
            LicensePlate = normalizedLicensePlate,
            ProductionYear = parsedProductionYear,
            CurrentMileage = parsedCurrentMileage,
            FuelEntries = SelectedCar.FuelEntries,
            ServiceEntries = SelectedCar.ServiceEntries
        };

        await _carService.UpdateAsync(updatedCar);

        Cars[selectedIndex] = updatedCar;
    }

    private bool TryValidateForm(
        out int parsedProductionYear,
        out int parsedCurrentMileage)
    {
        parsedProductionYear = 0;
        parsedCurrentMileage = 0;

        if (string.IsNullOrWhiteSpace(Brand))
        {
            ErrorMessage = "Brand is required.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(Model))
        {
            ErrorMessage = "Model is required.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(LicensePlate))
        {
            ErrorMessage = "License plate is required.";
            return false;
        }

        if (Brand.Trim().Length > 100 ||
            Model.Trim().Length > 100)
        {
            ErrorMessage =
                "Brand and model cannot exceed 100 characters.";

            return false;
        }

        if (LicensePlate.Trim().Length > 20)
        {
            ErrorMessage =
                "License plate cannot exceed 20 characters.";

            return false;
        }

        if (!int.TryParse(
                ProductionYear,
                out parsedProductionYear))
        {
            ErrorMessage =
                "Production year must be a whole number.";

            return false;
        }

        int maximumYear = DateTime.Now.Year + 1;

        if (parsedProductionYear < 1886 ||
            parsedProductionYear > maximumYear)
        {
            ErrorMessage =
                $"Production year must be between 1886 and {maximumYear}.";

            return false;
        }

        if (!int.TryParse(
                CurrentMileage,
                out parsedCurrentMileage))
        {
            ErrorMessage =
                "Current mileage must be a whole number.";

            return false;
        }

        if (parsedCurrentMileage < 0)
        {
            ErrorMessage =
                "Current mileage cannot be negative.";

            return false;
        }

        return true;
    }

    private void ClearForm()
    {
        SelectedCar = null;

        Brand = string.Empty;
        Model = string.Empty;
        LicensePlate = string.Empty;
        ProductionYear = string.Empty;
        CurrentMileage = string.Empty;

        ClearMessages();

        IsEditing = false;
    }

    private void ClearMessages()
    {
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;
    }
}