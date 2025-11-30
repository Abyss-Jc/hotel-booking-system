using System.ComponentModel;
using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.Application.Interfaces;
using HotelBookingSystem.WinForms.Presenters;
using HotelBookingSystem.WinForms.Views;

namespace HotelBookingSystem.WinForms.Forms;

public partial class FormCustomerDashboard : Form, ICustomerDashboardView
{

    private CustomerDashboardPresenter? _presenter;

    private readonly int currentUserId;


    private readonly BindingSource _bsHotels = new();
    private readonly BindingSource _bsRoomTypes = new();
    private readonly BindingSource _bsFoodOptions = new();
    private readonly BindingSource _bsRooms = new();
    private readonly BindingSource _bsBookings = new();
    private readonly BindingSource _bsFoodOrders = new();



    public FormCustomerDashboard()
    {

        InitializeComponent();
        
        
        
        
        
        
        SetupDataBindings();
        SetupEventHandlers();

    }


    public async Task SetPresenter(CustomerDashboardPresenter presenter)
    {
        _presenter = presenter;
        if (_presenter != null)
        {
            await _presenter.InitializeAsync();
        }
    }

    private void SetupDataBindings()
    {
        // Inicializar BindingSources con listas vacías del tipo correcto
        _bsHotels.DataSource = new List<HotelDto>();
        _bsRoomTypes.DataSource = new List<RoomTypeDto>();
        _bsFoodOptions.DataSource = new List<FoodOptionDto>();
        _bsRooms.DataSource = new List<RoomDto>();
        _bsBookings.DataSource = new List<BookingDto>();
        _bsFoodOrders.DataSource = new List<FoodOrderDto>();

        // ComboBoxes usando BindingSource
        cmbHotels.DataSource = _bsHotels;
        cmbHotels.DisplayMember = nameof(HotelDto.Name);
        cmbHotels.ValueMember = nameof(HotelDto.HotelId);

        cmbRoomTypes.DataSource = _bsRoomTypes;
        cmbRoomTypes.DisplayMember = nameof(RoomTypeDto.TypeName);
        cmbRoomTypes.ValueMember = nameof(RoomTypeDto.RoomTypeId);

        cmbFoodOption.DataSource = _bsFoodOptions;
        cmbFoodOption.DisplayMember = nameof(FoodOptionDto.OptionName);
        cmbFoodOption.ValueMember = nameof(FoodOptionDto.FoodOptionId);

        // DataGridViews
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
        btnLogOut.Click += (s, e) => LogoutClick?.Invoke(this, EventArgs.Empty);

        // Selection changes
        dgvBookings.SelectionChanged += (s, e) => SelectedBookingChanged?.Invoke(this, EventArgs.Empty);

        // Set default date
        dtpCheckIn.Value = DateTime.Now.AddDays(1);
        dtpCheckIn.MinDate = DateTime.Now;
    }

    // === Interface Implementation ===


    public int? SelectedHotelId => cmbHotels.SelectedValue as int?;

    public int? SelectedRoomTypeId => cmbRoomTypes.SelectedValue as int?;

    public int? SelectedFoodOptionId => cmbFoodOption.SelectedValue as int?;

    public DateTimeOffset CheckInDate => dtpCheckIn.Value;

    public int DurationHours => (int)nudDuration.Value * 24; // Convertir días a horas

    public RoomDto? SelectedRoom => _bsRooms.Current as RoomDto;

    public BookingDto? SelectedBooking => _bsBookings.Current as BookingDto;

    public string NewOrderItemName => txtNewOrder.Text;

    public int NewOrderItemQuantity => (int)nudOrderQuantity.Value;

    public void LoadHotels(List<HotelDto> hotels)
    {
        // Insertamos opción vacía al inicio de la lista para no mezclar Items con DataSource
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
        lblOrdersRemainingShow.Text = remaining.ToString();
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

    // === Form Load ===

    private async void FormCustomerDashboard_Load(object sender, EventArgs e)
    {
        if (_presenter != null)
        {
            await _presenter.InitializeAsync();
        }
    }

    // Limpieza de event handlers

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
        throw new System.NotImplementedException();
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
}