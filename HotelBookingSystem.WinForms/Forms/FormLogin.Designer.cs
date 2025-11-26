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
        txtPassword = new System.Windows.Forms.TextBox();
        txtUsername = new System.Windows.Forms.TextBox();
        panel1 = new System.Windows.Forms.Panel();
        lblErrorMessage = new System.Windows.Forms.Label();
        pictureBox1 = new System.Windows.Forms.PictureBox();
        label2 = new System.Windows.Forms.Label();
        label1 = new System.Windows.Forms.Label();
        btnLogin = new System.Windows.Forms.Button();
        btnCancel = new System.Windows.Forms.Button();
        lblWelcome = new System.Windows.Forms.Label();
        lblTitleDesc = new System.Windows.Forms.Label();
        panel1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
        SuspendLayout();
        // 
        // txtPassword
        // 
        txtPassword.BackColor = System.Drawing.Color.FromArgb(((int)((byte)217)), ((int)((byte)217)), ((int)((byte)217)));
        txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
        txtPassword.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        txtPassword.Location = new System.Drawing.Point(54, 301);
        txtPassword.Name = "txtPassword";
        txtPassword.PasswordChar = '*';
        txtPassword.Size = new System.Drawing.Size(206, 22);
        txtPassword.TabIndex = 2;
        txtPassword.TextChanged += textBox2_TextChanged;
        // 
        // txtUsername
        // 
        txtUsername.Anchor = System.Windows.Forms.AnchorStyles.Top;
        txtUsername.BackColor = System.Drawing.Color.FromArgb(((int)((byte)217)), ((int)((byte)217)), ((int)((byte)217)));
        txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.None;
        txtUsername.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        txtUsername.ImeMode = System.Windows.Forms.ImeMode.NoControl;
        txtUsername.Location = new System.Drawing.Point(54, 227);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new System.Drawing.Size(206, 22);
        txtUsername.TabIndex = 1;
        // 
        // panel1
        // 
        panel1.BackColor = System.Drawing.Color.FromArgb(((int)((byte)60)), ((int)((byte)110)), ((int)((byte)113)));
        panel1.Controls.Add(lblErrorMessage);
        panel1.Controls.Add(pictureBox1);
        panel1.Controls.Add(label2);
        panel1.Controls.Add(label1);
        panel1.Controls.Add(btnLogin);
        panel1.Controls.Add(btnCancel);
        panel1.Controls.Add(txtUsername);
        panel1.Controls.Add(txtPassword);
        panel1.Dock = System.Windows.Forms.DockStyle.Right;
        panel1.Location = new System.Drawing.Point(589, 0);
        panel1.Name = "panel1";
        panel1.Size = new System.Drawing.Size(314, 511);
        panel1.TabIndex = 3;
        panel1.Paint += panel1_Paint;
        // 
        // lblErrorMessage
        // 
        lblErrorMessage.Anchor = System.Windows.Forms.AnchorStyles.Top;
        lblErrorMessage.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        lblErrorMessage.ForeColor = System.Drawing.Color.FromArgb(((int)((byte)35)), ((int)((byte)35)), ((int)((byte)35)));
        lblErrorMessage.Location = new System.Drawing.Point(7, 374);
        lblErrorMessage.Name = "lblErrorMessage";
        lblErrorMessage.Size = new System.Drawing.Size(300, 18);
        lblErrorMessage.TabIndex = 8;
        lblErrorMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // pictureBox1
        // 
        pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
        pictureBox1.Image = global::HotelBookingSystem.WinForms.Properties.Resources.Untitled;
        pictureBox1.InitialImage = global::HotelBookingSystem.WinForms.Properties.Resources.Untitled;
        pictureBox1.Location = new System.Drawing.Point(107, 58);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new System.Drawing.Size(100, 100);
        pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
        pictureBox1.TabIndex = 7;
        pictureBox1.TabStop = false;
        pictureBox1.Click += pictureBox1_Click;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label2.ForeColor = System.Drawing.Color.White;
        label2.Location = new System.Drawing.Point(115, 269);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(81, 19);
        label2.TabIndex = 6;
        label2.Text = "Password";
        label2.Click += label2_Click;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label1.ForeColor = System.Drawing.Color.White;
        label1.Location = new System.Drawing.Point(115, 194);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(83, 19);
        label1.TabIndex = 5;
        label1.Text = "Username";
        // 
        // btnLogin
        // 
        btnLogin.Anchor = System.Windows.Forms.AnchorStyles.Top;
        btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)((byte)40)), ((int)((byte)75)), ((int)((byte)99)));
        btnLogin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)((byte)192)), ((int)((byte)227)), ((int)((byte)219)));
        btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnLogin.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        btnLogin.ForeColor = System.Drawing.Color.White;
        btnLogin.Location = new System.Drawing.Point(54, 410);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new System.Drawing.Size(90, 32);
        btnLogin.TabIndex = 4;
        btnLogin.Text = "Log In";
        btnLogin.UseVisualStyleBackColor = false;
        // 
        // btnCancel
        // 
        btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Top;
        btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)((byte)40)), ((int)((byte)75)), ((int)((byte)99)));
        btnCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)((byte)192)), ((int)((byte)227)), ((int)((byte)219)));
        btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnCancel.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        btnCancel.ForeColor = System.Drawing.Color.White;
        btnCancel.Location = new System.Drawing.Point(170, 410);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new System.Drawing.Size(90, 32);
        btnCancel.TabIndex = 3;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = false;
        // 
        // lblWelcome
        // 
        lblWelcome.AutoSize = true;
        lblWelcome.Font = new System.Drawing.Font("Times New Roman", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        lblWelcome.ForeColor = System.Drawing.Color.White;
        lblWelcome.Location = new System.Drawing.Point(160, 205);
        lblWelcome.Name = "lblWelcome";
        lblWelcome.Size = new System.Drawing.Size(269, 73);
        lblWelcome.TabIndex = 4;
        lblWelcome.Text = "Welcome";
        lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // lblTitleDesc
        // 
        lblTitleDesc.AutoSize = true;
        lblTitleDesc.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)0));
        lblTitleDesc.ForeColor = System.Drawing.Color.White;
        lblTitleDesc.Location = new System.Drawing.Point(181, 278);
        lblTitleDesc.Name = "lblTitleDesc";
        lblTitleDesc.Size = new System.Drawing.Size(226, 27);
        lblTitleDesc.TabIndex = 5;
        lblTitleDesc.Text = "Hotel Booking System";
        // 
        // FormLogin
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(((int)((byte)35)), ((int)((byte)35)), ((int)((byte)35)));
        ClientSize = new System.Drawing.Size(903, 511);
        Controls.Add(lblTitleDesc);
        Controls.Add(lblWelcome);
        Controls.Add(panel1);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "FormLogin";
        Load += FormLogin_Load;
        panel1.ResumeLayout(false);
        panel1.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.Label lblErrorMessage;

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
}