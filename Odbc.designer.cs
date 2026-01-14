namespace EIDAutoPoppulate.ODBC
{
    partial class Odbc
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
            this.gpListOfOdbc = new System.Windows.Forms.GroupBox();
            this.listView_datasource = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnOdbc = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnPrevious = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.gpListOfTables = new System.Windows.Forms.GroupBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gpFields = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Fields = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DBColumns = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.gpListOfOdbc.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.gpListOfTables.SuspendLayout();
            this.gpFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // gpListOfOdbc
            // 
            this.gpListOfOdbc.Controls.Add(this.listView_datasource);
            this.gpListOfOdbc.Location = new System.Drawing.Point(14, 37);
            this.gpListOfOdbc.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gpListOfOdbc.Name = "gpListOfOdbc";
            this.gpListOfOdbc.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gpListOfOdbc.Size = new System.Drawing.Size(568, 475);
            this.gpListOfOdbc.TabIndex = 0;
            this.gpListOfOdbc.TabStop = false;
            this.gpListOfOdbc.Text = "List Of ODBC Connections";
            // 
            // listView_datasource
            // 
            this.listView_datasource.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1});
            this.listView_datasource.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listView_datasource.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.listView_datasource.HideSelection = false;
            this.listView_datasource.Location = new System.Drawing.Point(4, 24);
            this.listView_datasource.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.listView_datasource.Name = "listView_datasource";
            this.listView_datasource.Size = new System.Drawing.Size(560, 446);
            this.listView_datasource.TabIndex = 10;
            this.listView_datasource.UseCompatibleStateImageBehavior = false;
            this.listView_datasource.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Width = 200;
            // 
            // btnOdbc
            // 
            this.btnOdbc.Location = new System.Drawing.Point(596, 37);
            this.btnOdbc.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnOdbc.Name = "btnOdbc";
            this.btnOdbc.Size = new System.Drawing.Size(184, 35);
            this.btnOdbc.TabIndex = 1;
            this.btnOdbc.Text = "ODBC";
            this.btnOdbc.UseVisualStyleBackColor = true;
            this.btnOdbc.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(596, 95);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(184, 35);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.button2_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.btnPrevious);
            this.groupBox2.Controls.Add(this.button4);
            this.groupBox2.Controls.Add(this.button3);
            this.groupBox2.Location = new System.Drawing.Point(18, 503);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox2.Size = new System.Drawing.Size(762, 78);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            // 
            // btnPrevious
            // 
            this.btnPrevious.Location = new System.Drawing.Point(330, 29);
            this.btnPrevious.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(112, 35);
            this.btnPrevious.TabIndex = 12;
            this.btnPrevious.Text = "Previous";
            this.btnPrevious.UseVisualStyleBackColor = true;
            this.btnPrevious.Visible = false;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(573, 29);
            this.button4.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(112, 35);
            this.button4.TabIndex = 1;
            this.button4.Text = "Clo&se";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(452, 29);
            this.button3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(112, 35);
            this.button3.TabIndex = 0;
            this.button3.Text = "N&ext";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // gpListOfTables
            // 
            this.gpListOfTables.Controls.Add(this.comboBox1);
            this.gpListOfTables.Controls.Add(this.label1);
            this.gpListOfTables.Location = new System.Drawing.Point(44, 11);
            this.gpListOfTables.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gpListOfTables.Name = "gpListOfTables";
            this.gpListOfTables.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gpListOfTables.Size = new System.Drawing.Size(568, 474);
            this.gpListOfTables.TabIndex = 11;
            this.gpListOfTables.TabStop = false;
            this.gpListOfTables.Text = "List Of Tables";
            this.gpListOfTables.Enter += new System.EventHandler(this.gpListOfTables_Enter);
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(152, 115);
            this.comboBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(337, 28);
            this.comboBox1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(42, 120);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Select Table";
            // 
            // gpFields
            // 
            this.gpFields.Controls.Add(this.dataGridView1);
            this.gpFields.Location = new System.Drawing.Point(24, 25);
            this.gpFields.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gpFields.Name = "gpFields";
            this.gpFields.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gpFields.Size = new System.Drawing.Size(663, 478);
            this.gpFields.TabIndex = 4;
            this.gpFields.TabStop = false;
            this.gpFields.Text = "Map Fields";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Fields,
            this.DBColumns});
            this.dataGridView1.Location = new System.Drawing.Point(16, 34);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.Size = new System.Drawing.Size(636, 435);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellEndEdit);
            this.dataGridView1.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellValueChanged);
            this.dataGridView1.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dataGridView1_DataError);
            this.dataGridView1.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dataGridView1_RowsAdded);
            // 
            // Fields
            // 
            this.Fields.DataPropertyName = "Fileds";
            this.Fields.HeaderText = "Fields";
            this.Fields.MinimumWidth = 8;
            this.Fields.Name = "Fields";
            this.Fields.Width = 150;
            // 
            // DBColumns
            // 
            this.DBColumns.HeaderText = "DB Columns";
            this.DBColumns.MinimumWidth = 8;
            this.DBColumns.Name = "DBColumns";
            this.DBColumns.Width = 150;
            // 
            // Odbc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(795, 589);
            this.Controls.Add(this.gpFields);
            this.Controls.Add(this.gpListOfTables);
            this.Controls.Add(this.gpListOfOdbc);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnOdbc);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.Name = "Odbc";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Odbc";
            this.Load += new System.EventHandler(this.Odbc_Load);
            this.gpListOfOdbc.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.gpListOfTables.ResumeLayout(false);
            this.gpListOfTables.PerformLayout();
            this.gpFields.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gpListOfOdbc;
        private System.Windows.Forms.Button btnOdbc;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ListView listView_datasource;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.GroupBox gpListOfTables;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gpFields;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnPrevious;
        private System.Windows.Forms.DataGridViewTextBoxColumn Fields;
        private System.Windows.Forms.DataGridViewComboBoxColumn DBColumns;
    }
}