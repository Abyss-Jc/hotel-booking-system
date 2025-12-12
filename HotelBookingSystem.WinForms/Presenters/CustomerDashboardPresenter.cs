
using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.Application.Interfaces;
using HotelBookingSystem.WinForms.Views;
using HotelBookingSystem.Domain.Enums;

namespace HotelBookingSystem.WinForms.Presenters
{
    public class CustomerDashboardPresenter
    {
        private readonly ICustomerDashboardView _view;
        private readonly IHotelService _hotelService;
        private readonly IRoomTypeService _roomTypeService;
        private readonly IFoodOptionService _foodOptionService;
        private readonly IRoomService _roomService;
        private readonly IBookingService _bookingService;
        private readonly IFoodOrderService _foodOrderService;
        private readonly IUserService _userService;
        
        private bool _isLoading = false;
        
        private readonly int _currentUserId;
        private List<BookingDto> _userBookings = new();
        private BookingDto? _activeBooking; 

        public CustomerDashboardPresenter(
            ICustomerDashboardView view,
            IHotelService hotelService,
            IRoomTypeService roomTypeService,
            IFoodOptionService foodOptionService,
            IRoomService roomService,
            IBookingService bookingService,
            IFoodOrderService foodOrderService,
            IUserService userService,
            int currentUserId)
        {
            _view = view;
            _hotelService = hotelService;
            _roomTypeService = roomTypeService;
            _foodOptionService = foodOptionService;
            _roomService = roomService;
            _bookingService = bookingService;
            _foodOrderService = foodOrderService;
            _userService = userService;
            _currentUserId = currentUserId;

            SubscribeToEvents();
        }

        private void SubscribeToEvents()
        {
            _view.SearchClick += OnSearchAsync;
            _view.BookRoomClick += OnBookRoomAsync;
            _view.OrderFoodClick += OnOrderFoodAsync;
            _view.SelectedBookingChanged += OnSelectedBookingChanged;
            _view.LogoutClick += OnLogout;
            _view.CancelBookingClick += OnCancelBookingAsync;
            _view.SelectedHotelChanged += OnSelectedHotelChangedAsync;
        }



        public async Task InitializeAsync()
        {
            try
            {
               
                await LoadComboBoxes();
                await LoadUserBookings();
                
                _view.SetBookingPanelEnabled(true);
                _view.SetFoodOrderPanelEnabled(false);
            }
            catch (Exception ex)
            {
                _view.ShowError($"Error loading dashboard: {ex.Message}");
            }
        }
        

        private async void OnCancelBookingAsync(object? sender, EventArgs e)
        {
            try
            {
                var selectedBooking = _view.SelectedBooking;
                if (selectedBooking == null)
                {
                    _view.ShowError("Please select a booking to cancel");
                    return;
                }
                await _bookingService.CancelBookingAsync(selectedBooking.BookingId);
                _view.ShowSuccess("Booking cancelled successfully!");
                
                _view.ClearFoodOrderList();
                await LoadUserBookings();
                

            }
            catch (Exception ex)
            {
                _view.ShowError($"Error cancelling booking: {ex.Message}");
            }
        }
        private async Task LoadComboBoxes()
        {
            var hotels = await _hotelService.GetAllHotelsAsync();
            var roomTypes = await _roomTypeService.GetAllRoomTypesAsync();
            var foodOptions = await _foodOptionService.GetAllAsync();
            
           
            

            _view.LoadHotels(hotels);
            _view.LoadRoomTypes(roomTypes);
            _view.LoadFoodOptions(foodOptions);
        }

        private async Task LoadUserBookings()
        {
            try
            {
                _userBookings = await _bookingService.GetBookingsByUserAsync(_currentUserId);

                _isLoading = true;
                
                _view.LoadMyBookings(_userBookings);
                
                _isLoading = false;

                // Auto-seleccionar el primer booking activo para el panel de comida
                
                _view.SetFoodOrderPanelEnabled(false);
                _view.SetFoodOptionInfo("No active booking", 0);
                _view.SetRemainingMeals(0);
                
                _activeBooking = _userBookings.FirstOrDefault(b => b.BookingStatus == BookingStatus.Active);
                if (_activeBooking != null)
                {
                    
                    await LoadFoodOrdersForBooking(_activeBooking);
                }
                else
                {
                    _view.SetFoodOrderPanelEnabled(false);
                    _view.SetFoodOptionInfo("No active booking", 0);
                    _view.SetRemainingMeals(0);
                }
            }
            catch (Exception ex)
            {
                _view.ShowError($"Error loading bookings: {ex.Message}");
            }
        }

