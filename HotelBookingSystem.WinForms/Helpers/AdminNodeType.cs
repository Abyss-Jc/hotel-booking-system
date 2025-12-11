namespace HotelBookingSystem.WinForms.Helpers;

// This enum defines the different types of nodes that can exist in the admin section's TreeView.
public enum AdminNodeType
{   
    AllHotels,
    Hotel,
    BookingGroup,
    ActiveBookingGroup,
    CompletedBookingGroup,
    CancelledBookingGroup,
    FloorGroup,
    Floor,
    Room,
    Asset,
    Booking,
    FoodOrder
}