using System.ComponentModel;

namespace HotelBookingSystem.WinForms.Forms;

partial class FormCustomerDashboard
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        panel1 = new Panel();
        btnLogOut = new Button();
        label10 = new Label();
        panel2 = new Panel();
        btnBook = new Button();
        btnSearch = new Button();
        label6 = new Label();
        lblDays = new Label();
        nudDuration = new NumericUpDown();
        lblCheckInDate = new Label();
        dtpCheckIn = new DateTimePicker();
        lblFoodOption = new Label();
        cmbFoodOption = new ComboBox();
        lblRoomType = new Label();
        cmbRoomTypes = new ComboBox();
        cmbHotels = new ComboBox();
        lblHotel = new Label();
        lblPickRoom = new Label();
        dgvRooms = new DataGridView();
        HotelName = new DataGridViewTextBoxColumn();
        RoomNumber = new DataGridViewTextBoxColumn();
        FloorNumber = new DataGridViewTextBoxColumn();
        BasePrice = new DataGridViewTextBoxColumn();
        Assets = new DataGridViewTextBoxColumn();
        lblBooking = new Label();
        dgvBookings = new DataGridView();
        BookingCode = new DataGridViewTextBoxColumn();
        BookingHotelName = new DataGridViewTextBoxColumn();
        BookingFloor = new DataGridViewTextBoxColumn();
        BookingRoomNumber = new DataGridViewTextBoxColumn();
        BookingFoodOption = new DataGridViewTextBoxColumn();
        BookingCheckInDate = new DataGridViewTextBoxColumn();
        BookingCheckOutDate = new DataGridViewTextBoxColumn();
        lblBookings = new Label();
        panel3 = new Panel();
        panel4 = new Panel();
        lblQuantity = new Label();
        nudOrderQuantity = new NumericUpDown();
        label7 = new Label();
        txtNewOrder = new TextBox();
        btnOrderFood = new Button();
        lblFoodOrders = new Label();
        dtgFoodOrders = new DataGridView();
        ItemName = new DataGridViewTextBoxColumn();
        Quantity = new DataGridViewTextBoxColumn();
        lblOrdersRemainingShow = new Label();
        label3 = new Label();
        lblFoodOptionShow = new Label();
        label1 = new Label();
        lblOrderFood = new Label();
        pictureBox1 = new PictureBox();
        panel1.SuspendLayout();
        panel2.SuspendLayout();
        ((ISupportInitialize)nudDuration).BeginInit();
        ((ISupportInitialize)dgvRooms).BeginInit();
        ((ISupportInitialize)dgvBookings).BeginInit();
        panel3.SuspendLayout();
        panel4.SuspendLayout();
        ((ISupportInitialize)nudOrderQuantity).BeginInit();
        ((ISupportInitialize)dtgFoodOrders).BeginInit();
        ((ISupportInitialize)pictureBox1).BeginInit();
        SuspendLayout();
        // 
        // panel1
        // 
        panel1.BackColor = Color.FromArgb(40, 75, 99);
        panel1.Controls.Add(pictureBox1);
        panel1.Controls.Add(btnLogOut);
        panel1.Controls.Add(label10);
        panel1.Dock = DockStyle.Top;
        panel1.Location = new Point(0, 0);
        panel1.Name = "panel1";
        panel1.Size = new Size(1587, 102);
        panel1.TabIndex = 0;
        // 
        // btnLogOut
        // 
        btnLogOut.BackgroundImage = Properties.Resources.exit;
        btnLogOut.BackgroundImageLayout = ImageLayout.Zoom;
        btnLogOut.FlatStyle = FlatStyle.Flat;
        btnLogOut.ForeColor = Color.FromArgb(40, 75, 99);
        btnLogOut.Location = new Point(1533, 27);
        btnLogOut.Name = "btnLogOut";
        btnLogOut.Size = new Size(30, 35);
        btnLogOut.TabIndex = 1;
        btnLogOut.UseVisualStyleBackColor = true;
        // 
        // label10
        // 
        label10.AutoSize = true;
        label10.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        label10.ForeColor = Color.White;
        label10.Location = new Point(699, 37);
        label10.Name = "label10";
        label10.Size = new Size(190, 25);
        label10.TabIndex = 0;
        label10.Text = "Customer Dashboard";
        // 
        // panel2
        // 
        panel2.BackColor = Color.FromArgb(53, 53, 53);
        panel2.BorderStyle = BorderStyle.FixedSingle;
        panel2.Controls.Add(btnBook);
        panel2.Controls.Add(btnSearch);
        panel2.Controls.Add(label6);
        panel2.Controls.Add(lblDays);
        panel2.Controls.Add(nudDuration);
        panel2.Controls.Add(lblCheckInDate);
        panel2.Controls.Add(dtpCheckIn);
        panel2.Controls.Add(lblFoodOption);
        panel2.Controls.Add(cmbFoodOption);
        panel2.Controls.Add(lblRoomType);
        panel2.Controls.Add(cmbRoomTypes);
        panel2.Controls.Add(cmbHotels);
        panel2.Controls.Add(lblHotel);
        panel2.Controls.Add(lblPickRoom);
        panel2.Controls.Add(dgvRooms);
        panel2.Controls.Add(lblBooking);
        panel2.Dock = DockStyle.Left;
        panel2.ForeColor = SystemColors.Control;
        panel2.Location = new Point(0, 102);
        panel2.Name = "panel2";
        panel2.Size = new Size(847, 738);
        panel2.TabIndex = 1;
        panel2.Paint += panel2_Paint;
        // 
        // btnBook
        // 
        btnBook.BackColor = Color.FromArgb(60, 110, 113);
        btnBook.FlatStyle = FlatStyle.Popup;
        btnBook.Location = new Point(462, 617);
        btnBook.Name = "btnBook";
        btnBook.Size = new Size(112, 28);
        btnBook.TabIndex = 20;
        btnBook.Text = "Book now";
        btnBook.UseVisualStyleBackColor = false;
        // 
        // btnSearch
        // 
        btnSearch.BackColor = Color.FromArgb(60, 110, 113);
        btnSearch.FlatStyle = FlatStyle.Popup;
        btnSearch.ForeColor = Color.White;
        btnSearch.Location = new Point(11, 513);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(190, 36);
        btnSearch.TabIndex = 8;
        btnSearch.Text = "Find available rooms";
        btnSearch.UseVisualStyleBackColor = false;
        // 
        // label6
        // 
        label6.AutoSize = true;
        label6.Location = new Point(66, 437);
        label6.Name = "label6";
        label6.Size = new Size(53, 15);
        label6.TabIndex = 18;
        label6.Text = "Duration";
        label6.Click += label6_Click;
        // 
        // lblDays
        // 
        lblDays.AutoSize = true;
        lblDays.Location = new Point(96, 473);
        lblDays.Name = "lblDays";
        lblDays.Size = new Size(32, 15);
        lblDays.TabIndex = 19;
        lblDays.Text = "Days";
        // 
        // nudDuration
        // 
        nudDuration.BorderStyle = BorderStyle.None;
        nudDuration.Location = new Point(29, 469);
        nudDuration.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
        nudDuration.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudDuration.Name = "nudDuration";
        nudDuration.Size = new Size(53, 19);
        nudDuration.TabIndex = 11;
        nudDuration.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // lblCheckInDate
        // 
        lblCheckInDate.AutoSize = true;
        lblCheckInDate.Location = new Point(66, 373);
        lblCheckInDate.Name = "lblCheckInDate";
        lblCheckInDate.Size = new Size(81, 15);
        lblCheckInDate.TabIndex = 12;
        lblCheckInDate.Text = "Check-in date";
        lblCheckInDate.Click += lblCheckInDate_Click;
        // 
        // dtpCheckIn
        // 
        dtpCheckIn.AccessibleRole = AccessibleRole.None;
        dtpCheckIn.Anchor = AnchorStyles.Top;
        dtpCheckIn.Format = DateTimePickerFormat.Short;
        dtpCheckIn.Location = new Point(12, 400);
        dtpCheckIn.Name = "dtpCheckIn";
        dtpCheckIn.Size = new Size(190, 23);
        dtpCheckIn.TabIndex = 5;
        dtpCheckIn.Value = new DateTime(2025, 11, 27, 23, 57, 50, 0);
        dtpCheckIn.ValueChanged += dateTimePicker1_ValueChanged;
        // 
        // lblFoodOption
        // 
        lblFoodOption.AutoSize = true;
        lblFoodOption.Location = new Point(271, 595);
        lblFoodOption.Name = "lblFoodOption";
        lblFoodOption.Size = new Size(104, 15);
        lblFoodOption.TabIndex = 17;
        lblFoodOption.Text = "Pick a food option";
        // 
        // cmbFoodOption
        // 
        cmbFoodOption.FormattingEnabled = true;
        cmbFoodOption.Location = new Point(228, 622);
        cmbFoodOption.Name = "cmbFoodOption";
        cmbFoodOption.Size = new Size(189, 23);
        cmbFoodOption.TabIndex = 2;
        // 
        // lblRoomType
        // 
        lblRoomType.AutoSize = true;
        lblRoomType.Location = new Point(51, 263);
        lblRoomType.Name = "lblRoomType";
        lblRoomType.Size = new Size(96, 15);
        lblRoomType.TabIndex = 16;
        lblRoomType.Text = "Pick a room type";
        // 
        // cmbRoomTypes
        // 
        cmbRoomTypes.FormattingEnabled = true;
        cmbRoomTypes.Location = new Point(12, 292);
        cmbRoomTypes.Name = "cmbRoomTypes";
        cmbRoomTypes.Size = new Size(190, 23);
        cmbRoomTypes.TabIndex = 6;
        // 
        // cmbHotels
        // 
        cmbHotels.FormattingEnabled = true;
        cmbHotels.Location = new Point(12, 189);
        cmbHotels.Name = "cmbHotels";
        cmbHotels.Size = new Size(190, 23);
        cmbHotels.TabIndex = 2;
        cmbHotels.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
        // 
        // lblHotel
        // 
        lblHotel.AutoSize = true;
        lblHotel.Location = new Point(68, 159);
        lblHotel.Name = "lblHotel";
        lblHotel.Size = new Size(79, 15);
        lblHotel.TabIndex = 15;
        lblHotel.Text = "Select a Hotel";
        // 
        // lblPickRoom
        // 
        lblPickRoom.AutoSize = true;
        lblPickRoom.Location = new Point(504, 127);
        lblPickRoom.Name = "lblPickRoom";
        lblPickRoom.Size = new Size(70, 15);
        lblPickRoom.TabIndex = 14;
        lblPickRoom.Text = "Pick a room";
        // 
        // dgvRooms
        // 
        dgvRooms.AllowUserToAddRows = false;
        dgvRooms.AllowUserToDeleteRows = false;
        dgvRooms.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvRooms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvRooms.Columns.AddRange(new DataGridViewColumn[] { HotelName, RoomNumber, FloorNumber, BasePrice, Assets });
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = SystemColors.Window;
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle1.ForeColor = SystemColors.Control;
        dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
        dgvRooms.DefaultCellStyle = dataGridViewCellStyle1;
        dgvRooms.Location = new Point(228, 159);
        dgvRooms.MultiSelect = false;
        dgvRooms.Name = "dgvRooms";
        dgvRooms.ReadOnly = true;
        dgvRooms.Size = new Size(603, 390);
        dgvRooms.TabIndex = 9;
        dgvRooms.CellContentClick += dataGridView1_CellContentClick;
        // 
        // HotelName
        // 
        HotelName.Frozen = true;
        HotelName.HeaderText = "Hotel";
        HotelName.Name = "HotelName";
        HotelName.ReadOnly = true;
        HotelName.Width = 150;
        // 
        // RoomNumber
        // 
        RoomNumber.HeaderText = "Room";
        RoomNumber.Name = "RoomNumber";
        RoomNumber.ReadOnly = true;
        RoomNumber.Width = 70;
        // 
        // FloorNumber
        // 
        FloorNumber.HeaderText = "Floor";
        FloorNumber.Name = "FloorNumber";
        FloorNumber.ReadOnly = true;
        FloorNumber.Width = 70;
        // 
        // BasePrice
        // 
        BasePrice.HeaderText = "Price";
        BasePrice.Name = "BasePrice";
        BasePrice.ReadOnly = true;
        BasePrice.Width = 80;
        // 
        // Assets
        // 
        Assets.HeaderText = "Assets";
        Assets.Name = "Assets";
        Assets.ReadOnly = true;
        Assets.Width = 190;
        // 
        // lblBooking
        // 
        lblBooking.AutoSize = true;
        lblBooking.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblBooking.Location = new Point(424, 34);
        lblBooking.Name = "lblBooking";
        lblBooking.Size = new Size(79, 21);
        lblBooking.TabIndex = 13;
        lblBooking.Text = "Book now";
        lblBooking.Click += lblBooking_Click;
        // 
        // dgvBookings
        // 
        dgvBookings.AllowUserToAddRows = false;
        dgvBookings.AllowUserToDeleteRows = false;
        dgvBookings.BackgroundColor = Color.Gray;
        dgvBookings.BorderStyle = BorderStyle.None;
        dgvBookings.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvBookings.Columns.AddRange(new DataGridViewColumn[] { BookingCode, BookingHotelName, BookingFloor, BookingRoomNumber, BookingFoodOption, BookingCheckInDate, BookingCheckOutDate });
        dgvBookings.GridColor = SystemColors.Menu;
        dgvBookings.Location = new Point(18, 73);
        dgvBookings.MultiSelect = false;
        dgvBookings.Name = "dgvBookings";
        dgvBookings.ReadOnly = true;
        dgvBookings.Size = new Size(692, 140);
        dgvBookings.TabIndex = 2;
        // 
        // BookingCode
        // 
        BookingCode.HeaderText = "Code";
        BookingCode.Name = "BookingCode";
        BookingCode.ReadOnly = true;
        // 
        // BookingHotelName
        // 
        BookingHotelName.HeaderText = "Hotel";
        BookingHotelName.Name = "BookingHotelName";
        BookingHotelName.ReadOnly = true;
        // 
        // BookingFloor
        // 
        BookingFloor.HeaderText = "Floor";
        BookingFloor.Name = "BookingFloor";
        BookingFloor.ReadOnly = true;
        BookingFloor.Width = 50;
        // 
        // BookingRoomNumber
        // 
        BookingRoomNumber.HeaderText = "Room";
        BookingRoomNumber.Name = "BookingRoomNumber";
        BookingRoomNumber.ReadOnly = true;
        // 
        // BookingFoodOption
        // 
        BookingFoodOption.HeaderText = "Food Option";
        BookingFoodOption.Name = "BookingFoodOption";
        BookingFoodOption.ReadOnly = true;
        // 
        // BookingCheckInDate
        // 
        BookingCheckInDate.HeaderText = "Check-in";
        BookingCheckInDate.Name = "BookingCheckInDate";
        BookingCheckInDate.ReadOnly = true;
        // 
        // BookingCheckOutDate
        // 
        BookingCheckOutDate.HeaderText = "Check-out";
        BookingCheckOutDate.Name = "BookingCheckOutDate";
        BookingCheckOutDate.ReadOnly = true;
        // 
        // lblBookings
        // 
        lblBookings.AutoSize = true;
        lblBookings.ForeColor = Color.White;
        lblBookings.Location = new Point(333, 35);
        lblBookings.Name = "lblBookings";
        lblBookings.Size = new Size(73, 15);
        lblBookings.TabIndex = 3;
        lblBookings.Text = "MyBookings";
        // 
        // panel3
        // 
        panel3.BackColor = Color.FromArgb(53, 53, 53);
        panel3.Controls.Add(lblBookings);
        panel3.Controls.Add(dgvBookings);
        panel3.Location = new Point(853, 102);
        panel3.Name = "panel3";
        panel3.Size = new Size(734, 269);
        panel3.TabIndex = 4;
        // 
        // panel4
        // 
        panel4.BackColor = Color.FromArgb(53, 53, 53);
        panel4.Controls.Add(lblQuantity);
        panel4.Controls.Add(nudOrderQuantity);
        panel4.Controls.Add(label7);
        panel4.Controls.Add(txtNewOrder);
        panel4.Controls.Add(btnOrderFood);
        panel4.Controls.Add(lblFoodOrders);
        panel4.Controls.Add(dtgFoodOrders);
        panel4.Controls.Add(lblOrdersRemainingShow);
        panel4.Controls.Add(label3);
        panel4.Controls.Add(lblFoodOptionShow);
        panel4.Controls.Add(label1);
        panel4.Controls.Add(lblOrderFood);
        panel4.Location = new Point(853, 377);
        panel4.Name = "panel4";
        panel4.Size = new Size(734, 463);
        panel4.TabIndex = 5;
        // 
        // lblQuantity
        // 
        lblQuantity.AutoSize = true;
        lblQuantity.ForeColor = Color.White;
        lblQuantity.Location = new Point(230, 367);
        lblQuantity.Name = "lblQuantity";
        lblQuantity.Size = new Size(53, 15);
        lblQuantity.TabIndex = 11;
        lblQuantity.Text = "Quantity";
        lblQuantity.Click += label8_Click;
        // 
        // nudOrderQuantity
        // 
        nudOrderQuantity.Location = new Point(302, 365);
        nudOrderQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudOrderQuantity.Name = "nudOrderQuantity";
        nudOrderQuantity.Size = new Size(66, 23);
        nudOrderQuantity.TabIndex = 10;
        nudOrderQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // label7
        // 
        label7.AutoSize = true;
        label7.ForeColor = Color.White;
        label7.Location = new Point(169, 324);
        label7.Name = "label7";
        label7.Size = new Size(114, 15);
        label7.TabIndex = 9;
        label7.Text = "Write you new order";
        // 
        // txtNewOrder
        // 
        txtNewOrder.Location = new Point(302, 321);
        txtNewOrder.MaxLength = 150;
        txtNewOrder.Multiline = true;
        txtNewOrder.Name = "txtNewOrder";
        txtNewOrder.Size = new Size(220, 26);
        txtNewOrder.TabIndex = 8;
        // 
        // btnOrderFood
        // 
        btnOrderFood.BackColor = Color.FromArgb(60, 110, 113);
        btnOrderFood.FlatStyle = FlatStyle.Popup;
        btnOrderFood.ForeColor = Color.White;
        btnOrderFood.Location = new Point(356, 420);
        btnOrderFood.Name = "btnOrderFood";
        btnOrderFood.Size = new Size(97, 31);
        btnOrderFood.TabIndex = 7;
        btnOrderFood.Text = "Order now";
        btnOrderFood.UseVisualStyleBackColor = false;
        // 
        // lblFoodOrders
        // 
        lblFoodOrders.AutoSize = true;
        lblFoodOrders.ForeColor = Color.White;
        lblFoodOrders.Location = new Point(465, 60);
        lblFoodOrders.Name = "lblFoodOrders";
        lblFoodOrders.Size = new Size(69, 15);
        lblFoodOrders.TabIndex = 6;
        lblFoodOrders.Text = "Your Orders";
        // 
        // dtgFoodOrders
        // 
        dtgFoodOrders.AllowUserToAddRows = false;
        dtgFoodOrders.AllowUserToDeleteRows = false;
        dtgFoodOrders.BorderStyle = BorderStyle.None;
        dtgFoodOrders.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dtgFoodOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dtgFoodOrders.Columns.AddRange(new DataGridViewColumn[] { ItemName, Quantity });
        dtgFoodOrders.Location = new Point(302, 88);
        dtgFoodOrders.Name = "dtgFoodOrders";
        dtgFoodOrders.ReadOnly = true;
        dtgFoodOrders.Size = new Size(393, 126);
        dtgFoodOrders.TabIndex = 5;
        // 
        // ItemName
        // 
        ItemName.HeaderText = "Item";
        ItemName.Name = "ItemName";
        ItemName.ReadOnly = true;
        ItemName.Width = 250;
        // 
        // Quantity
        // 
        Quantity.HeaderText = "Quantity";
        Quantity.Name = "Quantity";
        Quantity.ReadOnly = true;
        // 
        // lblOrdersRemainingShow
        // 
        lblOrdersRemainingShow.AutoSize = true;
        lblOrdersRemainingShow.ForeColor = Color.White;
        lblOrdersRemainingShow.Location = new Point(155, 131);
        lblOrdersRemainingShow.Name = "lblOrdersRemainingShow";
        lblOrdersRemainingShow.Size = new Size(28, 15);
        lblOrdersRemainingShow.TabIndex = 4;
        lblOrdersRemainingShow.Text = "Test";
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.ForeColor = Color.White;
        label3.Location = new Point(52, 131);
        label3.Name = "label3";
        label3.Size = new Size(99, 15);
        label3.TabIndex = 3;
        label3.Text = "Orders remaining";
        // 
        // lblFoodOptionShow
        // 
        lblFoodOptionShow.AutoSize = true;
        lblFoodOptionShow.ForeColor = Color.White;
        lblFoodOptionShow.Location = new Point(155, 88);
        lblFoodOptionShow.Name = "lblFoodOptionShow";
        lblFoodOptionShow.Size = new Size(28, 15);
        lblFoodOptionShow.TabIndex = 2;
        lblFoodOptionShow.Text = "Test";
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.ForeColor = Color.White;
        label1.Location = new Point(52, 88);
        label1.Name = "label1";
        label1.Size = new Size(97, 15);
        label1.TabIndex = 1;
        label1.Text = "Your food option";
        // 
        // lblOrderFood
        // 
        lblOrderFood.AutoSize = true;
        lblOrderFood.ForeColor = Color.White;
        lblOrderFood.Location = new Point(333, 26);
        lblOrderFood.Name = "lblOrderFood";
        lblOrderFood.Size = new Size(65, 15);
        lblOrderFood.TabIndex = 0;
        lblOrderFood.Text = "Order food";
        // 
        // pictureBox1
        // 
        pictureBox1.Image = Properties.Resources.userPlaceholder1;
        pictureBox1.Location = new Point(13, 12);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new Size(80, 64);
        pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBox1.TabIndex = 2;
        pictureBox1.TabStop = false;
        // 
        // FormCustomerDashboard
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(40, 75, 99);
        ClientSize = new Size(1587, 840);
        Controls.Add(panel4);
        Controls.Add(panel2);
        Controls.Add(panel1);
        Controls.Add(panel3);
        FormBorderStyle = FormBorderStyle.None;
        Location = new Point(15, 15);
        Name = "FormCustomerDashboard";
        StartPosition = FormStartPosition.CenterScreen;
        panel1.ResumeLayout(false);
        panel1.PerformLayout();
        panel2.ResumeLayout(false);
        panel2.PerformLayout();
        ((ISupportInitialize)nudDuration).EndInit();
        ((ISupportInitialize)dgvRooms).EndInit();
        ((ISupportInitialize)dgvBookings).EndInit();
        panel3.ResumeLayout(false);
        panel3.PerformLayout();
        panel4.ResumeLayout(false);
        panel4.PerformLayout();
        ((ISupportInitialize)nudOrderQuantity).EndInit();
        ((ISupportInitialize)dtgFoodOrders).EndInit();
        ((ISupportInitialize)pictureBox1).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.DataGridView dgvBookings;

    #endregion

    private System.Windows.Forms.Panel panel1;
    private System.Windows.Forms.Panel panel2;

    private System.Windows.Forms.ComboBox cmbFoodOption;
    private System.Windows.Forms.ComboBox cmbHotels;
  
    private System.Windows.Forms.DateTimePicker dtpCheckIn;
 
    private System.Windows.Forms.ComboBox cmbRoomTypes;
    private System.Windows.Forms.Button btnSearch;
    private System.Windows.Forms.DataGridView dgvRooms;

    private System.Windows.Forms.DataGridViewTextBoxColumn HotelName;
    private System.Windows.Forms.DataGridViewTextBoxColumn RoomNumber;
    private System.Windows.Forms.DataGridViewTextBoxColumn FloorNumber;
    private System.Windows.Forms.DataGridViewTextBoxColumn BasePrice;
    private System.Windows.Forms.DataGridViewTextBoxColumn Assets;
    private System.Windows.Forms.NumericUpDown nudDuration;
    private Label lblCheckInDate;
    private DataGridViewTextBoxColumn BookingCode;
    private DataGridViewTextBoxColumn BookingHotelName;
    private DataGridViewTextBoxColumn BookingFloor;
    private DataGridViewTextBoxColumn BookingRoomNumber;
    private DataGridViewTextBoxColumn BookingFoodOption;
    private DataGridViewTextBoxColumn BookingCheckInDate;
    private DataGridViewTextBoxColumn BookingCheckOutDate;
    private Label lblFoodOption;
    private Label lblRoomType;
    private Label lblHotel;
    private Label lblPickRoom;
    private Label lblBooking;
    private Label label6;
    private Label lblDays;
    private Label label10;
    private Label lblBookings;
    private Panel panel3;
    private Panel panel4;
    private Label lblOrderFood;
    private Label label1;
    private Label lblFoodOptionShow;
    private Label label3;
    private Label lblOrdersRemainingShow;
    private DataGridView dtgFoodOrders;
    private DataGridViewTextBoxColumn ItemName;
    private DataGridViewTextBoxColumn Quantity;
    private Label lblFoodOrders;
    private TextBox txtNewOrder;
    private Button btnOrderFood;
    private Button btnLogOut;
    private Label label7;
    private NumericUpDown nudOrderQuantity;
    private Label lblQuantity;
    private Button btnBook;
    private PictureBox pictureBox1;
}