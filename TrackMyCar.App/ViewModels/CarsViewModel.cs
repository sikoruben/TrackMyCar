using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TrackMyCar.Core.Models;

namespace TrackMyCar.App.ViewModels;

public partial class CarsViewModel : ObservableObject
{
    private int _nextId = 1;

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

    public string FormTitle =>
        IsEditing ? "Edit vehicle" : "Add vehicle";

    public string SaveButtonText =>
        IsEditing ? "Save changes" : "Add vehicle";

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

        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;
        IsEditing = true;
    }

    partial void OnIsEditingChanged(bool value)
    {
        OnPropertyChanged(nameof(FormTitle));
        OnPropertyChanged(nameof(SaveButtonText));
    }

    [RelayCommand]
    private void SaveCar()
    {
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

        if (HasDuplicateLicensePlate(normalizedLicensePlate))
        {
            ErrorMessage =
                "A vehicle with this license plate already exists.";

            return;
        }

        if (IsEditing && SelectedCar is not null)
        {
            UpdateExistingCar(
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
            AddNewCar(
                normalizedBrand,
                normalizedModel,
                normalizedLicensePlate,
                parsedProductionYear,
                parsedCurrentMileage);

            ClearForm();
            StatusMessage = "Vehicle added successfully.";
        }
    }

    [RelayCommand]
    private void CreateNewCar()
    {
        ClearForm();
    }

    [RelayCommand]
    private void DeleteSelectedCar()
    {
        ClearMessages();

        if (SelectedCar is null)
        {
            ErrorMessage = "Select a vehicle before deleting.";
            return;
        }

        string deletedVehicleName = SelectedCar.DisplayName;

        Cars.Remove(SelectedCar);
        ClearForm();

        StatusMessage =
            $"{deletedVehicleName} was deleted successfully.";
    }

    private void AddNewCar(
        string normalizedBrand,
        string normalizedModel,
        string normalizedLicensePlate,
        int parsedProductionYear,
        int parsedCurrentMileage)
    {
        var car = new Car
        {
            Id = _nextId++,
            Brand = normalizedBrand,
            Model = normalizedModel,
            LicensePlate = normalizedLicensePlate,
            ProductionYear = parsedProductionYear,
            CurrentMileage = parsedCurrentMileage
        };

        Cars.Add(car);
    }

    private void UpdateExistingCar(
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
            ErrorMessage = "The selected vehicle could not be found.";
            return;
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

        if (!int.TryParse(ProductionYear, out parsedProductionYear))
        {
            ErrorMessage = "Production year must be a whole number.";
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

        if (!int.TryParse(CurrentMileage, out parsedCurrentMileage))
        {
            ErrorMessage = "Current mileage must be a whole number.";
            return false;
        }

        if (parsedCurrentMileage < 0)
        {
            ErrorMessage = "Current mileage cannot be negative.";
            return false;
        }

        return true;
    }

    private bool HasDuplicateLicensePlate(
        string normalizedLicensePlate)
    {
        return Cars.Any(car =>
            car.Id != SelectedCar?.Id &&
            string.Equals(
                car.LicensePlate,
                normalizedLicensePlate,
                StringComparison.OrdinalIgnoreCase));
    }

    private void ClearForm()
    {
        SelectedCar = null;

        Brand = string.Empty;
        Model = string.Empty;
        LicensePlate = string.Empty;
        ProductionYear = string.Empty;
        CurrentMileage = string.Empty;

        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;
        IsEditing = false;
    }

    private void ClearMessages()
    {
        ErrorMessage = string.Empty;
        StatusMessage = string.Empty;
    }
}