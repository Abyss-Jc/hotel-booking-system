using HotelBookingSystem.Application.Interfaces;
using HotelBookingSystem.WinForms.Presenters;
using HotelBookingSystem.WinForms.Views;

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
    
    
    
    
    
    public FormLogin(IUserService userService)
    {
        InitializeComponent();
        _presenter = new LoginPresenter(this, userService);
        btnCancel.Click += (s, e) => CancelClick?.Invoke(this, EventArgs.Empty);
        btnLogin.Click += (s, e) => LoginClick?.Invoke(this, EventArgs.Empty);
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