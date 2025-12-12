using System;
using System.Collections.Generic;
using HotelBookingSystem.Application.DTOs;

namespace HotelBookingSystem.WinForms.Views
{
    public interface ICustomerDashboardView
    {
        // === Search Criteria ===
        int? SelectedHotelId { get; }
        int? SelectedRoomTypeId { get; }
        int? SelectedFoodOptionId { get; }
        DateTimeOffset CheckInDate { get; }
        int DurationHours { get; }
        
        // === Grid Selections ===
        RoomDto? SelectedRoom { get; }
        BookingDto? SelectedBooking { get; }
        
        // === Food Order ===
        string NewOrderItemName { get; }
        int NewOrderItemQuantity { get; }
        
        // === Data Loading ===
        void LoadHotels(List<HotelDto> hotels);
        void LoadRoomTypes(List<RoomTypeDto> roomTypes);
        void LoadFoodOptions(List<FoodOptionDto> foodOptions);
        void LoadSearchResults(List<RoomDto> rooms);
        void LoadMyBookings(List<BookingDto> bookings);
        void LoadFoodOrders(List<FoodOrderDto> orders);
        void ClearFoodOrderList();
        
        // === User Info & Status ===
        void SetCurrentUser(UserDto user);
        void SetFoodOptionInfo(string foodOptionName, int? mealLimit);
        void SetRemainingMeals(int remaining);
        void ShowBookingConfirmation(string message);
        void ShowError(string message);
        void ShowSuccess(string message);
        
        void LoadDefaultBookingHours(int hours);
        
        // === Navigation ===
        event EventHandler LogoutClick;
        
        // === Actions ===
        event EventHandler SearchClick;
        event EventHandler BookRoomClick;
        event EventHandler OrderFoodClick;
        event EventHandler SelectedBookingChanged;
        event EventHandler CancelBookingClick;

        event EventHandler SelectedHotelChanged;

        // === UI State ===
        void SetBookingPanelEnabled(bool enabled);
        void SetFoodOrderPanelEnabled(bool enabled);
    }
}