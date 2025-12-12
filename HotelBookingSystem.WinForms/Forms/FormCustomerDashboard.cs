using System.ComponentModel;
using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.Application.Interfaces;
using HotelBookingSystem.WinForms.Presenters;
using HotelBookingSystem.WinForms.Views;
using Microsoft.Extensions.DependencyInjection;

namespace HotelBookingSystem.WinForms.Forms;

public partial class FormCustomerDashboard : Form, ICustomerDashboardView
{
    private CustomerDashboardPresenter? _presenter;


    private readonly BindingSource _bsHotels = new();
    private readonly BindingSource _bsRoomTypes = new();
    private readonly BindingSource _bsFoodOptions = new();
    private readonly BindingSource _bsRooms = new();
    private readonly BindingSource _bsBookings = new();
    private readonly BindingSource _bsFoodOrders = new();

    private readonly FormLogin _loginForm;

    private UserDto _currentUser = new();


    public FormCustomerDashboard(FormLogin loginForm)
    {
        _loginForm = loginForm;

        InitializeComponent();

        // Disable automatic column generation
        dgvRooms.AutoGenerateColumns = false;
        dgvBookings.AutoGenerateColumns = false;
        dtgFoodOrders.AutoGenerateColumns = false;

        //Manually configure DataGridView columns in order to display only relevant info
        ConfigureRoomsGrid();
        ConfigureFoodOrdersGrid();
        ConfigureBookingsGrid();
        

        // Setup data bindings and event handlers
        SetupDataBindings();
        SetupEventHandlers();

        this.Load += FormCustomerDashboard_Load;
    }

