
partial class ConnectControl
{
    /// <summary> 
    /// Variable nécessaire au concepteur.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary> 
    /// Nettoyage des ressources utilisées.
    /// </summary>
    /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Code généré par le Concepteur de composants

    /// <summary> 
    /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas 
    /// le contenu de cette méthode avec l'éditeur de code.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        tableLayoutPanel1 = new TableLayoutPanel();
        label4 = new Label();
        panel2 = new Panel();
        label2 = new Label();
        udRws2Port = new NumericUpDown();
        chkRws = new CheckBox();
        lblConnected = new Label();
        panel1 = new Panel();
        btnConnect = new Button();
        btnDisconnect = new Button();
        lblLicense = new Label();
        chkRws2Https = new CheckBox();
        txtRws2Password = new TextBox();
        txtRws2User = new TextBox();
        lblRws2Port = new Label();
        lblRws2Password = new Label();
        lblRws2User = new Label();
        label3 = new Label();
        cbVersion = new ComboBox();
        btnScan = new Button();
        lblScanResult = new Label();
        cbDiscovered = new ComboBox();
        chkEgm = new CheckBox();
        lblEgmPort = new Label();
        panel3 = new Panel();
        lblEgmPortHint = new Label();
        udEgmPort = new NumericUpDown();
        lblEgmSessionTimeout = new Label();
        udEgmSessionTimeout = new NumericUpDown();
        lblEgmIdleBehavior = new Label();
        cbEgmIdleBehavior = new ComboBox();
        addressTooltip = new ToolTip(components);
        tableLayoutPanel1.SuspendLayout();
        panel2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)udRws2Port).BeginInit();
        panel1.SuspendLayout();
        panel3.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)udEgmPort).BeginInit();
        ((System.ComponentModel.ISupportInitialize)udEgmSessionTimeout).BeginInit();
        SuspendLayout();
        // 
        // tableLayoutPanel1
        // 
        tableLayoutPanel1.ColumnCount = 3;
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 205F));
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250F));
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
        tableLayoutPanel1.Controls.Add(label4, 2, 4);
        tableLayoutPanel1.Controls.Add(panel2, 1, 5);
        tableLayoutPanel1.Controls.Add(chkRws, 1, 1);
        tableLayoutPanel1.Controls.Add(lblConnected, 1, 13);
        tableLayoutPanel1.Controls.Add(panel1, 1, 12);
        tableLayoutPanel1.Controls.Add(lblLicense, 2, 12);
        tableLayoutPanel1.Controls.Add(chkRws2Https, 1, 6);
        tableLayoutPanel1.Controls.Add(txtRws2Password, 1, 4);
        tableLayoutPanel1.Controls.Add(txtRws2User, 1, 3);
        tableLayoutPanel1.Controls.Add(lblRws2Port, 0, 5);
        tableLayoutPanel1.Controls.Add(lblRws2Password, 0, 4);
        tableLayoutPanel1.Controls.Add(lblRws2User, 0, 3);
        tableLayoutPanel1.Controls.Add(label3, 0, 2);
        tableLayoutPanel1.Controls.Add(cbVersion, 1, 2);
        tableLayoutPanel1.Controls.Add(btnScan, 0, 0);
        tableLayoutPanel1.Controls.Add(lblScanResult, 2, 0);
        tableLayoutPanel1.Controls.Add(cbDiscovered, 1, 0);
        tableLayoutPanel1.Controls.Add(chkEgm, 1, 7);
        tableLayoutPanel1.Controls.Add(lblEgmPort, 0, 8);
        tableLayoutPanel1.Controls.Add(panel3, 1, 8);
        tableLayoutPanel1.Controls.Add(lblEgmSessionTimeout, 0, 9);
        tableLayoutPanel1.Controls.Add(udEgmSessionTimeout, 1, 9);
        tableLayoutPanel1.Controls.Add(lblEgmIdleBehavior, 0, 10);
        tableLayoutPanel1.Controls.Add(cbEgmIdleBehavior, 1, 10);
        tableLayoutPanel1.Location = new Point(21, 32);
        tableLayoutPanel1.Margin = new Padding(4, 3, 4, 3);
        tableLayoutPanel1.Name = "tableLayoutPanel1";
        tableLayoutPanel1.RowCount = 15;
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 17F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 29F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle());
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        tableLayoutPanel1.Size = new Size(628, 585);
        tableLayoutPanel1.TabIndex = 10;
        // 
        // label4
        // 
        label4.Anchor = AnchorStyles.Left;
        label4.AutoSize = true;
        label4.Location = new Point(458, 128);
        label4.Name = "label4";
        label4.Size = new Size(150, 15);
        label4.TabIndex = 11;
        label4.Text = "Default password : robotics";
        // 
        // panel2
        // 
        tableLayoutPanel1.SetColumnSpan(panel2, 2);
        panel2.Controls.Add(label2);
        panel2.Controls.Add(udRws2Port);
        panel2.Dock = DockStyle.Fill;
        panel2.Location = new Point(208, 153);
        panel2.Name = "panel2";
        panel2.Size = new Size(417, 23);
        panel2.TabIndex = 11;
        // 
        // label2
        // 
        label2.Dock = DockStyle.Fill;
        label2.Location = new Point(80, 0);
        label2.Name = "label2";
        label2.Size = new Size(337, 23);
        label2.TabIndex = 7;
        label2.Text = "(use 0 for default port : 80 or 443)";
        label2.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // udRws2Port
        // 
        udRws2Port.Dock = DockStyle.Left;
        udRws2Port.Location = new Point(0, 0);
        udRws2Port.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        udRws2Port.Name = "udRws2Port";
        udRws2Port.Size = new Size(80, 23);
        udRws2Port.TabIndex = 6;
        udRws2Port.Value = new decimal(new int[] { 443, 0, 0, 0 });
        // 
        // chkRws
        // 
        chkRws.Anchor = AnchorStyles.Left;
        chkRws.AutoSize = true;
        chkRws.Checked = true;
        chkRws.CheckState = CheckState.Checked;
        chkRws.Location = new Point(208, 39);
        chkRws.Name = "chkRws";
        chkRws.Size = new Size(88, 19);
        chkRws.TabIndex = 0;
        chkRws.Text = "Enable RWS";
        chkRws.UseVisualStyleBackColor = true;
        // 
        // lblConnected
        // 
        lblConnected.Dock = DockStyle.Fill;
        lblConnected.Location = new Point(209, 381);
        lblConnected.Margin = new Padding(4, 0, 4, 0);
        lblConnected.Name = "lblConnected";
        lblConnected.Size = new Size(242, 29);
        lblConnected.TabIndex = 19;
        lblConnected.Text = "______";
        lblConnected.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // panel1
        // 
        panel1.Controls.Add(btnConnect);
        panel1.Controls.Add(btnDisconnect);
        panel1.Dock = DockStyle.Fill;
        panel1.Location = new Point(209, 344);
        panel1.Margin = new Padding(4, 3, 4, 3);
        panel1.Name = "panel1";
        panel1.Size = new Size(242, 34);
        panel1.TabIndex = 12;
        // 
        // btnConnect
        // 
        btnConnect.Dock = DockStyle.Left;
        btnConnect.Location = new Point(0, 0);
        btnConnect.Margin = new Padding(4, 3, 4, 3);
        btnConnect.Name = "btnConnect";
        btnConnect.Size = new Size(112, 34);
        btnConnect.TabIndex = 17;
        btnConnect.Text = "Connect";
        btnConnect.UseVisualStyleBackColor = true;
        btnConnect.Click += btnConnect_Click;
        // 
        // btnDisconnect
        // 
        btnDisconnect.Dock = DockStyle.Right;
        btnDisconnect.Location = new Point(135, 0);
        btnDisconnect.Margin = new Padding(4, 3, 4, 3);
        btnDisconnect.Name = "btnDisconnect";
        btnDisconnect.Size = new Size(107, 34);
        btnDisconnect.TabIndex = 18;
        btnDisconnect.Text = "Disconnect";
        btnDisconnect.UseVisualStyleBackColor = true;
        btnDisconnect.Click += btnDisconnect_Click;
        // 
        // lblLicense
        // 
        lblLicense.Anchor = AnchorStyles.Left;
        lblLicense.AutoSize = true;
        lblLicense.Location = new Point(455, 353);
        lblLicense.Margin = new Padding(0);
        lblLicense.Name = "lblLicense";
        lblLicense.Size = new Size(13, 15);
        lblLicense.TabIndex = 25;
        lblLicense.Text = "..";
        // 
        // chkRws2Https
        // 
        chkRws2Https.Anchor = AnchorStyles.Left;
        chkRws2Https.AutoSize = true;
        chkRws2Https.Checked = true;
        chkRws2Https.CheckState = CheckState.Checked;
        chkRws2Https.Location = new Point(208, 184);
        chkRws2Https.Name = "chkRws2Https";
        chkRws2Https.Size = new Size(84, 19);
        chkRws2Https.TabIndex = 7;
        chkRws2Https.Text = "Use HTTPS";
        chkRws2Https.UseVisualStyleBackColor = true;
        // 
        // txtRws2Password
        // 
        txtRws2Password.Anchor = AnchorStyles.Left;
        txtRws2Password.Location = new Point(208, 124);
        txtRws2Password.Name = "txtRws2Password";
        txtRws2Password.Size = new Size(140, 23);
        txtRws2Password.TabIndex = 4;
        txtRws2Password.Text = "robotics";
        txtRws2Password.UseSystemPasswordChar = true;
        // 
        // txtRws2User
        // 
        txtRws2User.Anchor = AnchorStyles.Left;
        txtRws2User.Location = new Point(208, 95);
        txtRws2User.Name = "txtRws2User";
        txtRws2User.Size = new Size(140, 23);
        txtRws2User.TabIndex = 2;
        txtRws2User.Text = "Default User";
        // 
        // lblRws2Port
        // 
        lblRws2Port.Anchor = AnchorStyles.Right;
        lblRws2Port.AutoSize = true;
        lblRws2Port.Location = new Point(170, 157);
        lblRws2Port.Name = "lblRws2Port";
        lblRws2Port.Size = new Size(32, 15);
        lblRws2Port.TabIndex = 5;
        lblRws2Port.Text = "Port:";
        // 
        // lblRws2Password
        // 
        lblRws2Password.Anchor = AnchorStyles.Right;
        lblRws2Password.AutoSize = true;
        lblRws2Password.Location = new Point(142, 128);
        lblRws2Password.Name = "lblRws2Password";
        lblRws2Password.Size = new Size(60, 15);
        lblRws2Password.TabIndex = 3;
        lblRws2Password.Text = "Password:";
        // 
        // lblRws2User
        // 
        lblRws2User.Anchor = AnchorStyles.Right;
        lblRws2User.AutoSize = true;
        lblRws2User.Location = new Point(139, 99);
        lblRws2User.Name = "lblRws2User";
        lblRws2User.Size = new Size(63, 15);
        lblRws2User.TabIndex = 1;
        lblRws2User.Text = "Username:";
        // 
        // label3
        // 
        label3.Anchor = AnchorStyles.Right;
        label3.AutoSize = true;
        label3.Location = new Point(127, 70);
        label3.Name = "label3";
        label3.Size = new Size(75, 15);
        label3.TabIndex = 1;
        label3.Text = "RWS Version:";
        // 
        // cbVersion
        // 
        cbVersion.DropDownStyle = ComboBoxStyle.DropDownList;
        cbVersion.FormattingEnabled = true;
        cbVersion.Location = new Point(208, 66);
        cbVersion.Name = "cbVersion";
        cbVersion.Size = new Size(140, 23);
        cbVersion.TabIndex = 26;
        // 
        // btnScan
        // 
        btnScan.Anchor = AnchorStyles.Right;
        btnScan.Location = new Point(79, 4);
        btnScan.Name = "btnScan";
        btnScan.Size = new Size(123, 25);
        btnScan.TabIndex = 27;
        btnScan.Text = "Scan for robots";
        btnScan.UseVisualStyleBackColor = true;
        btnScan.Click += btnScan_Click;
        // 
        // lblScanResult
        // 
        lblScanResult.Dock = DockStyle.Fill;
        lblScanResult.Location = new Point(458, 0);
        lblScanResult.Name = "lblScanResult";
        lblScanResult.Size = new Size(167, 34);
        lblScanResult.TabIndex = 29;
        lblScanResult.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cbDiscovered
        // 
        cbDiscovered.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cbDiscovered.FormattingEnabled = true;
        cbDiscovered.Location = new Point(208, 5);
        cbDiscovered.Name = "cbDiscovered";
        cbDiscovered.Size = new Size(244, 23);
        cbDiscovered.TabIndex = 28;
        cbDiscovered.Text = "127.0.0.1";
        cbDiscovered.SelectedIndexChanged += cbDiscovered_SelectedIndexChanged;
        // 
        // chkEgm
        // 
        chkEgm.Anchor = AnchorStyles.Left;
        chkEgm.AutoSize = true;
        chkEgm.Location = new Point(208, 213);
        chkEgm.Name = "chkEgm";
        chkEgm.Size = new Size(88, 19);
        chkEgm.TabIndex = 30;
        chkEgm.Text = "Enable EGM";
        chkEgm.UseVisualStyleBackColor = true;
        // 
        // lblEgmPort
        // 
        lblEgmPort.Anchor = AnchorStyles.Right;
        lblEgmPort.AutoSize = true;
        lblEgmPort.Location = new Point(114, 244);
        lblEgmPort.Name = "lblEgmPort";
        lblEgmPort.Size = new Size(88, 15);
        lblEgmPort.TabIndex = 31;
        lblEgmPort.Text = "Local UDP port:";
        // 
        // panel3
        // 
        tableLayoutPanel1.SetColumnSpan(panel3, 2);
        panel3.Controls.Add(lblEgmPortHint);
        panel3.Controls.Add(udEgmPort);
        panel3.Dock = DockStyle.Fill;
        panel3.Location = new Point(208, 240);
        panel3.Name = "panel3";
        panel3.Size = new Size(417, 23);
        panel3.TabIndex = 32;
        // 
        // lblEgmPortHint
        // 
        lblEgmPortHint.Dock = DockStyle.Fill;
        lblEgmPortHint.Location = new Point(80, 0);
        lblEgmPortHint.Name = "lblEgmPortHint";
        lblEgmPortHint.Size = new Size(337, 23);
        lblEgmPortHint.TabIndex = 1;
        lblEgmPortHint.Text = "(port of the UDP device configured on the controller)";
        lblEgmPortHint.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // udEgmPort
        // 
        udEgmPort.Dock = DockStyle.Left;
        udEgmPort.Location = new Point(0, 0);
        udEgmPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
        udEgmPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        udEgmPort.Name = "udEgmPort";
        udEgmPort.Size = new Size(80, 23);
        udEgmPort.TabIndex = 0;
        udEgmPort.Value = new decimal(new int[] { 6510, 0, 0, 0 });
        // 
        // lblEgmSessionTimeout
        // 
        lblEgmSessionTimeout.Anchor = AnchorStyles.Right;
        lblEgmSessionTimeout.AutoSize = true;
        lblEgmSessionTimeout.Location = new Point(83, 273);
        lblEgmSessionTimeout.Name = "lblEgmSessionTimeout";
        lblEgmSessionTimeout.Size = new Size(119, 15);
        lblEgmSessionTimeout.TabIndex = 33;
        lblEgmSessionTimeout.Text = "Session timeout (ms):";
        // 
        // udEgmSessionTimeout
        // 
        udEgmSessionTimeout.Anchor = AnchorStyles.Left;
        udEgmSessionTimeout.Increment = new decimal(new int[] { 10, 0, 0, 0 });
        udEgmSessionTimeout.Location = new Point(208, 269);
        udEgmSessionTimeout.Maximum = new decimal(new int[] { 60000, 0, 0, 0 });
        udEgmSessionTimeout.Minimum = new decimal(new int[] { 12, 0, 0, 0 });
        udEgmSessionTimeout.Name = "udEgmSessionTimeout";
        udEgmSessionTimeout.Size = new Size(80, 23);
        udEgmSessionTimeout.TabIndex = 34;
        udEgmSessionTimeout.Value = new decimal(new int[] { 200, 0, 0, 0 });
        // 
        // lblEgmIdleBehavior
        // 
        lblEgmIdleBehavior.Anchor = AnchorStyles.Right;
        lblEgmIdleBehavior.AutoSize = true;
        lblEgmIdleBehavior.Location = new Point(98, 302);
        lblEgmIdleBehavior.Name = "lblEgmIdleBehavior";
        lblEgmIdleBehavior.Size = new Size(104, 15);
        lblEgmIdleBehavior.TabIndex = 35;
        lblEgmIdleBehavior.Text = "Answer when idle:";
        // 
        // cbEgmIdleBehavior
        // 
        cbEgmIdleBehavior.Anchor = AnchorStyles.Left;
        cbEgmIdleBehavior.DropDownStyle = ComboBoxStyle.DropDownList;
        cbEgmIdleBehavior.FormattingEnabled = true;
        cbEgmIdleBehavior.Location = new Point(208, 298);
        cbEgmIdleBehavior.Name = "cbEgmIdleBehavior";
        cbEgmIdleBehavior.Size = new Size(140, 23);
        cbEgmIdleBehavior.TabIndex = 36;
        // 
        // addressTooltip
        // 
        addressTooltip.AutomaticDelay = 0;
        addressTooltip.ToolTipIcon = ToolTipIcon.Info;
        addressTooltip.ToolTipTitle = "Examples :";
        addressTooltip.UseAnimation = false;
        addressTooltip.UseFading = false;
        // 
        // ConnectControl
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(tableLayoutPanel1);
        Margin = new Padding(4, 3, 4, 3);
        Name = "ConnectControl";
        Size = new Size(1091, 831);
        tableLayoutPanel1.ResumeLayout(false);
        tableLayoutPanel1.PerformLayout();
        panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)udRws2Port).EndInit();
        panel1.ResumeLayout(false);
        panel3.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)udEgmPort).EndInit();
        ((System.ComponentModel.ISupportInitialize)udEgmSessionTimeout).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    private System.Windows.Forms.Label lblConnected;
    private System.Windows.Forms.Panel panel1;
    private System.Windows.Forms.ToolTip addressTooltip;
    private Label lblLicense;
    private CheckBox chkRws;
    private Label lblRws2User;
    private TextBox txtRws2User;
    private Label lblRws2Password;
    private TextBox txtRws2Password;
    private Label lblRws2Port;
    private NumericUpDown udRws2Port;
    private CheckBox chkRws2Https;
    private Button btnConnect;
    private Button btnDisconnect;
    private Panel panel2;
    private Label label2;
    private Label label3;
    private ComboBox cbVersion;
    private Label label4;
    private Button btnScan;
    private ComboBox cbDiscovered;
    private Label lblScanResult;
    private CheckBox chkEgm;
    private Label lblEgmPort;
    private Panel panel3;
    private Label lblEgmPortHint;
    private NumericUpDown udEgmPort;
    private Label lblEgmSessionTimeout;
    private NumericUpDown udEgmSessionTimeout;
    private Label lblEgmIdleBehavior;
    private ComboBox cbEgmIdleBehavior;
}
