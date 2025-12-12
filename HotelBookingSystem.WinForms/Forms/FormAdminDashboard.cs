using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.Application.Interfaces;
using HotelBookingSystem.WinForms.Helpers;
using HotelBookingSystem.WinForms.Presenters;
using HotelBookingSystem.WinForms.Views;
using Microsoft.Extensions.DependencyInjection;

namespace HotelBookingSystem.WinForms.Forms;

public partial class FormAdminDashboard : Form, IAdminDashboardView

{
    private readonly AdminDashboardPresenter _presenter;

    private UserDto _currentUser = new();
    public event TreeViewCancelEventHandler? NodeExpanded;
    public event TreeViewEventHandler? NodeSelected;


    public event EventHandler? LoadDashboard;
    
    public event EventHandler? PromoteUserClick;

    private readonly FormLogin _loginForm;


    public FormAdminDashboard(FormLogin loginForm)
    {
        InitializeComponent();

        SetupEventHandlers();

        _presenter = GetPresenter();
        _loginForm = loginForm;
    }


    private AdminDashboardPresenter GetPresenter()
    {
        return new AdminDashboardPresenter(
            this,
            Program.ServiceProvider.GetRequiredService<IHotelService>(),
            Program.ServiceProvider.GetRequiredService<IRoomService>(),
            Program.ServiceProvider.GetRequiredService<IFloorService>(),
            Program.ServiceProvider.GetRequiredService<IAssetService>(),
            Program.ServiceProvider.GetRequiredService<IRoomAssetService>(),
            Program.ServiceProvider.GetRequiredService<IBookingService>(),
            Program.ServiceProvider.GetRequiredService<IFoodOrderService>(),
            Program.ServiceProvider.GetRequiredService<IRoomTypeService>(),
            Program.ServiceProvider.GetRequiredService<IFoodOptionService>(),
            Program.ServiceProvider.GetRequiredService<IUserService>(),
            _currentUser.UserId
        );
    }


    public void ConfigureUsersGrid()
    {
        dgvUsers.AutoGenerateColumns = false;
        dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvUsers.MultiSelect = false;
        dgvUsers.Columns.Clear();

        dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Username",
            HeaderText = "Username",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });

        dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Email",
            HeaderText = "Email",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });

        dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "FirstName",
            HeaderText = "First Name",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });

        dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "LastName",
            HeaderText = "Last Name",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });

        dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Phone",
            HeaderText = "Phone",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });

        dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "RolesSummary",
            HeaderText = "Roles",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        });
        
    }




    public UserDto? SelectedUserInGrid
    {
        get
        {
            if (dgvUsers.SelectedRows.Count > 0)
                return dgvUsers.SelectedRows[0].DataBoundItem as UserDto;
            return null;
        }
    }

    public void LoadUserGrid(List<UserDto> users)
    {
        dgvUsers.DataSource = null;
        dgvUsers.DataSource = users;
        
    }

    private void BtnLogOut_Click(object? sender, EventArgs e)
    {

        _loginForm.Show();
        Close();
    }
    public void HideActionPanel()
    {
        panelContextActions.Visible = false;
    }

    public void UpdateCreatorPanel(string title, object? data)
    {
        lblCreatorTitle.Text = title;
        pgCreator.SelectedObject = data;
    }
    public void UpdateActionPanel(string title, object? data, List<DashboardAction> actions)
    {
        panelContextActions.Visible = true;

        lblActionTitle.Text = title;
        pgMain.SelectedObject = data;

        flpActions.Controls.Clear();

        foreach (var action in actions)
        {
            var btn = new Button
            {
                Text = action.Text,
                AutoSize = true,
                Height = 25,
                BackColor = Color.FromArgb(60, 110, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(5)
            };
            btn.Click += action.OnClick;
            flpActions.Controls.Add(btn);
        }
    }

    public bool ConfirmAction(string title, string message)
    {
        var result = MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        return result == DialogResult.Yes;
    }

    public string PromptForInput(string title, string message)
    {
        using (var prompt = new Form())
        {
            prompt.Width = 400;
            prompt.Height = 200;
            prompt.Text = title;

            var lblMessage = new Label() { Left = 20, Top = 20, Text = message, Width = 340 };
            var txtInput = new TextBox() { Left = 20, Top = 60, Width = 340 };
            var btnOk = new Button() { Text = "OK", Left = 200, Width = 80, Top = 100, DialogResult = DialogResult.OK };
            var btnCancel = new Button()
            { Text = "Cancel", Left = 280, Width = 80, Top = 100, DialogResult = DialogResult.Cancel };

            prompt.Controls.Add(lblMessage);
            prompt.Controls.Add(txtInput);
            prompt.Controls.Add(btnOk);
            prompt.Controls.Add(btnCancel);
            prompt.AcceptButton = btnOk;
            prompt.CancelButton = btnCancel;

            var result = prompt.ShowDialog();
            return result == DialogResult.OK ? txtInput.Text : string.Empty;
        }
    }

    public void SetCurrentUser(UserDto user)
    {
        _currentUser = user;
    }

    public void ShowMessage(string message)
    {
        MessageBox.Show(message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }


    private void SetupEventHandlers()
    {
        tvHotels.BeforeExpand += (s, e) => NodeExpanded?.Invoke(s, e);
        tvHotels.AfterSelect += (s, e) => NodeSelected?.Invoke(s, e);
        btnLogOut.Click += BtnLogOut_Click;
        this.Load += (s, e) => LoadDashboard?.Invoke(s, e);
        
        
        menuItemPromote.Click += (s, e) => PromoteUserClick?.Invoke(s, e);
    }

    public void AddNodeTo(TreeNode? parentNode, TreeNode childNode)
    {
        if (parentNode == null)
        {
            tvHotels.Nodes.Add(childNode);
        }
        else
        {
            parentNode.Nodes.Add(childNode);
        }
    }

    public void ClearTreeView()
    {
        tvHotels.Nodes.Clear();
    }

    public void ClearChildren(TreeNode parentNode)
    {
        parentNode.Nodes.Clear();
    }

    public void UpdateNodeTag(TreeNode node, NodeData newData)
    {
        node.Tag = newData;
    }

    public void AddRootNode(TreeNode node)
    {
        tvHotels.Nodes.Add(node);
    }


    public void ShowError(string message)
    {
        MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void tvHotels_AfterSelect(object sender, TreeViewEventArgs e)
    {

    }

    private void dgvUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {

    }
}