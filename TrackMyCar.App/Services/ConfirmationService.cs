using System.Windows;
using TrackMyCar.Core.Interfaces;

namespace TrackMyCar.App.Services;

public class ConfirmationService : IConfirmationService
{
    public Task<bool> ConfirmDeleteAsync(
        string itemName)
    {
        MessageBoxResult result = MessageBox.Show(
            $"Are you sure you want to delete {itemName}?\n\n" +
            "This action cannot be undone.",
            "Confirm deletion",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning,
            MessageBoxResult.No);

        return Task.FromResult(
            result == MessageBoxResult.Yes);
    }
}