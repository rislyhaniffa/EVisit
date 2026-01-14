using EIDAutoPoppulate.GUI;
namespace EIDAutoPoppulate
{
    partial class Form1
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.moveUpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.button5 = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.button11 = new EIDAutoPoppulate.GUI.Buttons();
            this.button10 = new EIDAutoPoppulate.GUI.Buttons();
            this.button9 = new EIDAutoPoppulate.GUI.Buttons();
            this.button8 = new EIDAutoPoppulate.GUI.Buttons();
            this.button7 = new EIDAutoPoppulate.GUI.Buttons();
            this.button6 = new EIDAutoPoppulate.GUI.Buttons();
            this.button4 = new EIDAutoPoppulate.GUI.Buttons();
            this.listBox2 = new System.Windows.Forms.ListBox();
            this.button1 = new EIDAutoPoppulate.GUI.Buttons();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.groupBox1.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.button3);
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Location = new System.Drawing.Point(4, 535);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(689, 54);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(493, 19);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 1;
            this.button3.Text = "Save";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(574, 19);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 0;
            this.button2.Text = "Close";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(138, 22);
            this.toolStripMenuItem1.Text = "Move Down";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(135, 6);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(138, 22);
            this.toolStripMenuItem2.Text = "Delete";
            this.toolStripMenuItem2.Click += new System.EventHandler(this.toolStripMenuItem2_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.moveUpToolStripMenuItem,
            this.toolStripMenuItem1,
            this.toolStripSeparator1,
            this.toolStripMenuItem2});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(139, 76);
            this.contextMenuStrip1.Text = "Move Up";
            this.contextMenuStrip1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.contextMenuStrip1_MouseClick);
            // 
            // moveUpToolStripMenuItem
            // 
            this.moveUpToolStripMenuItem.Name = "moveUpToolStripMenuItem";
            this.moveUpToolStripMenuItem.Size = new System.Drawing.Size(138, 22);
            this.moveUpToolStripMenuItem.Text = "Move Up";
            this.moveUpToolStripMenuItem.Click += new System.EventHandler(this.moveUpToolStripMenuItem_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.checkBox1);
            this.groupBox2.Controls.Add(this.textBox1);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.button5);
            this.groupBox2.Controls.Add(this.comboBox1);
            this.groupBox2.Location = new System.Drawing.Point(12, 7);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(677, 52);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Settings";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(597, 23);
            this.checkBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(59, 17);
            this.checkBox1.TabIndex = 4;
            this.checkBox1.Text = "Enable";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            this.textBox1.Enabled = false;
            this.textBox1.Location = new System.Drawing.Point(235, 19);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(303, 20);
            this.textBox1.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(145, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Select Location :";
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(543, 19);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(49, 23);
            this.button5.TabIndex = 1;
            this.button5.Text = "...";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click_1);
            // 
            // comboBox1
            // 
            this.comboBox1.Enabled = false;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "--Select--",
            "AutoFill",
            "Excel",
            "PDF",
            "Text File",
            "XML"});
            this.comboBox1.Location = new System.Drawing.Point(9, 18);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(130, 21);
            this.comboBox1.TabIndex = 0;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.button11);
            this.groupBox3.Controls.Add(this.button10);
            this.groupBox3.Controls.Add(this.button9);
            this.groupBox3.Controls.Add(this.button8);
            this.groupBox3.Controls.Add(this.button7);
            this.groupBox3.Controls.Add(this.button6);
            this.groupBox3.Controls.Add(this.button4);
            this.groupBox3.Controls.Add(this.listBox2);
            this.groupBox3.Controls.Add(this.button1);
            this.groupBox3.Controls.Add(this.listBox1);
            this.groupBox3.Location = new System.Drawing.Point(7, 65);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(682, 464);
            this.groupBox3.TabIndex = 6;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Display Order";
            // 
            // button11
            // 
            this.button11.EndColor = System.Drawing.Color.DarkBlue;
            this.button11.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button11.ForeColor = System.Drawing.Color.White;
            this.button11.GradientAngle = 90;
            this.button11.Location = new System.Drawing.Point(249, 294);
            this.button11.MouseClickColor1 = System.Drawing.Color.DarkOrange;
            this.button11.MouseClickColor2 = System.Drawing.Color.Red;
            this.button11.MouseHoverColor1 = System.Drawing.Color.Yellow;
            this.button11.MouseHoverColor2 = System.Drawing.Color.DarkOrange;
            this.button11.Name = "button11";
            this.button11.Size = new System.Drawing.Size(175, 29);
            this.button11.StartColor = System.Drawing.Color.Blue;
            this.button11.TabIndex = 21;
            this.button11.Text = "Add All With ENTER";
            this.button11.TextLocation_X = 55;
            this.button11.TextLocation_Y = 10;
            this.button11.Transparent1 = 150;
            this.button11.Transparent2 = 150;
            this.button11.UseVisualStyleBackColor = true;
            this.button11.Click += new System.EventHandler(this.button11_Click);
            // 
            // button10
            // 
            this.button10.EndColor = System.Drawing.Color.DarkBlue;
            this.button10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button10.ForeColor = System.Drawing.Color.White;
            this.button10.GradientAngle = 90;
            this.button10.Location = new System.Drawing.Point(249, 195);
            this.button10.MouseClickColor1 = System.Drawing.Color.DarkOrange;
            this.button10.MouseClickColor2 = System.Drawing.Color.Red;
            this.button10.MouseHoverColor1 = System.Drawing.Color.Yellow;
            this.button10.MouseHoverColor2 = System.Drawing.Color.DarkOrange;
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(175, 29);
            this.button10.StartColor = System.Drawing.Color.Blue;
            this.button10.TabIndex = 20;
            this.button10.Text = "Add All With Tab";
            this.button10.TextLocation_X = 55;
            this.button10.TextLocation_Y = 10;
            this.button10.Transparent1 = 150;
            this.button10.Transparent2 = 150;
            this.button10.UseVisualStyleBackColor = true;
            this.button10.Click += new System.EventHandler(this.button10_Click);
            // 
            // button9
            // 
            this.button9.EndColor = System.Drawing.Color.DarkBlue;
            this.button9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button9.ForeColor = System.Drawing.Color.White;
            this.button9.GradientAngle = 90;
            this.button9.Location = new System.Drawing.Point(249, 250);
            this.button9.MouseClickColor1 = System.Drawing.Color.DarkOrange;
            this.button9.MouseClickColor2 = System.Drawing.Color.Red;
            this.button9.MouseHoverColor1 = System.Drawing.Color.Yellow;
            this.button9.MouseHoverColor2 = System.Drawing.Color.DarkOrange;
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(175, 29);
            this.button9.StartColor = System.Drawing.Color.Blue;
            this.button9.TabIndex = 19;
            this.button9.Text = "Add With Enter";
            this.button9.TextLocation_X = 55;
            this.button9.TextLocation_Y = 10;
            this.button9.Transparent1 = 150;
            this.button9.Transparent2 = 150;
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Click += new System.EventHandler(this.button9_Click);
            // 
            // button8
            // 
            this.button8.EndColor = System.Drawing.Color.DarkBlue;
            this.button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button8.ForeColor = System.Drawing.Color.White;
            this.button8.GradientAngle = 90;
            this.button8.Location = new System.Drawing.Point(249, 92);
            this.button8.MouseClickColor1 = System.Drawing.Color.DarkOrange;
            this.button8.MouseClickColor2 = System.Drawing.Color.Red;
            this.button8.MouseHoverColor1 = System.Drawing.Color.Yellow;
            this.button8.MouseHoverColor2 = System.Drawing.Color.DarkOrange;
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(175, 29);
            this.button8.StartColor = System.Drawing.Color.Blue;
            this.button8.TabIndex = 18;
            this.button8.Text = "Add With Tab";
            this.button8.TextLocation_X = 55;
            this.button8.TextLocation_Y = 10;
            this.button8.Transparent1 = 150;
            this.button8.Transparent2 = 150;
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.button8_Click);
            // 
            // button7
            // 
            this.button7.EndColor = System.Drawing.Color.DarkBlue;
            this.button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button7.ForeColor = System.Drawing.Color.White;
            this.button7.GradientAngle = 90;
            this.button7.Location = new System.Drawing.Point(249, 392);
            this.button7.MouseClickColor1 = System.Drawing.Color.DarkOrange;
            this.button7.MouseClickColor2 = System.Drawing.Color.Red;
            this.button7.MouseHoverColor1 = System.Drawing.Color.Yellow;
            this.button7.MouseHoverColor2 = System.Drawing.Color.DarkOrange;
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(175, 29);
            this.button7.StartColor = System.Drawing.Color.Blue;
            this.button7.TabIndex = 17;
            this.button7.Text = "Remove All";
            this.button7.TextLocation_X = 55;
            this.button7.TextLocation_Y = 10;
            this.button7.Transparent1 = 150;
            this.button7.Transparent2 = 150;
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // button6
            // 
            this.button6.EndColor = System.Drawing.Color.DarkBlue;
            this.button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button6.ForeColor = System.Drawing.Color.White;
            this.button6.GradientAngle = 90;
            this.button6.Location = new System.Drawing.Point(249, 141);
            this.button6.MouseClickColor1 = System.Drawing.Color.DarkOrange;
            this.button6.MouseClickColor2 = System.Drawing.Color.Red;
            this.button6.MouseHoverColor1 = System.Drawing.Color.Yellow;
            this.button6.MouseHoverColor2 = System.Drawing.Color.DarkOrange;
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(175, 29);
            this.button6.StartColor = System.Drawing.Color.Blue;
            this.button6.TabIndex = 16;
            this.button6.Text = "Add All";
            this.button6.TextLocation_X = 55;
            this.button6.TextLocation_Y = 10;
            this.button6.Transparent1 = 150;
            this.button6.Transparent2 = 150;
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // button4
            // 
            this.button4.EndColor = System.Drawing.Color.DarkBlue;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.White;
            this.button4.GradientAngle = 90;
            this.button4.Location = new System.Drawing.Point(249, 343);
            this.button4.MouseClickColor1 = System.Drawing.Color.DarkOrange;
            this.button4.MouseClickColor2 = System.Drawing.Color.Red;
            this.button4.MouseHoverColor1 = System.Drawing.Color.Yellow;
            this.button4.MouseHoverColor2 = System.Drawing.Color.DarkOrange;
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(175, 29);
            this.button4.StartColor = System.Drawing.Color.Blue;
            this.button4.TabIndex = 15;
            this.button4.Text = "Remove";
            this.button4.TextLocation_X = 55;
            this.button4.TextLocation_Y = 10;
            this.button4.Transparent1 = 150;
            this.button4.Transparent2 = 150;
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // listBox2
            // 
            this.listBox2.ContextMenuStrip = this.contextMenuStrip1;
            this.listBox2.FormattingEnabled = true;
            this.listBox2.Location = new System.Drawing.Point(439, 15);
            this.listBox2.Name = "listBox2";
            this.listBox2.Size = new System.Drawing.Size(234, 446);
            this.listBox2.TabIndex = 14;
            // 
            // button1
            // 
            this.button1.EndColor = System.Drawing.Color.DarkBlue;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.GradientAngle = 90;
            this.button1.Location = new System.Drawing.Point(249, 42);
            this.button1.MouseClickColor1 = System.Drawing.Color.DarkOrange;
            this.button1.MouseClickColor2 = System.Drawing.Color.Red;
            this.button1.MouseHoverColor1 = System.Drawing.Color.Yellow;
            this.button1.MouseHoverColor2 = System.Drawing.Color.DarkOrange;
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(175, 29);
            this.button1.StartColor = System.Drawing.Color.Blue;
            this.button1.TabIndex = 13;
            this.button1.Text = "Add";
            this.button1.TextLocation_X = 55;
            this.button1.TextLocation_Y = 10;
            this.button1.Transparent1 = 150;
            this.button1.Transparent2 = 150;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Items.AddRange(new object[] {
            "ID Number",
            "Card Number",
            "PHOTO",
            "IR IMAGE",
            "UV IMAGE",
            "VIS IMAGE",
            "ID Type",
            "Issue Date",
            "Expiry Date",
            "Title Arabic",
            "Full Name Arabic",
            "Title English",
            "Full Name English",
            "Gender",
            "Nationality Arabic",
            "Nationality English",
            "Nationality Code",
            "Date Of Birth",
            "Place Of Birth Arabic",
            "Place Of Birth English",
            "Occupation Code",
            "Occupation Arabic",
            "Occupation English",
            "Family Id",
            "Occupation Type Arabic",
            "Occupation Type English",
            "Occupation Field Code",
            "Company Name Arabic",
            "Company Name English",
            "Marital Status",
            "Husband Id Number",
            "Sponsor Type Code",
            "Sponser Unified Number",
            "Sponsor Name",
            "Residency Type Code",
            "Residency Number",
            "Residency Expiry Date",
            "Passport Number",
            "Passport Type Code",
            "Passport Country Code",
            "Passport Country Arabic",
            "Passport Country English",
            "Passport Issue Date",
            "Passport Expiry Date",
            "Passport Issue State",
            "Qualification Level Code",
            "Qualification Level Arabic",
            "Qualification Level English",
            "Degree Description Arabic",
            "Degree Description English",
            "Field Of Study Code",
            "Field Of Study Arabic",
            "Field Of Study English",
            "Place Of Study Arabic",
            "Place Of Study English",
            "Date Of Graduation",
            "Mother Full Name Arabic",
            "Mother Full Name English",
            "Home Address Type",
            "Home Location Code",
            "Home Emirate Code",
            "Home Emirate Arabic",
            "Home Emirate English",
            "Home City Code",
            "Home City Arabic",
            "Home City English",
            "Home Street Arabic",
            "Home Street English",
            "Home Po Box",
            "Home Area Code",
            "Home Area Arabic",
            "Home Area English",
            "Home Building Name Arabic",
            "Home Building Name English",
            "Home Land Phone Number",
            "Home Mobile Phone Number",
            "Home Email",
            "Home Flat Number",
            "Work Address Type Code",
            "Work Location Code",
            "Work Emirate Code",
            "Work Emirate Arabic",
            "Work Emirate English",
            "Work City Code",
            "Work City Arabic",
            "Work City English",
            "Work Street Arabic",
            "Work Street English",
            "Work Po Box",
            "Work Area Code",
            "Work Area Arabic",
            "Work Area English",
            "Work Building Name Arabic",
            "Work Building Name English",
            "Work Land Phone Number",
            "Work Mobile Phone Number",
            "Work Email",
            "Work Company Name Arabic",
            "Work Company Name English",
            "[TAB]",
            "[ENTER]",
            "[CUSTOM KEY]",
            "[TIME STAMP]"});
            this.listBox1.Location = new System.Drawing.Point(9, 20);
            this.listBox1.Name = "listBox1";
            this.listBox1.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.listBox1.Size = new System.Drawing.Size(234, 433);
            this.listBox1.TabIndex = 12;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(706, 593);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Settings";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.contextMenuStrip1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.ToolStripMenuItem moveUpToolStripMenuItem;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.GroupBox groupBox3;
        private EIDAutoPoppulate.GUI.Buttons button11;
        private EIDAutoPoppulate.GUI.Buttons button10;
        private EIDAutoPoppulate.GUI.Buttons button9;
        private Buttons button8;
        private Buttons button7;
        private Buttons button6;
        private Buttons button4;
        private System.Windows.Forms.ListBox listBox2;
        private Buttons button1;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.CheckBox checkBox1;
    }
}

