using System.ComponentModel;
using Microsoft.Extensions.DependencyInjection;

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
        
        txtUsername = new TextBox();
        panel1 = new Panel();
        lblRegisterPrompt = new Label();
        btnRegister = new Button();
        pictureBox1 = new PictureBox();
        label2 = new Label();
        label1 = new Label();
        btnLogin = new Button();
        btnCancel = new Button();
        lblWelcome = new Label();
        lblTitleDesc = new Label();
        lblErrorMessage = new Label();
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
        txtPassword.Location = new Point(54, 301);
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
        txtUsername.Location = new Point(54, 227);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(206, 22);
        txtUsername.TabIndex = 1;
        // 
        // panel1
        // 
        panel1.BackColor = Color.FromArgb(40, 75, 99);
        panel1.Controls.Add(lblErrorMessage);
        panel1.Controls.Add(lblRegisterPrompt);
        panel1.Controls.Add(btnRegister);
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
        // lblRegisterPrompt
        // 
        lblRegisterPrompt.AutoSize = true;
        lblRegisterPrompt.Location = new Point(40, 475);
        lblRegisterPrompt.Name = "lblRegisterPrompt";
        lblRegisterPrompt.Size = new Size(135, 15);
        lblRegisterPrompt.TabIndex = 10;
        lblRegisterPrompt.Text = "Dont't have an account?";
        // 
        // btnRegister
        // 
        btnRegister.Cursor = Cursors.Hand;
        btnRegister.FlatStyle = FlatStyle.Flat;
        btnRegister.Location = new Point(185, 466);
        btnRegister.Name = "btnRegister";
        btnRegister.Size = new Size(90, 33);
        btnRegister.TabIndex = 9;
        btnRegister.Text = "Register now";
        btnRegister.UseVisualStyleBackColor = true;
        // 
        // pictureBox1
        // 
        pictureBox1.BackgroundImageLayout = ImageLayout.Center;
        pictureBox1.Image = Properties.Resources.userPlaceholder;
        pictureBox1.InitialImage = Properties.Resources.Untitled;
        pictureBox1.Location = new Point(107, 58);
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
        label2.Location = new Point(115, 269);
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
        label1.Location = new Point(115, 194);
        label1.Name = "label1";
        label1.Size = new Size(83, 19);
        label1.TabIndex = 5;
        label1.Text = "Username";
        // 
        // btnLogin
        // 
        btnLogin.Anchor = AnchorStyles.Top;
        btnLogin.BackColor = Color.FromArgb(60, 110, 113);
        btnLogin.BackgroundImageLayout = ImageLayout.None;
        btnLogin.Cursor = Cursors.Hand;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(192, 227, 219);
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Yu Gothic UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(54, 410);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(90, 32);
        btnLogin.TabIndex = 4;
        btnLogin.Text = "Log In";
        btnLogin.UseVisualStyleBackColor = false;
        // 
        // btnCancel
        // 
        btnCancel.Anchor = AnchorStyles.Top;
        btnCancel.BackColor = Color.FromArgb(60, 110, 113);
        btnCancel.BackgroundImageLayout = ImageLayout.None;
        btnCancel.Cursor = Cursors.Hand;
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(192, 227, 219);
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Font = new Font("Yu Gothic UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnCancel.ForeColor = Color.White;
        btnCancel.Location = new Point(170, 410);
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
        lblWelcome.Location = new Point(160, 205);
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
        lblTitleDesc.Location = new Point(181, 278);
        lblTitleDesc.Name = "lblTitleDesc";
        lblTitleDesc.Size = new Size(226, 27);
        lblTitleDesc.TabIndex = 5;
        lblTitleDesc.Text = "Hotel Booking System";
        // 
        // lblErrorMessage
        // 
        lblErrorMessage.Font = new Font("Cambria", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblErrorMessage.ForeColor = Color.IndianRed;
        lblErrorMessage.Location = new Point(0, 381);
        lblErrorMessage.Name = "lblErrorMessage";
        lblErrorMessage.Size = new Size(314, 26);
        lblErrorMessage.TabIndex = 11;
        lblErrorMessage.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // FormLogin
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(53, 53, 53);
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
    
    public void ShowAdminDashboard()
    {
        var adminForm = Program.ServiceProvider.GetRequiredService<FormAdminDashboard>();
        adminForm.Show();
    }

    public void ShowCustomerDashboard()
    {
        var customerForm = Program.ServiceProvider.GetRequiredService<FormCustomerDashboard>();
        customerForm.Show();
    }

    #endregion

    private System.Windows.Forms.Panel panel1;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Button btnLogin;
    private System.Windows.Forms.Label lblWelcome;
    private System.Windows.Forms.Label lblTitleDesc;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.PictureBox pictureBox1;
    private Label lblRegisterPrompt;
    private Button btnRegister;
    private Label lblErrorMessage;
}