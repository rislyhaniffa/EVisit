using EIDAutoPoppulate.GUI;
namespace EIDAutoPoppulate
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnImportSettings = new EIDAutoPoppulate.GUI.Buttons();
            this.btnExportSettings = new EIDAutoPoppulate.GUI.Buttons();
            this.buttons1 = new EIDAutoPoppulate.GUI.Buttons();
            this.button8 = new EIDAutoPoppulate.GUI.Buttons();
            this.button7 = new EIDAutoPoppulate.GUI.Buttons();
            this.button6 = new EIDAutoPoppulate.GUI.Buttons();
            this.button3 = new EIDAutoPoppulate.GUI.Buttons();
            this.button5 = new EIDAutoPoppulate.GUI.Buttons();
            this.button4 = new EIDAutoPoppulate.GUI.Buttons();
            this.button2 = new EIDAutoPoppulate.GUI.Buttons();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.folderBrowserExport = new System.Windows.Forms.FolderBrowserDialog();
            this.OpenFileImport = new System.Windows.Forms.OpenFileDialog();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.btnImportSettings);
            this.groupBox2.Controls.Add(this.btnExportSettings);
            this.groupBox2.Controls.Add(this.buttons1);
            this.groupBox2.Controls.Add(this.button8);
            this.groupBox2.Controls.Add(this.button7);
            this.groupBox2.Controls.Add(this.button6);
            this.groupBox2.Controls.Add(this.button3);
            this.groupBox2.Controls.Add(this.button5);
            this.groupBox2.Controls.Add(this.button4);
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Location = new System.Drawing.Point(629, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(273, 521);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Settings";
            // 
            // btnImportSettings
            // 
            this.btnImportSettings.EndColor = System.Drawing.Color.DarkBlue;
            this.btnImportSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImportSettings.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnImportSettings.ForeColor = System.Drawing.Color.White;
            this.btnImportSettings.GradientAngle = 150;
            this.btnImportSettings.Location = new System.Drawing.Point(19, 470);
            this.btnImportSettings.MouseClickColor1 = System.Drawing.Color.Red;
            this.btnImportSettings.MouseClickColor2 = System.Drawing.Color.Red;
            this.btnImportSettings.MouseHoverColor1 = System.Drawing.Color.Red;
            this.btnImportSettings.MouseHoverColor2 = System.Drawing.Color.Red;
            this.btnImportSettings.Name = "btnImportSettings";
            this.btnImportSettings.Size = new System.Drawing.Size(237, 34);
            this.btnImportSettings.StartColor = System.Drawing.Color.Blue;
            this.btnImportSettings.TabIndex = 13;
            this.btnImportSettings.Text = "Import Settings";
            this.btnImportSettings.TextLocation_X = 71;
            this.btnImportSettings.TextLocation_Y = 10;
            this.btnImportSettings.Transparent1 = 150;
            this.btnImportSettings.Transparent2 = 150;
            this.btnImportSettings.UseVisualStyleBackColor = true;
            this.btnImportSettings.Visible = false;
            this.btnImportSettings.Click += new System.EventHandler(this.btnImportSettings_Click);
            // 
            // btnExportSettings
            // 
            this.btnExportSettings.EndColor = System.Drawing.Color.DarkBlue;
            this.btnExportSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportSettings.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportSettings.ForeColor = System.Drawing.Color.White;
            this.btnExportSettings.GradientAngle = 150;
            this.btnExportSettings.Location = new System.Drawing.Point(19, 420);
            this.btnExportSettings.MouseClickColor1 = System.Drawing.Color.Red;
            this.btnExportSettings.MouseClickColor2 = System.Drawing.Color.Red;
            this.btnExportSettings.MouseHoverColor1 = System.Drawing.Color.Red;
            this.btnExportSettings.MouseHoverColor2 = System.Drawing.Color.Red;
            this.btnExportSettings.Name = "btnExportSettings";
            this.btnExportSettings.Size = new System.Drawing.Size(237, 34);
            this.btnExportSettings.StartColor = System.Drawing.Color.Blue;
            this.btnExportSettings.TabIndex = 12;
            this.btnExportSettings.Text = "Export Settings";
            this.btnExportSettings.TextLocation_X = 71;
            this.btnExportSettings.TextLocation_Y = 10;
            this.btnExportSettings.Transparent1 = 150;
            this.btnExportSettings.Transparent2 = 150;
            this.btnExportSettings.UseVisualStyleBackColor = true;
            this.btnExportSettings.Visible = false;
            this.btnExportSettings.Click += new System.EventHandler(this.btnExportSettings_Click);
            // 
            // buttons1
            // 
            this.buttons1.EndColor = System.Drawing.Color.DarkBlue;
            this.buttons1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttons1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttons1.ForeColor = System.Drawing.Color.White;
            this.buttons1.GradientAngle = 150;
            this.buttons1.Location = new System.Drawing.Point(19, 370);
            this.buttons1.MouseClickColor1 = System.Drawing.Color.Red;
            this.buttons1.MouseClickColor2 = System.Drawing.Color.Red;
            this.buttons1.MouseHoverColor1 = System.Drawing.Color.Red;
            this.buttons1.MouseHoverColor2 = System.Drawing.Color.Red;
            this.buttons1.Name = "buttons1";
            this.buttons1.Size = new System.Drawing.Size(237, 34);
            this.buttons1.StartColor = System.Drawing.Color.Blue;
            this.buttons1.TabIndex = 11;
            this.buttons1.Text = "Passport Scanner";
            this.buttons1.TextLocation_X = 71;
            this.buttons1.TextLocation_Y = 10;
            this.buttons1.Transparent1 = 150;
            this.buttons1.Transparent2 = 150;
            this.buttons1.UseVisualStyleBackColor = true;
            this.buttons1.Visible = false;
            this.buttons1.Click += new System.EventHandler(this.buttons1_Click);
            // 
            // button8
            // 
            this.button8.EndColor = System.Drawing.Color.DarkBlue;
            this.button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button8.ForeColor = System.Drawing.Color.White;
            this.button8.GradientAngle = 150;
            this.button8.Location = new System.Drawing.Point(19, 320);
            this.button8.MouseClickColor1 = System.Drawing.Color.Red;
            this.button8.MouseClickColor2 = System.Drawing.Color.Red;
            this.button8.MouseHoverColor1 = System.Drawing.Color.Red;
            this.button8.MouseHoverColor2 = System.Drawing.Color.Red;
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(237, 34);
            this.button8.StartColor = System.Drawing.Color.Blue;
            this.button8.TabIndex = 10;
            this.button8.Text = "ODBC";
            this.button8.TextLocation_X = 71;
            this.button8.TextLocation_Y = 10;
            this.button8.Transparent1 = 150;
            this.button8.Transparent2 = 150;
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Visible = false;
            this.button8.Click += new System.EventHandler(this.button8_Click_1);
            // 
            // button7
            // 
            this.button7.EndColor = System.Drawing.Color.DarkBlue;
            this.button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button7.ForeColor = System.Drawing.Color.White;
            this.button7.GradientAngle = 150;
            this.button7.Location = new System.Drawing.Point(19, 270);
            this.button7.MouseClickColor1 = System.Drawing.Color.Red;
            this.button7.MouseClickColor2 = System.Drawing.Color.Red;
            this.button7.MouseHoverColor1 = System.Drawing.Color.Red;
            this.button7.MouseHoverColor2 = System.Drawing.Color.Red;
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(237, 34);
            this.button7.StartColor = System.Drawing.Color.Blue;
            this.button7.TabIndex = 9;
            this.button7.Text = "Export To XML";
            this.button7.TextLocation_X = 71;
            this.button7.TextLocation_Y = 10;
            this.button7.Transparent1 = 150;
            this.button7.Transparent2 = 150;
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Visible = false;
            this.button7.Click += new System.EventHandler(this.button7_Click_1);
            // 
            // button6
            // 
            this.button6.EndColor = System.Drawing.Color.DarkBlue;
            this.button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button6.ForeColor = System.Drawing.Color.White;
            this.button6.GradientAngle = 150;
            this.button6.Location = new System.Drawing.Point(19, 220);
            this.button6.MouseClickColor1 = System.Drawing.Color.Red;
            this.button6.MouseClickColor2 = System.Drawing.Color.Red;
            this.button6.MouseHoverColor1 = System.Drawing.Color.Red;
            this.button6.MouseHoverColor2 = System.Drawing.Color.Red;
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(237, 34);
            this.button6.StartColor = System.Drawing.Color.Blue;
            this.button6.TabIndex = 8;
            this.button6.Text = "Export To Text File";
            this.button6.TextLocation_X = 71;
            this.button6.TextLocation_Y = 10;
            this.button6.Transparent1 = 150;
            this.button6.Transparent2 = 150;
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Visible = false;
            this.button6.Click += new System.EventHandler(this.button6_Click_1);
            // 
            // button3
            // 
            this.button3.EndColor = System.Drawing.Color.DarkBlue;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.GradientAngle = 150;
            this.button3.Location = new System.Drawing.Point(19, 20);
            this.button3.MouseClickColor1 = System.Drawing.Color.Red;
            this.button3.MouseClickColor2 = System.Drawing.Color.Red;
            this.button3.MouseHoverColor1 = System.Drawing.Color.Red;
            this.button3.MouseHoverColor2 = System.Drawing.Color.Red;
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(237, 34);
            this.button3.StartColor = System.Drawing.Color.Blue;
            this.button3.TabIndex = 2;
            this.button3.Text = "Photo Location";
            this.button3.TextLocation_X = 71;
            this.button3.TextLocation_Y = 10;
            this.button3.Transparent1 = 150;
            this.button3.Transparent2 = 150;
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Visible = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button5
            // 
            this.button5.EndColor = System.Drawing.Color.DarkBlue;
            this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.ForeColor = System.Drawing.Color.White;
            this.button5.GradientAngle = 150;
            this.button5.Location = new System.Drawing.Point(19, 170);
            this.button5.MouseClickColor1 = System.Drawing.Color.Red;
            this.button5.MouseClickColor2 = System.Drawing.Color.Red;
            this.button5.MouseHoverColor1 = System.Drawing.Color.Red;
            this.button5.MouseHoverColor2 = System.Drawing.Color.Red;
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(237, 34);
            this.button5.StartColor = System.Drawing.Color.Blue;
            this.button5.TabIndex = 7;
            this.button5.Text = "Export To Excel";
            this.button5.TextLocation_X = 71;
            this.button5.TextLocation_Y = 10;
            this.button5.Transparent1 = 150;
            this.button5.Transparent2 = 150;
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Visible = false;
            this.button5.Click += new System.EventHandler(this.button5_Click_1);
            // 
            // button4
            // 
            this.button4.EndColor = System.Drawing.Color.DarkBlue;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.White;
            this.button4.GradientAngle = 150;
            this.button4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button4.Location = new System.Drawing.Point(19, 120);
            this.button4.MouseClickColor1 = System.Drawing.Color.Red;
            this.button4.MouseClickColor2 = System.Drawing.Color.Red;
            this.button4.MouseHoverColor1 = System.Drawing.Color.Red;
            this.button4.MouseHoverColor2 = System.Drawing.Color.Red;
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(237, 33);
            this.button4.StartColor = System.Drawing.Color.Blue;
            this.button4.TabIndex = 6;
            this.button4.Text = "Export To PDF";
            this.button4.TextLocation_X = 71;
            this.button4.TextLocation_Y = 10;
            this.button4.Transparent1 = 150;
            this.button4.Transparent2 = 150;
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Visible = false;
            this.button4.Click += new System.EventHandler(this.button4_Click_1);
            // 
            // button2
            // 
            this.button2.EndColor = System.Drawing.Color.DarkBlue;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.GradientAngle = 150;
            this.button2.Location = new System.Drawing.Point(19, 70);
            this.button2.MouseClickColor1 = System.Drawing.Color.Red;
            this.button2.MouseClickColor2 = System.Drawing.Color.Red;
            this.button2.MouseHoverColor1 = System.Drawing.Color.Red;
            this.button2.MouseHoverColor2 = System.Drawing.Color.Red;
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(237, 34);
            this.button2.StartColor = System.Drawing.Color.Blue;
            this.button2.TabIndex = 5;
            this.button2.Text = "Auto Fill";
            this.button2.TextLocation_X = 71;
            this.button2.TextLocation_Y = 10;
            this.button2.Transparent1 = 150;
            this.button2.Transparent2 = 150;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Visible = false;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(3, 7);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(620, 517);
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            this.pictureBox1.DoubleClick += new System.EventHandler(this.pictureBox1_DoubleClick);
            // 
            // timer1
            // 
            //this.timer1.Interval = 600;
            //this.timer1.Tick += new System.EventHandler(this.InitialiseTimer);
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.ContextMenuStrip = this.contextMenuStrip1;
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "E-ID Scan";
            this.notifyIcon1.Visible = true;
            this.notifyIcon1.DoubleClick += new System.EventHandler(this.notifyIcon1_DoubleClick);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openToolStripMenuItem,
            this.aboutToolStripMenuItem,
            this.helpToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(181, 114);
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.openToolStripMenuItem.Text = "Open";
            this.openToolStripMenuItem.Visible = false;
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Visible = false;
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.helpToolStripMenuItem.Text = "Help";
            this.helpToolStripMenuItem.Visible = false;
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(911, 530);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.groupBox2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EID Auto Poppulate";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.Shown += new System.EventHandler(this.MainForm_Shown);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Buttons button3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private Buttons button6;
        private Buttons button5;
        private Buttons button4;
        private Buttons button2;
        private Buttons button8;
        private Buttons button7;
        private Buttons buttons1;
        private Buttons btnImportSettings;
        private Buttons btnExportSettings;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserExport;
        private System.Windows.Forms.OpenFileDialog OpenFileImport;
    }
}