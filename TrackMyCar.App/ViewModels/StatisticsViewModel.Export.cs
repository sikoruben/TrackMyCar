using System.Globalization;
using System.IO;
using System.Text;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;

namespace TrackMyCar.App.ViewModels;

public partial class StatisticsViewModel
{
    [RelayCommand]
    private async Task ExportCsvAsync()
    {
        if (IsBusy)
        {
            return;
        }

        ErrorMessage = string.Empty;

        if (MonthlyItems.Count == 0)
        {
            ErrorMessage = "There is no data to export.";
            return;
        }

        var dialog = new SaveFileDialog
        {
            Title = "Export monthly statistics",
            Filter = "CSV files (*.csv)|*.csv",
            DefaultExt = ".csv",
            AddExtension = true,
            FileName = $"TrackMyCar_Statistics_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
        };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        IsBusy = true;

        try
        {
            var csv = new StringBuilder();

            csv.AppendLine(
                "Month,FuelCost,ServiceCost,TotalCost,FuelLiters,FuelEntries,ServiceEntries,TotalEntries");

            foreach (var item in MonthlyItems)
            {
                string line = string.Join(",",
                    item.MonthStart.ToString("yyyy-MM", CultureInfo.InvariantCulture),
                    item.FuelCost.ToString(CultureInfo.InvariantCulture),
                    item.ServiceCost.ToString(CultureInfo.InvariantCulture),
                    item.TotalCost.ToString(CultureInfo.InvariantCulture),
                    item.FuelLiters.ToString(CultureInfo.InvariantCulture),
                    item.FuelEntryCount.ToString(CultureInfo.InvariantCulture),
                    item.ServiceEntryCount.ToString(CultureInfo.InvariantCulture),
                    item.TotalEntryCount.ToString(CultureInfo.InvariantCulture));

                csv.AppendLine(line);
            }

            await File.WriteAllTextAsync(
                dialog.FileName,
                csv.ToString(),
                new UTF8Encoding(true));
        }
        catch (Exception exception)
        {
            ErrorMessage =
                $"Export failed: {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}