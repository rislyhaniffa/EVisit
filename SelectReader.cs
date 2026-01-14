using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using System.Data.SQLite;
using EIDAutoPoppulate.DataAccess;

namespace EIDAutoPoppulate
{
    public partial class SelectReader : Form
    {
        //protected ReaderManagement readersMgr = null;
        //protected PCSCReader reader = null;
        public SelectReader()
        {
            InitializeComponent();
           // this.readersMgr = rdMgr;
        }
        //protected override void OnPaintBackground(PaintEventArgs pevent)
        //{
        //    try
        //    {
        //        base.OnPaintBackground(pevent);
        //        using (System.Drawing.Drawing2D.LinearGradientBrush brush = new System.Drawing.Drawing2D.LinearGradientBrush(ClientRectangle, System.Drawing.Color.White, System.Drawing.Color.FromArgb(188, 206, 230), System.Drawing.Drawing2D.LinearGradientMode.Vertical))
        //        {
        //            pevent.Graphics.FillRectangle(brush, ClientRectangle);
        //        }
        //    }
        //    catch { }
        //}
        private void SelectReader_Load(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    comboBox1.Items.Add("--Select--");
                    //for (int i = 0; i < readersMgr.Readers.Length; i++)
                    //{
                    //    comboBox1.Items.Add(readersMgr.Readers[i].ReaderName);
                    //}
                    comboBox1.SelectedIndex = 0;
                }
                catch { }
                using (DataTable dt = ConnectionHelper.ExecuteDataTable("SELECT ReaderName, PassportScanner FROM Settings"))
                {
                    if (dt.Rows.Count > 0)
                    {
                        if (!dt.Rows[0][0].ToString().Equals(""))
                        {
                            comboBox1.SelectedIndex = comboBox1.FindString(dt.Rows[0][0].ToString());
                            
                            comboBox2.SelectedIndex = comboBox2.FindString(dt.Rows[0][1].ToString());
                        }
                    }
                }
            }
            catch { }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0 && comboBox2.SelectedIndex==0)
            {
                MessageBox.Show("Select the reader");
                return;
            }
            if (ConnectionHelper.ExecuteNonQuery("UPDATE Settings SET ReaderName='" + comboBox1.Text + "', PassportScanner='"+comboBox2.Text+"'"))
            {
                MessageBox.Show("Reader name saved successfully, Please restart the application to apply changes");
                this.Close();
            }
            else
            {
                MessageBox.Show("Error in saving the reader name");
            }
        }
    }
}
