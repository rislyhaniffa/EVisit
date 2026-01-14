using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using EIDAutoPoppulate.DataAccess;
using EIDAutoPoppulate.GUI;

namespace EIDAutoPoppulate
{
    public partial class Form1 : Form
    {
        DataTable dtAddedItems = new DataTable();
        public Form1()
        {
            InitializeComponent();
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
        private void button2_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < listBox2.SelectedItems.Count;i++ )
            {
                //listBox2.Items.Remove(listBox2.SelectedItems[i]);
                dtAddedItems.Rows.RemoveAt(listBox2.Items.IndexOf(listBox2.SelectedItems[i]));
                listBox2.DataSource = null;
                listBox2.DisplayMember = "FieldName";
                listBox2.ValueMember = "ID";
                listBox2.DataSource = dtAddedItems;
            }

          
        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (object objItem in listBox1.SelectedItems)
            {
                if (objItem.ToString().Equals("[CUSTOM KEY]"))
                {
                    string key= "[" + Microsoft.VisualBasic.Interaction.InputBox("Enter The Key Value", "Enter The Key Value", "", -1, -1) + "]";
                    DataRow dr = dtAddedItems.NewRow();
                    dr["FieldName"] = key;
                    dr["ID"] = dtAddedItems.Rows.Count + 1;
                    dtAddedItems.Rows.Add(dr);
                    listBox2.DataSource = null;
                    listBox2.DisplayMember = "FieldName";
                    listBox2.ValueMember = "ID";
                    listBox2.DataSource = dtAddedItems;
                   // listBox2.Items.Add(key);
                }
                else
                {
                   // listBox2.Items.Add(objItem);
                  //  listBox2.ContextMenu = contextMenuStrip1;
                    DataRow dr = dtAddedItems.NewRow();
                    dr["FieldName"] = objItem.ToString();
                    dr["ID"] = dtAddedItems.Rows.Count + 1;
                    dtAddedItems.Rows.Add(dr);
                    listBox2.DataSource = null;
                    listBox2.DisplayMember = "FieldName";
                    listBox2.ValueMember = "ID";
                    listBox2.DataSource = dtAddedItems;
                }
            }
            listBox1.SelectedIndex = -1;
        }
        private string FindCheckBoxValue()
        {
            if (comboBox1.SelectedIndex == 1)
                return "AutoFill";
            if (comboBox1.SelectedIndex == 2)
                return "ExportToExcel";
            if (comboBox1.SelectedIndex == 3)
                return "ExportToPdf";
            if (comboBox1.SelectedIndex == 4)
                return "ExportToTxt";
            if (comboBox1.SelectedIndex == 5)
                return "ExportToXml";

            return "Fields";
        }
        private string FindFieldName()
        {
            if (comboBox1.SelectedIndex == 1)
                return "Fields";
            if (comboBox1.SelectedIndex == 2)
                return "FieldsExcel";
            if (comboBox1.SelectedIndex == 3)
                return "FieldsPDF";
            if (comboBox1.SelectedIndex == 4)
                return "FieldsTXT";
            if (comboBox1.SelectedIndex == 5)
                return "FieldsXML";

            return "Fields";
        }
        private void button3_Click(object sender, EventArgs e)
        {

            if (listBox2.Items.Count == 0)
            {
                MessageBox.Show("Select Display Order");
                return;
            }
            if (comboBox1.SelectedIndex> 1 && textBox1.Text.Equals(""))
            {
                MessageBox.Show("Select the folder to create file");
                return;
            }
            string flds = "";
            foreach (object obj in listBox2.Items)
            {
                if (flds != "")
                    flds += ",_,$$###.^^^^@";
                flds += ((DataRowView)obj).Row["FieldName"].ToString();
            }
            if (comboBox1.SelectedIndex == 1)
            {
                if (ConnectionHelper.ExecuteNonQuery("UPDATE Settings SET " + FindFieldsR() + "=1, " + FindFieldName() + "='" + flds + "'," + FindCheckBoxValue() + "=" + (checkBox1.Checked ? "1" : "0")))
                {
                    MessageBox.Show("Display Order successfully");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error in saving the display Order");
                }
            }
            else
            {
                if (ConnectionHelper.ExecuteNonQuery("UPDATE Settings SET " + FindFieldsR() + "=1, " + FindFieldName() + "='" + flds + "'," + FindPathField() + "='" + textBox1.Text.Replace("'", "''") + "', "+FindCheckBoxValue()+"="+ (checkBox1.Checked ? "1" : "0")))
                {
                    MessageBox.Show("Display Order successfully");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error in saving the display Order");
                }
            }
        }

