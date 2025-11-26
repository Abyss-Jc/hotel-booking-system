using System.ComponentModel;

namespace HotelBookingSystem.WinForms.Forms;

partial class FormLogin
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
        TextBox txtPassword;
        txtUsername = new TextBox();
        panel1 = new Panel();
        pictureBox1 = new PictureBox();
        label2 = new Label();
        label1 = new Label();
        btnLogin = new Button();
        btnCancel = new Button();
        lblWelcome = new Label();
        lblTitleDesc = new Label();
        txtPassword = new TextBox();
        panel1.SuspendLayout();
        ((ISupportInitialize)pictureBox1).BeginInit();
        SuspendLayout();
        // 
        // txtPassword
        // 
        txtPassword.BackColor = Color.FromArgb(217, 217, 217);
        txtPassword.BorderStyle = BorderStyle.None;
        txtPassword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtPassword.Location = new Point(54, 268);
        txtPassword.Name = "txtPassword";
        txtPassword.PasswordChar = '*';
        txtPassword.Size = new Size(206, 22);
        txtPassword.TabIndex = 2;
        txtPassword.TextChanged += textBox2_TextChanged;
        // 
        // txtUsername
        // 
        txtUsername.Anchor = AnchorStyles.Top;
        txtUsername.BackColor = Color.FromArgb(217, 217, 217);
        txtUsername.BorderStyle = BorderStyle.None;
        txtUsername.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtUsername.ImeMode = ImeMode.NoControl;
        txtUsername.Location = new Point(54, 190);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(206, 22);
        txtUsername.TabIndex = 1;
        // 
        // panel1
        // 
        panel1.BackColor = Color.FromArgb(60, 110, 113);
        panel1.Controls.Add(pictureBox1);
        panel1.Controls.Add(label2);
        panel1.Controls.Add(label1);
        panel1.Controls.Add(btnLogin);
        panel1.Controls.Add(btnCancel);
        panel1.Controls.Add(txtUsername);
        panel1.Controls.Add(txtPassword);
        panel1.Dock = DockStyle.Right;
        panel1.Location = new Point(589, 0);
        panel1.Name = "panel1";
        panel1.Size = new Size(314, 511);
        panel1.TabIndex = 3;
        panel1.Paint += panel1_Paint;
        // 
        // pictureBox1
        // 
        pictureBox1.BackgroundImageLayout = ImageLayout.Center;
        pictureBox1.Image = Properties.Resources.Untitled;
        pictureBox1.InitialImage = Properties.Resources.Untitled;
        pictureBox1.Location = new Point(107, 25);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new Size(100, 100);
        pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        pictureBox1.TabIndex = 7;
        pictureBox1.TabStop = false;
        pictureBox1.Click += pictureBox1_Click;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Font = new Font("Cambria", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label2.ForeColor = Color.White;
        label2.Location = new Point(116, 234);
        label2.Name = "label2";
        label2.Size = new Size(81, 19);
        label2.TabIndex = 6;
        label2.Text = "Password";
        label2.Click += label2_Click;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Font = new Font("Cambria", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label1.ForeColor = Color.White;
        label1.Location = new Point(115, 150);
        label1.Name = "label1";
        label1.Size = new Size(83, 19);
        label1.TabIndex = 5;
        label1.Text = "Username";
        // 
        // btnLogin
        // 
        btnLogin.Anchor = AnchorStyles.Top;
        btnLogin.BackColor = Color.FromArgb(40, 75, 99);
        btnLogin.BackgroundImageLayout = ImageLayout.None;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(192, 227, 219);
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Yu Gothic UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(57, 350);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(90, 32);
        btnLogin.TabIndex = 4;
        btnLogin.Text = "Log In";
        btnLogin.UseVisualStyleBackColor = false;
        // 
        // btnCancel
        // 
        btnCancel.Anchor = AnchorStyles.Top;
        btnCancel.BackColor = Color.FromArgb(40, 75, 99);
        btnCancel.BackgroundImageLayout = ImageLayout.None;
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(192, 227, 219);
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Font = new Font("Yu Gothic UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnCancel.ForeColor = Color.White;
        btnCancel.Location = new Point(167, 350);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(90, 32);
        btnCancel.TabIndex = 3;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = false;
        // 
        // lblWelcome
        // 
        lblWelcome.AutoSize = true;
        lblWelcome.Font = new Font("Times New Roman", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblWelcome.ForeColor = Color.White;
        lblWelcome.Location = new Point(155, 163);
        lblWelcome.Name = "lblWelcome";
        lblWelcome.Size = new Size(269, 73);
        lblWelcome.TabIndex = 4;
        lblWelcome.Text = "Welcome";
        lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblTitleDesc
        // 
        lblTitleDesc.AutoSize = true;
        lblTitleDesc.Font = new Font("Times New Roman", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
        lblTitleDesc.ForeColor = Color.White;
        lblTitleDesc.Location = new Point(175, 240);
        lblTitleDesc.Name = "lblTitleDesc";
        lblTitleDesc.Size = new Size(226, 27);
        lblTitleDesc.TabIndex = 5;
        lblTitleDesc.Text = "Hotel Booking System";
        // 
        // FormLogin
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(35, 35, 35);
        ClientSize = new Size(903, 511);
        Controls.Add(lblTitleDesc);
        Controls.Add(lblWelcome);
        Controls.Add(panel1);
        FormBorderStyle = FormBorderStyle.None;
        Name = "FormLogin";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "FormLogin";
        Load += FormLogin_Load;
        panel1.ResumeLayout(false);
        panel1.PerformLayout();
        ((ISupportInitialize)pictureBox1).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.TextBox txtUsername;
    private System.Windows.Forms.TextBox txtPassword;

    #endregion

    private Panel panel1;
    private Button btnCancel;
    private Button btnLogin;
    private Label lblWelcome;
    private Label lblTitleDesc;
    private Label label1;
    private Label label2;
    private PictureBox pictureBox1;
}