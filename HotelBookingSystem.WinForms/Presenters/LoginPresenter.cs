// HotelBookingSystem.WinForms/Presenters/LoginPresenter.cs
using System;
namespace HotelBookingSystem.WinForms.Presenters;
using System.Threading.Tasks;
using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.Application.Interfaces;
using HotelBookingSystem.WinForms.Views;


    public class LoginPresenter
    {
        private readonly ILoginView _view;
        private readonly IUserService _userService;

        public LoginPresenter(ILoginView view, IUserService userService)
        {
            _view = view;
            _userService = userService;
            
            // Suscribir eventos
            _view.LoginClick += OnLoginAsync;
            _view.CancelClick += OnCancel;
            
            // Limpiar mensaje de error cuando escriben
            _view.Username = string.Empty;
            _view.Password = string.Empty;
            _view.ErrorMessage = string.Empty;
        }

        private async void OnLoginAsync(object? sender, EventArgs e)
        {
            try
            {
                _view.ErrorMessage = string.Empty;

                // Validar campos vacíos
                if (string.IsNullOrWhiteSpace(_view.Username))
                {
                    _view.ErrorMessage = "Username is required";
                    _view.Username = string.Empty;
                    _view.Password = string.Empty;
                    return;
                }

                if (string.IsNullOrWhiteSpace(_view.Password))
                {
                    _view.ErrorMessage = "Password is required";
                    _view.Username = string.Empty;
                    _view.Password = string.Empty;
                    return;
                }

                // Llamar al servicio
                var user = await _userService.AuthenticateAsync(_view.Username, _view.Password);

                if (user == null)
                {
                    _view.ErrorMessage = "Invalid username or password";
                    _view.Username = string.Empty;
                    _view.Password = string.Empty;
                    return;
                }

                // Determinar rol y navegar
                if (user.Roles.Contains("Admin"))
                {
                    _view.Hide();
                    _view.ShowAdminDashboard();
                }
                else if (user.Roles.Contains("Customer"))
                {
                    _view.Hide();
                    _view.ShowCustomerDashboard();
                }
                else
                {
                    _view.ErrorMessage = "User has no assigned roles";
                }
            }
            catch (Exception ex)
            {
                _view.ErrorMessage = $"Login error: {ex.Message}";
            }
        }

        private void OnCancel(object? sender, EventArgs e)
        {
            _view.Close();
        }
    }
