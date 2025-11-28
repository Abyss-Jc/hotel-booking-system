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
        panel1 = new Panel();
        panel2 = new Panel();
        dataGridView1 = new DataGridView();
        button1 = new Button();
        label5 = new Label();
        comboBox3 = new ComboBox();
        dateTimePicker1 = new DateTimePicker();
        label4 = new Label();
        label3 = new Label();
        label2 = new Label();
        comboBox1 = new ComboBox();
        label1 = new Label();
        comboBox2 = new ComboBox();
        label6 = new Label();
        HotelName = new DataGridViewTextBoxColumn();
        RoomNumber = new DataGridViewTextBoxColumn();
        FloorNumber = new DataGridViewTextBoxColumn();
        BasePrice = new DataGridViewTextBoxColumn();
        Assets = new DataGridViewTextBoxColumn();
        numericUpDown1 = new NumericUpDown();
        panel2.SuspendLayout();
        ((ISupportInitialize)dataGridView1).BeginInit();
        ((ISupportInitialize)numericUpDown1).BeginInit();
        SuspendLayout();
        // 
        // panel1
        // 
        panel1.BackColor = Color.FromArgb(40, 75, 99);
        panel1.Dock = DockStyle.Top;
        panel1.Location = new Point(0, 0);
        panel1.Name = "panel1";
        panel1.Size = new Size(1435, 102);
        panel1.TabIndex = 0;
        // 
        // panel2
        // 
        panel2.BackColor = Color.FromArgb(53, 53, 53);
        panel2.BorderStyle = BorderStyle.FixedSingle;
        panel2.Controls.Add(numericUpDown1);
        panel2.Controls.Add(label6);
        panel2.Controls.Add(dataGridView1);
        panel2.Controls.Add(button1);
        panel2.Controls.Add(label5);
        panel2.Controls.Add(comboBox3);
        panel2.Controls.Add(dateTimePicker1);
        panel2.Controls.Add(label4);
        panel2.Controls.Add(label3);
        panel2.Controls.Add(label2);
        panel2.Controls.Add(comboBox1);
        panel2.Controls.Add(label1);
        panel2.Controls.Add(comboBox2);
        panel2.Dock = DockStyle.Left;
        panel2.Enabled = false;
        panel2.ForeColor = SystemColors.Control;
        panel2.Location = new Point(0, 102);
        panel2.Name = "panel2";
        panel2.Size = new Size(847, 699);
        panel2.TabIndex = 1;
        panel2.Paint += panel2_Paint;
        // 
        // dataGridView1
        // 
        dataGridView1.AllowUserToAddRows = false;
        dataGridView1.AllowUserToDeleteRows = false;
        dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridView1.Columns.AddRange(new DataGridViewColumn[] { HotelName, RoomNumber, FloorNumber, BasePrice, Assets });
        dataGridView1.Location = new Point(227, 159);
        dataGridView1.Name = "dataGridView1";
        dataGridView1.ReadOnly = true;
        dataGridView1.Size = new Size(603, 390);
        dataGridView1.TabIndex = 9;
        dataGridView1.CellContentClick += dataGridView1_CellContentClick;
        // 
        // button1
        // 
        button1.BackColor = Color.FromArgb(60, 110, 113);
        button1.FlatStyle = FlatStyle.Flat;
        button1.ForeColor = SystemColors.ActiveCaptionText;
        button1.Location = new Point(12, 584);
        button1.Name = "button1";
        button1.Size = new Size(190, 36);
        button1.TabIndex = 8;
        button1.Text = "Find available rooms";
        button1.UseVisualStyleBackColor = false;
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.Location = new Point(71, 304);
        label5.Name = "label5";
        label5.Size = new Size(75, 15);
        label5.TabIndex = 7;
        label5.Text = "Select a floor";
        // 
        // comboBox3
        // 
        comboBox3.FormattingEnabled = true;
        comboBox3.Location = new Point(11, 243);
        comboBox3.Name = "comboBox3";
        comboBox3.Size = new Size(190, 23);
        comboBox3.TabIndex = 6;
        // 
        // dateTimePicker1
        // 
        dateTimePicker1.AccessibleRole = AccessibleRole.None;
        dateTimePicker1.Anchor = AnchorStyles.Top;
        dateTimePicker1.Format = DateTimePickerFormat.Short;
        dateTimePicker1.Location = new Point(12, 423);
        dateTimePicker1.Name = "dateTimePicker1";
        dateTimePicker1.Size = new Size(190, 23);
        dateTimePicker1.TabIndex = 5;
        dateTimePicker1.Value = new DateTime(2025, 11, 27, 23, 57, 50, 0);
        // 
        // label4
        // 
        label4.Anchor = AnchorStyles.Top;
        label4.AutoSize = true;
        label4.ForeColor = Color.White;
        label4.Location = new Point(65, 394);
        label4.Name = "label4";
        label4.Size = new Size(81, 15);
        label4.TabIndex = 4;
        label4.Text = "Check-in date";
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
        label3.ForeColor = Color.White;
        label3.Location = new Point(65, 127);
        label3.Name = "label3";
        label3.Size = new Size(90, 17);
        label3.TabIndex = 3;
        label3.Text = "Chose a Hotel\r\n";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
        label2.ForeColor = Color.White;
        label2.Location = new Point(49, 212);
        label2.Name = "label2";
        label2.Size = new Size(125, 17);
        label2.TabIndex = 2;
        label2.Text = "Chose a Room Type";
        label2.Click += label2_Click;
        // 
        // comboBox1
        // 
        comboBox1.FormattingEnabled = true;
        comboBox1.Location = new Point(11, 159);
        comboBox1.Name = "comboBox1";
        comboBox1.Size = new Size(190, 23);
        comboBox1.TabIndex = 2;
        comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
        // 
        // label1
        // 
        label1.Anchor = AnchorStyles.Top;
        label1.AutoSize = true;
        label1.CausesValidation = false;
        label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        label1.ForeColor = Color.White;
        label1.Location = new Point(368, 43);
        label1.Name = "label1";
        label1.Size = new Size(95, 25);
        label1.TabIndex = 2;
        label1.Text = "Book now";
        label1.Click += label1_Click;
        // 
        // comboBox2
        // 
        comboBox2.FormattingEnabled = true;
        comboBox2.Location = new Point(12, 331);
        comboBox2.Name = "comboBox2";
        comboBox2.Size = new Size(189, 23);
        comboBox2.TabIndex = 2;
        // 
        // label6
        // 
        label6.AutoSize = true;
        label6.Location = new Point(490, 127);
        label6.Name = "label6";
        label6.Size = new Size(70, 15);
        label6.TabIndex = 10;
        label6.Text = "Pick a room";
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
        // numericUpDown1
        // 
        numericUpDown1.BorderStyle = BorderStyle.None;
        numericUpDown1.Location = new Point(49, 496);
        numericUpDown1.Name = "numericUpDown1";
        numericUpDown1.Size = new Size(120, 19);
        numericUpDown1.TabIndex = 11;
        // 
        // FormCustomerDashboard
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(219, 219, 219);
        ClientSize = new Size(1435, 801);
        Controls.Add(panel2);
        Controls.Add(panel1);
        FormBorderStyle = FormBorderStyle.None;
        Name = "FormCustomerDashboard";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "FormCustomerDashboard";
        panel2.ResumeLayout(false);
        panel2.PerformLayout();
        ((ISupportInitialize)dataGridView1).EndInit();
        ((ISupportInitialize)numericUpDown1).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private Panel panel1;
    private Panel panel2;
    private Label label1;
    private ComboBox comboBox2;
    private ComboBox comboBox1;
    private Label label2;
    private Label label3;
    private DateTimePicker dateTimePicker1;
    private Label label4;
    private Label label5;
    private ComboBox comboBox3;
    private Button button1;
    private DataGridView dataGridView1;
    private Label label6;
    private DataGridViewTextBoxColumn HotelName;
    private DataGridViewTextBoxColumn RoomNumber;
    private DataGridViewTextBoxColumn FloorNumber;
    private DataGridViewTextBoxColumn BasePrice;
    private DataGridViewTextBoxColumn Assets;
    private NumericUpDown numericUpDown1;
}