    private async void FormCustomerDashboard_Load(object? sender, EventArgs e)
    {
        try
        {
            _presenter = GetPresenter();
            await InitializePresenter(_presenter);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"An error occurred while loading the dashboard: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private CustomerDashboardPresenter GetPresenter()
    {
        return new CustomerDashboardPresenter(
            this,
            Program.ServiceProvider.GetRequiredService<IHotelService>(),
            Program.ServiceProvider.GetRequiredService<IRoomTypeService>(),
            Program.ServiceProvider.GetRequiredService<IFoodOptionService>(),
            Program.ServiceProvider.GetRequiredService<IRoomService>(),
            Program.ServiceProvider.GetRequiredService<IBookingService>(),
            Program.ServiceProvider.GetRequiredService<IFoodOrderService>(),
            Program.ServiceProvider.GetRequiredService<IUserService>(),
            _currentUser.UserId
        );
    }

    public void LoadDefaultBookingHours(int hours)
    {
        nudDays.Value =hours / 24; 
        nudHours.Value = hours % 24;
    }

    public void ClearFoodOrderList()
    {
        _bsFoodOrders.Clear();
        txtNewOrder.Text = string.Empty;
        nudOrderQuantity.Value = 1;
    }

    private void ConfigureBookingsGrid()
    {
        dgvBookings.Columns.Clear();

        dgvBookings.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "BookingCodeColumn",
            HeaderText = "Booking Code",
            DataPropertyName = "BookingCode"
        });

        dgvBookings.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "RoomNumberColumn",
            HeaderText = "Room",
            DataPropertyName = "RoomNumber"
        });

        dgvBookings.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "HotelNameColumn",
            HeaderText = "Hotel",
            DataPropertyName = "HotelName",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });

        dgvBookings.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "FoodOptionNameColumn",
            HeaderText = "Food Option",
            DataPropertyName = "FoodOptionName"
        });

        dgvBookings.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "CheckInDateColumn",
            HeaderText = "Check-In",
            DataPropertyName = "CheckInDate",
            DefaultCellStyle = { Format = "g" }
        });

        dgvBookings.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "CheckOutDateColumn",
            HeaderText = "Check-Out",
            DataPropertyName = "CheckOutDate",
            DefaultCellStyle = { Format = "g" }
        });
    }

    private void ConfigureFoodOrdersGrid()
    {
        dtgFoodOrders.Columns.Clear();

        dtgFoodOrders.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "OrderDateColumn",
            HeaderText = "Date",
            DataPropertyName = "OrderTime",
            DefaultCellStyle = { Format = "g" }
        });

        dtgFoodOrders.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ItemNameColumn",
            HeaderText = "Item",
            DataPropertyName = "ItemName",

            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });

        dtgFoodOrders.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "QuantityColumn",
            HeaderText = "Qty",
            DataPropertyName = "Quantity"
        });

        dtgFoodOrders.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "TotalPriceColumn",
            HeaderText = "Unit Price",
            DataPropertyName = "UnitPrice",
            DefaultCellStyle = { Format = "C2" }
        });
    }


    private void ConfigureRoomsGrid()
    {
        dgvRooms.Columns.Clear();

        dgvRooms.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "RoomNumberColumn",
            HeaderText = "Room",
            DataPropertyName = "RoomNumber",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
        });

        dgvRooms.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "FloorColumn",
            HeaderText = "Floor",
            DataPropertyName = "FloorNumber",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
        });

        dgvRooms.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "RoomTypeNameColumn",
            HeaderText = "Type",
            DataPropertyName = "RoomTypeName",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
        });

        dgvRooms.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "BasePriceColumn",
            HeaderText = "Base Price",
            DataPropertyName = "BasePrice",
            DefaultCellStyle = { Format = "C2" }, // opcional, formato moneda
            AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
        });

        dgvRooms.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "AssetsColumn",
            HeaderText = "Assets",
            DataPropertyName = "AssetSummary",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });

        dgvRooms.DefaultCellStyle.ForeColor = Color.Black;
    }


    private async Task InitializePresenter(CustomerDashboardPresenter presenter)
    {
        _presenter = presenter;
        if (_presenter != null)
        {
            await _presenter.InitializeAsync();
        }
    }

    private void SetupDataBindings()
    {
        _bsHotels.DataSource = new List<HotelDto>();
        _bsRoomTypes.DataSource = new List<RoomTypeDto>();
        _bsFoodOptions.DataSource = new List<FoodOptionDto>();
        _bsRooms.DataSource = new List<RoomDto>();
        _bsBookings.DataSource = new List<BookingDto>();
        _bsFoodOrders.DataSource = new List<FoodOrderDto>();


        cmbHotels.DataSource = _bsHotels;
        cmbHotels.DisplayMember = nameof(HotelDto.Name);
        cmbHotels.ValueMember = nameof(HotelDto.HotelId);

        cmbRoomTypes.DataSource = _bsRoomTypes;
        cmbRoomTypes.DisplayMember = nameof(RoomTypeDto.TypeName);
        cmbRoomTypes.ValueMember = nameof(RoomTypeDto.RoomTypeId);

        cmbFoodOption.DataSource = _bsFoodOptions;
        cmbFoodOption.DisplayMember = nameof(FoodOptionDto.OptionName);
        cmbFoodOption.ValueMember = nameof(FoodOptionDto.FoodOptionId);


        dgvRooms.DataSource = _bsRooms;
        dgvBookings.DataSource = _bsBookings;
        dtgFoodOrders.DataSource = _bsFoodOrders;
    }

    private void SetupEventHandlers()
    {
        // Actions
        btnSearch.Click += (s, e) => SearchClick?.Invoke(this, EventArgs.Empty);
        btnBook.Click += (s, e) => BookRoomClick?.Invoke(this, EventArgs.Empty);
        btnOrderFood.Click += (s, e) => OrderFoodClick?.Invoke(this, EventArgs.Empty);
        btnLogOut.Click += BtnLogOut_Click;
        btnCancelBooking.Click += (s, e) => CancelBookingClick?.Invoke(this, EventArgs.Empty);
        cmbHotels.SelectedIndexChanged += (s, e) => SelectedHotelChanged?.Invoke(this, EventArgs.Empty);
        
        

        // Selection changes
        dgvBookings.SelectionChanged += (s, e) => SelectedBookingChanged?.Invoke(this, EventArgs.Empty);

        // Set default date
        dtpCheckIn.Value = DateTime.Now.AddDays(1);
        dtpCheckIn.MinDate = DateTime.Now;
    }

    private void BtnLogOut_Click(object? sender, EventArgs e)
    {
        _loginForm.Show();
        Close();
    }

    // === Interface Implementation ===


    public int? SelectedHotelId => cmbHotels.SelectedValue as int?;

    public int? SelectedRoomTypeId => cmbRoomTypes.SelectedValue as int?;

    public int? SelectedFoodOptionId => cmbFoodOption.SelectedValue as int?;

    public DateTimeOffset CheckInDate => dtpCheckIn.Value;

    public int DurationHours => (int)(nudDays.Value * 24) + (int)nudHours.Value; //Convert days to hours

    public RoomDto? SelectedRoom => _bsRooms.Current as RoomDto;

    public BookingDto? SelectedBooking => _bsBookings.Current as BookingDto;

    public string NewOrderItemName => txtNewOrder.Text;

    public int NewOrderItemQuantity => (int)nudOrderQuantity.Value;

    public void LoadHotels(List<HotelDto> hotels)
    {
        // Add default selection
        hotels.Insert(0, new HotelDto { HotelId = 0, Name = "-- Select Hotel --" });
        _bsHotels.DataSource = hotels;
        if (cmbHotels.Items.Count > 0)
        {
            cmbHotels.SelectedIndex = 0;
        }
    }

    public void LoadRoomTypes(List<RoomTypeDto> roomTypes)
    {
        _bsRoomTypes.DataSource = roomTypes;
    }

    public void LoadFoodOptions(List<FoodOptionDto> foodOptions)
    {
        _bsFoodOptions.DataSource = foodOptions;
    }

    public void LoadSearchResults(List<RoomDto> rooms)
    {
        _bsRooms.DataSource = rooms;
    }

    public void ClearSearchResults()
    {
        _bsRooms.Clear();
    }

    public void LoadMyBookings(List<BookingDto> bookings)
    {
        _bsBookings.DataSource = bookings;
    }

    public void LoadFoodOrders(List<FoodOrderDto> orders)
    {
        _bsFoodOrders.DataSource = orders;
    }

    public void SetCurrentUser(UserDto user)
    {
        _currentUser = user;
    }

    public void SetFoodOptionInfo(string foodOptionName, int? mealLimit)
    {
        lblFoodOptionShow.Text = foodOptionName;
        lblFoodOptionShow.ForeColor = string.IsNullOrEmpty(foodOptionName) || foodOptionName == "None"
            ? System.Drawing.Color.Red
            : System.Drawing.Color.LightGreen;
    }

    public void SetRemainingMeals(int remaining)
    {
        if (remaining == int.MaxValue)
        {
            lblOrdersRemainingShow.Text = "Unlimited";
        }
        else
        {
            lblOrdersRemainingShow.Text = remaining.ToString();
        }
        
        lblOrdersRemainingShow.ForeColor = remaining > 0 ? System.Drawing.Color.LightGreen : System.Drawing.Color.Red;
    }

    public void ShowBookingConfirmation(string message)
    {
        MessageBox.Show(message, "Booking Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public void ShowError(string message)
    {
        MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public void ShowSuccess(string message)
    {
        MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public void SetBookingPanelEnabled(bool enabled)
    {
        panel2.Enabled = enabled;
    }

    public void SetFoodOrderPanelEnabled(bool enabled)
    {
        panel4.Enabled = enabled;
        btnOrderFood.Enabled = enabled;
        txtNewOrder.Enabled = enabled;
        nudOrderQuantity.Enabled = enabled;
    }

    // === Events ===

    public event EventHandler? SearchClick;

    public event EventHandler? BookRoomClick;

    public event EventHandler? OrderFoodClick;

    public event EventHandler? SelectedBookingChanged;

    public event EventHandler? LogoutClick;

    public event EventHandler? CancelBookingClick;

    public event EventHandler? SelectedHotelChanged;


    //Event cleanup

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        SearchClick = null;
        BookRoomClick = null;
        OrderFoodClick = null;
        SelectedBookingChanged = null;
        LogoutClick = null;
        base.OnFormClosing(e);
    }


    private void label1_Click(object sender, EventArgs e)
    {
    }

    private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
    {
    }

    private void panel2_Paint(object sender, PaintEventArgs e)
    {
    }

    private void label2_Click(object sender, EventArgs e)
    {
    }

    private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
    }

    private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
    }

    private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
    {
    }

    private void label6_Click(object sender, EventArgs e)
    {
    }

    private void lblBooking_Click(object sender, EventArgs e)
    {
    }

    private void label8_Click(object sender, EventArgs e)
    {
    }

    private void lblCheckInDate_Click(object sender, EventArgs e)
    {
    }

    private void panel3_Paint(object sender, PaintEventArgs e)
    {
    }

    private void FormCustomerDashboard_Load_1(object sender, EventArgs e)
    {
    }

    private void lblOrdersRemainingShow_Click(object sender, EventArgs e)
    {
    }

    private void lblFoodOptionShow_Click(object sender, EventArgs e)
    {
    }

    private void nudDuration_ValueChanged(object sender, EventArgs e)
    {
    }

    private void label2_Click_1(object sender, EventArgs e)
    {
    }
}