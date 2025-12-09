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
        label5 = new System.Windows.Forms.Label();
        panelHotelDisplay = new System.Windows.Forms.Panel();
        btnAddHotel = new System.Windows.Forms.Button();
        lblHotelDisplay = new System.Windows.Forms.Label();
        tvHotels = new System.Windows.Forms.TreeView();
        panelContextActions = new System.Windows.Forms.Panel();
        lblCreatorTitle = new System.Windows.Forms.Label();
        pgCreator = new System.Windows.Forms.PropertyGrid();
        flpActions = new System.Windows.Forms.FlowLayoutPanel();
        pgMain = new System.Windows.Forms.PropertyGrid();
        lblActionTitle = new System.Windows.Forms.Label();
        panelHeader.SuspendLayout();
        panelHotelDisplay.SuspendLayout();
        panelContextActions.SuspendLayout();
        SuspendLayout();
        // 
        // panelHeader
        // 
        panelHeader.Controls.Add(label5);
        panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
        panelHeader.Font = new System.Drawing.Font("Yu Gothic UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)0));
        panelHeader.Location = new System.Drawing.Point(0, 0);
        panelHeader.Name = "panelHeader";
        panelHeader.Size = new System.Drawing.Size(1587, 102);
        panelHeader.TabIndex = 0;
        // 
        // label5
        // 
        label5.ForeColor = System.Drawing.Color.White;
        label5.Location = new System.Drawing.Point(786, 31);
        label5.Name = "label5";
        label5.Size = new System.Drawing.Size(113, 35);
        label5.TabIndex = 0;
        label5.Text = "Admin Dashboard";
        // 
        // panelHotelDisplay
        // 
        panelHotelDisplay.BackColor = System.Drawing.Color.FromArgb(((int)((byte)53)), ((int)((byte)53)), ((int)((byte)53)));
        panelHotelDisplay.Controls.Add(btnAddHotel);
        panelHotelDisplay.Controls.Add(lblHotelDisplay);
        panelHotelDisplay.Controls.Add(tvHotels);
        panelHotelDisplay.Dock = System.Windows.Forms.DockStyle.Left;
        panelHotelDisplay.Location = new System.Drawing.Point(0, 102);
        panelHotelDisplay.Name = "panelHotelDisplay";
        panelHotelDisplay.Size = new System.Drawing.Size(297, 738);
        panelHotelDisplay.TabIndex = 1;
        // 
        // btnAddHotel
        // 
        btnAddHotel.BackColor = System.Drawing.Color.FromArgb(((int)((byte)60)), ((int)((byte)110)), ((int)((byte)113)));
        btnAddHotel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnAddHotel.ForeColor = System.Drawing.Color.White;
        btnAddHotel.Location = new System.Drawing.Point(22, 698);
        btnAddHotel.Name = "btnAddHotel";
        btnAddHotel.Size = new System.Drawing.Size(101, 28);
        btnAddHotel.TabIndex = 5;
        btnAddHotel.Text = "Add New Hotel";
        btnAddHotel.UseVisualStyleBackColor = false;
        // 
        // lblHotelDisplay
        // 
        lblHotelDisplay.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
        lblHotelDisplay.Location = new System.Drawing.Point(100, 25);
        lblHotelDisplay.Name = "lblHotelDisplay";
        lblHotelDisplay.Size = new System.Drawing.Size(105, 23);
        lblHotelDisplay.TabIndex = 1;
        lblHotelDisplay.Text = "Manage Hotels";
        lblHotelDisplay.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // tvHotels
        // 
        tvHotels.BackColor = System.Drawing.Color.FromArgb(((int)((byte)217)), ((int)((byte)217)), ((int)((byte)217)));
        tvHotels.BorderStyle = System.Windows.Forms.BorderStyle.None;
        tvHotels.Font = new System.Drawing.Font("Yu Gothic UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        tvHotels.ForeColor = System.Drawing.Color.Black;
        tvHotels.Location = new System.Drawing.Point(22, 63);
        tvHotels.Name = "tvHotels";
        tvHotels.Size = new System.Drawing.Size(251, 607);
        tvHotels.TabIndex = 0;
        // 
        // panelContextActions
        // 
        panelContextActions.BackColor = System.Drawing.Color.FromArgb(((int)((byte)53)), ((int)((byte)53)), ((int)((byte)53)));
        panelContextActions.Controls.Add(lblCreatorTitle);
        panelContextActions.Controls.Add(pgCreator);
        panelContextActions.Controls.Add(flpActions);
        panelContextActions.Controls.Add(pgMain);
        panelContextActions.Controls.Add(lblActionTitle);
        panelContextActions.Location = new System.Drawing.Point(303, 103);
        panelContextActions.Name = "panelContextActions";
        panelContextActions.Size = new System.Drawing.Size(527, 737);
        panelContextActions.TabIndex = 2;
        // 
        // lblCreatorTitle
        // 
        lblCreatorTitle.ForeColor = System.Drawing.Color.White;
        lblCreatorTitle.Location = new System.Drawing.Point(16, 348);
        lblCreatorTitle.Name = "lblCreatorTitle";
        lblCreatorTitle.Size = new System.Drawing.Size(343, 23);
        lblCreatorTitle.TabIndex = 4;
        lblCreatorTitle.Text = "Nothing to create";
        lblCreatorTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // pgCreator
        // 
        pgCreator.Location = new System.Drawing.Point(16, 385);
        pgCreator.Name = "pgCreator";
        pgCreator.Size = new System.Drawing.Size(343, 284);
        pgCreator.TabIndex = 3;
        pgCreator.ViewBackColor = System.Drawing.Color.FromArgb(((int)((byte)217)), ((int)((byte)217)), ((int)((byte)217)));
        // 
        // flpActions
        // 
        flpActions.BackColor = System.Drawing.Color.FromArgb(((int)((byte)217)), ((int)((byte)217)), ((int)((byte)217)));
        flpActions.Location = new System.Drawing.Point(365, 62);
        flpActions.Name = "flpActions";
        flpActions.Size = new System.Drawing.Size(145, 254);
        flpActions.TabIndex = 2;
        // 
        // pgMain
        // 
        pgMain.Location = new System.Drawing.Point(16, 62);
        pgMain.Name = "pgMain";
        pgMain.Size = new System.Drawing.Size(343, 254);
        pgMain.TabIndex = 1;
        pgMain.ViewBackColor = System.Drawing.Color.FromArgb(((int)((byte)217)), ((int)((byte)217)), ((int)((byte)217)));
        // 
        // lblActionTitle
        // 
        lblActionTitle.ForeColor = System.Drawing.Color.White;
        lblActionTitle.Location = new System.Drawing.Point(16, 24);
        lblActionTitle.Name = "lblActionTitle";
        lblActionTitle.Size = new System.Drawing.Size(343, 26);
        lblActionTitle.TabIndex = 0;
        lblActionTitle.Text = "No actions available";
        lblActionTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // FormAdminDashboard
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(((int)((byte)40)), ((int)((byte)75)), ((int)((byte)99)));
        ClientSize = new System.Drawing.Size(1587, 840);
        Controls.Add(panelContextActions);
        Controls.Add(panelHotelDisplay);
        Controls.Add(panelHeader);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "FormAdminDashboard";
        panelHeader.ResumeLayout(false);
        panelHotelDisplay.ResumeLayout(false);
        panelContextActions.ResumeLayout(false);
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label lblCreatorTitle;

    private System.Windows.Forms.PropertyGrid pgCreator;

    private System.Windows.Forms.FlowLayoutPanel flpActions;

    private System.Windows.Forms.PropertyGrid pgMain;

    private System.Windows.Forms.Label lblActionTitle;

    private System.Windows.Forms.Panel panelContextActions;

    private System.Windows.Forms.Button btnAddHotel;

    private System.Windows.Forms.Label label5;


    private System.Windows.Forms.Label lblHotelDisplay;

    private System.Windows.Forms.TreeView tvHotels;

   

    private System.Windows.Forms.Panel panelHotelDisplay;

    private System.Windows.Forms.Panel panelHeader;

    #endregion
}