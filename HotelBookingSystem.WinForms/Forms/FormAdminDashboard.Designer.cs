using System.ComponentModel;

namespace HotelBookingSystem.WinForms.Forms;

partial class FormAdminDashboard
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
        components = new Container();
        panelHeader = new Panel();
        lblWelcomeMsg = new Label();
        pictureBox1 = new PictureBox();
        btnLogOut = new Button();
        label5 = new Label();
        panelHotelDisplay = new Panel();
        lblHotelDisplay = new Label();
        tvHotels = new TreeView();
        panelContextActions = new Panel();
        lblCreatorTitle = new Label();
        pgCreator = new PropertyGrid();
        flpActions = new FlowLayoutPanel();
        pgMain = new PropertyGrid();
        lblActionTitle = new Label();
        panel1 = new Panel();
        label1 = new Label();
        dgvUsers = new DataGridView();
        ctxUserMenu = new ContextMenuStrip(components);
        menuItemPromote = new ToolStripMenuItem();
        panelHeader.SuspendLayout();
        ((ISupportInitialize)pictureBox1).BeginInit();
        panelHotelDisplay.SuspendLayout();
        panelContextActions.SuspendLayout();
        panel1.SuspendLayout();
        ((ISupportInitialize)dgvUsers).BeginInit();
        ctxUserMenu.SuspendLayout();
        SuspendLayout();
        // 
        // panelHeader
        // 
        panelHeader.Controls.Add(lblWelcomeMsg);
        panelHeader.Controls.Add(pictureBox1);
        panelHeader.Controls.Add(btnLogOut);
        panelHeader.Controls.Add(label5);
        panelHeader.Dock = DockStyle.Top;
        panelHeader.Font = new Font("Yu Gothic UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        panelHeader.Location = new Point(0, 0);
        panelHeader.Name = "panelHeader";
        panelHeader.Size = new Size(1587, 100);
        panelHeader.TabIndex = 0;
        // 
        // lblWelcomeMsg
        // 
        lblWelcomeMsg.Font = new Font("Cambria", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblWelcomeMsg.ForeColor = Color.White;
        lblWelcomeMsg.Location = new Point(598, 55);
        lblWelcomeMsg.Name = "lblWelcomeMsg";
        lblWelcomeMsg.Size = new Size(391, 26);
        lblWelcomeMsg.TabIndex = 5;
        lblWelcomeMsg.Text = "Welcome";
        lblWelcomeMsg.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pictureBox1
        // 
        pictureBox1.Image = Properties.Resources.admin_alt;
        pictureBox1.Location = new Point(20, 20);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new Size(60, 60);
        pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBox1.TabIndex = 2;
        pictureBox1.TabStop = false;
        // 
        // btnLogOut
        // 
        btnLogOut.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnLogOut.BackgroundImage = Properties.Resources.exit;
        btnLogOut.BackgroundImageLayout = ImageLayout.Zoom;
        btnLogOut.FlatStyle = FlatStyle.Flat;
        btnLogOut.ForeColor = Color.FromArgb(40, 75, 99);
        btnLogOut.Location = new Point(1527, 30);
        btnLogOut.Name = "btnLogOut";
        btnLogOut.Size = new Size(40, 40);
        btnLogOut.TabIndex = 1;
        btnLogOut.UseVisualStyleBackColor = true;
        // 
        // label5
        // 
        label5.Anchor = AnchorStyles.None;
        label5.Font = new Font("Yu Gothic UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
        label5.ForeColor = Color.White;
        label5.Location = new Point(694, 20);
        label5.Name = "label5";
        label5.Size = new Size(199, 35);
        label5.TabIndex = 0;
        label5.Text = "Admin Dashboard";
        label5.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // panelHotelDisplay
        // 
        panelHotelDisplay.BackColor = Color.FromArgb(53, 53, 53);
        panelHotelDisplay.Controls.Add(lblHotelDisplay);
        panelHotelDisplay.Controls.Add(tvHotels);
        panelHotelDisplay.Dock = DockStyle.Left;
        panelHotelDisplay.Location = new Point(0, 100);
        panelHotelDisplay.Name = "panelHotelDisplay";
        panelHotelDisplay.Size = new Size(297, 740);
        panelHotelDisplay.TabIndex = 1;
        // 
        // lblHotelDisplay
        // 
        lblHotelDisplay.Font = new Font("Cambria", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblHotelDisplay.ForeColor = SystemColors.ButtonHighlight;
        lblHotelDisplay.Location = new Point(22, 25);
        lblHotelDisplay.Name = "lblHotelDisplay";
        lblHotelDisplay.Size = new Size(251, 23);
        lblHotelDisplay.TabIndex = 1;
        lblHotelDisplay.Text = "Manage Hotels";
        lblHotelDisplay.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // tvHotels
        // 
        tvHotels.BackColor = SystemColors.ControlDarkDark;
        tvHotels.BorderStyle = BorderStyle.None;
        tvHotels.Font = new Font("Yu Gothic UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        tvHotels.ForeColor = Color.White;
        tvHotels.Location = new Point(22, 63);
        tvHotels.Name = "tvHotels";
        tvHotels.Size = new Size(251, 607);
        tvHotels.TabIndex = 0;
        tvHotels.AfterSelect += tvHotels_AfterSelect;
        // 
        // panelContextActions
        // 
        panelContextActions.BackColor = Color.FromArgb(53, 53, 53);
        panelContextActions.Controls.Add(lblCreatorTitle);
        panelContextActions.Controls.Add(pgCreator);
        panelContextActions.Controls.Add(flpActions);
        panelContextActions.Controls.Add(pgMain);
        panelContextActions.Controls.Add(lblActionTitle);
        panelContextActions.Location = new Point(303, 100);
        panelContextActions.Name = "panelContextActions";
        panelContextActions.Size = new Size(592, 740);
        panelContextActions.TabIndex = 2;
        // 
        // lblCreatorTitle
        // 
        lblCreatorTitle.Font = new Font("Cambria", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblCreatorTitle.ForeColor = Color.White;
        lblCreatorTitle.Location = new Point(124, 400);
        lblCreatorTitle.Name = "lblCreatorTitle";
        lblCreatorTitle.Size = new Size(343, 23);
        lblCreatorTitle.TabIndex = 4;
        lblCreatorTitle.Text = "Nothing to create";
        lblCreatorTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pgCreator
        // 
        pgCreator.Location = new Point(124, 430);
        pgCreator.Name = "pgCreator";
        pgCreator.Size = new Size(343, 284);
        pgCreator.TabIndex = 3;
        pgCreator.ViewBackColor = Color.FromArgb(217, 217, 217);
        // 
        // flpActions
        // 
        flpActions.BackColor = SystemColors.ControlDarkDark;
        flpActions.Location = new Point(400, 62);
        flpActions.Name = "flpActions";
        flpActions.Size = new Size(175, 318);
        flpActions.TabIndex = 2;
        // 
        // pgMain
        // 
        pgMain.CommandsBackColor = Color.FromArgb(53, 53, 53);
        pgMain.HelpBackColor = Color.White;
        pgMain.HelpForeColor = Color.Black;
        pgMain.Location = new Point(18, 62);
        pgMain.Name = "pgMain";
        pgMain.Size = new Size(372, 318);
        pgMain.TabIndex = 1;
        pgMain.ViewBackColor = Color.FromArgb(217, 217, 217);
        // 
        // lblActionTitle
        // 
        lblActionTitle.Font = new Font("Cambria", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblActionTitle.ForeColor = Color.White;
        lblActionTitle.Location = new Point(47, 24);
        lblActionTitle.Name = "lblActionTitle";
        lblActionTitle.Size = new Size(498, 26);
        lblActionTitle.TabIndex = 0;
        lblActionTitle.Text = "No actions available";
        lblActionTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // panel1
        // 
        panel1.BackColor = Color.FromArgb(53, 53, 53);
        panel1.Controls.Add(label1);
        panel1.Controls.Add(dgvUsers);
        panel1.Dock = DockStyle.Right;
        panel1.Location = new Point(901, 100);
        panel1.Name = "panel1";
        panel1.Size = new Size(686, 740);
        panel1.TabIndex = 3;
        // 
        // label1
        // 
        label1.Font = new Font("Cambria", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        label1.ForeColor = Color.White;
        label1.Location = new Point(3, 25);
        label1.Name = "label1";
        label1.Size = new Size(683, 26);
        label1.TabIndex = 1;
        label1.Text = "Registered users";
        label1.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // dgvUsers
        // 
        dgvUsers.ContextMenuStrip = ctxUserMenu;
        dgvUsers.Location = new Point(15, 62);
        dgvUsers.Name = "dgvUsers";
        dgvUsers.Size = new Size(659, 581);
        dgvUsers.TabIndex = 0;
        dgvUsers.CellContentClick += dgvUsers_CellContentClick;
        // 
        // ctxUserMenu
        // 
        ctxUserMenu.Items.AddRange(new ToolStripItem[] { menuItemPromote });
        ctxUserMenu.Name = "ctxUserMenu";
        ctxUserMenu.Size = new Size(183, 26);
        // 
        // menuItemPromote
        // 
        menuItemPromote.Name = "menuItemPromote";
        menuItemPromote.Size = new Size(182, 22);
        menuItemPromote.Text = "Promote to admin ⇮";
        // 
        // FormAdminDashboard
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(40, 75, 99);
        ClientSize = new Size(1587, 840);
        Controls.Add(panel1);
        Controls.Add(panelContextActions);
        Controls.Add(panelHotelDisplay);
        Controls.Add(panelHeader);
        FormBorderStyle = FormBorderStyle.None;
        Name = "FormAdminDashboard";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "FormAdminDashboard";
        panelHeader.ResumeLayout(false);
        ((ISupportInitialize)pictureBox1).EndInit();
        panelHotelDisplay.ResumeLayout(false);
        panelContextActions.ResumeLayout(false);
        panel1.ResumeLayout(false);
        ((ISupportInitialize)dgvUsers).EndInit();
        ctxUserMenu.ResumeLayout(false);
        ResumeLayout(false);
    }

    private System.Windows.Forms.ContextMenuStrip ctxUserMenu;

    private System.Windows.Forms.DataGridView dgvUsers;

    private System.Windows.Forms.PictureBox pictureBox1;

    private System.Windows.Forms.Button btnLogOut;

    private System.Windows.Forms.Label lblCreatorTitle;

    private System.Windows.Forms.PropertyGrid pgCreator;

    private System.Windows.Forms.FlowLayoutPanel flpActions;

    private System.Windows.Forms.PropertyGrid pgMain;

    private System.Windows.Forms.Label lblActionTitle;

    private System.Windows.Forms.Panel panelContextActions;

    private System.Windows.Forms.Label label5;


    private System.Windows.Forms.Label lblHotelDisplay;

    private System.Windows.Forms.TreeView tvHotels;

   

    private System.Windows.Forms.Panel panelHotelDisplay;

    private System.Windows.Forms.Panel panelHeader;

    #endregion

    private System.Windows.Forms.Panel panel1;
    private Label lblWelcomeMsg;
    private ToolStripMenuItem menuItemPromote;
    private Label label1;
}