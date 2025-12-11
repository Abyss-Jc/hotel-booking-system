using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.Application.Interfaces;
using HotelBookingSystem.WinForms.Presenters;
using HotelBookingSystem.WinForms.Views;
using Microsoft.Extensions.DependencyInjection;

namespace HotelBookingSystem.WinForms.Forms;

public partial class FormLogin : Form, ILoginView

{
    
    
    private readonly LoginPresenter _presenter;

    public string Username
    {
        get => txtUsername.Text;
        set => txtUsername.Text = value;
    }
    
    public string Password
    {
        get => txtPassword.Text;
        set => txtPassword.Text = value;
    }

    public string ErrorMessage
    {
        set => lblErrorMessage.Text = value;
    }
    
    public event EventHandler? LoginClick;
    public event EventHandler? CancelClick;
    
    public void ShowAdminDashboard(UserDto user)
    {
        var adminDashboardForm = Program.ServiceProvider.GetRequiredService<FormAdminDashboard>();
        adminDashboardForm.SetCurrentUser(user);
        adminDashboardForm.Show();
    }

    public void ShowCustomerDashboard(UserDto user)
    {
        var customerDashboardForm = Program.ServiceProvider.GetRequiredService<FormCustomerDashboard>();
        
        
        customerDashboardForm.SetCurrentUser(user);
        customerDashboardForm.Show();
        Hide();
    }
    
    public void ShowRegisterForm()
    {
        var registerForm = Program.ServiceProvider.GetRequiredService<FormRegister>();
        registerForm.Show();
        Hide();
    }
    
    
    
    public FormLogin(IUserService userService)
    {
        InitializeComponent();
        _presenter = new LoginPresenter(this, userService);
        btnCancel.Click += (s, e) => CancelClick?.Invoke(this, EventArgs.Empty);
        btnLogin.Click += (s, e) => LoginClick?.Invoke(this, EventArgs.Empty);
        btnRegister.Click += (s, e) => ShowRegisterForm();
    }

    private void FormLogin_Load(object sender, EventArgs e)
    {

    }

    private void panel1_Paint(object sender, PaintEventArgs e)
    {

    }

    private void textBox2_TextChanged(object sender, EventArgs e)
    {

    }

    private void label2_Click(object sender, EventArgs e)
    {

    }

    private void imgUserIcon_Click(object sender, EventArgs e)
    {

    }

    private void pictureBox1_Click(object sender, EventArgs e)
    {

    }
}