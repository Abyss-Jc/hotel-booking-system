using HotelBookingSystem.Application.Interfaces;
using HotelBookingSystem.WinForms.Presenters;
using HotelBookingSystem.WinForms.Views;
using Microsoft.Extensions.DependencyInjection;

namespace HotelBookingSystem.WinForms.Forms;

public partial class FormRegister : Form, IRegisterView
{

    private readonly RegisterPresenter _presenter;
    private readonly ILoginView _loginView;
    public FormRegister(FormLogin loginView)
    {
        _loginView = loginView;
        InitializeComponent();
        SetupEventHandlers();
        _presenter = GetPresenter();

    }
    
    private RegisterPresenter GetPresenter()
    {
        return new RegisterPresenter(
            this,
            Program.ServiceProvider.GetRequiredService<IUserService>()
        );
    }
    public void SetupEventHandlers()
    {
        btnRegister.Click += (s, e) => RegisterClick?.Invoke(this, EventArgs.Empty);
        btnCancel.Click += (s, e) => CancelClick?.Invoke(this, EventArgs.Empty);
        Load += (s, e) => LoadDashboard?.Invoke(this, EventArgs.Empty);
    }

    public void ShowLoginView()
    {
        _loginView.Show();
        Close();
    }
    
    public void ShowMessage(string message)
    {
        MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void label5_Click(object sender, EventArgs e)
    {

    }

    public string Username
    {
        get => txtUsername.Text;
        set => txtUsername.Text = value;
    }
    
    public string Email
    {
        get => txtEmail.Text;
        set => txtEmail.Text = value;
    }
    
    public string FirstName
    {
        get => txtFirstName.Text;
        set => txtFirstName.Text = value;
    }
    
    public string LastName
    {
        get => txtLastName.Text;
        set => txtLastName.Text = value;
    }
    
    public string PhoneNumber
    {
        get => txtPhoneNumber.Text;
        set => txtPhoneNumber.Text = value;
    }

    public string Password
    {
        get => txtPassword.Text;
        set => txtPassword.Text = value;
    }
    public string ConfirmPassword
    {
        get => txtConfirmPassword.Text;
        set => txtConfirmPassword.Text = value;
    }

    public string ErrorMessage { set => lblErrorMessage.Text = value; }

    public event EventHandler? LoadDashboard;
    public event EventHandler? RegisterClick;
    public event EventHandler? CancelClick;
}