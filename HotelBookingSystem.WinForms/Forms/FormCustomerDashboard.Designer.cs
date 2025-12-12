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
        DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle15 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle16 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle17 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle18 = new DataGridViewCellStyle();
        panel1 = new Panel();
        lblWelcomeMsg = new Label();
        pictureBox1 = new PictureBox();
        btnLogOut = new Button();
        label10 = new Label();
        panel2 = new Panel();
        panel6 = new Panel();
        dtpCheckIn = new DateTimePicker();
        lblHotel = new Label();
        cmbHotels = new ComboBox();
        btnSearch = new Button();
        lblRoomType = new Label();
        lblDays = new Label();
        label6 = new Label();
        nudDays = new NumericUpDown();
        cmbRoomTypes = new ComboBox();
        lblCheckInDate = new Label();
        btnBook = new Button();
        lblFoodOption = new Label();
        cmbFoodOption = new ComboBox();
        dgvRooms = new DataGridView();
        lblBooking = new Label();
        dgvBookings = new DataGridView();
        lblBookings = new Label();
        panel3 = new Panel();
        btnCancelBooking = new Button();
        panel4 = new Panel();
        panel5 = new Panel();
        label1 = new Label();
        label3 = new Label();
        lblFoodOptionShow = new Label();
        lblOrdersRemainingShow = new Label();
        lblQuantity = new Label();
        nudOrderQuantity = new NumericUpDown();
        label7 = new Label();
        txtNewOrder = new TextBox();
        btnOrderFood = new Button();
        lblFoodOrders = new Label();
        dtgFoodOrders = new DataGridView();
        lblOrderFood = new Label();
        nudHours = new NumericUpDown();
        label2 = new Label();
        panel1.SuspendLayout();
        ((ISupportInitialize)pictureBox1).BeginInit();
        panel2.SuspendLayout();
        panel6.SuspendLayout();
        ((ISupportInitialize)nudDays).BeginInit();
        ((ISupportInitialize)dgvRooms).BeginInit();
        ((ISupportInitialize)dgvBookings).BeginInit();
        panel3.SuspendLayout();
        panel4.SuspendLayout();
        panel5.SuspendLayout();
        ((ISupportInitialize)nudOrderQuantity).BeginInit();
        ((ISupportInitialize)dtgFoodOrders).BeginInit();
        ((ISupportInitialize)nudHours).BeginInit();
        SuspendLayout();
        // 
        // panel1
        // 
        panel1.BackColor = Color.FromArgb(40, 75, 99);
        panel1.Controls.Add(lblWelcomeMsg);
        panel1.Controls.Add(pictureBox1);
        panel1.Controls.Add(btnLogOut);
        panel1.Controls.Add(label10);
        panel1.Dock = DockStyle.Top;
        panel1.Location = new Point(0, 0);
        panel1.Name = "panel1";
        panel1.Size = new Size(1587, 100);
        panel1.TabIndex = 0;
        // 
        // lblWelcomeMsg
        // 
        lblWelcomeMsg.Font = new Font("Cambria", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblWelcomeMsg.ForeColor = Color.White;
        lblWelcomeMsg.Location = new Point(598, 50);
        lblWelcomeMsg.Name = "lblWelcomeMsg";
        lblWelcomeMsg.Size = new Size(391, 26);
        lblWelcomeMsg.TabIndex = 4;
        lblWelcomeMsg.Text = "Welcome";
        lblWelcomeMsg.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pictureBox1
        // 
        pictureBox1.Image = Properties.Resources.userPlaceholder1;
        pictureBox1.Location = new Point(12, 12);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new Size(70, 70);
        pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBox1.TabIndex = 2;
        pictureBox1.TabStop = false;
        // 
        // btnLogOut
        // 
        btnLogOut.BackgroundImage = Properties.Resources.exit;
        btnLogOut.BackgroundImageLayout = ImageLayout.Zoom;
        btnLogOut.FlatStyle = FlatStyle.Flat;
        btnLogOut.ForeColor = Color.FromArgb(40, 75, 99);
        btnLogOut.Location = new Point(1527, 28);
        btnLogOut.Name = "btnLogOut";
        btnLogOut.Size = new Size(40, 40);
        btnLogOut.TabIndex = 1;
        btnLogOut.UseVisualStyleBackColor = true;
        // 
        // label10
        // 
        label10.AutoSize = true;
        label10.Font = new Font("Yu Gothic UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
        label10.ForeColor = Color.White;
        label10.Location = new Point(689, 20);
        label10.Name = "label10";
        label10.Size = new Size(209, 30);
        label10.TabIndex = 0;
        label10.Text = "Customer Dashboard";
        // 
        // panel2
        // 
        panel2.BackColor = Color.FromArgb(53, 53, 53);
        panel2.Controls.Add(panel6);
        panel2.Controls.Add(btnBook);
        panel2.Controls.Add(lblFoodOption);
        panel2.Controls.Add(cmbFoodOption);
        panel2.Controls.Add(dgvRooms);
        panel2.Controls.Add(lblBooking);
        panel2.Dock = DockStyle.Left;
        panel2.ForeColor = SystemColors.Control;
        panel2.Location = new Point(0, 100);
        panel2.Name = "panel2";
        panel2.Size = new Size(686, 740);
        panel2.TabIndex = 1;
        panel2.Paint += panel2_Paint;
        // 
        // panel6
        // 
        panel6.BackColor = Color.FromArgb(53, 53, 53);
        panel6.Controls.Add(label2);
        panel6.Controls.Add(nudHours);
        panel6.Controls.Add(dtpCheckIn);
        panel6.Controls.Add(lblHotel);
        panel6.Controls.Add(cmbHotels);
        panel6.Controls.Add(btnSearch);
        panel6.Controls.Add(lblRoomType);
        panel6.Controls.Add(lblDays);
        panel6.Controls.Add(label6);
        panel6.Controls.Add(nudDays);
        panel6.Controls.Add(cmbRoomTypes);
        panel6.Controls.Add(lblCheckInDate);
        panel6.Location = new Point(10, 159);
        panel6.Name = "panel6";
        panel6.Size = new Size(200, 390);
        panel6.TabIndex = 21;
        // 
        // dtpCheckIn
        // 
        dtpCheckIn.AccessibleRole = AccessibleRole.None;
        dtpCheckIn.CalendarMonthBackground = SystemColors.ControlDarkDark;
        dtpCheckIn.CalendarTitleBackColor = SystemColors.ControlDarkDark;
        dtpCheckIn.Format = DateTimePickerFormat.Short;
        dtpCheckIn.Location = new Point(30, 156);
        dtpCheckIn.Name = "dtpCheckIn";
        dtpCheckIn.Size = new Size(140, 23);
        dtpCheckIn.TabIndex = 17;
        dtpCheckIn.Value = new DateTime(2025, 11, 27, 23, 57, 50, 0);
        // 
        // lblHotel
        // 
        lblHotel.AutoSize = true;
        lblHotel.Location = new Point(60, 19);
        lblHotel.Name = "lblHotel";
        lblHotel.Size = new Size(79, 15);
        lblHotel.TabIndex = 15;
        lblHotel.Text = "Select a Hotel";
        lblHotel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // cmbHotels
        // 
        cmbHotels.BackColor = SystemColors.WindowFrame;
        cmbHotels.FlatStyle = FlatStyle.Flat;
        cmbHotels.ForeColor = Color.White;
        cmbHotels.FormattingEnabled = true;
        cmbHotels.Location = new Point(30, 37);
        cmbHotels.Name = "cmbHotels";
        cmbHotels.Size = new Size(140, 23);
        cmbHotels.TabIndex = 2;
        cmbHotels.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
        // 
        // btnSearch
        // 
        btnSearch.BackColor = Color.FromArgb(60, 110, 113);
        btnSearch.FlatStyle = FlatStyle.Popup;
        btnSearch.ForeColor = Color.White;
        btnSearch.Location = new Point(30, 333);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(140, 36);
        btnSearch.TabIndex = 8;
        btnSearch.Text = "Find available rooms";
        btnSearch.UseVisualStyleBackColor = false;
        // 
        // lblRoomType
        // 
        lblRoomType.AutoSize = true;
        lblRoomType.Location = new Point(52, 80);
        lblRoomType.Name = "lblRoomType";
        lblRoomType.Size = new Size(96, 15);
        lblRoomType.TabIndex = 16;
        lblRoomType.Text = "Pick a room type";
        lblRoomType.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblDays
        // 
        lblDays.AutoSize = true;
        lblDays.Location = new Point(106, 233);
        lblDays.Name = "lblDays";
        lblDays.Size = new Size(32, 15);
        lblDays.TabIndex = 19;
        lblDays.Text = "Days";
        // 
        // label6
        // 
        label6.AutoSize = true;
        label6.Location = new Point(52, 199);
        label6.Name = "label6";
        label6.Size = new Size(100, 15);
        label6.TabIndex = 18;
        label6.Text = "Booking Duration";
        label6.Click += label6_Click;
        // 
        // nudDays
        // 
        nudDays.BackColor = SystemColors.ControlDarkDark;
        nudDays.BorderStyle = BorderStyle.None;
        nudDays.ForeColor = Color.White;
        nudDays.Location = new Point(47, 231);
        nudDays.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
        nudDays.Name = "nudDays";
        nudDays.Size = new Size(53, 19);
        nudDays.TabIndex = 11;
        nudDays.ValueChanged += nudDuration_ValueChanged;
        // 
        // cmbRoomTypes
        // 
        cmbRoomTypes.BackColor = SystemColors.ControlDarkDark;
        cmbRoomTypes.FlatStyle = FlatStyle.Flat;
        cmbRoomTypes.ForeColor = Color.White;
        cmbRoomTypes.FormattingEnabled = true;
        cmbRoomTypes.Location = new Point(30, 98);
        cmbRoomTypes.Name = "cmbRoomTypes";
        cmbRoomTypes.Size = new Size(140, 23);
        cmbRoomTypes.TabIndex = 6;
        // 
        // lblCheckInDate
        // 
        lblCheckInDate.AutoSize = true;
        lblCheckInDate.Location = new Point(60, 140);
        lblCheckInDate.Name = "lblCheckInDate";
        lblCheckInDate.Size = new Size(81, 15);
        lblCheckInDate.TabIndex = 12;
        lblCheckInDate.Text = "Check-in date";
        lblCheckInDate.TextAlign = ContentAlignment.MiddleCenter;
        lblCheckInDate.Click += lblCheckInDate_Click;
        // 
        // btnBook
        // 
        btnBook.BackColor = Color.FromArgb(60, 110, 113);
        btnBook.FlatStyle = FlatStyle.Popup;
        btnBook.Location = new Point(367, 621);
        btnBook.Name = "btnBook";
        btnBook.Size = new Size(112, 23);
        btnBook.TabIndex = 20;
        btnBook.Text = "Book now";
        btnBook.UseVisualStyleBackColor = false;
        // 
        // lblFoodOption
        // 
        lblFoodOption.AutoSize = true;
        lblFoodOption.Location = new Point(233, 600);
        lblFoodOption.Name = "lblFoodOption";
        lblFoodOption.Size = new Size(104, 15);
        lblFoodOption.TabIndex = 17;
        lblFoodOption.Text = "Pick a food option";
        // 
        // cmbFoodOption
        // 
        cmbFoodOption.BackColor = SystemColors.ControlDarkDark;
        cmbFoodOption.FormattingEnabled = true;
        cmbFoodOption.Location = new Point(207, 621);
        cmbFoodOption.Name = "cmbFoodOption";
        cmbFoodOption.Size = new Size(150, 23);
        cmbFoodOption.TabIndex = 2;
        // 
        // dgvRooms
        // 
        dgvRooms.AllowUserToAddRows = false;
        dgvRooms.AllowUserToDeleteRows = false;
        dgvRooms.BackgroundColor = SystemColors.ControlDarkDark;
        dgvRooms.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle10.BackColor = SystemColors.Control;
        dataGridViewCellStyle10.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle10.ForeColor = Color.Black;
        dataGridViewCellStyle10.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle10.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle10.WrapMode = DataGridViewTriState.True;
        dgvRooms.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
        dgvRooms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle11.BackColor = Color.FromArgb(217, 217, 217);
        dataGridViewCellStyle11.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle11.ForeColor = SystemColors.Control;
        dataGridViewCellStyle11.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle11.SelectionForeColor = Color.Black;
        dataGridViewCellStyle11.WrapMode = DataGridViewTriState.False;
        dgvRooms.DefaultCellStyle = dataGridViewCellStyle11;
        dgvRooms.GridColor = Color.Black;
        dgvRooms.Location = new Point(216, 159);
        dgvRooms.MultiSelect = false;
        dgvRooms.Name = "dgvRooms";
        dgvRooms.ReadOnly = true;
        dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle12.BackColor = SystemColors.Control;
        dataGridViewCellStyle12.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle12.ForeColor = SystemColors.WindowText;
        dataGridViewCellStyle12.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle12.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle12.WrapMode = DataGridViewTriState.True;
        dgvRooms.RowHeadersDefaultCellStyle = dataGridViewCellStyle12;
        dgvRooms.Size = new Size(444, 390);
        dgvRooms.TabIndex = 9;
        dgvRooms.CellContentClick += dataGridView1_CellContentClick;
        // 
        // lblBooking
        // 
        lblBooking.AutoSize = true;
        lblBooking.Font = new Font("Cambria", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblBooking.Location = new Point(319, 70);
        lblBooking.Name = "lblBooking";
        lblBooking.Size = new Size(92, 22);
        lblBooking.TabIndex = 13;
        lblBooking.Text = "Book now";
        lblBooking.Click += lblBooking_Click;
        // 
        // dgvBookings
        // 
        dgvBookings.AllowUserToAddRows = false;
        dgvBookings.AllowUserToDeleteRows = false;
        dgvBookings.BackgroundColor = SystemColors.ControlDarkDark;
        dgvBookings.BorderStyle = BorderStyle.None;
        dgvBookings.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle13.BackColor = SystemColors.Control;
        dataGridViewCellStyle13.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle13.ForeColor = SystemColors.WindowText;
        dataGridViewCellStyle13.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle13.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle13.WrapMode = DataGridViewTriState.True;
        dgvBookings.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
        dataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle14.BackColor = SystemColors.Window;
        dataGridViewCellStyle14.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle14.ForeColor = SystemColors.ControlText;
        dataGridViewCellStyle14.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle14.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle14.WrapMode = DataGridViewTriState.False;
        dgvBookings.DefaultCellStyle = dataGridViewCellStyle14;
        dgvBookings.GridColor = SystemColors.Menu;
        dgvBookings.Location = new Point(91, 48);
        dgvBookings.MultiSelect = false;
        dgvBookings.Name = "dgvBookings";
        dgvBookings.ReadOnly = true;
        dataGridViewCellStyle15.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle15.BackColor = SystemColors.Control;
        dataGridViewCellStyle15.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle15.ForeColor = SystemColors.WindowText;
        dataGridViewCellStyle15.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle15.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle15.WrapMode = DataGridViewTriState.True;
        dgvBookings.RowHeadersDefaultCellStyle = dataGridViewCellStyle15;
        dgvBookings.Size = new Size(716, 171);
        dgvBookings.TabIndex = 2;
        // 
        // lblBookings
        // 
        lblBookings.AutoSize = true;
        lblBookings.Font = new Font("Cambria", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblBookings.ForeColor = Color.White;
        lblBookings.Location = new Point(428, 12);
        lblBookings.Name = "lblBookings";
        lblBookings.Size = new Size(86, 17);
        lblBookings.TabIndex = 3;
        lblBookings.Text = "MyBookings";
        // 
        // panel3
        // 
        panel3.BackColor = Color.FromArgb(53, 53, 53);
        panel3.Controls.Add(btnCancelBooking);
        panel3.Controls.Add(lblBookings);
        panel3.Controls.Add(dgvBookings);
        panel3.Location = new Point(692, 102);
        panel3.Name = "panel3";
        panel3.Size = new Size(895, 324);
        panel3.TabIndex = 4;
        panel3.Paint += panel3_Paint;
        // 
        // btnCancelBooking
        // 
        btnCancelBooking.BackColor = Color.FromArgb(60, 110, 113);
        btnCancelBooking.FlatStyle = FlatStyle.Popup;
        btnCancelBooking.ForeColor = Color.White;
        btnCancelBooking.Location = new Point(91, 237);
        btnCancelBooking.Name = "btnCancelBooking";
        btnCancelBooking.Size = new Size(115, 31);
        btnCancelBooking.TabIndex = 8;
        btnCancelBooking.Text = "Cancel booking";
        btnCancelBooking.UseVisualStyleBackColor = false;
        // 
        // panel4
        // 
        panel4.BackColor = Color.FromArgb(53, 53, 53);
        panel4.Controls.Add(panel5);
        panel4.Controls.Add(lblQuantity);
        panel4.Controls.Add(nudOrderQuantity);
        panel4.Controls.Add(label7);
        panel4.Controls.Add(txtNewOrder);
        panel4.Controls.Add(btnOrderFood);
        panel4.Controls.Add(lblFoodOrders);
        panel4.Controls.Add(dtgFoodOrders);
        panel4.Controls.Add(lblOrderFood);
        panel4.Location = new Point(692, 432);
        panel4.Name = "panel4";
        panel4.Size = new Size(895, 408);
        panel4.TabIndex = 5;
        // 
        // panel5
        // 
        panel5.BackColor = SystemColors.ControlDarkDark;
        panel5.Controls.Add(label1);
        panel5.Controls.Add(label3);
        panel5.Controls.Add(lblFoodOptionShow);
        panel5.Controls.Add(lblOrdersRemainingShow);
        panel5.Location = new Point(28, 110);
        panel5.Name = "panel5";
        panel5.Size = new Size(255, 126);
        panel5.TabIndex = 12;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label1.ForeColor = Color.White;
        label1.Location = new Point(26, 36);
        label1.Name = "label1";
        label1.Size = new Size(112, 17);
        label1.TabIndex = 1;
        label1.Text = "Your food option";
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label3.ForeColor = Color.White;
        label3.Location = new Point(24, 73);
        label3.Name = "label3";
        label3.Size = new Size(114, 17);
        label3.TabIndex = 3;
        label3.Text = "Orders remaining";
        // 
        // lblFoodOptionShow
        // 
        lblFoodOptionShow.AutoSize = true;
        lblFoodOptionShow.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblFoodOptionShow.ForeColor = Color.White;
        lblFoodOptionShow.Location = new Point(141, 36);
        lblFoodOptionShow.Name = "lblFoodOptionShow";
        lblFoodOptionShow.Size = new Size(31, 17);
        lblFoodOptionShow.TabIndex = 2;
        lblFoodOptionShow.Text = "Test";
        lblFoodOptionShow.Click += lblFoodOptionShow_Click;
        // 
        // lblOrdersRemainingShow
        // 
        lblOrdersRemainingShow.AutoSize = true;
        lblOrdersRemainingShow.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblOrdersRemainingShow.ForeColor = Color.White;
        lblOrdersRemainingShow.Location = new Point(141, 70);
        lblOrdersRemainingShow.Name = "lblOrdersRemainingShow";
        lblOrdersRemainingShow.Size = new Size(31, 17);
        lblOrdersRemainingShow.TabIndex = 4;
        lblOrdersRemainingShow.Text = "Test";
        lblOrdersRemainingShow.Click += lblOrdersRemainingShow_Click;
        // 
        // lblQuantity
        // 
        lblQuantity.AutoSize = true;
        lblQuantity.ForeColor = Color.White;
        lblQuantity.Location = new Point(230, 340);
        lblQuantity.Name = "lblQuantity";
        lblQuantity.Size = new Size(53, 15);
        lblQuantity.TabIndex = 11;
        lblQuantity.Text = "Quantity";
        lblQuantity.Click += label8_Click;
        // 
        // nudOrderQuantity
        // 
        nudOrderQuantity.Location = new Point(302, 340);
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
        label7.Location = new Point(169, 290);
        label7.Name = "label7";
        label7.Size = new Size(114, 15);
        label7.TabIndex = 9;
        label7.Text = "Write you new order";
        // 
        // txtNewOrder
        // 
        txtNewOrder.Location = new Point(302, 290);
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
        btnOrderFood.Location = new Point(425, 340);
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
        lblFoodOrders.Location = new Point(552, 58);
        lblFoodOrders.Name = "lblFoodOrders";
        lblFoodOrders.Size = new Size(69, 15);
        lblFoodOrders.TabIndex = 6;
        lblFoodOrders.Text = "Your Orders";
        // 
        // dtgFoodOrders
        // 
        dtgFoodOrders.AllowUserToAddRows = false;
        dtgFoodOrders.AllowUserToDeleteRows = false;
        dtgFoodOrders.BackgroundColor = SystemColors.ControlDarkDark;
        dtgFoodOrders.BorderStyle = BorderStyle.None;
        dtgFoodOrders.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle16.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle16.BackColor = SystemColors.Control;
        dataGridViewCellStyle16.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle16.ForeColor = SystemColors.WindowText;
        dataGridViewCellStyle16.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle16.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle16.WrapMode = DataGridViewTriState.True;
        dtgFoodOrders.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle16;
        dtgFoodOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewCellStyle17.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle17.BackColor = SystemColors.Window;
        dataGridViewCellStyle17.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle17.ForeColor = SystemColors.ControlText;
        dataGridViewCellStyle17.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle17.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle17.WrapMode = DataGridViewTriState.False;
        dtgFoodOrders.DefaultCellStyle = dataGridViewCellStyle17;
        dtgFoodOrders.Location = new Point(302, 110);
        dtgFoodOrders.Name = "dtgFoodOrders";
        dtgFoodOrders.ReadOnly = true;
        dataGridViewCellStyle18.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle18.BackColor = SystemColors.Control;
        dataGridViewCellStyle18.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle18.ForeColor = SystemColors.WindowText;
        dataGridViewCellStyle18.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle18.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle18.WrapMode = DataGridViewTriState.True;
        dtgFoodOrders.RowHeadersDefaultCellStyle = dataGridViewCellStyle18;
        dtgFoodOrders.Size = new Size(569, 126);
        dtgFoodOrders.TabIndex = 5;
        // 
        // lblOrderFood
        // 
        lblOrderFood.AutoSize = true;
        lblOrderFood.Font = new Font("Cambria", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblOrderFood.ForeColor = Color.White;
        lblOrderFood.Location = new Point(437, 14);
        lblOrderFood.Name = "lblOrderFood";
        lblOrderFood.Size = new Size(77, 17);
        lblOrderFood.TabIndex = 0;
        lblOrderFood.Text = "Order food";
        // 
        // nudHours
        // 
        nudHours.BackColor = SystemColors.ControlDarkDark;
        nudHours.BorderStyle = BorderStyle.None;
        nudHours.ForeColor = Color.White;
        nudHours.Location = new Point(47, 259);
        nudHours.Maximum = new decimal(new int[] { 24, 0, 0, 0 });
        nudHours.Name = "nudHours";
        nudHours.Size = new Size(53, 19);
        nudHours.TabIndex = 20;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(106, 260);
        label2.Name = "label2";
        label2.Size = new Size(39, 15);
        label2.TabIndex = 21;
        label2.Text = "Hours";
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
        Load += FormCustomerDashboard_Load_1;
        panel1.ResumeLayout(false);
        panel1.PerformLayout();
        ((ISupportInitialize)pictureBox1).EndInit();
        panel2.ResumeLayout(false);
        panel2.PerformLayout();
        panel6.ResumeLayout(false);
        panel6.PerformLayout();
        ((ISupportInitialize)nudDays).EndInit();
        ((ISupportInitialize)dgvRooms).EndInit();
        ((ISupportInitialize)dgvBookings).EndInit();
        panel3.ResumeLayout(false);
        panel3.PerformLayout();
        panel4.ResumeLayout(false);
        panel4.PerformLayout();
        panel5.ResumeLayout(false);
        panel5.PerformLayout();
        ((ISupportInitialize)nudOrderQuantity).EndInit();
        ((ISupportInitialize)dtgFoodOrders).EndInit();
        ((ISupportInitialize)nudHours).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.DataGridView dgvBookings;

    #endregion

    private System.Windows.Forms.Panel panel1;
    private System.Windows.Forms.Panel panel2;

    private System.Windows.Forms.ComboBox cmbFoodOption;
    private System.Windows.Forms.ComboBox cmbHotels;
 
    private System.Windows.Forms.ComboBox cmbRoomTypes;
    private System.Windows.Forms.Button btnSearch;
    private System.Windows.Forms.DataGridView dgvRooms;
    private System.Windows.Forms.NumericUpDown nudDays;
    private System.Windows.Forms.Label lblCheckInDate;
    private Label lblFoodOption;
    private System.Windows.Forms.Label lblRoomType;
    private System.Windows.Forms.Label lblHotel;
    private System.Windows.Forms.Label lblBooking;
    private Label label6;
    private Label lblDays;
    private System.Windows.Forms.Label label10;
    private System.Windows.Forms.Label lblBookings;
    private System.Windows.Forms.Panel panel3;
    private System.Windows.Forms.Panel panel4;
    private System.Windows.Forms.Label lblOrderFood;
    private Label label1;
    private Label lblFoodOptionShow;
    private Label label3;
    private Label lblOrdersRemainingShow;
    private System.Windows.Forms.DataGridView dtgFoodOrders;
    private System.Windows.Forms.Label lblFoodOrders;
    private System.Windows.Forms.TextBox txtNewOrder;
    private System.Windows.Forms.Button btnOrderFood;
    private System.Windows.Forms.Button btnLogOut;
    private System.Windows.Forms.Label label7;
    private System.Windows.Forms.NumericUpDown nudOrderQuantity;
    private System.Windows.Forms.Label lblQuantity;
    private Button btnBook;
    private System.Windows.Forms.PictureBox pictureBox1;
    private System.Windows.Forms.Panel panel5;
    private Panel panel6;
    private DateTimePicker dtpCheckIn;
    private Button btnCancelBooking;
    private Label lblWelcomeMsg;
    private NumericUpDown nudHours;
    private Label label2;
}