using HotelBookingSystem.Domain.Entities;
using HotelBookingSystem.WinForms.Helpers;
using HotelBookingSystem.WinForms.ViewModels;
using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.Domain.Enums;

namespace HotelBookingSystem.WinForms.Presenters;

using HotelBookingSystem.Application.Interfaces;
using HotelBookingSystem.WinForms.Views;

public class AdminDashboardPresenter
{
    private readonly IAdminDashboardView _view;
    private readonly IHotelService _hotelService;
    private readonly IRoomService _roomService;
    private readonly IFloorService _floorService;
    private readonly IAssetService _assetService;
    private readonly IRoomAssetService _roomAssetService;
    private readonly IBookingService _bookingService;
    private readonly IFoodOrderService _foodOrderService;
    private readonly IRoomTypeService _roomTypeService;
    private readonly IFoodOptionService _foodOptionService;
    private readonly int _currentAdminId;

    private const string DUMMY_TEXT = "Loading...";

    public AdminDashboardPresenter(
        IAdminDashboardView view,
        IHotelService hotelService,
        IRoomService roomService,
        IFloorService floorService,
        IAssetService assetService,
        IRoomAssetService roomAssetService,
        IBookingService bookingService,
        IFoodOrderService foodOrderService,
        IRoomTypeService roomTypeService,
        IFoodOptionService foodOptionService,
        int currentAdminId)
    {
        _view = view;
        _hotelService = hotelService;
        _roomService = roomService;
        _floorService = floorService;
        _assetService = assetService;
        _roomAssetService = roomAssetService;
        _currentAdminId = currentAdminId;
        _bookingService = bookingService;
        _foodOrderService = foodOrderService;
        _roomTypeService = roomTypeService;
        _foodOptionService = foodOptionService;

        SubscribeToEvents();
    }

    private void SubscribeToEvents()
    {
        _view.LoadDashboard += OnLoadDashboardAsync;
        _view.NodeExpanded += OnNodeExpanding;
        _view.NodeSelected += OnNodeSelected;
        
    }

    private void OnNodeSelected(object? sender, TreeViewEventArgs e)
    {
        var selectedNode = e.Node;
        if (selectedNode?.Tag is not NodeData data) return;

        var actions = new List<DashboardAction>();
        string title = "";
        object? displayObject = null;
        switch (data.Type)
        {
            case AdminNodeType.Hotel:
                if (data.SourceObject is HotelDto hotelDto)
                {
                    title = $"Editing Hotel {hotelDto.Name}";

                    var hotelVm = new HotelViewModel(hotelDto);
                    displayObject = hotelVm;

                    actions.Add(new DashboardAction("Add Floor", (s, args) =>
                    {
                        /* Add Floor Logic */
                    }));
                    actions.Add(new DashboardAction("Delete Hotel", (s, args) =>
                    {
                        OnDeleteHotelClicked(hotelDto, selectedNode);
                    }));
                    actions.Add(new DashboardAction("Save Changes",
                        (s, args) => { OnHotelSaveChangesClicked(hotelVm, hotelDto, selectedNode); }));
                }

                break;
            case AdminNodeType.Floor:
                if (data.SourceObject is FloorDto floorDto)
                {
                    title = $"Editing Floor N°{floorDto.FloorNumber}";

                    var floorVm = new FloorViewModel(floorDto);
                    displayObject = floorVm;

                    actions.Add(new DashboardAction("Add Room", (s, args) =>
                    {
                        /* Add Room Logic */
                    }));
                    actions.Add(new DashboardAction("Delete Floor", (s, args) =>
                    {
                        OnDeleteFloorClicked(floorDto, selectedNode);
                    }));
                    actions.Add(new DashboardAction("Save Changes",
                        (s, args) => { OnFloorSaveChangesClicked(floorVm, floorDto, selectedNode); }));
                }

                break;
            case AdminNodeType.Room:
                if (data.SourceObject is RoomDto roomDto)
                {
                    title = $"Editing Room {roomDto.RoomNumber}";

                    var roomVm = new RoomViewModel(roomDto);
                    displayObject = roomVm;

                    actions.Add(new DashboardAction("Add Asset", (s, args) =>
                    {
                        /* Add Asset Logic */
                    }));
                    actions.Add(new DashboardAction("Delete Room", (s, args) =>
                    {
                        OnDeleteRoomClicked(roomDto, selectedNode);
                    }));
                    actions.Add(new DashboardAction("Save Changes",
                        (s, args) => { OnRoomSaveChangesClicked(roomVm, roomDto); }));
                }

                break;
            case AdminNodeType.Asset:
                if (data.SourceObject is RoomAssetDto roomAssetDto)
                {
                    title = $"Modifying Asset {roomAssetDto.AssetName}";

                    var assetVm = new RoomAssetViewModel(roomAssetDto);
                    displayObject = assetVm;

                    actions.Add(new DashboardAction("Save Changes",
                        (s, args) => { OnAssetSaveChangesClicked(assetVm, roomAssetDto); }));
                    actions.Add(new DashboardAction("Remove Asset", (s, args) =>
                    {
                        OnDeleteAssetClicked(roomAssetDto, selectedNode);
                    }));
                }

                break;
            case AdminNodeType.Booking:
                if (data.SourceObject is BookingDto bookingDto)
                {   
                    title = $"Booking {bookingDto.BookingCode}";
                    var bookingVm = new BookingViewModel(bookingDto);
                    displayObject = bookingVm;
                    actions.Add(new DashboardAction("Save Changes", (s, args) =>
                    {
                        OnBookingSaveChangesClicked(bookingVm, bookingDto);
                        _view.UpdateActionPanel(title, displayObject, actions);
                    }));
                }
                break;
            case AdminNodeType.FoodOrder:
                if (data.SourceObject is FoodOrderDto foodOrderDto)
                {
                    title = $"Order N°{foodOrderDto.FoodOrderId}";
                    var orderVm = new FoodOrderViewModel(foodOrderDto);
                    displayObject = orderVm;
                }
                
                break;
            default:
                title = "No Actions Available";
                displayObject = null;
                break;
        }


        _view.UpdateActionPanel(title, displayObject, actions);
    }
    
