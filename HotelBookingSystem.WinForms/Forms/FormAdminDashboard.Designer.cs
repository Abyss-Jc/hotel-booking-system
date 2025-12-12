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
        panelHeader = new System.Windows.Forms.Panel();
        lblWelcomeMsg = new System.Windows.Forms.Label();
        pictureBox1 = new System.Windows.Forms.PictureBox();
        btnLogOut = new System.Windows.Forms.Button();
        label5 = new System.Windows.Forms.Label();
        panelHotelDisplay = new System.Windows.Forms.Panel();
        lblHotelDisplay = new System.Windows.Forms.Label();
        tvHotels = new System.Windows.Forms.TreeView();
        panelContextActions = new System.Windows.Forms.Panel();
        lblCreatorTitle = new System.Windows.Forms.Label();
        pgCreator = new System.Windows.Forms.PropertyGrid();
        flpActions = new System.Windows.Forms.FlowLayoutPanel();
        pgMain = new System.Windows.Forms.PropertyGrid();
        lblActionTitle = new System.Windows.Forms.Label();
        panel1 = new System.Windows.Forms.Panel();
        dataGridView1 = new System.Windows.Forms.DataGridView();
        panelHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
        panelHotelDisplay.SuspendLayout();
        panelContextActions.SuspendLayout();
        panel1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
        SuspendLayout();
        // 
        // panelHeader
        // 
        panelHeader.Controls.Add(lblWelcomeMsg);
        panelHeader.Controls.Add(pictureBox1);
        panelHeader.Controls.Add(btnLogOut);
        panelHeader.Controls.Add(label5);
        panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
        panelHeader.Font = new System.Drawing.Font("Yu Gothic UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        panelHeader.Location = new System.Drawing.Point(0, 0);
        panelHeader.Name = "panelHeader";
        panelHeader.Size = new System.Drawing.Size(1587, 100);
        panelHeader.TabIndex = 0;
        // 
        // lblWelcomeMsg
        // 
        lblWelcomeMsg.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        lblWelcomeMsg.ForeColor = System.Drawing.Color.White;
        lblWelcomeMsg.Location = new System.Drawing.Point(598, 55);
        lblWelcomeMsg.Name = "lblWelcomeMsg";
        lblWelcomeMsg.Size = new System.Drawing.Size(391, 26);
        lblWelcomeMsg.TabIndex = 5;
        lblWelcomeMsg.Text = "Welcome";
        lblWelcomeMsg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // pictureBox1
        // 
        pictureBox1.Image = global::HotelBookingSystem.WinForms.Properties.Resources.admin_alt;
        pictureBox1.Location = new System.Drawing.Point(20, 20);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new System.Drawing.Size(60, 60);
        pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        pictureBox1.TabIndex = 2;
        pictureBox1.TabStop = false;
        // 
        // btnLogOut
        // 
        btnLogOut.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        btnLogOut.BackgroundImage = global::HotelBookingSystem.WinForms.Properties.Resources.exit;
        btnLogOut.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
        btnLogOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnLogOut.ForeColor = System.Drawing.Color.FromArgb(((int)((byte)40)), ((int)((byte)75)), ((int)((byte)99)));
        btnLogOut.Location = new System.Drawing.Point(1527, 30);
        btnLogOut.Name = "btnLogOut";
        btnLogOut.Size = new System.Drawing.Size(40, 40);
        btnLogOut.TabIndex = 1;
        btnLogOut.UseVisualStyleBackColor = true;
        // 
        // label5
        // 
        label5.Anchor = System.Windows.Forms.AnchorStyles.None;
        label5.Font = new System.Drawing.Font("Yu Gothic UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label5.ForeColor = System.Drawing.Color.White;
        label5.Location = new System.Drawing.Point(694, 20);
        label5.Name = "label5";
        label5.Size = new System.Drawing.Size(199, 35);
        label5.TabIndex = 0;
        label5.Text = "Admin Dashboard";
        label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // panelHotelDisplay
        // 
        panelHotelDisplay.BackColor = System.Drawing.Color.FromArgb(((int)((byte)53)), ((int)((byte)53)), ((int)((byte)53)));
        panelHotelDisplay.Controls.Add(lblHotelDisplay);
        panelHotelDisplay.Controls.Add(tvHotels);
        panelHotelDisplay.Dock = System.Windows.Forms.DockStyle.Left;
        panelHotelDisplay.Location = new System.Drawing.Point(0, 100);
        panelHotelDisplay.Name = "panelHotelDisplay";
        panelHotelDisplay.Size = new System.Drawing.Size(297, 740);
        panelHotelDisplay.TabIndex = 1;
        // 
        // lblHotelDisplay
        // 
        lblHotelDisplay.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        lblHotelDisplay.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        lblHotelDisplay.Location = new System.Drawing.Point(22, 25);
        lblHotelDisplay.Name = "lblHotelDisplay";
        lblHotelDisplay.Size = new System.Drawing.Size(251, 23);
        lblHotelDisplay.TabIndex = 1;
        lblHotelDisplay.Text = "Manage Hotels";
        lblHotelDisplay.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // tvHotels
        // 
        tvHotels.BackColor = System.Drawing.SystemColors.ControlDarkDark;
        tvHotels.BorderStyle = System.Windows.Forms.BorderStyle.None;
        tvHotels.Font = new System.Drawing.Font("Yu Gothic UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        tvHotels.ForeColor = System.Drawing.Color.White;
        tvHotels.Location = new System.Drawing.Point(22, 63);
        tvHotels.Name = "tvHotels";
        tvHotels.Size = new System.Drawing.Size(251, 607);
        tvHotels.TabIndex = 0;
        tvHotels.AfterSelect += tvHotels_AfterSelect;
        // 
        // panelContextActions
        // 
        panelContextActions.BackColor = System.Drawing.Color.FromArgb(((int)((byte)53)), ((int)((byte)53)), ((int)((byte)53)));
        panelContextActions.Controls.Add(lblCreatorTitle);
        panelContextActions.Controls.Add(pgCreator);
        panelContextActions.Controls.Add(flpActions);
        panelContextActions.Controls.Add(pgMain);
        panelContextActions.Controls.Add(lblActionTitle);
        panelContextActions.Location = new System.Drawing.Point(303, 100);
        panelContextActions.Name = "panelContextActions";
        panelContextActions.Size = new System.Drawing.Size(592, 740);
        panelContextActions.TabIndex = 2;
        // 
        // lblCreatorTitle
        // 
        lblCreatorTitle.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        lblCreatorTitle.ForeColor = System.Drawing.Color.White;
        lblCreatorTitle.Location = new System.Drawing.Point(124, 400);
        lblCreatorTitle.Name = "lblCreatorTitle";
        lblCreatorTitle.Size = new System.Drawing.Size(343, 23);
        lblCreatorTitle.TabIndex = 4;
        lblCreatorTitle.Text = "Nothing to create";
        lblCreatorTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // pgCreator
        // 
        pgCreator.Location = new System.Drawing.Point(124, 430);
        pgCreator.Name = "pgCreator";
        pgCreator.Size = new System.Drawing.Size(343, 284);
        pgCreator.TabIndex = 3;
        pgCreator.ViewBackColor = System.Drawing.Color.FromArgb(((int)((byte)217)), ((int)((byte)217)), ((int)((byte)217)));
        // 
        // flpActions
        // 
        flpActions.BackColor = System.Drawing.SystemColors.ControlDarkDark;
        flpActions.Location = new System.Drawing.Point(400, 62);
        flpActions.Name = "flpActions";
        flpActions.Size = new System.Drawing.Size(175, 318);
        flpActions.TabIndex = 2;
        // 
        // pgMain
        // 
        pgMain.CommandsBackColor = System.Drawing.Color.FromArgb(((int)((byte)53)), ((int)((byte)53)), ((int)((byte)53)));
        pgMain.HelpBackColor = System.Drawing.Color.White;
        pgMain.HelpForeColor = System.Drawing.Color.Black;
        pgMain.Location = new System.Drawing.Point(18, 62);
        pgMain.Name = "pgMain";
        pgMain.Size = new System.Drawing.Size(372, 318);
        pgMain.TabIndex = 1;
        pgMain.ViewBackColor = System.Drawing.Color.FromArgb(((int)((byte)217)), ((int)((byte)217)), ((int)((byte)217)));
        // 
        // lblActionTitle
        // 
        lblActionTitle.Font = new System.Drawing.Font("Cambria", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        lblActionTitle.ForeColor = System.Drawing.Color.White;
        lblActionTitle.Location = new System.Drawing.Point(47, 24);
        lblActionTitle.Name = "lblActionTitle";
        lblActionTitle.Size = new System.Drawing.Size(498, 26);
        lblActionTitle.TabIndex = 0;
        lblActionTitle.Text = "No actions available";
        lblActionTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // panel1
        // 
        panel1.BackColor = System.Drawing.Color.FromArgb(((int)((byte)53)), ((int)((byte)53)), ((int)((byte)53)));
        panel1.Controls.Add(dataGridView1);
        panel1.Dock = System.Windows.Forms.DockStyle.Right;
        panel1.Location = new System.Drawing.Point(901, 100);
        panel1.Name = "panel1";
        panel1.Size = new System.Drawing.Size(686, 740);
        panel1.TabIndex = 3;
        // 
        // dataGridView1
        // 
        dataGridView1.Location = new System.Drawing.Point(15, 192);
        dataGridView1.Name = "dataGridView1";
        dataGridView1.Size = new System.Drawing.Size(659, 429);
        dataGridView1.TabIndex = 0;
        // 
        // FormAdminDashboard
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(((int)((byte)40)), ((int)((byte)75)), ((int)((byte)99)));
        ClientSize = new System.Drawing.Size(1587, 840);
        Controls.Add(panel1);
        Controls.Add(panelContextActions);
        Controls.Add(panelHotelDisplay);
        Controls.Add(panelHeader);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "FormAdminDashboard";
        panelHeader.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
        panelHotelDisplay.ResumeLayout(false);
        panelContextActions.ResumeLayout(false);
        panel1.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.DataGridView dataGridView1;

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
}