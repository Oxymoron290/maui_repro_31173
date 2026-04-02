namespace MauiStaleUiRepro.Services;

/// <summary>
/// Singleton service that holds shared state across pages.
/// Changes made on PageB will be visible when PageA reappears,
/// making the stale UI flash obvious.
/// </summary>
public class SharedDataService
{
    private static int _globalCounter = 0;

    public int VisitCount { get; private set; }
    public string LastUpdatedBy { get; private set; } = "Nobody";
    public DateTime LastUpdatedAt { get; private set; } = DateTime.Now;
    public string Message { get; private set; } = "Initial state — no changes yet.";

    public void IncrementFromPageB()
    {
        _globalCounter++;
        VisitCount = _globalCounter;
        LastUpdatedBy = "PageB";
        LastUpdatedAt = DateTime.Now;
        Message = $"Data changed by PageB (update #{VisitCount})";
    }

    public void RecordPageAAppearing()
    {
        LastUpdatedBy = "PageA (OnAppearing)";
        LastUpdatedAt = DateTime.Now;
    }
}