    private async void OnDeleteAssetClicked(RoomAssetDto asset, TreeNode selectedNode)
    {
        bool confirm = _view.ConfirmAction("Confirm Deletion",
            $"Are you sure you want to delete Asset {asset.AssetName} from Room {asset.RoomNumber}?\nThis action cannot be undone.");
        if (!confirm) return;
        try
        {
            await _roomAssetService.RemoveAssetFromRoomAsync(asset.AssetId);
            selectedNode.Remove();
            _view.UpdateActionPanel("No actions available", null, new List<DashboardAction>());
            _view.ShowMessage("Asset deleted successfully.");
        }
        catch (Exception ex)
        {
            _view.ShowError($"Error deleting asset: {ex.Message}");
        }
    }
    private async void OnDeleteRoomClicked(RoomDto room, TreeNode selectedNode)
    {
        bool confirm = _view.ConfirmAction("Confirm Deletion",
            $"Are you sure you want to delete Room {room.RoomNumber}?\nThis action cannot be undone.");
        if (!confirm) return;
        try
        {
            await _roomService.DeleteRoomAsync(room.RoomId);
            selectedNode.Remove();
            _view.UpdateActionPanel("No actions available", null, new List<DashboardAction>());
            _view.ShowMessage("Room deleted successfully.");
        }
        catch (Exception ex)
        {
            _view.ShowError($"Error deleting room: {ex.Message}");
        }
    }
    private async void OnDeleteFloorClicked(FloorDto floor, TreeNode selectedNode)
    {
        bool confirm = _view.ConfirmAction("Confirm Deletion",
            $"Are you sure you want to delete Floor {floor.FloorNumber}?\nThis action cannot be undone.");
        if (!confirm) return;
        try
        {
            await _floorService.DeleteFloorAsync(floor.FloorId);
            selectedNode.Remove();
            _view.UpdateActionPanel("No actions available", null, new List<DashboardAction>());
            _view.ShowMessage("Floor deleted successfully.");
        }
        catch (Exception ex)
        {
            _view.ShowError($"Error deleting floor: {ex.Message}");
        }
    }

