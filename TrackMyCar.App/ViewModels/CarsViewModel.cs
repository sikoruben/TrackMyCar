using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TrackMyCar.Core.Interfaces;
using TrackMyCar.Core.Models;

namespace TrackMyCar.App.ViewModels;

public partial class CarsViewModel : ObservableObject
{
    private readonly ICarService _carService;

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

    public CarsViewModel(ICarService carService)
    {
        _carService = carService;
    }

    public async Task LoadAsync()
    {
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

            bool licensePlateExists =
                await _carService.LicensePlateExistsAsync(
                    normalizedLicensePlate,
                    excludedCarId);

            if (licensePlateExists)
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
                StatusMessage = "Vehicle updated successfully.";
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
                StatusMessage = "Vehicle added successfully.";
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
        if (IsBusy)
        {
            return;
        }

        ClearForm();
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
            ErrorMessage = "Select a vehicle before deleting.";
            return;
        }

        Car carToDelete = SelectedCar;
        string deletedVehicleName = carToDelete.DisplayName;

        IsBusy = true;

        try
        {
            await _carService.DeleteAsync(carToDelete.Id);

            Cars.Remove(carToDelete);
            ClearForm();

            StatusMessage =
                $"{deletedVehicleName} was deleted successfully.";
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

        if (!int.TryParse(
                ProductionYear,
                out parsedProductionYear))
        {
            ErrorMessage =
                "Production year must be a whole number.";

            return false;
        }

        int maximumProductionYear = DateTime.Now.Year + 1;

        if (parsedProductionYear < 1886 ||
            parsedProductionYear > maximumProductionYear)
        {
            ErrorMessage =
                $"Production year must be between 1886 and {maximumProductionYear}.";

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