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
    private readonly IUserService _userService;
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
        IUserService userService,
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
        _userService = userService;

        SubscribeToEvents();
    }

    private void SubscribeToEvents()
    {
        _view.LoadDashboard += OnLoadDashboardAsync;
        _view.NodeExpanded += OnNodeExpanding;
        _view.NodeSelected += OnNodeSelected;

        _view.PromoteUserClick += OnPromoteUserContextClicked;

    }

    private async void OnPromoteUserContextClicked(object? sender, EventArgs e)
    {
        var user = _view.SelectedUserInGrid;
        
        if (user == null)
        {
            _view.ShowError("No user selected.");
            return;
        }
        
        if (user.Roles.Contains("Admin"))
        {
            _view.ShowError("Selected user is already an Admin.");
            return;
        }

        await _userService.PromoteToAdminAsync(user.UserId);
        _view.ShowMessage($"User {user.Username} has been promoted to Admin.");
        await LoadUsers();
    }

    private async Task LoadUsers()
    {
        try
        {
            var users = await _userService.GetAllUsersAsync();
            _view.LoadUserGrid(users);
        }
        catch (Exception ex)
        {
            _view.ShowError($"Error loading users: {ex.Message}");
        }
    }


    private void OnNodeSelected(object? sender, TreeViewEventArgs e)
    {
        var selectedNode = e.Node;
        if (selectedNode?.Tag is not NodeData data) return;

        var actions = new List<DashboardAction>();
        string editorTitle = "";
        string creatorTitle = "";
        
        object? displayObject = null;
        object? editObject = null;
        switch (data.Type)
        {   
            case AdminNodeType.AllHotels:
                editorTitle = "Nothing to modify";
                creatorTitle ="Register New Hotel";
                
                displayObject = null;
                editObject = new CreateHotelViewModel(_currentAdminId);
                
                actions.Add(new DashboardAction("Register Hotel", (s, args) =>
                {
                    if (editObject is CreateHotelViewModel hotelVm)
                    {
                        OnQuickAddHotel(hotelVm, selectedNode);
                    }
                }));
                
                
                break;
            case AdminNodeType.Hotel:
                if (data.SourceObject is HotelDto hotelDto)
                {
                    editorTitle = $"Editing Hotel {hotelDto.Name}";
                    creatorTitle = "Add New Floor";

                    var hotelVm = new HotelViewModel(hotelDto);
                    displayObject = hotelVm;
                    editObject = new CreateFloorViewModel();

                    actions.Add(new DashboardAction("Add Floor", (s, args) =>
                    {
                        if (editObject is CreateFloorViewModel floorVm)
                        {
                            OnQuickAddFloor(floorVm, selectedNode, hotelDto.HotelId);
                        }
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
                    editorTitle = $"Editing Floor N°{floorDto.FloorNumber}";
                    creatorTitle = "Add New Room";

                    var floorVm = new FloorViewModel(floorDto);
                    editObject = new CreateRoomViewModel(floorDto.FloorId, _currentAdminId);
                    displayObject = floorVm;

                    actions.Add(new DashboardAction("Add Room", (s, args) =>
                    {
                        if (editObject is CreateRoomViewModel roomVm)
                        {
                            OnQuickAddRoom(roomVm, selectedNode);
                        }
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
                    editorTitle = $"Editing Room {roomDto.RoomNumber}";
                    creatorTitle = "Assign Asset to Room";

                    var roomVm = new RoomViewModel(roomDto);
                    displayObject = roomVm;
                    editObject = new SelectAssetViewModel();

                    actions.Add(new DashboardAction("Add Asset", (s, args) =>
                    {
                        if (editObject is SelectAssetViewModel selectAssetViewModel)
                        {
                            OnQuickAddAsset(selectAssetViewModel, selectedNode);
                        }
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
                    editorTitle = $"Modifying Asset {roomAssetDto.AssetName}";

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
                    editorTitle = $"Booking {bookingDto.BookingCode}";
                    var bookingVm = new BookingViewModel(bookingDto);
                    displayObject = bookingVm;
                    actions.Add(new DashboardAction("Save Changes", (s, args) =>
                    {
                        OnBookingSaveChangesClicked(bookingVm, bookingDto);
                        _view.UpdateActionPanel(editorTitle, displayObject, actions);
                    }));
                }
                break;
            case AdminNodeType.FoodOrder:
                if (data.SourceObject is FoodOrderDto foodOrderDto)
                {
                    editorTitle = $"Order N°{foodOrderDto.FoodOrderId}";
                    var orderVm = new FoodOrderViewModel(foodOrderDto);
                    displayObject = orderVm;
                }
                
                break;
            default:
                editorTitle = "No Actions Available";
                creatorTitle= "Nothing to create";
                editObject = null;
                displayObject = null;
                break;
        }
        
        _view.UpdateCreatorPanel(creatorTitle, editObject);

        _view.UpdateActionPanel(editorTitle, displayObject, actions);
    }

    private async void OnQuickAddAsset(SelectAssetViewModel selectAssetViewModel, TreeNode node)
    {
        try
        {
            var selectedAsset = selectAssetViewModel.GetSelectedAsset();
            if (selectedAsset == null)
            {
                _view.ShowError("No asset selected or asset does not exist.");
                return;
            }

            if (node.Tag is NodeData data && data.Type == AdminNodeType.Room)
            {
                var roomId = data.Id;
                var roomAsset = await _roomAssetService.AssignAssetToRoomAsync(roomId, selectedAsset.AssetId);

                var assetNode = CreateNode(selectedAsset.AssetName, roomAsset.AssetId, AdminNodeType.Asset, roomAsset);
                _view.AddNodeTo(node, assetNode);
            }
            _view.ShowMessage("Asset added to room successfully.");
        }
        catch (Exception e)
        {
            _view.ShowError($"Error adding asset to room: {e.Message}");
        }
    }
    private async void OnQuickAddRoom(CreateRoomViewModel createRoomViewModel, TreeNode node)
    {
        try
        {
            var selectedType = await _roomTypeService.GetRoomTypeByNameAsync(createRoomViewModel.RoomTypeName);
            if (selectedType == null)
            {
                _view.ShowError(
                    $"Selected room type '{createRoomViewModel.RoomTypeName}' does not exist or is inactive.");
                return;
            }
            createRoomViewModel.RoomTypeId = selectedType.RoomTypeId;
            var newRoom = await _roomService.AddRoomAsync(createRoomViewModel.ToDto());
            
            if (node.Tag is NodeData data && !data.HasDummy)
            {
                var roomNode = CreateNode($"Room {newRoom.RoomNumber}", newRoom.RoomId, AdminNodeType.Room, newRoom);
                AddDummyNode(roomNode);
                _view.AddNodeTo(node, roomNode);
            }
            _view.ShowMessage("Room added successfully.");
        }
        catch (Exception e)
        {
            _view.ShowError($"Error adding room: {e.Message}");
        }
    }

    private async void OnQuickAddFloor(CreateFloorViewModel floorVm, TreeNode hotelNode, int hotelId)
    {
        try
        {
            var newFloor = await _floorService.AddFloorAsync(hotelId, floorVm.Description);

            if (hotelNode.Tag is NodeData data && !data.HasDummy)
            {
                var floorNode = CreateNode($"Floor {newFloor.FloorNumber}", newFloor.FloorId, AdminNodeType.Floor, newFloor);
                AddDummyNode(floorNode);
                _view.AddNodeTo(hotelNode, floorNode);
            }

            _view.ShowMessage("Floor added successfully.");
        }
        catch (Exception ex)
        {
            _view.ShowError($"Error adding floor: {ex.Message}");
        }
    }
    private async void OnQuickAddHotel(CreateHotelViewModel hotelVm, TreeNode rootNode)
    {
        try
        {

            var newHotel = await _hotelService.AddHotelAsync(hotelVm.ToDto());

            if (rootNode.Tag is NodeData data && !data.HasDummy)
            {
                var hotelNode = CreateNode(newHotel.Name, newHotel.HotelId, AdminNodeType.Hotel, newHotel);
                AddDummyNode(hotelNode);
                _view.AddNodeTo(rootNode, hotelNode);
            }

            
            _view.ShowMessage("Hotel added successfully.");
        }
        catch (Exception ex)
        {
            _view.ShowError($"Error adding hotel: {ex.Message}");
        }
    }

    private async void OnDeleteAssetClicked(RoomAssetDto asset, TreeNode selectedNode)
    {
        bool confirm = _view.ConfirmAction("Confirm Deletion",
            $"Are you sure you want to delete Asset {asset.AssetName} from Room {asset.RoomNumber}?\nThis action cannot be undone.");
        if (!confirm) return;
        try
        {
            await _roomAssetService.RemoveAssetFromRoomAsync(asset.RoomAssetId);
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
        _view.ConfigureUsersGrid(); 

        await LoadUsers();
        
        

        // Preload types for the PropertyGrid
        RoomTypeConverter.RoomTypes = await _roomTypeService.GetAllRoomTypesAsync();
        // Preload food options for booking edits
        FoodOptionConverter.FoodOptions = await _foodOptionService.GetAllAsync();
        // Preload assets for asset assignments
        AssetConverter.Assets = await _assetService.GetAllAssetsAsync();
        
        var rootNode = CreateNode("All Hotels", 0, AdminNodeType.AllHotels, null);
        _view.AddNodeTo(null, rootNode);

        var hotels = await _hotelService.GetAllHotelsAsync();
        
        foreach (var hotel in hotels)
        {
            var hotelNode = CreateNode(hotel.Name, hotel.HotelId, AdminNodeType.Hotel, hotel);
            AddDummyNode(hotelNode);
            _view.AddNodeTo(rootNode, hotelNode);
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