    private async void OnDeleteHotelClicked(HotelDto hotel, TreeNode selectedNode)
    {
        bool confirm = _view.ConfirmAction("Confirm Deletion",$"Are you sure you want to delete {hotel.Name}?\nThis action cannot be undone.");
        
        if (!confirm) return;

        try
        {
            await _hotelService.DeleteHotelAsync(hotel.HotelId);
            selectedNode.Remove();
            _view.UpdateActionPanel("No actions available", null, new List<DashboardAction>());
            _view.ShowMessage("Hotel deleted successfully.");
        }
        catch (Exception ex)
        {
            _view.ShowError($"Error deleting hotel: {ex.Message}");
        }
    }

    private async void OnBookingSaveChangesClicked(BookingViewModel bookingVm, BookingDto originalDto)
    {
        try
        {
            
            if (!string.IsNullOrWhiteSpace(bookingVm.FoodOptionName))
            {
                var match = FoodOptionConverter.FoodOptions
                    .FirstOrDefault(fo => fo.OptionName == bookingVm.FoodOptionName);

                if (match == null)
                {
                    _view.ShowError($"Selected food option '{bookingVm.FoodOptionName}' does not exist.");
                    return;
                }

                bookingVm.FoodOptionId = match.FoodOptionId;
            }
            else
            {
                bookingVm.FoodOptionId = null;
            }

            var updateDto = bookingVm.ToUpdateDto();

            var updated = await _bookingService.UpdateBookingAsync(updateDto);

            
            originalDto.BookingStatus = updated.BookingStatus;
            originalDto.FoodOptionId = updated.FoodOptionId;
            originalDto.FoodOptionName = updated.FoodOptionName;
            originalDto.DurationHours = updated.DurationHours;
            originalDto.CheckOutDate = originalDto.CheckInDate.AddHours(updated.DurationHours);
            

            //bookingVm.UpdateDto(originalDto);
            
            _view.ShowMessage("Booking changes saved successfully.");
        }
        catch (Exception ex)
        {
            _view.ShowError($"Error saving booking changes: {ex.Message}");
        }
    }
    private async void OnAssetSaveChangesClicked(RoomAssetViewModel assetVm, RoomAssetDto originalDto)
    {
        try
        {
            await _roomAssetService.UpdateAssetStatusAsync(assetVm.RoomAssetId, assetVm.AssetStatus);

            assetVm.UpdateDto(originalDto);

            _view.ShowMessage("Asset changes saved successfully.");
        }
        catch (Exception ex)
        {
            _view.ShowError($"Error saving asset changes: {ex.Message}");
        }
    }

    private async void OnFloorSaveChangesClicked(FloorViewModel floorVm, FloorDto originalDto, TreeNode selectedNode)
    {
        try
        {
            var updateDto = floorVm.ToUpdateDto();

            await _floorService.UpdateFloorAsync(updateDto);

            floorVm.UpdateDto(originalDto);

            if (selectedNode?.Tag is NodeData data && data.SourceObject is FloorDto updatedDto)
            {
                selectedNode.Text = $"Floor {updatedDto.FloorNumber}";
            }

            _view.ShowMessage("Floor changes saved successfully.");
        }
        catch (Exception ex)
        {
            _view.ShowError($"Error saving floor changes: {ex.Message}");
        }
    }

    private async void OnHotelSaveChangesClicked(HotelViewModel hotelVm, HotelDto originalDto, TreeNode selectedNode)
    {
        try
        {
            var updateDto = hotelVm.ToUpdateDto();

            await _hotelService.UpdateHotelAsync(updateDto);

            hotelVm.UpdateDto(originalDto);

            if (selectedNode?.Tag is NodeData data && data.SourceObject is HotelDto updatedDto)
            {
                selectedNode.Text = updatedDto.Name;
            }

            _view.ShowMessage("Hotel changes saved successfully.");
        }
        catch (Exception ex)
        {
            _view.ShowError($"Error saving hotel changes: {ex.Message}");
        }
    }

