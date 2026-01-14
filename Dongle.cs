using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using lc_handle_t = System.UInt32;
using System.Security.Cryptography;
using System.Runtime.Serialization;

namespace EIDAutoPoppulate.License
{
    class Dongle
    {
        public static string version = "Demo";
        static public uint LC_SUCCESS = 0;  // Successful
        static public uint LC_OPEN_DEVICE_FAILED = 1;  // Open device failed
        static public uint LC_FIND_DEVICE_FAILED = 2;  // No matching device was found
        static public uint LC_INVALID_PARAMETER = 3;  // Parameter Error
        static public uint LC_INVALID_BLOCK_NUMBER = 4;  // Block Error
        static public uint LC_HARDWARE_COMMUNICATE_ERROR = 5;  // Communication error with hardware
        static public uint LC_INVALID_PASSWORD = 6;  // Invalid Password
        static public uint LC_ACCESS_DENIED = 7;  // No privileges
        static public uint LC_ALREADY_OPENED = 8;  // Device is open
        static public uint LC_ALLOCATE_MEMORY_FAILED = 9;  // Allocate memory failed
        static public uint LC_INVALID_UPDATE_PACKAGE = 10; // Invalid update package
        static public uint LC_SYN_ERROR = 11; // thread Synchronization error
        static public uint LC_OTHER_ERROR = 12;// Other unknown exceptions

        [DllImport("lc.dll")]
        private static extern int LC_open(int vendor, int index, ref lc_handle_t handle);
        [DllImport("lc.dll")]
        private static extern int LC_close(lc_handle_t handle);
        [DllImport("lc.dll")]
        private static extern int LC_passwd(lc_handle_t handle, int type, byte[] passwd);
        [DllImport("lc.dll")]
        private static extern int LC_read(lc_handle_t handle, int block, byte[] buffer);
        [DllImport("lc.dll")]
        private static extern int LC_write(lc_handle_t handle, int block, byte[] buffer);
        [DllImport("lc.dll")]
        private static extern int LC_encrypt(lc_handle_t handle, byte[] plaintext, byte[] ciphertext);
        [DllImport("lc.dll")]
        private static extern int LC_decrypt(lc_handle_t handle, byte[] ciphertext, byte[] plaintext);
        [DllImport("lc.dll")]
        private static extern int LC_set_passwd(lc_handle_t handle, int type, byte[] newpasswd, int retries);
        [DllImport("lc.dll")]
        private static extern int LC_change_passwd(lc_handle_t handle, int type, byte[] oldpasswd, byte[] newpasswd);
        [DllImport("lc.dll")]
        private static extern int LC_get_hardware_info(lc_handle_t handle, ref LC_hardware_info info);
        [DllImport("lc.dll")]
        private static extern int LC_get_software_info(ref LC_software_info info);
        [DllImport("lc.dll")]
        private static extern int LC_hmac(lc_handle_t handle, byte[] text, int textlen, byte[] digest);
        [DllImport("lc.dll")]
        private static extern int LC_hmac_software(byte[] text, int textlen, byte[] key, byte[] digest);
        [DllImport("lc.dll")]
        private static extern int LC_update(lc_handle_t handle, byte[] buffer);
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        // Hardware information structure
        public struct LC_hardware_info
        {
            public int developerNumber;             // Developer ID
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
            public byte[] serialNumber;             // Unique Device Serial Number
            public int setDate;                     // Manufacturing date
            public int reservation;                // Reserve
        }

        // Software information structure
        public struct LC_software_info
        {
            public int version;        // Software edition
            public int reservation;    // Reserve
        }
        public string FindSLNumber()
        {
            lc_handle_t handle = 0;
            int res;

            // open device
            res = LC_open(0, 0, ref handle);
            if (res != LC_SUCCESS)
            {
                // MessageBox.Show("open failed!");
                Console.WriteLine("ERROR CODE:{0}", res);
                Console.ReadLine();
                LC_close(handle);
                return "Not Connected";
            }
            Console.WriteLine("open succeed!");

            // get hardware info
            LC_hardware_info info = new LC_hardware_info();

            res = LC_get_hardware_info(handle, ref info);
            if (res != LC_SUCCESS)
            {
                //   MessageBox.Show("get hardware info failed!");
                Console.WriteLine("ERROR CODE:{0}", res);
                Console.ReadLine();
                LC_close(handle);
                return "Error Reading";
            }
            LC_close(handle);
            return System.Text.Encoding.Default.GetString(info.serialNumber);
        }

