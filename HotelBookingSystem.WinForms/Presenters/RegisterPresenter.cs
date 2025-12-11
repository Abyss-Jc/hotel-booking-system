using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.Application.Interfaces;
using HotelBookingSystem.WinForms.Views;
using Microsoft.Identity.Client;


namespace HotelBookingSystem.WinForms.Presenters;

public class RegisterPresenter
{
    private readonly IUserService _userService;
    private readonly IRegisterView _view;
    
    
    public RegisterPresenter
    (
        
        IRegisterView view,
        IUserService userService
    )
    {
    _userService = userService;
    _view = view;
    
    _view.RegisterClick += OnRegisterClick;
    _view.CancelClick += OnCancel;
    }
    
    
    
    
    
    
    
    
    private async void OnRegisterClick(object? sender, EventArgs e)
    {

        if (_view.Password != _view.ConfirmPassword)
        {
            _view.ErrorMessage = "Passwords do not match, try again.";
            return;
        }

        var user = new CreateUserDto
        {
            Username = _view.Username,
            Email = _view.Email,
            FirstName = _view.FirstName,
            LastName = _view.LastName,
            Phone = _view.PhoneNumber,
            Password = _view.Password
        };
        try
        {
            var newUser = await _userService.RegisterCustomerAsync(user);
            _view.ShowMessage("Registration successful! Please log in.");
            _view.ShowLoginView();
        }
        catch (Exception ex)
        {
            _view.ErrorMessage = ex.Message;
        }
    }
    
    private void OnCancel(object? sender, EventArgs e)
    {
        _view.ShowLoginView();
    }
    




}