    private async void OnRoomSaveChangesClicked(RoomViewModel roomVm, RoomDto originalDto)
    {
        try
        {
            var selectedType = await _roomTypeService.GetRoomTypeByNameAsync(roomVm.RoomTypeName);
            if (selectedType == null)
            {
                _view.ShowError($"Selected room type '{roomVm.RoomTypeName}' does not exist or is inactive.");
                return;
            }

            roomVm.RoomTypeId = selectedType.RoomTypeId;
            roomVm.BasePrice = selectedType.BasePrice;

            var updateDto = roomVm.ToUpdateDto();

            await _roomService.UpdateRoomAsync(updateDto);

            roomVm.UpdateDto(originalDto);
            _view.ShowMessage("Room changes saved successfully.");
        }
        catch (Exception ex)
        {
            _view.ShowError($"Error saving room changes: {ex.Message}");
        }
    }

    private async void OnLoadDashboardAsync(object? sender, EventArgs e)
    {
        _view.ClearTreeView();

        // Preload types for the PropertyGrid
        RoomTypeConverter.RoomTypes = await _roomTypeService.GetAllRoomTypesAsync();
        // Preload food options for booking edits
        FoodOptionConverter.FoodOptions = await _foodOptionService.GetAllAsync();

        var hotels = await _hotelService.GetAllHotelsAsync();

        foreach (var hotel in hotels)
        {
            var hotelNode = CreateNode(hotel.Name, hotel.HotelId, AdminNodeType.Hotel, hotel);
            AddDummyNode(hotelNode);
            _view.AddNodeTo(null, hotelNode);
        }
    }

    private async void OnNodeExpanding(object? sender, TreeViewCancelEventArgs e)
    {
        var parentNode = e.Node;
        if (parentNode?.Tag is not NodeData data) return;

        if (!data.HasDummy) return;

        try
        {
            Cursor.Current = Cursors.WaitCursor;

            _view.ClearChildren(parentNode);

            switch (data.Type)
            {
                case AdminNodeType.Hotel:
                    await LoadHotelChildren(parentNode, data.Id);
                    break;
                case AdminNodeType.Floor:
                    await LoadRooms(parentNode, data.Id);
                    break;
                case AdminNodeType.Room:
                    await LoadAssets(parentNode, data.Id);
                    break;
                case AdminNodeType.BookingGroup:
                    await LoadBookingCategoryChildren(parentNode, data.Id);
                    break;
                case AdminNodeType.ActiveBookingGroup:
                    await LoadActiveBookingChildren(parentNode, data.Id);
                    break;
                case AdminNodeType.CancelledBookingGroup:
                    await LoadCancelledBookingChildren(parentNode, data.Id);
                    break;
                case AdminNodeType.CompletedBookingGroup:
                    await LoadCompletedBookingChildren(parentNode, data.Id);
                    break;
                case AdminNodeType.FloorGroup:
                    await LoadFloors(parentNode, data.Id);
                    break;
                case AdminNodeType.Booking:
                    await LoadFoodOrders(parentNode, data.Id);
                    break;
            }

            data.HasDummy = false;
            _view.UpdateNodeTag(parentNode, data);
        }
        catch (Exception ex)
        {
            _view.ShowError($"Error loading data: {ex.Message}");
        }
        finally
        {
            Cursor.Current = Cursors.Default;
        }
    }
    
    
    private async Task LoadBookingCategoryChildren(TreeNode parentNode, int hotelId)
    {
        var activeBookingsNode = CreateNode("Active Bookings", hotelId, AdminNodeType.ActiveBookingGroup, null);
        AddDummyNode(activeBookingsNode);
        _view.AddNodeTo(parentNode, activeBookingsNode);
        
        var canceledBookingsNode = CreateNode("Canceled Bookings", hotelId, AdminNodeType.CancelledBookingGroup, null);
        AddDummyNode(canceledBookingsNode);
        _view.AddNodeTo(parentNode, canceledBookingsNode);
        
        var completedBookingsNode = CreateNode("Completed Bookings", hotelId, AdminNodeType.CompletedBookingGroup, null);
        AddDummyNode(completedBookingsNode);
        _view.AddNodeTo(parentNode, completedBookingsNode);
        
        
    }
    
