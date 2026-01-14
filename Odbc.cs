using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using BizDraw.Data;
//using ODBCMngr;

namespace EIDAutoPoppulate.ODBC
{
    public partial class Odbc : Form
    {
        private DataSource _dataSource;

        public DataSource DataSource
        {
            get
            {
                return _dataSource;
            }
            set
            {
                _dataSource = value;
            }
        }
        public Odbc()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
          System.Diagnostics.Process p=  System.Diagnostics.Process.Start("odbcad32.exe");
            LoadDataSoursce();
        }
        private bool ValidDSN_CheckVersion(string dsnDriverName)
        {
            if (this.DataSource.GetDSNType(dsnDriverName) == DataSource.DSNType.SQL)
                return false;
            else if (this.DataSource.GetDSNType(dsnDriverName) == DataSource.DSNType.Oracle)
                return false;
            else
                return true;
        }
        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            try
            {
                base.OnPaintBackground(pevent);
                using (System.Drawing.Drawing2D.LinearGradientBrush brush = new System.Drawing.Drawing2D.LinearGradientBrush(ClientRectangle, System.Drawing.Color.White, System.Drawing.Color.FromArgb(188, 206, 230), System.Drawing.Drawing2D.LinearGradientMode.Vertical))
                {
                    pevent.Graphics.FillRectangle(brush, ClientRectangle);
                }
            }
            catch { }
        }
        private bool LoadDataSoursce()
        {
            bool result = true;
            try
            {
                // MessageBox.Show("01");

                DSNNameComparer comparer = new DSNNameComparer();
                string connectionString = "";
                listView_datasource.Items.Clear();
                //ODBCDriver[] drivers = ODBCManager.GetODBCDrivers();
                // MessageBox.Show("02");
                //ODBCDSN[] systemDSN = ODBCManager.GetSystemDSNList();
                ODBCDSN[] userDSN = null;
                try
                {
                    userDSN = ODBCManager.GetUserDSNList();
                }
                catch (Exception ex)
                {// MessageBox.Show(ex.Message); 
                }

                // MessageBox.Show("03");   
                if (userDSN != null)
                {
                   // string dsnName = "";
                    using (DataTable dt = EIDAutoPoppulate.DataAccess.ConnectionHelper.ExecuteDataTable("SELECT *  FROM OdbcSettings"))
                    {
                        if (dt.Rows.Count > 0)
                        {
                            dsnName = dt.Rows[0]["OdbcName"].ToString();
                        }
                    }
                    //  MessageBox.Show("04");
                    Array.Sort(userDSN, comparer);
                    for (int i = 0; i < userDSN.Length; i++)
                    {
                        //  MessageBox.Show("05");
                        if (this.DataSource.Version == 1)          //1: Smart ID Lite (no SQL, Oracle Connection)
                        {
                            if (!ValidDSN_CheckVersion(userDSN[i].GetDSNDriverName()))
                                continue;
                        }
                        ListViewItem litem = new ListViewItem();
                        if(dsnName.Equals(userDSN[i].ToString()))
                            litem.Selected=true;
                        litem.Text = userDSN[i].ToString();
                        //listView_datasource.Items.Add(new ListViewItem(userDSN[i].ToString()));
                        connectionString = "DSN=" + userDSN[i].GetDSNName() + "; UID=" + userDSN[i].GetDSNUserID() + "; PWD=" + userDSN[i].GetDSNPassword();
                        litem.SubItems.Add(connectionString);
                        litem.SubItems.Add(this.DataSource.GetDSNType(userDSN[i].GetDSNDriverName()).ToString());
                        litem.SubItems.Add(userDSN[i].GetDSNName());   //DSN
                        litem.SubItems.Add(userDSN[i].GetDSNUserID());   //UID
                        litem.SubItems.Add(userDSN[i].GetDSNPassword());   //PWD
                        litem.SubItems.Add(userDSN[i].GetDSNDriverName()).ToString();   //Driver
                        listView_datasource.Items.Add(litem);

                        if (this.DataSource.DSN == userDSN[i].GetDSNName())
                        {
                            litem.Selected = true;
                            litem.Focused = true;
                        }


                        //  MessageBox.Show("05");

                    }
                    listView_datasource.FullRowSelect = true;
                    foreach (ListViewItem item in listView_datasource.Items)
                    {
                        if (this.DataSource.DSN == item.Text)
                            item.Selected = true;

                    }
                }
                else
                {
                    //  MessageBox.Show("Unable to connect to database", "Insta ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    //  result = false;
                    result = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Datasource: " + ex.Message);
                result = false;
            }
            //Shio
            //if (listView_datasource.Items.Count == 0)
            //    result = false;

            return result;
        }
        string dsnName = "";
        string tablename = "";
        string fldmapping = "";
        //ODBCSettings ObjOdbc = new ODBCSettings();
        private void Odbc_Load(object sender, EventArgs e)
        {
            using (DataTable dt = EIDAutoPoppulate.DataAccess.ConnectionHelper.ExecuteDataTable("SELECT * FROM OdbcSettings"))
            {
                if (dt.Rows.Count > 0)
                {
                    dsnName = dt.Rows[0]["OdbcName"].ToString();
                    tablename = dt.Rows[0]["TableName"].ToString();
                    fldmapping = dt.Rows[0]["FieldMapping"].ToString();
                    //ObjOdbc.
                }
            }
            this.DataSource = new ODBC.DataSource();
            LoadDataSoursce();
            LoadGroupBoxes(0);

           
        }

        private void LoadGroupBoxes(int activtab)
        {
            if (activtab == 0)
            {
                gpListOfOdbc.Visible = true;
                gpListOfTables.Visible = false;
                gpFields.Visible = false;
                btnOdbc.Visible = true;
                btnRefresh.Visible = true;
                
            }
            else if (activtab == 1)
            {
                gpListOfOdbc.Visible = false;
                gpListOfTables.Visible = true;
                gpFields.Visible = false;

                btnOdbc.Visible = false;
                btnRefresh.Visible = false;
                btnPrevious.Visible = true;
            }
            else
            {
                gpListOfOdbc.Visible = false;
                gpListOfTables.Visible = false;
                gpFields.Visible = true;

                btnOdbc.Visible = false;
                btnRefresh.Visible = false;
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadDataSoursce();


        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (gpListOfOdbc.Visible)
            {
                if (listView_datasource.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Select the Datasource");
                    return;
                }
                if (listView_datasource.SelectedItems[0].SubItems[2].Text.Equals("Excel"))
                {
                    MessageBox.Show("Invalid Datasource");
                    return;
                }
                DataSource.DSNType tempDsn;
                tempDsn = (DataSource.DSNType)Enum.Parse(typeof(DataSource.DSNType), listView_datasource.SelectedItems[0].SubItems[2].Text);
                if (CanConnect(listView_datasource.SelectedItems[0].SubItems[1].Text, listView_datasource.SelectedItems[0].SubItems[6].Text, listView_datasource.SelectedItems[0].Text.ToString(), tempDsn))
                {
                    //  if (listView_datasource.SelectedItems[0].SubItems[2].Text == "Access" | listView_datasource.SelectedItems[0].SubItems[2].Text == "SQL")
                    // this.DataSource.GetTables(listViewtableViews, listView_datasource.SelectedItems[0].SubItems[1].Text, (DataSource.DSNType)Enum.Parse(typeof(DataSource.DSNType), listView_datasource.SelectedItems[0].SubItems[2].Text));
                    this.DataSource.connectionString = listView_datasource.SelectedItems[0].SubItems[1].Text;
                    this.DataSource.GetTables(comboBox1, listView_datasource.SelectedItems[0].SubItems[1].Text, (DataSource.DSNType)Enum.Parse(typeof(DataSource.DSNType), listView_datasource.SelectedItems[0].SubItems[2].Text));
                    //else
                    // this.DataSource.GetTables(listViewtableViews, listView_datasource.SelectedItems[0].SubItems[1].Text, (DataSource.DSNType)Enum.Parse(typeof(DataSource.DSNType), listView_datasource.SelectedItems[0].SubItems[2].Text));
                    //   MessageBox.Show("Invalid Datasource");
                    LoadGroupBoxes(1);
                    try
                    {
                        comboBox1.SelectedIndex = comboBox1.FindString(tablename);
                    }
                    catch { }
                }
            }
            else if (gpListOfTables.Visible)
            {
                DataGridViewComboBoxColumn cmbColumn = (DataGridViewComboBoxColumn)dataGridView1.Columns["DBColumns"];
                cmbColumn.DisplayMember = "ColumnName";
                cmbColumn.ValueMember = "ColumnName";

                
                // DataTable dtt = this.DataSource.GetTableFields(null, null, listView_datasource.SelectedItems[0].SubItems[1].Text, comboBox1.Text.Trim(), (DataSource.DSNType)Enum.Parse(typeof(DataSource.DSNType), comboBox1.ValueMember.ToString()));

                DataTable dtFields = this.DataSource.GetTableFields(null, null, listView_datasource.SelectedItems[0].SubItems[1].Text, comboBox1.Text.Trim(), (DataSource.DSNType)Enum.Parse(typeof(DataSource.DSNType), comboBox1.ValueMember.ToString()));
                DataRow Dr = dtFields.NewRow();
                Dr["Columnname"] = "--Select--";
                dtFields.Rows.InsertAt(Dr, 0);
                cmbColumn.DataSource = dtFields; //this.DataSource.GetTableFields(null, null, listView_datasource.SelectedItems[0].SubItems[1].Text, comboBox1.Text.Trim(), (DataSource.DSNType)Enum.Parse(typeof(DataSource.DSNType), comboBox1.ValueMember.ToString()));
                LoadGroupBoxes(2);

               // ((ComboBox)cmbColumn).SelectedIndex = 0;

                this.DataSource.TableName = comboBox1.Text;

                DataTable dtItems = new DataTable();
                dtItems.Columns.Add("Fileds");

                AddNewRow("Full Name", dtItems);
                AddNewRow("First Name", dtItems);
                AddNewRow("Last Name", dtItems);
                AddNewRow("Arabic Full Name", dtItems);
                AddNewRow("ID Number", dtItems);
                AddNewRow("Photo", dtItems);
                AddNewRow("Photo Path", dtItems);
                AddNewRow("IR Image", dtItems);
                AddNewRow("IR Image Path", dtItems);
                AddNewRow("Vis Image", dtItems);
                AddNewRow("Vis Image Path", dtItems);
                AddNewRow("UV Image", dtItems);
                AddNewRow("UV Image Path", dtItems);
                AddNewRow("Issue Date", dtItems);
                AddNewRow("Expiry Date", dtItems);
                AddNewRow("Sex", dtItems);
                AddNewRow("Date of Birth", dtItems);
                AddNewRow("ID Type", dtItems);
                AddNewRow("Marital Status", dtItems);
                AddNewRow("Nationality", dtItems);
                AddNewRow("Arabic Nationality", dtItems);
                AddNewRow("Title", dtItems);
                AddNewRow("Arabic Title", dtItems);
                AddNewRow("Card Number", dtItems);
                AddNewRow("Mother First Name", dtItems);
                AddNewRow("Arabic Mother First Name", dtItems);
                AddNewRow("Sponsor Name", dtItems);
                AddNewRow("Residency Type", dtItems);
                AddNewRow("Residency Number", dtItems);
                AddNewRow("Residency Expiry Date", dtItems);
                AddNewRow("Occupation", dtItems);
                AddNewRow("Occupation (Arabic)", dtItems);
                AddNewRow("Occupation Field", dtItems);
                AddNewRow("Company Name English", dtItems);
                AddNewRow("Company Name (Arabic)", dtItems);
                AddNewRow("Passport Number", dtItems);
                AddNewRow("Passport Issue Date", dtItems);
                AddNewRow("Passport Expiry Date", dtItems); 
                AddNewRow("Home Email", dtItems);
                AddNewRow("Work Email", dtItems);
                AddNewRow("Passport Country", dtItems); 
                AddNewRow("Mobile", dtItems);
                AddNewRow("Home Area English", dtItems);
                AddNewRow("Home City English", dtItems);
                AddNewRow("Home Po Box", dtItems);               
                AddNewRow("Place Of Birth English", dtItems);

                dataGridView1.DataSource = dtItems;
                button3.Text = "Save";
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    try
                    {
                        if (row.Cells[1].Value != null)
                        {
                            if (row.Cells[1].Value.Equals("Photo") || row.Cells[1].Value.Equals("IR Image") || row.Cells[1].Value.Equals("Vis Image") || row.Cells[1].Value.Equals("UV Image"))
                            {
                                System.Collections.Generic.List<Column> lst = this.DataSource.GetPhotoFields();
                                DataTable dtColumn = new DataTable();
                                dtColumn.Columns.Add("ColumnName");
                                foreach (Column clm in lst)
                                {
                                    DataRow rw = dtColumn.NewRow();
                                    rw["ColumnName"] = clm.Name;
                                    dtColumn.Rows.Add(rw);
                                }
                                ((DataGridViewComboBoxCell)row.Cells[0]).DataSource = dtColumn;

                            }

                            if (fldmapping.Contains(row.Cells[1].Value.ToString() + "[$$$$]"))
                            {
                                try
                                {
                                    string value = fldmapping.Remove(0, fldmapping.IndexOf(row.Cells[1].Value.ToString() + "[$$$$]") + (row.Cells[1].Value.ToString() + "[$$$$]").Length);
                                    if (value.Contains("[,,,]"))
                                        value = value.Remove(value.IndexOf("[,,,]"));
                                    row.Cells[0].Value = value;
                                }
                                catch (Exception ex)
                                {

                                }

                            }
                            else
                            {
                                try
                                {
                                    
                                    row.Cells[0].Value = "--Select--";
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                        }
                        else
                        {
                            try
                            {

                                row.Cells[0].Value = "--Select--";
                            }
                            catch (Exception ex)
                            {

                            }
                        }
                    }
                    catch(Exception ex)
                    {
                        string msg = ex.Message;
                    }
                }

            }
            else if (gpFields.Visible)
            {

                string fields = "";
                EIDAutoPoppulate.DataAccess.ConnectionHelper.ExecuteNonQuery("DELETE FROM OdbcSettings");
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    try
                    {
                        if (((DataGridViewComboBoxCell)row.Cells["DBColumns"]).Value != null)
                        {



                            if (!((DataGridViewComboBoxCell)row.Cells["DBColumns"]).Value.Equals("") && !((DataGridViewComboBoxCell)row.Cells["DBColumns"]).Value.Equals("--Select--"))
                            {
                                if (fields != "")
                                    fields += "[,,,]";
                                fields += row.Cells[1].Value.ToString() + "[$$$$]" +
                                    ((DataGridViewComboBoxCell)row.Cells[0]).Value.ToString();
                            }
                        }
                    }
                    catch { }
                }
                if (EIDAutoPoppulate.DataAccess.ConnectionHelper.ExecuteNonQuery("INSERT INTO OdbcSettings(FieldMapping, ConnectionString, DisplayOrderID, OdbcName, TableName, DSNType)VALUES('" + fields +
                      "','" + this.DataSource.ConnectionString + "',0,'" + listView_datasource.SelectedItems[0].SubItems[0].Text + "','" + this.DataSource.TableName + "','" + 
                      (DataSource.DSNType)Enum.Parse(typeof(DataSource.DSNType), comboBox1.ValueMember.ToString()) + "')"))
                {
                    MessageBox.Show("ODBC Settings Saved Successfully");
                }
            }
        }

        private bool CanConnect(string connectionString, string driver, string dsnName, DataSource.DSNType dsnType)
        {
            string finalConnString = "";
            bool result = true;
            //if (dsnType == DataSource.DSNType.Excel || dsnType == DataSource.DSNType.CSV)
            //{
            try
            {

                finalConnString = BuildConnectionString(connectionString);

                //Shijo
                int index = listView_datasource.FindItemWithText(dsnName).Index;

                if (finalConnString == "")
                    result = false;
                else
                {
                    //Shijo
                    listView_datasource.Items[index].SubItems[1].Text = finalConnString;
                    listView_datasource.Items[index].Selected = true;
                    connectionString = finalConnString;
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot establish the requested connection to Database", "ODBC", MessageBoxButtons.OK, MessageBoxIcon.Error);
                result = false;
            }

            return result;

        }
        private string BuildConnectionString(string conn)
        {

            IntPtr henv = IntPtr.Zero;
            IntPtr hdbc = IntPtr.Zero;
            string finalConnectionString = "";
            short result = 0;
            try
            {

                result = NativeMethods.SQLAllocEnv(out henv);

                if (!NativeMethods.SQL_SUCCEEDED(result))
                {
                    MessageBox.Show("Cannot establish the requested connection to Database", "ODBC", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return "";

                }

                result = NativeMethods.SQLAllocConnect(henv, out hdbc);
                if (!NativeMethods.SQL_SUCCEEDED(result))
                {
                    MessageBox.Show("Cannot establish the requested connection to Database", "ODBC", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return "";

                }

                string[] tempString = conn.Split(';');
                string currentConnectionString = tempString[0] + "; " + tempString[1];
                finalConnectionString = currentConnectionString;
                System.Text.StringBuilder newConnectionString = new System.Text.StringBuilder(1024);
                short newConnectionStringLength = 0;

                result = BizDraw.Data.NativeMethods.SQLDriverConnect(hdbc, this.Handle, currentConnectionString, (short)currentConnectionString.Length, newConnectionString, 1024, out newConnectionStringLength, BizDraw.Data.NativeMethods.SQL_DRIVER_COMPLETE);

                if (!BizDraw.Data.NativeMethods.SQL_SUCCEEDED(result) && result !=BizDraw.Data.NativeMethods.SQL_NO_DATA)
                {
                    MessageBox.Show("Cannot establish the requested connection to Database", "ODBC", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return "";
                }
                else
                {
                    BizDraw.Data.NativeMethods.SQLDisconnect(hdbc);
                }

                if (newConnectionStringLength > 0)
                {
                    finalConnectionString = newConnectionString.ToString();

                }
                else
                    finalConnectionString = "";
            }
            finally
            {
                if (hdbc != IntPtr.Zero)
                {
                    NativeMethods.SQLFreeConnect(hdbc);
                }
                if (henv != IntPtr.Zero)
                {
                    NativeMethods.SQLFreeEnv(henv);
                }
            }
            return finalConnectionString;
        }

        private static void AddNewRow(string fieldName, DataTable dtItems)
        {
            DataRow row = dtItems.NewRow();
            row[0] = fieldName;
            dtItems.Rows.Add(row);
          
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void gpListOfTables_Enter(object sender, EventArgs e)
        {

        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (gpListOfTables.Visible)
            {
                gpListOfOdbc.Visible = true;
                gpListOfTables.Visible = false;
                gpFields.Visible = false;
                btnOdbc.Visible = true;
                btnRefresh.Visible = true;
                btnPrevious.Visible = false;
            }
            if (gpFields.Visible)
            {
                gpListOfOdbc.Visible = false;
                gpListOfTables.Visible = true;
                gpFields.Visible = false;

                btnOdbc.Visible = false;
                btnRefresh.Visible = false;
                btnPrevious.Visible = true;
                button3.Text = "Next";
            }
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {

        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }
    }
    public class DSNNameComparer : IComparer<ODBCDSN>
    {
        public int Compare(ODBCDSN s1, ODBCDSN s2)
        {
            return (s1.GetDSNName().CompareTo(s2.GetDSNName()));
        }
    }
}