        private string FindFieldsR()
        {
            if (comboBox1.SelectedIndex == 1)
                return "AutoFill";
            if (comboBox1.SelectedIndex == 2)
                return "ExportToExcel";
            if (comboBox1.SelectedIndex == 3)
                return "ExportToPdf";
            if (comboBox1.SelectedIndex == 4)
                return "ExportToTxt";
            if (comboBox1.SelectedIndex ==5)
                return "ExportToXml";

            return "Fields";
        }

        private string FindPathField()
        {
            if (comboBox1.SelectedIndex == 1)
                return "''";
            if (comboBox1.SelectedIndex == 2)
                return "ExcelLocation";
            if (comboBox1.SelectedIndex == 3)
                return "PdfLocation";
            if (comboBox1.SelectedIndex == 4)
                return "TextFileLocation";
            if (comboBox1.SelectedIndex == 5)
                return "XmlLocation";

            return "Fields";
        }
        //private string GetFieldName()
        //{
        //    if (comboBox1.SelectedIndex == 1)
        //    {
        //        return "Fields,AutoFill, ";
        //    }
        //}
         public string type = "";
         private void Form1_Load(object sender, EventArgs e)
         {
             comboBox1.SelectedIndex = comboBox1.FindString(type);

          

           listBox1.Items.Insert(10,"First Name");
            listBox1.Items.Insert(11, "Middle Name");
            listBox1.Items.Insert(12, "Last Name");
         

            dtAddedItems.Columns.Add("FieldName");
             dtAddedItems.Columns.Add("ID", System.Type.GetType("System.Int32"));
             //dtAddedItems.Columns[1].AutoIncrement = true;
             //dtAddedItems.Columns[1].AutoIncrementSeed = 0;
             //dtAddedItems.Columns[1].AutoIncrementStep = 1;
             if (comboBox1.SelectedIndex < 0)
                 comboBox1.SelectedIndex = 0;

             using (DataTable dt = ConnectionHelper.ExecuteDataTable("SELECT " + FindFieldName() + " as FieldName," + FindPathField() + " as PathField,"+FindCheckBoxValue()+" as ChkValue FROM Settings"))
             {
                 if (dt.Rows.Count > 0)
                 {
                     if (!dt.Rows[0][0].ToString().Equals(""))
                     {
                         string[] str = new string[1] { ",_,$$###.^^^^@" };
                         string[] fileds = dt.Rows[0][0].ToString().Split(str, StringSplitOptions.None);
                         DataRow dr = null;
                         foreach (string item in fileds)
                         {
                             dr = dtAddedItems.NewRow();
                             dr["FieldName"] = item;
                             dr["ID"] = dtAddedItems.Rows.Count + 1;
                             dtAddedItems.Rows.Add(dr);
                             //if (item != "")
                             //    listBox2.Items.Add(item);                           
                         }
                         listBox2.DisplayMember = "FieldName";
                         listBox2.ValueMember = "ID";
                         listBox2.DataSource = dtAddedItems;

                         textBox1.Text = dt.Rows[0]["PathField"].ToString();

                        checkBox1.Checked = (dt.Rows[0]["ChkValue"].ToString().Equals("1") ? true : false);
                     }
                 }

             }

         }

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void listBox2_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                //select the item under the mouse pointer
                listBox2.SelectedIndex = listBox2.IndexFromPoint(e.Location);
                if (listBox2.SelectedIndex != -1)
                {
                    //contextMenuStrip1.
                    contextMenuStrip1.Show(Cursor.Position);// new Point(e.Location.X + this.Location.X + listBox2.Location.X, e.Location.Y + this.Location.Y + listBox2.Location.Y));
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
          //  Microsoft.VisualBasic.Interaction.InputBox(
        }

