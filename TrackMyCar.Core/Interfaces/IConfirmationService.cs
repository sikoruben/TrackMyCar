namespace TrackMyCar.Core.Interfaces;

public interface IConfirmationService
{
    Task<bool> ConfirmDeleteAsync(
        string itemName);
}