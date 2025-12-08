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
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
        panel1 = new System.Windows.Forms.Panel();
        pictureBox1 = new System.Windows.Forms.PictureBox();
        btnLogOut = new System.Windows.Forms.Button();
        label10 = new System.Windows.Forms.Label();
        panel2 = new System.Windows.Forms.Panel();
        btnBook = new System.Windows.Forms.Button();
        btnSearch = new System.Windows.Forms.Button();
        label6 = new System.Windows.Forms.Label();
        lblDays = new System.Windows.Forms.Label();
        nudDuration = new System.Windows.Forms.NumericUpDown();
        lblCheckInDate = new System.Windows.Forms.Label();
        dtpCheckIn = new System.Windows.Forms.DateTimePicker();
        lblFoodOption = new System.Windows.Forms.Label();
        cmbFoodOption = new System.Windows.Forms.ComboBox();
        lblRoomType = new System.Windows.Forms.Label();
        cmbRoomTypes = new System.Windows.Forms.ComboBox();
        cmbHotels = new System.Windows.Forms.ComboBox();
        lblHotel = new System.Windows.Forms.Label();
        lblPickRoom = new System.Windows.Forms.Label();
        dgvRooms = new System.Windows.Forms.DataGridView();
        lblBooking = new System.Windows.Forms.Label();
        dgvBookings = new System.Windows.Forms.DataGridView();
        lblBookings = new System.Windows.Forms.Label();
        panel3 = new System.Windows.Forms.Panel();
        panel4 = new System.Windows.Forms.Panel();
        lblQuantity = new System.Windows.Forms.Label();
        nudOrderQuantity = new System.Windows.Forms.NumericUpDown();
        label7 = new System.Windows.Forms.Label();
        txtNewOrder = new System.Windows.Forms.TextBox();
        btnOrderFood = new System.Windows.Forms.Button();
        lblFoodOrders = new System.Windows.Forms.Label();
        dtgFoodOrders = new System.Windows.Forms.DataGridView();
        lblOrdersRemainingShow = new System.Windows.Forms.Label();
        label3 = new System.Windows.Forms.Label();
        lblFoodOptionShow = new System.Windows.Forms.Label();
        label1 = new System.Windows.Forms.Label();
        lblOrderFood = new System.Windows.Forms.Label();
        panel1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
        panel2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudDuration).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvRooms).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvBookings).BeginInit();
        panel3.SuspendLayout();
        panel4.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudOrderQuantity).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dtgFoodOrders).BeginInit();
        SuspendLayout();
        // 
        // panel1
        // 
        panel1.BackColor = System.Drawing.Color.FromArgb(((int)((byte)40)), ((int)((byte)75)), ((int)((byte)99)));
        panel1.Controls.Add(pictureBox1);
        panel1.Controls.Add(btnLogOut);
        panel1.Controls.Add(label10);
        panel1.Dock = System.Windows.Forms.DockStyle.Top;
        panel1.Location = new System.Drawing.Point(0, 0);
        panel1.Name = "panel1";
        panel1.Size = new System.Drawing.Size(1587, 102);
        panel1.TabIndex = 0;
        // 
        // pictureBox1
        // 
        pictureBox1.Image = global::HotelBookingSystem.WinForms.Properties.Resources.userPlaceholder1;
        pictureBox1.Location = new System.Drawing.Point(12, 21);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new System.Drawing.Size(80, 64);
        pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        pictureBox1.TabIndex = 2;
        pictureBox1.TabStop = false;
        // 
        // btnLogOut
        // 
        btnLogOut.BackgroundImage = global::HotelBookingSystem.WinForms.Properties.Resources.exit;
        btnLogOut.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
        btnLogOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnLogOut.ForeColor = System.Drawing.Color.FromArgb(((int)((byte)40)), ((int)((byte)75)), ((int)((byte)99)));
        btnLogOut.Location = new System.Drawing.Point(1533, 33);
        btnLogOut.Name = "btnLogOut";
        btnLogOut.Size = new System.Drawing.Size(30, 35);
        btnLogOut.TabIndex = 1;
        btnLogOut.UseVisualStyleBackColor = true;
        // 
        // label10
        // 
        label10.AutoSize = true;
        label10.Font = new System.Drawing.Font("Yu Gothic UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label10.ForeColor = System.Drawing.Color.White;
        label10.Location = new System.Drawing.Point(689, 38);
        label10.Name = "label10";
        label10.Size = new System.Drawing.Size(209, 30);
        label10.TabIndex = 0;
        label10.Text = "Customer Dashboard";
        // 
        // panel2
        // 
        panel2.BackColor = System.Drawing.Color.FromArgb(((int)((byte)53)), ((int)((byte)53)), ((int)((byte)53)));
        panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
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
        panel2.Dock = System.Windows.Forms.DockStyle.Left;
        panel2.ForeColor = System.Drawing.SystemColors.Control;
        panel2.Location = new System.Drawing.Point(0, 102);
        panel2.Name = "panel2";
        panel2.Size = new System.Drawing.Size(686, 738);
        panel2.TabIndex = 1;
        panel2.Paint += panel2_Paint;
        // 
        // btnBook
        // 
        btnBook.BackColor = System.Drawing.Color.FromArgb(((int)((byte)60)), ((int)((byte)110)), ((int)((byte)113)));
        btnBook.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
        btnBook.Location = new System.Drawing.Point(462, 617);
        btnBook.Name = "btnBook";
        btnBook.Size = new System.Drawing.Size(112, 28);
        btnBook.TabIndex = 20;
        btnBook.Text = "Book now";
        btnBook.UseVisualStyleBackColor = false;
        // 
        // btnSearch
        // 
        btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)((byte)60)), ((int)((byte)110)), ((int)((byte)113)));
        btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
        btnSearch.ForeColor = System.Drawing.Color.White;
        btnSearch.Location = new System.Drawing.Point(11, 513);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new System.Drawing.Size(190, 36);
        btnSearch.TabIndex = 8;
        btnSearch.Text = "Find available rooms";
        btnSearch.UseVisualStyleBackColor = false;
        // 
        // label6
        // 
        label6.AutoSize = true;
        label6.Location = new System.Drawing.Point(66, 437);
        label6.Name = "label6";
        label6.Size = new System.Drawing.Size(53, 15);
        label6.TabIndex = 18;
        label6.Text = "Duration";
        label6.Click += label6_Click;
        // 
        // lblDays
        // 
        lblDays.AutoSize = true;
        lblDays.Location = new System.Drawing.Point(96, 473);
        lblDays.Name = "lblDays";
        lblDays.Size = new System.Drawing.Size(32, 15);
        lblDays.TabIndex = 19;
        lblDays.Text = "Days";
        // 
        // nudDuration
        // 
        nudDuration.BorderStyle = System.Windows.Forms.BorderStyle.None;
        nudDuration.Location = new System.Drawing.Point(29, 469);
        nudDuration.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
        nudDuration.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudDuration.Name = "nudDuration";
        nudDuration.Size = new System.Drawing.Size(53, 19);
        nudDuration.TabIndex = 11;
        nudDuration.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // lblCheckInDate
        // 
        lblCheckInDate.AutoSize = true;
        lblCheckInDate.Location = new System.Drawing.Point(38, 373);
        lblCheckInDate.Name = "lblCheckInDate";
        lblCheckInDate.Size = new System.Drawing.Size(81, 15);
        lblCheckInDate.TabIndex = 12;
        lblCheckInDate.Text = "Check-in date";
        lblCheckInDate.Click += lblCheckInDate_Click;
        // 
        // dtpCheckIn
        // 
        dtpCheckIn.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
        dtpCheckIn.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        dtpCheckIn.Location = new System.Drawing.Point(12, 400);
        dtpCheckIn.Name = "dtpCheckIn";
        dtpCheckIn.Size = new System.Drawing.Size(135, 23);
        dtpCheckIn.TabIndex = 5;
        dtpCheckIn.Value = new System.DateTime(2025, 11, 27, 23, 57, 50, 0);
        dtpCheckIn.ValueChanged += dateTimePicker1_ValueChanged;
        // 
        // lblFoodOption
        // 
        lblFoodOption.AutoSize = true;
        lblFoodOption.Location = new System.Drawing.Point(271, 595);
        lblFoodOption.Name = "lblFoodOption";
        lblFoodOption.Size = new System.Drawing.Size(104, 15);
        lblFoodOption.TabIndex = 17;
        lblFoodOption.Text = "Pick a food option";
        // 
        // cmbFoodOption
        // 
        cmbFoodOption.FormattingEnabled = true;
        cmbFoodOption.Location = new System.Drawing.Point(228, 622);
        cmbFoodOption.Name = "cmbFoodOption";
        cmbFoodOption.Size = new System.Drawing.Size(189, 23);
        cmbFoodOption.TabIndex = 2;
        // 
        // lblRoomType
        // 
        lblRoomType.AutoSize = true;
        lblRoomType.Location = new System.Drawing.Point(29, 265);
        lblRoomType.Name = "lblRoomType";
        lblRoomType.Size = new System.Drawing.Size(96, 15);
        lblRoomType.TabIndex = 16;
        lblRoomType.Text = "Pick a room type";
        // 
        // cmbRoomTypes
        // 
        cmbRoomTypes.FormattingEnabled = true;
        cmbRoomTypes.Location = new System.Drawing.Point(12, 292);
        cmbRoomTypes.Name = "cmbRoomTypes";
        cmbRoomTypes.Size = new System.Drawing.Size(135, 23);
        cmbRoomTypes.TabIndex = 6;
        // 
        // cmbHotels
        // 
        cmbHotels.FormattingEnabled = true;
        cmbHotels.Location = new System.Drawing.Point(12, 189);
        cmbHotels.Name = "cmbHotels";
        cmbHotels.Size = new System.Drawing.Size(135, 23);
        cmbHotels.TabIndex = 2;
        cmbHotels.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
        // 
        // lblHotel
        // 
        lblHotel.AutoSize = true;
        lblHotel.Location = new System.Drawing.Point(29, 159);
        lblHotel.Name = "lblHotel";
        lblHotel.Size = new System.Drawing.Size(79, 15);
        lblHotel.TabIndex = 15;
        lblHotel.Text = "Select a Hotel";
        // 
        // lblPickRoom
        // 
        lblPickRoom.AutoSize = true;
        lblPickRoom.Location = new System.Drawing.Point(429, 129);
        lblPickRoom.Name = "lblPickRoom";
        lblPickRoom.Size = new System.Drawing.Size(70, 15);
        lblPickRoom.TabIndex = 14;
        lblPickRoom.Text = "Pick a room";
        // 
        // dgvRooms
        // 
        dgvRooms.AllowUserToAddRows = false;
        dgvRooms.AllowUserToDeleteRows = false;
        dgvRooms.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
        dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
        dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        dgvRooms.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = System.Drawing.Color.Black;
        dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.Control;
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        dgvRooms.DefaultCellStyle = dataGridViewCellStyle2;
        dgvRooms.GridColor = System.Drawing.Color.White;
        dgvRooms.Location = new System.Drawing.Point(228, 159);
        dgvRooms.MultiSelect = false;
        dgvRooms.Name = "dgvRooms";
        dgvRooms.ReadOnly = true;
        dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
        dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
        dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        dgvRooms.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
        dgvRooms.Size = new System.Drawing.Size(444, 390);
        dgvRooms.TabIndex = 9;
        dgvRooms.CellContentClick += dataGridView1_CellContentClick;
        // 
        // lblBooking
        // 
        lblBooking.AutoSize = true;
        lblBooking.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        lblBooking.Location = new System.Drawing.Point(296, 49);
        lblBooking.Name = "lblBooking";
        lblBooking.Size = new System.Drawing.Size(79, 21);
        lblBooking.TabIndex = 13;
        lblBooking.Text = "Book now";
        lblBooking.Click += lblBooking_Click;
        // 
        // dgvBookings
        // 
        dgvBookings.AllowUserToAddRows = false;
        dgvBookings.AllowUserToDeleteRows = false;
        dgvBookings.BackgroundColor = System.Drawing.Color.Gray;
        dgvBookings.BorderStyle = System.Windows.Forms.BorderStyle.None;
        dgvBookings.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
        dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
        dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        dgvBookings.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
        dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
        dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
        dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        dgvBookings.DefaultCellStyle = dataGridViewCellStyle5;
        dgvBookings.GridColor = System.Drawing.SystemColors.Menu;
        dgvBookings.Location = new System.Drawing.Point(18, 73);
        dgvBookings.MultiSelect = false;
        dgvBookings.Name = "dgvBookings";
        dgvBookings.ReadOnly = true;
        dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
        dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
        dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        dgvBookings.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
        dgvBookings.Size = new System.Drawing.Size(865, 171);
        dgvBookings.TabIndex = 2;
        // 
        // lblBookings
        // 
        lblBookings.AutoSize = true;
        lblBookings.ForeColor = System.Drawing.Color.White;
        lblBookings.Location = new System.Drawing.Point(474, 33);
        lblBookings.Name = "lblBookings";
        lblBookings.Size = new System.Drawing.Size(73, 15);
        lblBookings.TabIndex = 3;
        lblBookings.Text = "MyBookings";
        // 
        // panel3
        // 
        panel3.BackColor = System.Drawing.Color.FromArgb(((int)((byte)53)), ((int)((byte)53)), ((int)((byte)53)));
        panel3.Controls.Add(lblBookings);
        panel3.Controls.Add(dgvBookings);
        panel3.Location = new System.Drawing.Point(692, 102);
        panel3.Name = "panel3";
        panel3.Size = new System.Drawing.Size(895, 269);
        panel3.TabIndex = 4;
        panel3.Paint += panel3_Paint;
        // 
        // panel4
        // 
        panel4.BackColor = System.Drawing.Color.FromArgb(((int)((byte)53)), ((int)((byte)53)), ((int)((byte)53)));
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
        panel4.Location = new System.Drawing.Point(692, 377);
        panel4.Name = "panel4";
        panel4.Size = new System.Drawing.Size(895, 463);
        panel4.TabIndex = 5;
        // 
        // lblQuantity
        // 
        lblQuantity.AutoSize = true;
        lblQuantity.ForeColor = System.Drawing.Color.White;
        lblQuantity.Location = new System.Drawing.Point(230, 367);
        lblQuantity.Name = "lblQuantity";
        lblQuantity.Size = new System.Drawing.Size(53, 15);
        lblQuantity.TabIndex = 11;
        lblQuantity.Text = "Quantity";
        lblQuantity.Click += label8_Click;
        // 
        // nudOrderQuantity
        // 
        nudOrderQuantity.Location = new System.Drawing.Point(302, 365);
        nudOrderQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudOrderQuantity.Name = "nudOrderQuantity";
        nudOrderQuantity.Size = new System.Drawing.Size(66, 23);
        nudOrderQuantity.TabIndex = 10;
        nudOrderQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // label7
        // 
        label7.AutoSize = true;
        label7.ForeColor = System.Drawing.Color.White;
        label7.Location = new System.Drawing.Point(169, 324);
        label7.Name = "label7";
        label7.Size = new System.Drawing.Size(114, 15);
        label7.TabIndex = 9;
        label7.Text = "Write you new order";
        // 
        // txtNewOrder
        // 
        txtNewOrder.Location = new System.Drawing.Point(302, 321);
        txtNewOrder.MaxLength = 150;
        txtNewOrder.Multiline = true;
        txtNewOrder.Name = "txtNewOrder";
        txtNewOrder.Size = new System.Drawing.Size(220, 26);
        txtNewOrder.TabIndex = 8;
        // 
        // btnOrderFood
        // 
        btnOrderFood.BackColor = System.Drawing.Color.FromArgb(((int)((byte)60)), ((int)((byte)110)), ((int)((byte)113)));
        btnOrderFood.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
        btnOrderFood.ForeColor = System.Drawing.Color.White;
        btnOrderFood.Location = new System.Drawing.Point(356, 420);
        btnOrderFood.Name = "btnOrderFood";
        btnOrderFood.Size = new System.Drawing.Size(97, 31);
        btnOrderFood.TabIndex = 7;
        btnOrderFood.Text = "Order now";
        btnOrderFood.UseVisualStyleBackColor = false;
        // 
        // lblFoodOrders
        // 
        lblFoodOrders.AutoSize = true;
        lblFoodOrders.ForeColor = System.Drawing.Color.White;
        lblFoodOrders.Location = new System.Drawing.Point(465, 60);
        lblFoodOrders.Name = "lblFoodOrders";
        lblFoodOrders.Size = new System.Drawing.Size(69, 15);
        lblFoodOrders.TabIndex = 6;
        lblFoodOrders.Text = "Your Orders";
        // 
        // dtgFoodOrders
        // 
        dtgFoodOrders.AllowUserToAddRows = false;
        dtgFoodOrders.AllowUserToDeleteRows = false;
        dtgFoodOrders.BorderStyle = System.Windows.Forms.BorderStyle.None;
        dtgFoodOrders.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
        dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
        dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        dtgFoodOrders.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
        dtgFoodOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
        dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
        dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        dtgFoodOrders.DefaultCellStyle = dataGridViewCellStyle8;
        dtgFoodOrders.Location = new System.Drawing.Point(302, 88);
        dtgFoodOrders.Name = "dtgFoodOrders";
        dtgFoodOrders.ReadOnly = true;
        dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
        dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
        dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        dtgFoodOrders.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
        dtgFoodOrders.Size = new System.Drawing.Size(569, 126);
        dtgFoodOrders.TabIndex = 5;
        // 
        // lblOrdersRemainingShow
        // 
        lblOrdersRemainingShow.AutoSize = true;
        lblOrdersRemainingShow.ForeColor = System.Drawing.Color.White;
        lblOrdersRemainingShow.Location = new System.Drawing.Point(155, 131);
        lblOrdersRemainingShow.Name = "lblOrdersRemainingShow";
        lblOrdersRemainingShow.Size = new System.Drawing.Size(28, 15);
        lblOrdersRemainingShow.TabIndex = 4;
        lblOrdersRemainingShow.Text = "Test";
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.ForeColor = System.Drawing.Color.White;
        label3.Location = new System.Drawing.Point(52, 131);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(99, 15);
        label3.TabIndex = 3;
        label3.Text = "Orders remaining";
        // 
        // lblFoodOptionShow
        // 
        lblFoodOptionShow.AutoSize = true;
        lblFoodOptionShow.ForeColor = System.Drawing.Color.White;
        lblFoodOptionShow.Location = new System.Drawing.Point(155, 88);
        lblFoodOptionShow.Name = "lblFoodOptionShow";
        lblFoodOptionShow.Size = new System.Drawing.Size(28, 15);
        lblFoodOptionShow.TabIndex = 2;
        lblFoodOptionShow.Text = "Test";
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.ForeColor = System.Drawing.Color.White;
        label1.Location = new System.Drawing.Point(52, 88);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(97, 15);
        label1.TabIndex = 1;
        label1.Text = "Your food option";
        // 
        // lblOrderFood
        // 
        lblOrderFood.AutoSize = true;
        lblOrderFood.ForeColor = System.Drawing.Color.White;
        lblOrderFood.Location = new System.Drawing.Point(333, 26);
        lblOrderFood.Name = "lblOrderFood";
        lblOrderFood.Size = new System.Drawing.Size(65, 15);
        lblOrderFood.TabIndex = 0;
        lblOrderFood.Text = "Order food";
        // 
        // FormCustomerDashboard
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(((int)((byte)40)), ((int)((byte)75)), ((int)((byte)99)));
        ClientSize = new System.Drawing.Size(1587, 840);
        Controls.Add(panel4);
        Controls.Add(panel2);
        Controls.Add(panel1);
        Controls.Add(panel3);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
        Location = new System.Drawing.Point(15, 15);
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Load += FormCustomerDashboard_Load_1;
        panel1.ResumeLayout(false);
        panel1.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
        panel2.ResumeLayout(false);
        panel2.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudDuration).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvRooms).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvBookings).EndInit();
        panel3.ResumeLayout(false);
        panel3.PerformLayout();
        panel4.ResumeLayout(false);
        panel4.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudOrderQuantity).EndInit();
        ((System.ComponentModel.ISupportInitialize)dtgFoodOrders).EndInit();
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
    private System.Windows.Forms.NumericUpDown nudDuration;
    private System.Windows.Forms.Label lblCheckInDate;
    private Label lblFoodOption;
    private System.Windows.Forms.Label lblRoomType;
    private System.Windows.Forms.Label lblHotel;
    private System.Windows.Forms.Label lblPickRoom;
    private System.Windows.Forms.Label lblBooking;
    private Label label6;
    private Label lblDays;
    private System.Windows.Forms.Label label10;
    private System.Windows.Forms.Label lblBookings;
    private System.Windows.Forms.Panel panel3;
    private System.Windows.Forms.Panel panel4;
    private Label lblOrderFood;
    private Label label1;
    private Label lblFoodOptionShow;
    private Label label3;
    private Label lblOrdersRemainingShow;
    private System.Windows.Forms.DataGridView dtgFoodOrders;
    private Label lblFoodOrders;
    private TextBox txtNewOrder;
    private Button btnOrderFood;
    private System.Windows.Forms.Button btnLogOut;
    private Label label7;
    private NumericUpDown nudOrderQuantity;
    private Label lblQuantity;
    private Button btnBook;
    private System.Windows.Forms.PictureBox pictureBox1;
}