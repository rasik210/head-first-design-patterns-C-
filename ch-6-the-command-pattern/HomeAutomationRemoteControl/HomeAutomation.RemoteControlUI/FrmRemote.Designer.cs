namespace HomeAutomation.RemoteControl;

partial class FrmRemote
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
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
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        grpBoxMain = new GroupBox();
        lblHotTub = new Label();
        lblGardenLight = new Label();
        lblGarageDoor = new Label();
        lblFaucetControl = new Label();
        lblCeilingLight = new Label();
        lblCeilingFan = new Label();
        lblDeviceRow1 = new Label();
        btnRow4On = new Button();
        btnRow7On = new Button();
        btnRow7Off = new Button();
        btnRow6On = new Button();
        btnRow6Off = new Button();
        btnRow5On = new Button();
        btnRow5Off = new Button();
        btnRow3Off = new Button();
        btnRow4Off = new Button();
        btnRow3On = new Button();
        btnRow2On = new Button();
        btnRow2Off = new Button();
        btnRow1On = new Button();
        btnRow1Off = new Button();
        btnUndo = new Button();
        grpBoxMain.SuspendLayout();
        SuspendLayout();
        // 
        // grpBoxMain
        // 
        grpBoxMain.Controls.Add(lblHotTub);
        grpBoxMain.Controls.Add(lblGardenLight);
        grpBoxMain.Controls.Add(lblGarageDoor);
        grpBoxMain.Controls.Add(lblFaucetControl);
        grpBoxMain.Controls.Add(lblCeilingLight);
        grpBoxMain.Controls.Add(lblCeilingFan);
        grpBoxMain.Controls.Add(lblDeviceRow1);
        grpBoxMain.Controls.Add(btnRow4On);
        grpBoxMain.Controls.Add(btnRow7On);
        grpBoxMain.Controls.Add(btnRow7Off);
        grpBoxMain.Controls.Add(btnRow6On);
        grpBoxMain.Controls.Add(btnRow6Off);
        grpBoxMain.Controls.Add(btnRow5On);
        grpBoxMain.Controls.Add(btnRow5Off);
        grpBoxMain.Controls.Add(btnRow3Off);
        grpBoxMain.Controls.Add(btnRow4Off);
        grpBoxMain.Controls.Add(btnRow3On);
        grpBoxMain.Controls.Add(btnRow2On);
        grpBoxMain.Controls.Add(btnRow2Off);
        grpBoxMain.Controls.Add(btnRow1On);
        grpBoxMain.Controls.Add(btnRow1Off);
        grpBoxMain.Location = new Point(8, -2);
        grpBoxMain.Name = "grpBoxMain";
        grpBoxMain.Size = new Size(295, 219);
        grpBoxMain.TabIndex = 0;
        grpBoxMain.TabStop = false;
        // 
        // lblHotTub
        // 
        lblHotTub.AutoSize = true;
        lblHotTub.Location = new Point(13, 195);
        lblHotTub.Name = "lblHotTub";
        lblHotTub.Size = new Size(55, 17);
        lblHotTub.TabIndex = 23;
        lblHotTub.Text = "Hot Tub";
        // 
        // lblGardenLight
        // 
        lblGardenLight.AutoSize = true;
        lblGardenLight.Location = new Point(13, 166);
        lblGardenLight.Name = "lblGardenLight";
        lblGardenLight.Size = new Size(83, 17);
        lblGardenLight.TabIndex = 22;
        lblGardenLight.Text = "Garden Light";
        // 
        // lblGarageDoor
        // 
        lblGarageDoor.AutoSize = true;
        lblGarageDoor.Location = new Point(13, 137);
        lblGarageDoor.Name = "lblGarageDoor";
        lblGarageDoor.Size = new Size(85, 17);
        lblGarageDoor.TabIndex = 21;
        lblGarageDoor.Text = "Garage Door";
        // 
        // lblFaucetControl
        // 
        lblFaucetControl.AutoSize = true;
        lblFaucetControl.Location = new Point(13, 108);
        lblFaucetControl.Name = "lblFaucetControl";
        lblFaucetControl.Size = new Size(92, 17);
        lblFaucetControl.TabIndex = 20;
        lblFaucetControl.Text = "Faucet Control";
        // 
        // lblCeilingLight
        // 
        lblCeilingLight.AutoSize = true;
        lblCeilingLight.Location = new Point(13, 79);
        lblCeilingLight.Name = "lblCeilingLight";
        lblCeilingLight.Size = new Size(79, 17);
        lblCeilingLight.TabIndex = 19;
        lblCeilingLight.Text = "Ceiling Light";
        // 
        // lblCeilingFan
        // 
        lblCeilingFan.AutoSize = true;
        lblCeilingFan.Location = new Point(13, 50);
        lblCeilingFan.Name = "lblCeilingFan";
        lblCeilingFan.Size = new Size(71, 17);
        lblCeilingFan.TabIndex = 18;
        lblCeilingFan.Text = "Ceiling Fan";
        // 
        // lblDeviceRow1
        // 
        lblDeviceRow1.AutoSize = true;
        lblDeviceRow1.Location = new Point(13, 21);
        lblDeviceRow1.Name = "lblDeviceRow1";
        lblDeviceRow1.Size = new Size(112, 17);
        lblDeviceRow1.TabIndex = 17;
        lblDeviceRow1.Text = "Appliance Control";
        // 
        // btnRow4On
        // 
        btnRow4On.Location = new Point(133, 105);
        btnRow4On.Name = "btnRow4On";
        btnRow4On.Size = new Size(75, 23);
        btnRow4On.TabIndex = 16;
        btnRow4On.Text = "ON";
        btnRow4On.UseVisualStyleBackColor = true;
        btnRow4On.Click += BtnRow4On_Click;
        // 
        // btnRow7On
        // 
        btnRow7On.Location = new Point(131, 192);
        btnRow7On.Name = "btnRow7On";
        btnRow7On.Size = new Size(75, 23);
        btnRow7On.TabIndex = 13;
        btnRow7On.Text = "ON";
        btnRow7On.UseVisualStyleBackColor = true;
        btnRow7On.Click += BtnRow7On_Click;
        // 
        // btnRow7Off
        // 
        btnRow7Off.Location = new Point(214, 192);
        btnRow7Off.Name = "btnRow7Off";
        btnRow7Off.Size = new Size(75, 23);
        btnRow7Off.TabIndex = 14;
        btnRow7Off.Text = "OFF";
        btnRow7Off.UseVisualStyleBackColor = true;
        btnRow7Off.Click += BtnRow7Off_Click;
        // 
        // btnRow6On
        // 
        btnRow6On.Location = new Point(131, 163);
        btnRow6On.Name = "btnRow6On";
        btnRow6On.Size = new Size(75, 23);
        btnRow6On.TabIndex = 11;
        btnRow6On.Text = "ON";
        btnRow6On.UseVisualStyleBackColor = true;
        btnRow6On.Click += BtnRow6On_Click;
        // 
        // btnRow6Off
        // 
        btnRow6Off.Location = new Point(214, 163);
        btnRow6Off.Name = "btnRow6Off";
        btnRow6Off.Size = new Size(75, 23);
        btnRow6Off.TabIndex = 12;
        btnRow6Off.Text = "OFF";
        btnRow6Off.UseVisualStyleBackColor = true;
        btnRow6Off.Click += BtnRow6Off_Click;
        // 
        // btnRow5On
        // 
        btnRow5On.Location = new Point(131, 134);
        btnRow5On.Name = "btnRow5On";
        btnRow5On.Size = new Size(75, 23);
        btnRow5On.TabIndex = 9;
        btnRow5On.Text = "ON";
        btnRow5On.UseVisualStyleBackColor = true;
        btnRow5On.Click += BtnRow5On_Click;
        // 
        // btnRow5Off
        // 
        btnRow5Off.Location = new Point(214, 134);
        btnRow5Off.Name = "btnRow5Off";
        btnRow5Off.Size = new Size(75, 23);
        btnRow5Off.TabIndex = 10;
        btnRow5Off.Text = "OFF";
        btnRow5Off.UseVisualStyleBackColor = true;
        btnRow5Off.Click += BtnRow5Off_Click;
        // 
        // btnRow3Off
        // 
        btnRow3Off.Location = new Point(214, 76);
        btnRow3Off.Name = "btnRow3Off";
        btnRow3Off.Size = new Size(75, 23);
        btnRow3Off.TabIndex = 6;
        btnRow3Off.Text = "OFF";
        btnRow3Off.UseVisualStyleBackColor = true;
        btnRow3Off.Click += BtnRow3Off_Click;
        // 
        // btnRow4Off
        // 
        btnRow4Off.Location = new Point(214, 105);
        btnRow4Off.Name = "btnRow4Off";
        btnRow4Off.Size = new Size(75, 23);
        btnRow4Off.TabIndex = 8;
        btnRow4Off.Text = "OFF";
        btnRow4Off.UseVisualStyleBackColor = true;
        btnRow4Off.Click += BtnRow4Off_Click;
        // 
        // btnRow3On
        // 
        btnRow3On.Location = new Point(131, 76);
        btnRow3On.Name = "btnRow3On";
        btnRow3On.Size = new Size(75, 23);
        btnRow3On.TabIndex = 5;
        btnRow3On.Text = "ON";
        btnRow3On.UseVisualStyleBackColor = true;
        btnRow3On.Click += BtnRow3On_Click;
        // 
        // btnRow2On
        // 
        btnRow2On.Location = new Point(131, 47);
        btnRow2On.Name = "btnRow2On";
        btnRow2On.Size = new Size(75, 23);
        btnRow2On.TabIndex = 3;
        btnRow2On.Text = "ON";
        btnRow2On.UseVisualStyleBackColor = true;
        btnRow2On.Click += BtnRow2On_Click;
        // 
        // btnRow2Off
        // 
        btnRow2Off.Location = new Point(214, 47);
        btnRow2Off.Name = "btnRow2Off";
        btnRow2Off.Size = new Size(75, 23);
        btnRow2Off.TabIndex = 4;
        btnRow2Off.Text = "OFF";
        btnRow2Off.UseVisualStyleBackColor = true;
        btnRow2Off.Click += BtnRow2Off_Click;
        // 
        // btnRow1On
        // 
        btnRow1On.Location = new Point(131, 18);
        btnRow1On.Name = "btnRow1On";
        btnRow1On.Size = new Size(75, 23);
        btnRow1On.TabIndex = 1;
        btnRow1On.Text = "ON";
        btnRow1On.UseVisualStyleBackColor = true;
        btnRow1On.Click += BtnRow1On_Click;
        // 
        // btnRow1Off
        // 
        btnRow1Off.Location = new Point(214, 18);
        btnRow1Off.Name = "btnRow1Off";
        btnRow1Off.Size = new Size(75, 23);
        btnRow1Off.TabIndex = 2;
        btnRow1Off.Text = "OFF";
        btnRow1Off.UseVisualStyleBackColor = true;
        btnRow1Off.Click += BtnRow1Off_Click;
        // 
        // btnUndo
        // 
        btnUndo.Location = new Point(93, 223);
        btnUndo.Name = "btnUndo";
        btnUndo.Size = new Size(75, 23);
        btnUndo.TabIndex = 15;
        btnUndo.Text = "Undo";
        btnUndo.UseVisualStyleBackColor = true;
        btnUndo.Click += BtnUndo_Click;
        // 
        // FrmRemote
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(315, 253);
        Controls.Add(grpBoxMain);
        Controls.Add(btnUndo);
        MaximizeBox = false;
        Name = "FrmRemote";
        Text = "Home Automation";
        grpBoxMain.ResumeLayout(false);
        grpBoxMain.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private GroupBox grpBoxMain;
    private Button btnUndo;
    private Button btnRow7On;
    private Button btnRow4Off;
    private Button btnRow7Off;
    private Button btnRow6Off;
    private Button btnRow5On;
    private Button btnRow5Off;
    private Button btnRow6On;
    private Button btnRow3On;
    private Button btnRow3Off;
    private Button btnRow2On;
    private Button btnRow2Off;
    private Button btnRow1On;
    private Button btnRow1Off;
    private Button btnRow4On;
    private Label lblDeviceRow1;
    private Label lblCeilingFan;
    private Label lblCeilingLight;
    private Label lblFaucetControl;
    private Label lblGarageDoor;
    private Label lblGardenLight;
    private Label lblHotTub;
}
