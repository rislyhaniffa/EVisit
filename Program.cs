using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
//using EmiratesId.AE;
using System.Threading;
using System.Data;
using System.Security.Cryptography;
using EIDScanApp;

namespace EIDAutoPoppulate
{
    static class Program
    {
        private static long TryparseLong(string value)
        {
            long lg = 0;
            bool success = long.TryParse(value, out lg);
            return lg;
        }
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //Create a new folder to path
            string folderName = @"c:\EIDSCAN";
            string pathString = System.IO.Path.Combine(folderName, "PDF");
            System.IO.Directory.CreateDirectory(pathString);

            try
            {
                string[] finfo = System.IO.Directory.GetFiles(Application.StartupPath);
                foreach (string str in finfo)
                {
                    if(str.EndsWith(".log")) 
                    {
                       // System.IO.File.Delete(str);
                    }
                    if (str.Contains("EIDAToolkit_1.4.1_"))
                    {
                        System.IO.File.Delete(str);
                    }
                }

            }
            catch { }

            try
            {

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Thread.Sleep(1000);
                bool createdNew;

                Mutex m = new Mutex(true, "EIDScanApp", out createdNew);

                if (!createdNew)
                {
                    // myApp is already running...
                    MessageBox.Show("EID Scan is already running!", "Multiple Instances");
                    return;
                }

            }
            catch (Exception ex)
            {
            }

            try
            {

                EIDAutoPoppulate.License.Dongle dongle = new License.Dongle();

                if (!dongle.Liecensed())
                {
                    return;
                }

                if (EIDAutoPoppulate.DataAccess.ConnectionHelper.ExecuteDataTable("SELECT * FROM LCSettings").Rows.Count > 0)
                {
                    MessageBox.Show("License Suspended");
                    EIDAutoPoppulate.Debug.logs.WriteLines("License Suspended");
                    return;
                }

                Application.Run(new MainForm()); //shinoj remove comment
               // Application.Run(new EIDScanV2.frmAlTayerNew(null)); //shinoj remove

              // EIDScanV2.frmAlTayerNew frm = new EIDScanV2.frmAlTayerNew();



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        static  string SLNO= "";
        private static bool ValidateKey(string v)
        {
            try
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
                SLNO = aes.Decrypt(v, key, iv);
                return k.CheckKey(TryparseLong(SLNO.Remove(SLNO.Length-4)));
            }
            catch { return false; }
        }
    
    }
}
