// HotelBookingSystem.WinForms/Views/ILoginView.cs
using System;

namespace HotelBookingSystem.WinForms.Views
{
    public interface ILoginView
    {
        string Username { get; set; }
        string Password { get; set; }
        string ErrorMessage { set; }
        event EventHandler LoginClick;
        event EventHandler CancelClick;
        
        void Show();
        void Hide();
        void Close();
        void ShowAdminDashboard();
        void ShowCustomerDashboard();
    }
}