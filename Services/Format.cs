using GreenLawnCare.Models;

namespace GreenLawnCare.Services;

// Small display helpers used by the pages
public static class Format
{
    public static string Money(decimal amount) => "$" + amount.ToString("0.00");

    public static string Day(DateTime date) => date.ToString("ddd, MMM d");

    public static string StatusText(BookingStatus status) => status switch
    {
        BookingStatus.CrewAssigned => "Crew Assigned",
        BookingStatus.InProgress => "In Progress",
        _ => status.ToString()
    };

    public static string Badge(BookingStatus status) => status switch
    {
        BookingStatus.Scheduled => "bg-secondary",
        BookingStatus.CrewAssigned => "bg-primary",
        BookingStatus.InProgress => "bg-warning text-dark",
        BookingStatus.Completed => "bg-success",
        BookingStatus.Canceled => "bg-danger",
        _ => "bg-secondary"
    };

    public static string Stars(int rating) => new string('★', rating) + new string('☆', 5 - rating);
}