        private void button6_Click(object sender, EventArgs e)
        {
            foreach (object objItem in listBox1.Items)
            {
                if (objItem.ToString().StartsWith("[") && objItem.ToString().EndsWith("]"))
                {
                    //string key = "[" + Microsoft.VisualBasic.Interaction.InputBox("Enter The Key Value", "Enter The Key Value", "", -1, -1) + "]";
                    //listBox2.Items.Add(key);
                }
                else
                {
                   // listBox2.Items.Add(objItem);
                    DataRow dr = dtAddedItems.NewRow();

                    dr["FieldName"] = objItem.ToString();
                    dr["ID"] = dtAddedItems.Rows.Count + 1;
                    dtAddedItems.Rows.Add(dr);

                   
                }
            }
            listBox2.DataSource = null;
            listBox2.DisplayMember = "FieldName";
            listBox2.ValueMember = "ID";
            listBox2.DataSource = dtAddedItems;
            listBox1.SelectedIndex = -1;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            foreach (object objItem in listBox1.SelectedItems)
            {
                if (objItem.ToString().Equals("[CUSTOM KEY]"))
                {
                    string key = "[" + Microsoft.VisualBasic.Interaction.InputBox("Enter The Key Value", "Enter The Key Value", "", -1, -1) + "]";
                    //listBox2.Items.Add(key);

                    //listBox2.Items.Add("[TAB]");


                    DataRow dr = dtAddedItems.NewRow();
                    dr["FieldName"] = key;
                    dr["ID"] = dtAddedItems.Rows.Count + 1;
                    dtAddedItems.Rows.Add(dr);                 
                   

                     dr = dtAddedItems.NewRow();
                     dr["FieldName"] = "[TAB]";
                    dr["ID"] = dtAddedItems.Rows.Count + 1;
                    dtAddedItems.Rows.Add(dr);

                    listBox2.DataSource = null;
                    listBox2.DisplayMember = "FieldName";
                    listBox2.ValueMember = "ID";
                    listBox2.DataSource = dtAddedItems;
                }
                else
                {
                    //listBox2.Items.Add(objItem);

                    //listBox2.Items.Add("[TAB]");
                    DataRow dr = dtAddedItems.NewRow();
                    dr["FieldName"] = objItem.ToString();
                    dr["ID"] = dtAddedItems.Rows.Count + 1;
                    dtAddedItems.Rows.Add(dr);


                    dr = dtAddedItems.NewRow();
                    dr["FieldName"] = "[TAB]";
                    dr["ID"] = dtAddedItems.Rows.Count + 1;
                    dtAddedItems.Rows.Add(dr);

                    listBox2.DataSource = null;
                    listBox2.DisplayMember = "FieldName";
                    listBox2.ValueMember = "ID";
                    listBox2.DataSource = dtAddedItems;
                    //  listBox2.ContextMenu = contextMenuStrip1;
                }
            }
            listBox1.SelectedIndex = -1;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            foreach (object objItem in listBox1.SelectedItems)
            {
                if (objItem.ToString().Equals("[CUSTOM KEY]"))
                {
                    string key = "[" + Microsoft.VisualBasic.Interaction.InputBox("Enter The Key Value", "Enter The Key Value", "", -1, -1) + "]";
                    //listBox2.Items.Add(key);

                    //listBox2.Items.Add("[TAB]");


                    DataRow dr = dtAddedItems.NewRow();
                    dr["FieldName"] = key;
                    dr["ID"] = dtAddedItems.Rows.Count + 1;
                    dtAddedItems.Rows.Add(dr);


                    dr = dtAddedItems.NewRow();
                    dr["FieldName"] = "[ENTER]";
                    dr["ID"] = dtAddedItems.Rows.Count + 1;
                    dtAddedItems.Rows.Add(dr);

                    listBox2.DataSource = null;
                    listBox2.DisplayMember = "FieldName";
                    listBox2.ValueMember = "ID";
                    listBox2.DataSource = dtAddedItems;
                }
                else
                {
                    //listBox2.Items.Add(objItem);

                    //listBox2.Items.Add("[TAB]");
                    DataRow dr = dtAddedItems.NewRow();
                    dr["FieldName"] = objItem.ToString();
                    dr["ID"] = dtAddedItems.Rows.Count + 1;
                    dtAddedItems.Rows.Add(dr);


                    dr = dtAddedItems.NewRow();
                    dr["FieldName"] = "[ENTER]";
                    dr["ID"] = dtAddedItems.Rows.Count + 1;
                    dtAddedItems.Rows.Add(dr);

                    listBox2.DataSource = null;
                    listBox2.DisplayMember = "FieldName";
                    listBox2.ValueMember = "ID";
                    listBox2.DataSource = dtAddedItems;
                    //  listBox2.ContextMenu = contextMenuStrip1;
                }
            }
            listBox1.SelectedIndex = -1;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            foreach (object objItem in listBox1.Items)
            {
                if (objItem.ToString().StartsWith("[") && objItem.ToString().EndsWith("]"))
                {
                    
                }
                else
                {
                    //listBox2.Items.Add(objItem);

                    //listBox2.Items.Add("[TAB]");
                    DataRow dr = dtAddedItems.NewRow();
                    dr["FieldName"] = objItem.ToString();
                    dr["ID"] = dtAddedItems.Rows.Count + 1;
                    dtAddedItems.Rows.Add(dr);


                    dr = dtAddedItems.NewRow();
                    dr["FieldName"] = "[TAB]";
                    dr["ID"] = dtAddedItems.Rows.Count + 1;
                    dtAddedItems.Rows.Add(dr);

                   
                    //  listBox2.ContextMenu = contextMenuStrip1;
                }
            }
            listBox2.DataSource = null;
            listBox2.DisplayMember = "FieldName";
            listBox2.ValueMember = "ID";
            listBox2.DataSource = dtAddedItems;
            listBox1.SelectedIndex = -1;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            foreach (object objItem in listBox1.Items)
            {
                if (objItem.ToString().StartsWith("[") && objItem.ToString().EndsWith("]"))
                {

                }
                else
                {
                    //listBox2.Items.Add(objItem);

                    //listBox2.Items.Add("[TAB]");
                    DataRow dr = dtAddedItems.NewRow();
                    dr["FieldName"] = objItem.ToString();
                    dr["ID"] = dtAddedItems.Rows.Count + 1;
                    dtAddedItems.Rows.Add(dr);


                    dr = dtAddedItems.NewRow();
                    dr["FieldName"] = "[ENTER]";
                    dr["ID"] = dtAddedItems.Rows.Count + 1;
                    dtAddedItems.Rows.Add(dr);


                    //  listBox2.ContextMenu = contextMenuStrip1;
                }
            }
            listBox2.DataSource = null;
            listBox2.DisplayMember = "FieldName";
            listBox2.ValueMember = "ID";
            listBox2.DataSource = dtAddedItems;
            listBox1.SelectedIndex = -1;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            dtAddedItems = new DataTable();
            dtAddedItems.Columns.Add("FieldName");
            dtAddedItems.Columns.Add("ID");
            listBox2.DataSource = null;
            listBox2.DataSource = dtAddedItems;
           // listBox2.Items.Clear();
            //for (int i = 0; i < listBox2.Items.Count; i++)
            //{
            //    try
            //    {
            //        listBox2.Items.Remove(listBox2.SelectedItems[i]);
            //    }
            //}
        }