    private async Task LoadCompletedBookingChildren(TreeNode parentNode, int hotelId)
    {
        var bookings = await _bookingService.GetBookingsByStatusAndHotelAsync(hotelId, BookingStatus.Completed);
        foreach (var booking in bookings)
        {
            var bookingNode = CreateNode($"Booking {booking.BookingCode}", booking.BookingId, AdminNodeType.Booking,
                booking);
            AddDummyNode(bookingNode);
            _view.AddNodeTo(parentNode, bookingNode);
        }
    }
    
    private async Task LoadCancelledBookingChildren(TreeNode parentNode, int hotelId)
    {
        var bookings = await _bookingService.GetBookingsByStatusAndHotelAsync(hotelId, BookingStatus.Cancelled);
        foreach (var booking in bookings)
        {
            var bookingNode = CreateNode($"Booking {booking.BookingCode}", booking.BookingId, AdminNodeType.Booking,
                booking);
            AddDummyNode(bookingNode);
            _view.AddNodeTo(parentNode, bookingNode);
        }
    }
    private async Task LoadActiveBookingChildren(TreeNode parentNode, int hotelId)
    {
        var bookings = await _bookingService.GetActiveBookingsByHotel(hotelId);
        foreach (var booking in bookings)
        {
            var bookingNode = CreateNode($"Booking {booking.BookingCode}", booking.BookingId, AdminNodeType.Booking,
                booking);
            AddDummyNode(bookingNode);
            _view.AddNodeTo(parentNode, bookingNode);
        }
    }

    private async Task LoadFoodOrders(TreeNode parentNode, int bookingId)
    {
        var orders = await _foodOrderService.GetOrdersByBookingAsync(bookingId);

        foreach (var order in orders)
        {
            var orderNode = CreateNode($"Food Order {order.FoodOrderId}", order.FoodOrderId, AdminNodeType.FoodOrder,
                order);
            _view.AddNodeTo(parentNode, orderNode);
        }
    }


    private Task LoadHotelChildren(TreeNode parentNode, int hotelId)
    {
        var bookingsNode = CreateNode("Bookings", hotelId, AdminNodeType.BookingGroup, null);
        AddDummyNode(bookingsNode);
        _view.AddNodeTo(parentNode, bookingsNode);

        var floorsNode = CreateNode("Floors", hotelId, AdminNodeType.FloorGroup, null);
        AddDummyNode(floorsNode);
        _view.AddNodeTo(parentNode, floorsNode);

        return Task.CompletedTask;
    }

    private async Task LoadFloors(TreeNode parentNode, int hotelId)
    {
        var floors = await _floorService.GetFloorsByHotelAsync(hotelId);

        foreach (var floor in floors)
        {
            var floorNode = CreateNode($"Floor {floor.FloorNumber}", floor.FloorId, AdminNodeType.Floor, floor);
            AddDummyNode(floorNode);
            _view.AddNodeTo(parentNode, floorNode);
        }
    }

    private async Task LoadRooms(TreeNode parentNode, int floorId)
    {
        var rooms = await _roomService.GetRoomsByFloorAsync(floorId);
        foreach (var room in rooms)
        {
            var roomNode = CreateNode($"Room {room.RoomNumber}", room.RoomId, AdminNodeType.Room, room);
            AddDummyNode(roomNode);
            _view.AddNodeTo(parentNode, roomNode);
        }
    }

    private async Task LoadAssets(TreeNode parentNode, int roomId)
    {
        var assets = await _roomAssetService.GetAssetsByRoomAsync(roomId);
        foreach (var asset in assets)
        {
            var assetNode = CreateNode(asset.AssetName, asset.AssetId, AdminNodeType.Asset, asset);
            _view.AddNodeTo(parentNode, assetNode);
        }
    }


    private TreeNode CreateNode(string text, int id, AdminNodeType nodeType, object? source)
    {
        var node = new TreeNode(text);
        node.Tag = new NodeData
        {
            Id = id,
            Type = nodeType,
            SourceObject = source,
            HasDummy = false
        };
        return node;
    }

    private void AddDummyNode(TreeNode parentNode)
    {
        parentNode.Nodes.Add(new TreeNode(DUMMY_TEXT));

        if (parentNode.Tag is NodeData data)
        {
            data.HasDummy = true;
        }
    }
}