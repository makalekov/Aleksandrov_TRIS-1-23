namespace backend.Models;

public static class TicketStatuses
{
    public const string New = "New";
    public const string InProgress = "InProgress";
    public const string Closed = "Closed";
    public const string Cancelled = "Cancelled";

    public static bool IsKnown(string status) => status is New or InProgress or Closed or Cancelled;

    public static bool CanMove(string from, string to) => (from, to) switch
    {
        (New, InProgress) => true,
        (New, Cancelled) => true,
        (InProgress, Closed) => true,
        _ => false
    };
}
