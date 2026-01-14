using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using EIDAutoPoppulate.DataAccess;
using System.Data.SQLite;

namespace EIDAutoPoppulate
{
    public partial class PhotoLocation : Form
    {
        public PhotoLocation()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Equals(""))
            {
                MessageBox.Show("Select The Photo Location");
                return;
            }
            SQLiteCommand cmd = new SQLiteCommand("UPDATE Settings SET PhotoLocation=@PhotoLocation, UVImageLocation=@UVImageLocation, VisImageLocation=@VisImageLocation, IRImageLocation=@IRImageLocation");
            cmd.Parameters.Add("@PhotoLocation", DbType.String).Value = textBox1.Text;
            cmd.Parameters.Add("@UVImageLocation", DbType.String).Value = textBox4.Text;
            cmd.Parameters.Add("@VisImageLocation", DbType.String).Value = textBox2.Text;
            cmd.Parameters.Add("@IRImageLocation", DbType.String).Value = textBox3.Text;
            if (ConnectionHelper.ExecuteNonQuery(cmd))
            {
                MessageBox.Show("Photo Location Saved Successfully");
            }
            else
            {
                MessageBox.Show("Error while saving the location");
            }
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
           if(folderBrowserDialog1.ShowDialog()==DialogResult.OK)
            textBox1.Text = folderBrowserDialog1.SelectedPath;
        }

        private void PhotoLocation_Load(object sender, EventArgs e)
        {
            using (DataTable dt = ConnectionHelper.ExecuteDataTable("SELECT PhotoLocation, UVImageLocation, VisImageLocation, IRImageLocation FROM Settings"))
            {
                if (dt.Rows.Count > 0)
                {
                    if (!dt.Rows[0][0].ToString().Equals(""))
                    {
                        textBox1.Text = dt.Rows[0][0].ToString();
                        textBox4.Text=dt.Rows[0]["UVImageLocation"].ToString();
                        textBox2.Text=dt.Rows[0]["VisImageLocation"].ToString();
                        textBox3.Text=dt.Rows[0]["IRImageLocation"].ToString();
                      
                    }
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
                textBox3.Text = folderBrowserDialog1.SelectedPath;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
                textBox2.Text = folderBrowserDialog1.SelectedPath;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
                textBox4.Text = folderBrowserDialog1.SelectedPath;
        }
    }
}