        private async Task LoadFoodOrdersForBooking(BookingDto? activeBooking)
        {
            if (_isLoading) return;

            int bookingId = activeBooking?.BookingId ?? 0;
            
            try
            {
                var orders = await _foodOrderService.GetOrdersByBookingAsync(bookingId);
                _view.LoadFoodOrders(orders);
                
                _view.SetFoodOptionInfo(
                    _activeBooking.FoodOptionName ?? "None", 
                    null); 
                

                var remaining = await _foodOrderService.GetRemainingMealsAsync(bookingId);
                _view.SetRemainingMeals(remaining);
                
                _view.SetFoodOrderPanelEnabled(_activeBooking.FoodOptionName != "None");
            }
            catch (Exception ex)
            {
                _view.ShowError($"Error loading food orders: {ex.Message}");
            }
        }

        private async void OnSearchAsync(object? sender, EventArgs e)
        {
            try
            {
                var hotelId = _view.SelectedHotelId;
                var roomTypeId = _view.SelectedRoomTypeId;
                var checkIn = _view.CheckInDate;
                var duration = _view.DurationHours;

                if (!hotelId.HasValue)
                {
                    _view.ShowError("Please select a hotel");
                    return;
                }

                if (!roomTypeId.HasValue)
                {
                    _view.ShowError("Please select a room type");
                    return;
                }

                var rooms = await _roomService.SearchAvailableRoomsAsync(
                    hotelId, 
                    roomTypeId, 
                    checkIn, 
                    duration);

                _view.LoadSearchResults(rooms);
            }
            catch (Exception ex)
            {
                _view.ShowError($"Search error: {ex.Message}");
            }
        }

        private async void OnBookRoomAsync(object? sender, EventArgs e)
        {
            try
            {
                var selectedRoom = _view.SelectedRoom;
                if (selectedRoom == null)
                {
                    _view.ShowError("Please select a room");
                    return;
                }

                var foodOptionId = _view.SelectedFoodOptionId;
                var checkIn = _view.CheckInDate;
                var duration = _view.DurationHours;

                var booking = await _bookingService.CreateBookingAsync(
                    selectedRoom.RoomId,
                    _currentUserId,
                    checkIn,
                    duration,
                    foodOptionId ?? 0
                );

                _view.ShowBookingConfirmation(
                    $"Booking confirmed! Code: {booking.BookingCode}\n" +
                    $"Hotel: {booking.HotelName}\n" +
                    $"Room: {booking.RoomNumber}\n" +
                    $"Check-in: {booking.CheckInDate:dd/MM/yyyy}\n" +
                    $"Total hours: {duration}"
                );

                
                
                // Recargar bookings
                await LoadUserBookings();
            }
            catch (Exception ex)
            {
                _view.ShowError($"Booking error: {ex.Message}");
            }
        }

        private async void OnSelectedHotelChangedAsync(object? sender, EventArgs e)
        {
            try
            {
                var selectedHotelId = _view.SelectedHotelId;
                if (selectedHotelId.HasValue)
                {
                    int hours = await _hotelService.GetDefaultBookingHoursAsync(selectedHotelId.Value);
                    _view.LoadDefaultBookingHours(hours);
                }
            }
            catch(Exception ex)
            {
                _view.ShowError($"Error loading default booking hours: {ex.Message}");
            }
        }

        private async void OnOrderFoodAsync(object? sender, EventArgs e)
        {
            try
            {
                if (_activeBooking == null)
                {
                    _view.ShowError("No active booking selected for food orders");
                    return;
                }

                var itemName = _view.NewOrderItemName.Trim();
                var quantity = _view.NewOrderItemQuantity;
                var unitPrice = itemName.Length;

                if (string.IsNullOrWhiteSpace(itemName))
                {
                    _view.ShowError("Please enter an item name");
                    return;
                }

                if (quantity <= 0)
                {
                    _view.ShowError("Quantity must be greater than 0");
                    return;
                }

                await _foodOrderService.CreateFoodOrderAsync(
                    new CreateFoodOrderDto
                    {
                        BookingId = _activeBooking.BookingId,
                        ItemName = itemName,
                        Quantity = quantity,
                        UnitPrice = unitPrice
                        
                    }
                );

                _view.ShowSuccess("Food order placed successfully!");
                await LoadFoodOrdersForBooking(_activeBooking);
            }
            catch (Exception ex)
            {
                _view.ShowError($"Food order error: {ex.Message}");
            }
        }

        private async void OnSelectedBookingChanged(object? sender, EventArgs e)
        {
            var selectedBooking = _view.SelectedBooking;
            if (selectedBooking != null)
            {
                _activeBooking = selectedBooking;
                await LoadFoodOrdersForBooking(selectedBooking);
            }
        }

        private void OnLogout(object? sender, EventArgs e)
        {
            
        }
    }
}