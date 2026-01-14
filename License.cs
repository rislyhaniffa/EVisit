using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using EIDAutoPoppulate.DataAccess;
using System.Security.Cryptography;

namespace EIDScanApp
{
    public partial class License : Form
    {
        public DialogResult activate = DialogResult.Retry;
        public License()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AES aes = new AES(System.Text.Encoding.UTF8);
            KeyGenerator.SecurityManager sm = new KeyGenerator.SecurityManager();
            byte[] str = System.Text.Encoding.ASCII.GetBytes(txtProductKey.Text.Remove(7));

            byte[] key = new byte[32];
            for (int i = 0; i < 31; i++)
            {
                key[i] = (byte)i;
            }
            str.CopyTo(key, 0);
            byte[] iv = new byte[16];
            for (int i = 40; i < 56; i++)
            {
                iv[i - 40] = (byte)i;
            }
            str.CopyTo(iv, 6);
            if (ValidateKey())
            {
                if(int.Parse(SLNUMBER.Remove(0,SLNUMBER.Length-5))<int.Parse(DateTime.Now.ToString("MMdd")))
                {
                    MessageBox.Show("Activation Key Expired");
                    return;
                }
                ConnectionHelper.ExecuteNonQuery("DELETE FROM Liecense");
                if (ConnectionHelper.ExecuteNonQuery("INSERT INTO Liecense(RegTime, ActivationKey, CDKey, ProdKey, Product, Version)VALUES('"+ 
                    aes.Encrypt(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), key, iv) 
                    + "','" + txtActivationKey.Text + "','','" + txtProductKey.Text + "','EIDSCAN','"+ aes.Encrypt("DEMO", key, iv) + "')"))
                {
                    MessageBox.Show("Activated Successfully");
                    activate = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error in Activate");
                }
            }
            //if (!Timepaq_Module.ModTimepaq.ReturnCDKey_ValidOrNot(txtCdKey.Text))
            //{
            //    MessageBox.Show("Invalid Details");
            //    return;
            //}
            //if (!Timepaq_Module.ModTimepaq.ReturnRegKey_ValidOrNot(txtActivationKey.Text))
            //{
            //    MessageBox.Show("Invalid Details");
            //    return;
            //}
            //if (Timepaq_Module.ModTimepaq.ReturnCDKey_ValidOrNot(txtCdKey.Text))
            //{
            //    ConnectionHelper.ExecuteNonQuery("DELETE FROM Liecense");
            //    if (ConnectionHelper.ExecuteNonQuery("INSERT INTO Liecense(ActivationKey, CDKey, ProdKey, Product, Version)VALUES('" + txtActivationKey.Text + "','" + txtCdKey.Text + "','" + txtProductKey.Text + "','EIDSCAN','STANDARD')"))
            //    {
            //        MessageBox.Show("Activated Successfully");
            //        activate = DialogResult.OK;
            //        this.Close();
            //    }
            //    else
            //    {
            //        MessageBox.Show("Error in Activate");
            //    }
            //}
        }
        string SLNUMBER = "";
        private bool ValidateKey()
        {
            KeyGenerator.SecurityManager k = new KeyGenerator.SecurityManager();

            AES aes = new AES(System.Text.Encoding.UTF8);

            RNGCryptoServiceProvider rngCsp = new RNGCryptoServiceProvider();


            byte[] str = System.Text.Encoding.ASCII.GetBytes("EIDSCAN");

            byte[] key = new byte[32];
            for (int i = 0; i < 31; i++)
            {
                key[i] = (byte)i;
            }
            str.CopyTo(key, 0);
            byte[] iv = new byte[16];
            for (int i = 40; i < 56; i++)
            {
                iv[i - 40] = (byte)i;
            }

            str.CopyTo(iv, 6);
            SLNUMBER = aes.Decrypt(txtActivationKey.Text, key, iv);
            return k.CheckKey(TryparseLong(SLNUMBER.Remove(SLNUMBER.Length-4)));
        }
        private long TryparseLong(string value)
        {
            long lg = 0;
            bool success = long.TryParse(value, out lg);
            return lg;
        }
        private void button1_Click(object sender, EventArgs e)
        {
         // txtCdKey.Text=Timepaq_Module.ModTimepaq.returnCDKey(txtProductKey.Text);
        }

        private void License_Load(object sender, EventArgs e)
        {
            AES aes = new AES(System.Text.Encoding.UTF8);
            KeyGenerator.SecurityManager sm = new KeyGenerator.SecurityManager();

            RNGCryptoServiceProvider rngCsp = new RNGCryptoServiceProvider();
            long serial = sm.GetSerial();
         //   long key1 = new KeyGenerator.KeyGenerator().GenerateKey(serial);
            byte[] str = Encoding.ASCII.GetBytes("EIDSCAN");

            byte[] key = new byte[32];
            for (int i = 0; i < 31; i++)
            {
                key[i] = (byte)i;
            }
            str.CopyTo(key, 0);
            byte[] iv = new byte[16];
            for (int i = 40; i < 56; i++)
            {
                iv[i - 40] = (byte)i;
            }
            str.CopyTo(iv, 6);

            txtProductKey.Text = aes.Encrypt(serial.ToString(), key, iv);
        }
    }
}
