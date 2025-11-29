// HotelBookingSystem.WinForms/Views/ICustomerDashboardView.cs
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using HotelBookingSystem.Application.DTOs;

namespace HotelBookingSystem.WinForms.Views
{
    public interface ICustomerDashboardView
    {
        // Search criteria
        int? SelectedHotelId { get; set; }
        int? SelectedRoomTypeId { get; set; }
        int? SelectedFoodOptionId { get; set; }
        DateTimeOffset CheckInDate { get; set; }
        int DurationHours { get; set; }
        
        //Grid selections
        RoomDto? SelectedRoom { get; }
        BookingDto? SelectedBooking { get; }
        
        //Food order details
        int NewOrderItemName { get; set; }
        int NewOrderItemQuantity { get; set; }
        
        // ComboBox data loading
        void LoadHotels(List<HotelDto> hotels);
        void LoadRoomTypes(List<RoomTypeDto> roomTypes);
        void LoadFoodOptions(List<FoodOptionDto> foodOptions);
        
        // Results
        void LoadSearchResults(List<RoomDto> rooms);
        void ClearSearchResults();
        void LoadMyBookings(List<BookingDto> bookings);
        void LoadFoodOrders(List<FoodOrderDto> orders);
        
        // User info
        void SetCurrentUser(UserDto user);
        
        // Events
        event EventHandler SearchClick;
        event EventHandler BookRoomClick;
        event EventHandler OrderFoodClick;
        event EventHandler SelectedRoomChanged;
        event EventHandler SelectedBookingChanged;
        
        //Feedback / navegación
        void ShowBookingConfirmation(RoomDto room, decimal totalPrice);
        void ShowMyBookings(List<BookingDto> bookings);
        void ShowError(string message);

        //Food panel
        void SetFoodOptionInfo(string foodOption);
        void SetRemainingMeals(int remaining);


    }
}