        private void contextMenuStrip1_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void moveUpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MoveItem(-1);
        }

        public void MoveItem(int direction)
        {
            // Checking selected item
            if (listBox2.SelectedItem == null || listBox2.SelectedIndex < 0)
                return; // No selected item - nothing to do

            // Calculate new index using move direction
            int newIndex = listBox2.SelectedIndex + direction;

            // Checking bounds of the range
            if (newIndex < 0 || newIndex >= listBox2.Items.Count)
                return; // Index out of range - nothing to do

            object selected = listBox2.SelectedItem;

            
            // Removing removable element
        //    listBox2.Items.Remove(listBox2.Items[listBox2.SelectedIndex]);
            string value=((DataRowView)selected).Row["FieldName"].ToString();  
            dtAddedItems.Rows.RemoveAt(listBox2.SelectedIndex);
            // Insert it in new position
          //  listBox2.Items.Insert(newIndex, selected);
            DataRow dr = dtAddedItems.NewRow();
            dr["FieldName"] = value;          
            int i = 0;
            foreach (DataRow drow in dtAddedItems.Rows)
            {
                i += 1;
                drow["ID"] = i;
            }
            dtAddedItems.Rows.InsertAt(dr, newIndex);
            listBox2.DataSource = null;
            listBox2.DisplayMember = "FieldName";
            listBox2.ValueMember = "ID";
            listBox2.DataSource = dtAddedItems;
            // Restore selection
            listBox2.SetSelected(newIndex, true);
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            MoveItem(1);
          
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (object item in listBox2.SelectedItems)
                {
                   // listBox2.Items.Remove(item);
                    dtAddedItems.Rows.RemoveAt(listBox2.Items.IndexOf(item));
                    listBox2.DataSource = null;
                    listBox2.DisplayMember = "FieldName";
                    listBox2.ValueMember = "ID";
                    listBox2.DataSource = dtAddedItems;
                }
            }
            catch { }
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                textBox1.Text = folderBrowserDialog1.SelectedPath;
                // excelFolder.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (object item in listBox2.SelectedItems)
                {
                    // listBox2.Items.Remove(item);
                    dtAddedItems.Rows.RemoveAt(listBox2.Items.IndexOf(item));
                    listBox2.DataSource = null;
                    listBox2.DisplayMember = "FieldName";
                    listBox2.ValueMember = "ID";
                    listBox2.DataSource = dtAddedItems;
                }
            }
            catch { }
        }
    }
}
