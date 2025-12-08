namespace HotelBookingSystem.WinForms.Helpers;

// This class represents an action item in the dashboard with text and an associated click event handler.
public class DashboardAction
{
    public string Text { get; set; } = string.Empty;
    public EventHandler? OnClick { get; set; }
    public DashboardAction(string text, EventHandler? onClick)
    {
        Text = text;
        OnClick = onClick;
    }
    
}