        public string GetVersion()
        {
            lc_handle_t handle = 0;
            int res;

            // open device
            res = LC_open(0, 0, ref handle);
            if (res != LC_SUCCESS)
            {
                Console.WriteLine("ERROR CODE:{0}", res);
                Console.ReadLine();

                return "Demo"; //shinoj added . LC_close(handle); closes the application

                //LC_close(handle); //shinoj commented
                //return "Demo";    //shinoj commented
            }

            Console.WriteLine("open succeed!");

            // get hardware info
            LC_hardware_info info = new LC_hardware_info();

            res = LC_get_hardware_info(handle, ref info);
            if (res != LC_SUCCESS)
            {
                //   MessageBox.Show("get hardware info failed!");
                Console.WriteLine("ERROR CODE:{0}", res);
                Console.ReadLine();

                LC_close(handle); 
                return "Demo";    
            }


            //verify user password
            byte[] passwd = Encoding.ASCII.GetBytes("09876543");//{ (byte)'1', (byte)'2', (byte)'3', (byte)'4', (byte)'5', (byte)'6', (byte)'7', (byte)'8' };
            res = LC_passwd(handle, 1, passwd);
            if (res != LC_SUCCESS)
            {
                //  MessageBox.Show("verify user password failed!");
                Console.WriteLine("ERROR CODE:{0}", res);
                Console.ReadLine();
                LC_close(handle);
                return "Demo";
            }

            // Read Block 0
            byte[] outdata = new byte[512]; // at least 512 bytes

            res = LC_read(handle, 2, outdata);
            if (res != LC_SUCCESS)
            {
                //  MessageBox.Show("read block 0 failed!");
                Console.WriteLine("ERROR CODE:{0}", res);
                Console.ReadLine();
                LC_close(handle);
                return "Demo";
            }
            string value = System.Text.Encoding.Default.GetString(outdata);
            if (!value.ToLower().Contains("eid"))
            {
                LC_close(handle);

                return "Standard";
            }
            else if (value.ToLower().Contains("premium"))
            {
                LC_close(handle);
                return "Premium";
            }
            else if (value.ToLower().Contains("standard"))
            {
                LC_close(handle);
                return "Standard";
            }
            else if (value.ToLower().Contains("proffessional"))
            {
                LC_close(handle);
                return "Proffessional";

            }
            else if (value.ToLower().Contains("ultimate"))
            {
                LC_close(handle);
                return "Ultimate";

            }
            LC_close(handle);
            return "Standard";

        }

        public static bool WriteLog = false;

