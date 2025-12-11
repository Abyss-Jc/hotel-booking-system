namespace HotelBookingSystem.WinForms.Views;

public interface IRegisterView
{
    string Username { get; set; }
    
    string Email { get; set; }
    string FirstName { get; set; }
    string LastName { get; set; }
    string PhoneNumber { get; set; }
    string Password { get; set; }
    string ConfirmPassword { get; set; }
    string ErrorMessage { set; }

    event EventHandler LoadDashboard;
   
    event EventHandler CancelClick;
    
    event EventHandler RegisterClick;

    void Show();
    void Hide();
    void Close();

    void ShowLoginView();
    void ShowMessage(string message);
    
}