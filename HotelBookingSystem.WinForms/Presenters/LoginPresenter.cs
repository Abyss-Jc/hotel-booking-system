// HotelBookingSystem.WinForms/Presenters/LoginPresenter.cs
using System;
using HotelBookingSystem.Application.Interfaces;
using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.WinForms.Views;

namespace HotelBookingSystem.WinForms.Presenters
{
    public class LoginPresenter
    {
        private readonly ILoginView _view;
        private readonly IUserService _userService;

        public LoginPresenter(ILoginView view, IUserService userService)
        {
            _view = view;
            _userService = userService;

            _view.LoginClick += OnLoginAsync;
            _view.CancelClick += OnCancel;
            

            _view.Username = string.Empty;
            _view.Password = string.Empty;
            _view.ErrorMessage = string.Empty;
        }
        
        
        private async void OnLoginAsync(object? sender, EventArgs e)
        {
            try
            {
                _view.ErrorMessage = string.Empty;

                if (string.IsNullOrWhiteSpace(_view.Username))
                {
                    _view.ErrorMessage = "Username is required";
                    ResetFields();
                    return;
                }

                if (string.IsNullOrWhiteSpace(_view.Password))
                {
                    _view.ErrorMessage = "Password is required";
                    ResetFields();
                    return;
                }

                var user = await _userService.AuthenticateAsync(_view.Username, _view.Password);

                if (user == null)
                {
                    _view.ErrorMessage = "Invalid username or password";
                    ResetFields();
                    return;
                }

                // Navigation
                _view.Hide();
                if (user.Roles.Contains("Admin"))
                {
                    _view.ShowAdminDashboard(user);
                }
                else if (user.Roles.Contains("Customer"))
                {
                    _view.ShowCustomerDashboard(user);
                }
                else
                {
                    _view.ErrorMessage = "User has no assigned roles";
                    _view.Show();
                }
            }
            catch (Exception ex)
            {
                _view.ErrorMessage = $"Login error: {ex.Message}";
            }
        }

        private void ResetFields()
        {
            _view.Username = string.Empty;
            _view.Password = string.Empty;
        }

        private void OnCancel(object? sender, EventArgs e)
        {
            _view.Close();
            System.Windows.Forms.Application.Exit();
        }
    }
}