        public bool Liecensed()
        {

            if (System.IO.File.Exists(Application.StartupPath + "\\EIDSCAN.txt"))
            {
                EIDAutoPoppulate.Debug.logs.WriteLines("Liecense Suspended");
                return false;
            }

            if (EIDAutoPoppulate.DataAccess.ConnectionHelper.ExecuteDataTable("SELECT * FROM LCSettings").Rows.Count > 0)
            {
                EIDAutoPoppulate.Debug.logs.WriteLines("Liecense Suspended");
                return false;
            }

            EIDAutoPoppulate.License.Dongle.version =new EIDAutoPoppulate.License.Dongle().GetVersion();

            if (EIDAutoPoppulate.License.Dongle.version.Equals("Demo"))
            {

                using (DataTable dt = DataAccess.ConnectionHelper.ExecuteDataTable("SELECT * FROM Liecense"))
                {
                    if (dt.Rows.Count > 0)
                    {

                        long serial = 0;

                        if (ValidateKey(dt.Rows[0]["ActivationKey"].ToString())) //shinoj nnoe
                        {
                            return true;
                        }


                        if (ValidateKey(dt.Rows[0]["ActivationKey"].ToString()))
                        {

                            if (int.Parse(SLNO.Remove(0, SLNO.Length - 5)) + 15 < int.Parse(DateTime.Now.ToString("MMdd")))
                            {

                                if (!WriteLog)
                                    MessageBox.Show("Activation Key Expired");
                                return false;
                            }
                            AES aes = new AES(System.Text.Encoding.UTF8);
                            KeyGenerator.SecurityManager sm = new KeyGenerator.SecurityManager();
                            byte[] str = System.Text.Encoding.ASCII.GetBytes(dt.Rows[0]["ProdKey"].ToString().Remove(7));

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

                            DateTime dtregtime = DateTime.Now;
                            try
                            {
                                dtregtime = DateTime.ParseExact(aes.Decrypt(dt.Rows[0]["RegTime"].ToString(), key, iv),
                                "dd/MM/yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
                            }
                            catch
                            {
                                try
                                {
                                    dtregtime = DateTime.ParseExact(aes.Decrypt(dt.Rows[0]["RegTime"].ToString(), key, iv),
                                "dd-MM-yyyy HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
                                }
                                catch (Exception ex) { MessageBox.Show(ex.Message); return false; }
                            }
                            try
                            {
                                if (dtregtime.AddDays(7) < DateTime.Now)
                                {
                                    if (!WriteLog)
                                        MessageBox.Show("Trial Period Expired");
                                    return false;
                                }
                            }
                            catch (Exception e)
                            {
                                MessageBox.Show(e.Message);
                            }
                        }
                        else
                        {
                            EIDScanApp.License Obj = new EIDScanApp.License();
                            Obj.ShowDialog();
                            if (Obj.activate != DialogResult.OK)
                            {
                                if (!WriteLog)
                                    MessageBox.Show("Cannot Find The License");
                                return false;
                            }
                        }
                    }
                    else
                    {
                        EIDScanApp.License Obj = new EIDScanApp.License();
                        Obj.ShowDialog();
                        if (Obj.activate != DialogResult.OK)
                        {
                            if (!WriteLog)
                                MessageBox.Show("Cannot Find The License");
                            return false;
                        }
                    }

                }
            }

            return true;
        }


        void PostComplaint()
        {
            try
            {
                string url = "http://idvcloud.org/Service.svc/SelectLiecenseUser";
                Uri uri = new Uri(url);

                System.Net.HttpWebRequest req = null;
                System.Net.HttpWebResponse res = null;

                req = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(uri);
                req.Method = "POST";
                req.ContentType = "application/json";
                req.Headers.Add("SOAPAction", url);

                //Commented
                //ComplaintData iData = new ComplaintData();
                //iData.ComplaintID = txtComplaintID.Text;
                //iData.EntryBy = txtEntryBy.Text;
                string stringvalue = FindSLNumber();
                //Added
                var iData = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new { StringValue = stringvalue });
                //
                using (var streamWriter = new System.IO.StreamWriter(req.GetRequestStream()))
                {
                    streamWriter.Write(iData);
                }

                res = (System.Net.HttpWebResponse)req.GetResponse();
                using (var streamReader = new System.IO.StreamReader(res.GetResponseStream()))
                {
                    string result = streamReader.ReadToEnd().Replace("{\"SelectLiecenseUserResult\":", "").Replace("}}","}");
                    using (var ms = new System.IO.MemoryStream(Encoding.Unicode.GetBytes(result)))
                    {

                        System.Runtime.Serialization.Json.DataContractJsonSerializer deserializer = new System.Runtime.Serialization.Json.DataContractJsonSerializer(typeof(SelectLiecenseUserResult));
                        SelectLiecenseUserResult bsObj2 = (SelectLiecenseUserResult)deserializer.ReadObject(ms);

                        if (bsObj2.BoolValue)
                        {
                            EIDAutoPoppulate.DataAccess.ConnectionHelper.ExecuteNonQuery("INSERT INTO LCSettings(DongleNumber)VALUES('" + stringvalue + "')");

                            if (EIDAutoPoppulate.DataAccess.ConnectionHelper.ExecuteDataTable("SELECT * FROM LCSettings").Rows.Count == 0)
                            {
                                using (System.IO.StreamWriter file =
                                new System.IO.StreamWriter(Application.StartupPath + "\\EIDSCAN.txt", true))
                                {
                                    file.WriteLine("EIDSCAN");
                                }
                            }
                        }

                    }

                    SelectLiecenseUserResult cty = ((SelectLiecenseUserResult)Newtonsoft.Json.JsonConvert.DeserializeObject<SelectLiecenseUserResult>(result));


                    // object o = Newtonsoft.Json.JsonConvert.DeserializeObject(streamReader.ReadToEnd());
                    
                    // await System.Text.Json.Jav
                    // TextBox1.Text = result;
                }
            }
            catch (Exception ex)
            { }
        }


        public string HttpPost()
        {
            System.Net.WebRequest req = System.Net.WebRequest.Create("http://idvcloud.org/Service.svc/SelectLiecenseUser");
            req.ContentType = "text/xml";
            req.Method = "POST";
            // req.Timeout = 600000;
            byte[] bytes = System.Text.Encoding.ASCII.GetBytes(FindSLNumber());
            req.ContentLength = bytes.Length;
            System.IO.Stream os = req.GetRequestStream();
            os.Write(bytes, 0, bytes.Length);
            os.Close();
            System.Net.WebResponse resp = req.GetResponse();
            if (resp == null)
                return null;
            System.IO.StreamReader sr = new System.IO.StreamReader(resp.GetResponseStream());
            return sr.ReadToEnd().Trim();
        }

        static string SLNO = "";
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
                return k.CheckKey(TryparseLong(SLNO.Remove(SLNO.Length - 4)));
            }
            catch { return false; }
        }

        private static long TryparseLong(string value)
        {
            long lg = 0;
            bool success = long.TryParse(value, out lg);
            return lg;
        }
    }
    [DataContract]
    public class SelectLiecenseUserResult
    {
        [DataMember]
        public string StringValue { get; set; }

        [DataMember]
        public bool BoolValue { get; set; }

        //public SelectLiecenseUserResult(SerializationInfo info, StreamingContext context)
        // : this()
        //{
        //}
        //public void GetObjectData(SerializationInfo info, StreamingContext context)
        //{
        //}
        //public SelectLiecenseUserResult()
        //{

        //}
    }
}
