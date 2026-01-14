using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.Security.Cryptography.X509Certificates;
using System.Data.Odbc;
using AE.EmiratesId.IdCard.DataModels;
using AE.EmiratesId.IdCard;
using EIDAutoPoppulate.DataAccess;
using EIDAutoPoppulate.Debug;
using EIDAutoPoppulate.ODBC;
using System.Drawing.Printing;
using EIDAToolkitApp;
using System.Runtime.InteropServices;

namespace EIDAutoPoppulate
{
    public partial class MainForm : Form
    {
        IntPtr hhook = IntPtr.Zero;
      //  private keyboardHookProc hookProcDelegate;
        public MainForm()
        {
            try
            {
                InitializeComponent();
                this.Icon = new System.Drawing.Icon(Application.StartupPath + "\\eid.ico");
            }
            catch(Exception ex) 
            { 
            }
        }

        Toolkit ToolkitObj = null;
        CardReader[] CardReaders = new CardReader[0];
        CardReader SelectedCardReader = null;
        int Counter = 0;

        private void button1_Click(object sender, EventArgs e)
        {
           
       
        }
        bool autofill = false;
        bool exporttoexcel, exporttopdf, exporttoxml, exporttotxt, odbc = false;
        string readernane = "";
        
        //string photofilename = "";

        private string _photofilename = "";
        public string photofilename { get { return _photofilename; }
            set {
                _photofilename = value; 
            }
        }

        private string _visfilename = "";
        public string visfilename
        {
            get { return _visfilename; }
            set
            {
                _visfilename = value;
            }
        }

        private string _irfilename = "";
        public string IRfilename
        {
            get { return _irfilename; }
            set
            {
                _irfilename = value;
            }
        }

        private string _uvfilename = "";
        public string UVfilename
        {
            get { return _uvfilename; }
            set
            {
                _uvfilename = value;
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
        string excellocation, pdflocation, textloacation, xmllocation;

        string configParams = null;
        bool processMode = false;
        private void MainForm_Load(object sender, EventArgs e)
        {
         // SaveTOServer();
            try
            {
               // isrunning = true; 
             //   MessageBox.Show("1");
                pictureBox1.BackgroundImage = Image.FromFile(Application.StartupPath + "\\technology-mg.jpg");
               

                try
                {
                    for (; ; )
                    {
                        try
                        {
                            string configFilePath = "config_ap";
                            if (System.IO.File.Exists(configFilePath))
                            {
                                // Read config_ap file content into a string
                                configParams = System.IO.File.ReadAllText(configFilePath);
                            }

                            processMode = true;

                            // Initialize Toolkit
                            ToolkitObj = new Toolkit(processMode, configParams);

                            //IsToolkitInitialized = true;
                            //CleanupToolkitButton.IsEnabled = true;
                            //this.InitializeToolkitError.Text = "Success";
                            //this.InitializeToolkitError.Foreground = Brushes.RoyalBlue;
                        }
                        catch (ToolkitException Ex)
                        {
                            //this.InitializeToolkitButton.IsEnabled = true;
                            //this.InitializeToolkitError.Text = tEx.Message;
                            //this.InitializeToolkitError.Foreground = Brushes.IndianRed;
                        }
                        catch (Exception ex)
                        {
                            //this.InitializeToolkitButton.IsEnabled = true;
                            //this.InitializeToolkitError.Text = ex.Message;
                            //this.InitializeToolkitError.Foreground = Brushes.IndianRed;
                        }

                        // final break
                        break;
                    }

                }
                catch (Exception ex)
                {
                   // MessageBox.Show("4");
                   //MessageBox.Show(ex.Message);
                }


               // MessageBox.Show("5");
                using (DataTable dtSettings = ConnectionHelper.ExecuteDataTable("SELECT * FROM Settings"))
                {
                  //  MessageBox.Show("6");
                    if (dtSettings.Rows.Count > 0)
                    {
                        if (dtSettings.Rows[0]["AutoFill"].ToString() == "1")
                        {
                            //chkAutoFill.Checked = true;
                            autofill = true;
                        }
                       // logs.WriteLines("EXPEXCL :" + dtSettings.Rows[0]["ExportToExcel"].ToString());
                        if (dtSettings.Rows[0]["ExportToExcel"].ToString() == "1")
                        {
                           // chkExportExcel.Checked = true;
                            exporttoexcel = true;
                          excellocation = dtSettings.Rows[0]["ExcelLocation"].ToString();
                        }
                        if (dtSettings.Rows[0]["ExportToPdf"].ToString() == "1")
                        {
                            //ChkExportPdf.Checked = true;
                            exporttopdf = true;
                          pdflocation = dtSettings.Rows[0]["PdfLocation"].ToString();
                        }
                        if (dtSettings.Rows[0]["ExportToXml"].ToString() == "1")
                        {
                            //chkExportXml.Checked = true;
                            exporttoxml = true;
                          xmllocation = dtSettings.Rows[0]["XmlLocation"].ToString();
                        }
                        if (dtSettings.Rows[0]["ExportToTxt"].ToString() == "1")
                        {
                          //  chkExportTxt.Checked = true;
                            exporttotxt = true;
                          textloacation = dtSettings.Rows[0]["TextFileLocation"].ToString();
                        }
                        if (dtSettings.Rows[0]["ODBC"].ToString() == "1")
                        {
                          //  chkOdbc.Checked = true;
                            //exporttotxt = true;
                            odbc = true;
                            SetOdbcSettings();
                           // textFolder.Text = dtSettings.Rows[0]["TextFileLocation"].ToString();
                        }
                        //if (!EIDAutoPoppulate.License.Dongle.version.Equals("Demo") && !EIDAutoPoppulate.License.Dongle.version.Equals("Standard"))
                        //{
                        //MessageBox.Show("");
                        if (dtSettings.Rows[0]["PassportScanner"].ToString() != "" && dtSettings.Rows[0]["PassportScanner"].ToString() != "--Select--")
                        {
                            //  MessageBox.Show("1");
                            // timer1.Start();
                            if (dtSettings.Rows[0]["PassportScanner"].ToString().Equals("Gemalto"))
                            {
                               // MessageBox.Show("");
                                //MessageBox.Show("Gemalto");
                                //Thread thrdReadPassport = new Thread(new ThreadStart(AutoReadPassport));
                                //thrdReadPassport.Start();
                            }
                            else if (dtSettings.Rows[0]["PassportScanner"].ToString().Equals("Access IS 315/316"))
                            {
                                try
                                {
                                    // Get Form class as we need to update when data arrives
                                    // create the delegates for the callback functions
                                    msrData = new msrDelegate(msrCallback);
                                    HandleReadData += new HandleData(EndData);
                                    msrDataConnection = new msrConnectionDelegate(msrConnectionCallback);
                                    initialiseReader();
                                }
                                catch (Exception ex)
                                {

                                }
                                //  AccessIDViewModel msr = new AccessIDViewModel(this);
                                ////  msr.HandleReadData = null;
                                //  msr.HandleReadData += new AccessIDViewModel.HandleData(EndData);
                                //  msr.initialiseReader();
                            }

                        }
                        //}
                    }
                }
                // timer1.Start();
                //if (readerMgr.Readers == null || readerMgr.Readers.Length == 0)
                //{

                //}
                //else
                //{
                Thread thrdReadCard = new Thread(new ThreadStart(AutoRead));
                thrdReadCard.Start(); 
                // }
            }
            catch (Exception ex)
            {
                logs.WriteLines("ACVB21 :"+ex.Message);

               // g
            }
        }

        private void SetOdbcSettings()
        {
            using (DataTable dt = ConnectionHelper.ExecuteDataTable("SELECT * FROM OdbcSettings"))
            {
                if (dt.Rows.Count > 0)
                {
                    objOdbc.ConnectionString = dt.Rows[0]["ConnectionString"].ToString();
                    objOdbc.DsnType = dt.Rows[0]["DsnType"].ToString();
                    objOdbc.FieldMapping = dt.Rows[0]["FieldMapping"].ToString();
                    objOdbc.OdbcName = dt.Rows[0]["OdbcName"].ToString();
                    objOdbc.TableName = dt.Rows[0]["TableName"].ToString();
                }
            }
        }
        private bool readpassport = true;
        //GemaltoAuto ObjGemalto = new GemaltoAuto();
        //private void AutoReadPassport()
        //{
        //    try
        //    {
        //        MMM.Readers.ErrorCode result = ObjGemalto.Initialise();
        //        ObjGemalto.StartDataCallBack += new GemaltoAuto.StartData(StartData);
        //        ObjGemalto.ReadDataCallBack += new GemaltoAuto.ReadData(DataCallback);
        //        ObjGemalto.EndDataCallBack += new GemaltoAuto.EndData(EndData);
        //        if (result == MMM.Readers.ErrorCode.NO_ERROR_OCCURRED)
        //        {
                    
        //        }
        //        else
        //        {
        //            this.Invoke(new Action(() =>
        //            {

        //            //    System.Windows.Forms.MessageBox.Show(
        //            //    string.Format(
        //            //        "An error occurred in passport scanner - {0}",
        //            //        result.ToString()
        //            //    ),
        //            //    "Error",
        //            //    System.Windows.Forms.MessageBoxButtons.OK,
        //            //    System.Windows.Forms.MessageBoxIcon.Error
        //            //);
        //            }));
        //        }

        //        //GemaltoAuto Obj = new GemaltoAuto();
        //        //MMM.Readers.ErrorCode errorcode=Obj.Initialise();
        //        //if ( errorcode== MMM.Readers.ErrorCode.NO_ERROR_OCCURRED)
        //        //{
        //        //    while (readpassport)
        //        //    {
        //        //MMM.Readers.ErrorCode result =
        //        //MMM.Readers.FullPage.Reader.WaitForDocumentOnWindow(10000);

        //        //if (result == MMM.Readers.ErrorCode.NO_ERROR_OCCURRED)
        //        //{
        //        //    //System.Windows.Forms.MessageBox.Show(
        //        //    //    "Found a document",
        //        //    //    "Information",
        //        //    //    System.Windows.Forms.MessageBoxButtons.OK,
        //        //    //    System.Windows.Forms.MessageBoxIcon.Information
        //        //    //);
        //        //}
        //        //else if (result == MMM.Readers.ErrorCode.ERROR_TIMED_OUT)
        //        //{
        //        //    //System.Windows.Forms.MessageBox.Show(
        //        //    //    "Timed out waiting for document",
        //        //    //    "Warning",
        //        //    //    System.Windows.Forms.MessageBoxButtons.OK,
        //        //    //    System.Windows.Forms.MessageBoxIcon.Warning
        //        //    //);
        //        //}
        //        //else
        //        //{
        //        //this.Invoke(new Action(() =>
        //        //{

        //        //    System.Windows.Forms.MessageBox.Show(
        //        //    string.Format(
        //        //        "An error occurred in passport scanner - {0}",
        //        //        result.ToString()
        //        //    ),
        //        //    "Error",
        //        //    System.Windows.Forms.MessageBoxButtons.OK,
        //        //    System.Windows.Forms.MessageBoxIcon.Error
        //        //);


        //        //}));
        //        //    readpassport = false;
        //        //}
        //        //    }
        //        //}
        //    }
        //    catch(Exception ex)
        //    {
        //        logs.WriteLines(ex.Message);
        //    }
        //}
        private void StartData()
        {
                    logs.WriteLines("start date");
            photoImage = null;
            visimage = null;
            irImage = null;
            uVimage = null;
        }
        private void EndData()        
       
         {
            try
            {
                photofilename = SavePhoto();
                UVfilename = SaveUVImage();
                IRfilename = SaveIRImage();
                visfilename = SaveVisImage();
            }
            catch (Exception ex)
            {

            }
         //   SaveTOServer();
            if (autofill)
            {
                try
                {
                    string[] fileds = GetFileds(0);
                    foreach (string str in fileds)
                    {
                        if (str.StartsWith("[") && str.EndsWith("]"))
                        {
                            if (str.Equals("[TAB]"))
                                System.Windows.Forms.SendKeys.SendWait("\t");
                            else if (str.Equals("[ENTER]"))
                                
                                System.Windows.Forms.SendKeys.SendWait("\r");
                            else if (str.Equals("[TIME STAMP]"))
                            {
                                System.Windows.Forms.SendKeys.SendWait(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                            }
                            else
                                System.Windows.Forms.SendKeys.Send(str.Replace("[", "").Replace("]", ""));
                        }
                        else if (str.Equals("PHOTO"))
                        {

                            System.Windows.Forms.SendKeys.SendWait(photofilename);
                        }
                        else if (str.Equals("IR IMAGE"))
                        {
                            System.Windows.Forms.SendKeys.SendWait(IRfilename);
                        }
                        else if (str.Equals("UV IMAGE"))
                        {
                            System.Windows.Forms.SendKeys.SendWait(UVfilename);
                        }
                       else if (str.Equals("VIS IMAGE"))
                        {
                            System.Windows.Forms.SendKeys.SendWait(visfilename);
                        }
                       else if (str.Equals("First Name"))
                        {                           
                            System.Windows.Forms.SendKeys.SendWait(firstname);                           
                        }
                        else if (str.Equals("ID Type"))
                        {
                            System.Windows.Forms.SendKeys.SendWait(idtype);
                        }
                        else if (str.Equals("Full Name") || str.Equals("Full Name English"))
                        {
                            System.Windows.Forms.SendKeys.SendWait(firstname + " " + lastname);
                        }
                        else if (str.Equals("Last Name"))
                        {
                            System.Windows.Forms.SendKeys.SendWait(lastname);
                        }
                        else if (str.Equals("Nationality English"))
                        {
                            System.Windows.Forms.SendKeys.SendWait(nationality);
                        }
                        else if (str.Equals("Expiry Date") || str.Equals("Passport Expiry Date"))
                        {
                            System.Windows.Forms.SendKeys.SendWait(dateofexpiry);
                        }
                        else if (str.Equals("Passport Issue State"))
                        {
                            System.Windows.Forms.SendKeys.SendWait(issuingState);
                        }
                        else if (str.Equals("Passport Number"))
                        {
                            System.Windows.Forms.SendKeys.SendWait(docnumber);
                        }
                        else if (str.Equals("Date Of Birth"))
                        {
                            System.Windows.Forms.SendKeys.SendWait(dob);
                        }
                        else if (str.Equals("Nationality"))
                        {
                            System.Windows.Forms.SendKeys.SendWait(nationality);
                        }
                        else if (str.Equals("Gender"))
                        {
                            System.Windows.Forms.SendKeys.SendWait(sex);
                        }
                        else
                        {
                          //  System.Windows.Forms.SendKeys.SendWait(GetValueFromID(str));
                        }
                    }
                }
                catch (Exception ex) { 
                    logs.WriteLines("BMC4123: " + ex.Message);
                }
            }
            if (exporttoexcel)
            {
                object filename = GetFName(0);
                //HandleControls del = new HandleControls(GetFName);
                //object filename = this.Invoke(del, new object[] { 0 });
                //this.Invoke(delegate(){
                //    ExportToExcel(fileds, folderexcel.Text + "\\" + DateTime.Now.ToString("ddMMyyyy") + ".xlsx")};);
                ExportToExcelPassport(GetFileds(1), filename.ToString() + "\\" + DateTime.Now.ToString("ddMMyyyy") + ".xlsx");
            }

            if (exporttopdf)
            {
                object filename = GetFName(1);
                //HandleControls del = new HandleControls(GetFName);
                //object filename = this.Invoke(del, new object[] { 0 });
                //this.Invoke(delegate(){
                //    ExportToExcel(fileds, folderexcel.Text + "\\" + DateTime.Now.ToString("ddMMyyyy") + ".xlsx")};);
                ExportToPDFPassport(GetFileds(2), filename.ToString());
            }

            if (exporttotxt)
            {
                object filename = GetFName(2);
                //this.Invoke(delegate(){
                //    ExportToExcel(fileds, folderexcel.Text + "\\" + DateTime.Now.ToString("ddMMyyyy") + ".xlsx")};);
                ExportToTextPassport(GetFileds(3), filename.ToString());
            }

            if (exporttoxml)
            {
                object filename = GetFName(3);
                //this.Invoke(delegate(){
                //    ExportToExcel(fileds, folderexcel.Text + "\\" + DateTime.Now.ToString("ddMMyyyy") + ".xlsx")};);
                ExportToXML(GetFileds(3), filename.ToString());
            }

            if (odbc)
            {
                ExportToODBCPassport();
            }

        }
      //  public Bitmap passportphoto = null;
        public Bitmap visimage = null;
        public Bitmap irImage = null;
        public Bitmap photoImage = null;
        public Bitmap uVimage = null;
       public string firstname = "";
       public string lastname = "";
       public string docnumber = "";
       public string sex = "";
       public string nationality = "";
       public string dob = "";
       public string idtype = "";
       public string dateofexpiry = "";
        public string dateofissue = "";
        public string issuingState = "";
       // public string 
        public String cardnumber = "";
       // string idnumber = "";
/*        void DataCallback(MMM.Readers.FullPage.DataType aDataType, object aData) */
        //{
        //    try
        //    {
        //        //  LogDataItem(aDataType, aData);

        //        if (aData != null)
        //        {
        //            switch (aDataType)
        //            {
        //                case MMM.Readers.FullPage.DataType.CD_CODELINE_DATA:
        //                    {
        //                        MMM.Readers.CodelineData codeline = (MMM.Readers.CodelineData)aData;

        //                        //richTextBoxCodeline.Text =
        //                        //    codeline.Line1 + "\n" +
        //                        //    codeline.Line2 + "\n" +
        //                        //    codeline.Line3;
        //                        //HighlightCodelineCheckDigits(codeline);
        //                        firstname = codeline.Forename;
        //                        lastname = codeline.Surname+" "+codeline.SecondName;
        //                        nationality = codeline.Nationality;
        //                        sex = codeline.Sex;
        //                        cardnumber = codeline.DocNumber;
        //                        dob = string.Format(
        //                             "{0:00}-{1:00}-{2:00}",
        //                             codeline.DateOfBirth.Day,
        //                             codeline.DateOfBirth.Month,
        //                             (codeline.DateOfBirth.Year > 40 ? 1900 : 2000) + codeline.DateOfBirth.Year
        //                         );
        //                        if (codeline.OptionalData1.Length != 15)
        //                            docnumber = codeline.DocNumber;
        //                        else
        //                            docnumber = codeline.OptionalData1;
        //                        dateofexpiry = string.Format(
        //                            "{0:00}-{1:00}-{2:00}",
        //                            codeline.ExpiryDate.Day,
        //                            codeline.ExpiryDate.Month,
        //                            codeline.ExpiryDate.Year + 2000);
        //                        idnumber = codeline.OptionalData1;
        //                        issuingState = codeline.IssuingState;
        //                        //lblDocumentType.Text = codeline.DocType;
        //                        break;
        //                    }
        //                case MMM.Readers.FullPage.DataType.CD_IMAGEIR:
        //                    {
        //                       irImage = aData as Bitmap;
        //                        break;
        //                    }
        //                case MMM.Readers.FullPage.DataType.CD_IMAGEVIS:
        //                    {
        //                        visimage  = aData as Bitmap;
        //                        break;
        //                    }
        //                case MMM.Readers.FullPage.DataType.CD_IMAGEPHOTO:
        //                    {
        //                        photoImage = aData as Bitmap;
        //                        break;
        //                    }
        //                case MMM.Readers.FullPage.DataType.CD_IMAGEUV:
        //                    {
        //                        uVimage = aData as Bitmap;
        //                        break;
        //                    }
        //                case MMM.Readers.FullPage.DataType.CD_IMAGEIRREAR:
        //                    {
        //                     //  irImage = aData as Bitmap;
        //                        break;
        //                    }
        //                case MMM.Readers.FullPage.DataType.CD_IMAGEVISREAR:
        //                    {
        //                        //  visibleImageRear.Image = aData as Bitmap;
        //                        break;
        //                    }
        //                case MMM.Readers.FullPage.DataType.CD_IMAGEUVREAR:
        //                    {
        //                        // uvImageRear.Image = aData as Bitmap;
        //                        break;
        //                    }
        //                case MMM.Readers.FullPage.DataType.CD_SCAIRBAUD:
        //                    {
        //                        // lblAirBaudRate.Text = aData as string;
        //                        break;
        //                    }
        //                case MMM.Readers.FullPage.DataType.CD_BACKEY_CORRECTION:
        //                    {
        //                        bool lTemp = ObjGemalto._threadHelperControl.InvokeRequired;
        //                        {
        //                            System.Text.StringBuilder lStringBuilder =
        //                                aData as System.Text.StringBuilder;

        //                            if (lStringBuilder != null)
        //                            {
        //                                // FormBACKeyCorrection lForm = new FormBACKeyCorrection();
        //                                //  lForm.SetCodeline(lStringBuilder.ToString());

        //                                //if (lForm.ShowDialog() == DialogResult.OK)
        //                                //{
        //                                //    lStringBuilder.Replace(
        //                                //        lStringBuilder.ToString(),
        //                                //        lForm.GetCodeline()
        //                                //    );
        //                                //}
        //                            }
        //                        }

        //                        break;
        //                    }
        //                case MMM.Readers.FullPage.DataType.CD_SCDG1_CODELINE_DATA:
        //                    {
        //                        MMM.Readers.CodelineData codeline = (MMM.Readers.CodelineData)aData;

        //                        //lblRFCodeline.Text = codeline.Data;

        //                       firstname = codeline.Surname;
        //                       lastname = codeline.Forenames;
        //                        nationality = codeline.Nationality;
        //                       sex = codeline.Sex;
        //                       dob = string.Format(
        //                            "{0:00}-{1:00}-{2:00}",
        //                            codeline.DateOfBirth.Day,
        //                            codeline.DateOfBirth.Month,
        //                            codeline.DateOfBirth.Year
        //                        );
        //                       docnumber = codeline.DocNumber;
        //                        dateofexpiry = string.Format(
        //                            "{0:00}-{1:00}-{2:00}",
        //                            codeline.ExpiryDate.Day,
        //                            codeline.ExpiryDate.Month,
        //                            codeline.ExpiryDate.Year);

        //                        issuingState = codeline.IssuingState;
        //                        break;
        //                    }
        //                case MMM.Readers.FullPage.DataType.CD_SCDG2_PHOTO:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG6_EDL_PHOTO:
        //                    {
        //                        byte[] lInputBuffer = aData as byte[];
        //                        try
        //                        {
        //                            // .NET bitmaps can be constructed from JPEG images
        //                            System.IO.Stream streamBuffer = new System.IO.MemoryStream();
        //                            streamBuffer.Write(lInputBuffer, 0, lInputBuffer.Length);
        //                            streamBuffer.Seek(0, System.IO.SeekOrigin.Begin);
        //                            //  rfImage.Image = new Bitmap(streamBuffer);
        //                        }
        //                        catch (Exception imgExcept)
        //                        {
        //                            // but it throws an exception if its a JPEG 2000. You can use the 
        //                            // low level API to convert JPEG 2000 to BMP though.
        //                            byte[] lOutputBuffer = null;

        //                            MMM.Readers.Modules.Imaging.ConvertFormat
        //                                        (MMM.Readers.FullPage.ImageFormats.RTE_BMP,
        //                                        lInputBuffer, out lOutputBuffer);

        //                            if (lOutputBuffer != null)
        //                            {
        //                                try
        //                                {
        //                                    System.IO.Stream j2kStream = new System.IO.MemoryStream();
        //                                    j2kStream.Write(lOutputBuffer, 0, lOutputBuffer.Length);
        //                                    j2kStream.Seek(0, System.IO.SeekOrigin.Begin);
        //                                    //  rfImage.Image = new Bitmap(j2kStream);
        //                                }
        //                                catch (Exception decodeExcept)
        //                                {
        //                                  //  System.Windows.Forms.MessageBox.Show(decodeExcept.ToString());
        //                                }
        //                            }
        //                        }

        //                        break;
        //                    }
        //                case MMM.Readers.FullPage.DataType.CD_SCCHIPID:
        //                    {
        //                        //  lblChipId.Text = aData as string;
        //                        break;
        //                    }
        //                case MMM.Readers.FullPage.DataType.CD_SCDG1_VALIDATE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG2_VALIDATE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG3_VALIDATE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG4_VALIDATE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG5_VALIDATE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG6_VALIDATE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG7_VALIDATE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG8_VALIDATE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG9_VALIDATE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG10_VALIDATE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG11_VALIDATE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG12_VALIDATE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG13_VALIDATE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG14_VALIDATE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG15_VALIDATE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG16_VALIDATE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG1_VALIDATE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG2_VALIDATE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG3_VALIDATE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG4_VALIDATE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG5_VALIDATE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG6_VALIDATE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG7_VALIDATE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG8_VALIDATE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG9_VALIDATE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG10_VALIDATE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG11_VALIDATE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG12_VALIDATE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG13_VALIDATE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG14_VALIDATE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG15_VALIDATE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG16_VALIDATE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG17_VALIDATE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG18_VALIDATE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG19_VALIDATE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG20_VALIDATE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG21_VALIDATE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG22_VALIDATE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG1_VALIDATE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG2_VALIDATE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG3_VALIDATE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG4_VALIDATE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG5_VALIDATE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG6_VALIDATE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG7_VALIDATE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG8_VALIDATE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG9_VALIDATE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG10_VALIDATE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG11_VALIDATE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG12_VALIDATE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG13_VALIDATE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG14_VALIDATE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCSIGNEDATTRS_VALIDATE:
        //                case MMM.Readers.FullPage.DataType.CD_SCSIGNEDATTRS_VALIDATE_CARD_SECURITY_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_SCSIGNEDATTRS_VALIDATE_CHIP_SECURITY_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_SCSIGNATURE_VALIDATE:
        //                case MMM.Readers.FullPage.DataType.CD_SCSIGNATURE_VALIDATE_CARD_SECURITY_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_SCSIGNATURE_VALIDATE_CHIP_SECURITY_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_VALIDATE_DOC_SIGNER_CERT:
        //                    {
        //                        //ListViewItem thisItem = validatedList.Items.Add(aDataType.ToString());

        //                        MMM.Readers.Modules.RF.ValidationCode lValidationResult = (MMM.Readers.Modules.RF.ValidationCode)aData;
        //                        //  thisItem.SubItems.Add(lValidationResult.ToString());
        //                        break;
        //                    }
        //                case MMM.Readers.FullPage.DataType.CD_ACTIVE_AUTHENTICATION:
        //                case MMM.Readers.FullPage.DataType.CD_SCBAC_STATUS:
        //                case MMM.Readers.FullPage.DataType.CD_SAC_STATUS:
        //                case MMM.Readers.FullPage.DataType.CD_SCTERMINAL_AUTHENTICATION_STATUS:
        //                case MMM.Readers.FullPage.DataType.CD_SCCHIP_AUTHENTICATION_STATUS:
        //                    {
        //                        // ListViewItem thisItem = validatedList.Items.Add(aDataType.ToString());

        //                        MMM.Readers.Modules.RF.TriState lState = (MMM.Readers.Modules.RF.TriState)aData;
        //                        //  thisItem.SubItems.Add(lState.ToString());
        //                        break;
        //                    }
        //                case MMM.Readers.FullPage.DataType.CD_SCDG1_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG2_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG3_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG4_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG5_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG6_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG7_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG8_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG9_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG10_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG11_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG12_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG13_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG14_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG15_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG16_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG1_FILE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG2_FILE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG3_FILE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG4_FILE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG5_FILE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG6_FILE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG7_FILE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG8_FILE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG9_FILE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG10_FILE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG11_FILE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG12_FILE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG13_FILE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG14_FILE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG15_FILE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG16_FILE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG17_FILE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG18_FILE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG19_FILE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG20_FILE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG21_FILE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG22_FILE_EID:
        //                case MMM.Readers.FullPage.DataType.CD_SCEF_COM_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_SCEF_SOD_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_SCEF_CVCA_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_SCEF_CARD_SECURITY_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_SCEF_CHIP_SECURITY_FILE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG1_FILE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG2_FILE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG3_FILE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG4_FILE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG5_FILE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG6_FILE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG7_FILE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG8_FILE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG9_FILE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG10_FILE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG11_FILE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG12_FILE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG13_FILE_EDL:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG14_FILE_EDL:
        //                    {
        //                        byte[] lFileData = aData as byte[];

        //                        //ListViewItem thisItem = dataFileList.Items.Add(aDataType.ToString());
        //                        //thisItem.SubItems.Add(lFileData.Length.ToString() + " bytes");
        //                        break;
        //                    }

        //                case MMM.Readers.FullPage.DataType.CD_UHF_EPC:
        //                    {
        //                        String lEPCString = "";
        //                        foreach (byte lByte in (byte[])aData)
        //                        {
        //                            if (lEPCString.Length != 0)
        //                                lEPCString += "-";
        //                            lEPCString += lByte.ToString("X4");
        //                        }

        //                        // EPCField.Text = lEPCString;
        //                        break;
        //                    }
        //                case MMM.Readers.FullPage.DataType.CD_UHF_TAGID:
        //                    {
        //                        if (aData is MMM.Readers.FullPage.UHFTagIDData)
        //                        {
        //                            //DisplayUHFTagID(
        //                            //    (MMM.Readers.FullPage.UHFTagIDData)aData);
        //                        }
        //                        break;
        //                    }
        //                #region eID
        //                // eID related data for reference
        //                case MMM.Readers.FullPage.DataType.CD_SCDG2_EID_ISSUING_ENTITY:
        //                    {
        //                        MMM.Readers.FullPage.EIDASIssuingEntity data = (MMM.Readers.FullPage.EIDASIssuingEntity)aData;
        //                        int x = 0;
        //                        break;
        //                    }
        //                case MMM.Readers.FullPage.DataType.CD_SCDG3_EID_VALIDITY_PERIOD:
        //                    {
        //                        MMM.Readers.FullPage.EIDASValidityPeriod data = (MMM.Readers.FullPage.EIDASValidityPeriod)aData;
        //                        int x = 0;
        //                        break;
        //                    }
        //                case MMM.Readers.FullPage.DataType.CD_SCDG9_EID_PLACE_OF_BIRTH:
        //                    {
        //                        MMM.Readers.FullPage.EIDASGeneralPlace data = (MMM.Readers.FullPage.EIDASGeneralPlace)aData;
        //                        int x = 0;
        //                        break;
        //                    }
        //                case MMM.Readers.FullPage.DataType.CD_SCDG17_EID_PLACE_OF_RESIDENCE:
        //                    {
        //                        MMM.Readers.FullPage.EIDASPlaceOfResidence data = (MMM.Readers.FullPage.EIDASPlaceOfResidence)aData;
        //                        int x = 0;
        //                        break;
        //                    }
        //                case MMM.Readers.FullPage.DataType.CD_SCDG12_EID_OPTIONAL_DATA_R:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG14_EID_WRITTEN_SIGNATURE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG18_EID_MUNICIPALITY_ID:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG21_EID_OPTIONAL_DATA_RW:
        //                    {
        //                        byte[] data = (byte[])aData;
        //                        int x = 0;
        //                        break;
        //                    }
        //                case MMM.Readers.FullPage.DataType.CD_SCDG1_EID_DOCUMENT_TYPE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG4_EID_GIVEN_NAMES:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG5_EID_FAMILY_NAMES:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG6_EID_NOM_DE_PLUME:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG7_EID_ACADEMIC_TITLE:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG8_EID_DATE_OF_BIRTH:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG10_EID_NATIONALITY:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG11_EID_SEX:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG13_EID_BIRTH_NAME:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG19_EID_RESIDENCE_PERMIT_1:
        //                case MMM.Readers.FullPage.DataType.CD_SCDG20_EID_RESIDENCE_PERMIT_2:
        //                    {
        //                        string test = aData.ToString();
        //                        break;
        //                    }
        //                #endregion
        //                case MMM.Readers.FullPage.DataType.CD_SCDG1_EDL_DATA:
        //                    {
        //                        MMM.Readers.FullPage.EDLDataGroup1Data data = (MMM.Readers.FullPage.EDLDataGroup1Data)aData;
        //                        break;
        //                    }
        //            }

        //            switch (aDataType)
        //            {
        //                case MMM.Readers.FullPage.DataType.CD_SCBAC_STATUS:
        //                    {
        //                        MMM.Readers.Modules.RF.TriState lState = (MMM.Readers.Modules.RF.TriState)aData;
        //                        // this.lblBACStatus.Text = lState.ToString();
        //                        break;
        //                    }
        //                case MMM.Readers.FullPage.DataType.CD_SAC_STATUS:
        //                    {
        //                        MMM.Readers.Modules.RF.TriState lState = (MMM.Readers.Modules.RF.TriState)aData;
        //                        //  this.lblSACStatus.Text = lState.ToString();
        //                        break;
        //                    }
        //            }
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        //this.Invoke(new Action(() =>
        //        //{

        //        //    System.Windows.Forms.MessageBox.Show(
        //        //    string.Format(
        //        //        "An error occurred in passport scanner - {0}",
        //        //        e.ToString()
        //        //    ),
        //        //    "Error",
        //        //    System.Windows.Forms.MessageBoxButtons.OK,
        //        //    System.Windows.Forms.MessageBoxIcon.Error
        //        //);
        //        //}));
        //        //MessageBox.Show(
        //        //    e.ToString(),
        //        //    "Error",
        //        //    MessageBoxButtons.OK,
        //        //    MessageBoxIcon.Error
        //        //);
        //    }
        //}
        //private void InitialiseTimer(object sender, System.EventArgs e)
        //{
        //    timer1.Stop();


        //    GemaltoAuto Obj = new GemaltoAuto();
           
        //    if (Obj.Initialise() == MMM.Readers.ErrorCode.NO_ERROR_OCCURRED)
        //    {

        //    }



        //}




    //    private async System.Threading.Tasks.Task<object> SaveTOServer()
    //    {
    //        try
    //        {



    //            var client = new System.Net.Http.HttpClient();

    //            //client.e


    //            client.DefaultRequestHeaders.Add("Accept", "application/json; charset=utf-8");
              
    //            client.DefaultRequestHeaders.Add("ContentType", "multipart/form-data; boundary=FormBoundaryXYZ");

    //            var cpyimg = new System.IO.FileStream(@"E:\eid.png", System.IO.FileMode.Open);
    //            var json = new System.IO.FileStream(@"E:\test.json", System.IO.FileMode.Open);

    //            //var dic = new Dictionary<string, string>();
    //            //dic.Add("Test1", "This was the first test.");

    //            var uri = "http://carstaxidxb.fortidyndns.com:9002/orbitsws/app-test/emiratesId";

    //            using (var content = new System.Net.Http.MultipartFormDataContent())
    //            {


    //                System.Net.Http.StreamContent JsonContent = new System.Net.Http.StreamContent(json);
    //                JsonContent.Headers.ContentType = System.Net.Http.Headers.MediaTypeHeaderValue.Parse("application/json");
    //                content.Add(JsonContent, "data");


    //                //content.Headers.ContentType =new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");
    //                //content.Add(new System.Net.Http.StreamContent(json), "data");
    //                //content.Headers.ContentType = System.Net.Http.Headers.MediaTypeHeaderValue.Parse("image/png");

    //                System.Net.Http.StreamContent streamContent= new System.Net.Http.StreamContent(cpyimg);
    //                streamContent.Headers.ContentType = System.Net.Http.Headers.MediaTypeHeaderValue.Parse("image/png");
    //                content.Add(streamContent, "file1","eid.png");

    //                var response = await client.PostAsync(uri, content);
    //             response.EnsureSuccessStatusCode();

    //                string finalresults = await response.Content.ReadAsStringAsync();
    //            }



                

    //        }
    //        catch(Exception ex) 
    //        { }




    //        string url = "http://carstaxidxb.fortidyndns.com:9002/orbitsws/app-test/emiratesId";
    //        try
    //        {
    //            Image newImage = Image.FromFile(@"E:\eid.png");
    //            ImageConverter _imageConverter = new ImageConverter();
    //            byte[] paramFileStream = (byte[])_imageConverter.ConvertTo(newImage, typeof(byte[]));

    //           System.IO.FileStream fs = System.IO.File.OpenRead(@"E:\test.json");
    //            var streamContent = new System.Net.Http.StreamContent(fs);

    //            var formContent = new  System.Net.Http.MultipartFormDataContent
    //            {
    //    // Send form text values here
    //    //{new System.Net.Http.StringContent("value1"),"key1"},
    //    //{new System.Net.Http.StringContent("value2"),"key2" },
    //    // Send Image Here
    //    {new System.Net.Http.StreamContent(fs),"data",""},
    //    {new System.Net.Http.StreamContent(new System.IO.MemoryStream(paramFileStream)),"file1","filename.png"}
    //};

    //            var myHttpClient = new System.Net.Http.HttpClient();
    //            var response = await myHttpClient.PostAsync(url, formContent);
    //            string stringContent = await response.Content.ReadAsStringAsync();


    //            return response;



    //            Uri uri = new Uri(url);

    //            System.Net.HttpWebRequest req = null;
    //            System.Net.HttpWebResponse res = null;

    //            req = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(uri);
    //            req.Method = "POST";
    //            req.ContentType = "application/json";
    //            req.Headers.Add("SOAPAction", url);


    //            //AES aes = new AES(System.Text.Encoding.UTF8);
    //            //System.Security.Cryptography.RNGCryptoServiceProvider rngCsp = new System.Security.Cryptography.RNGCryptoServiceProvider();
    //            //byte[] strKey = Encoding.ASCII.GetBytes("12AX9IZSO$");

    //            //byte[] key = new byte[32];

    //            //strKey.CopyTo(key, 0);
    //            //byte[] iv = new byte[16];
    //            //strKey.CopyTo(iv, 0);

    //            //Commented
    //            //ComplaintData iData = new ComplaintData();
    //            //iData.ComplaintID = txtComplaintID.Text;
    //            //iData.EntryBy = txtEntryBy.Text;
    //            // string stringvalue = FindSLNumber();
    //            //Added

    //            //InsertEIDNew(new EIDNew()
    //            //{
    //            //    IDNUMBER = (row["IDNUMBER"].ToString().Equals("") ? "" : aes.Decrypt(row["IDNUMBER"].ToString(), key, iv)),
    //            //    NameEnglish = (row["NameEnglish"].ToString().Equals("") ? "" : aes.Decrypt(row["NameEnglish"].ToString(), key, iv)),
    //            //    CardNumber = (row["CardNumber"].ToString().Equals("") ? "" : aes.Decrypt(row["CardNumber"].ToString(), key, iv)),
    //            //    IDType = (row["IDType"].ToString().Equals("") ? "" : aes.Decrypt(row["IDType"].ToString(), key, iv)),
    //            //    ISSUEDATE = (row["ISSUEDATE"].ToString().Equals("") ? "" : aes.Decrypt(row["ISSUEDATE"].ToString(), key, iv)),
    //            //    ExpiryDate = (row["ExpiryDate"].ToString().Equals("") ? "" : aes.Decrypt(row["ExpiryDate"].ToString(), key, iv)),
    //            //    TitleArabic = (row["TitleArabic"].ToString().Equals("") ? "" : aes.Decrypt(row["TitleArabic"].ToString(), key, iv)),
    //            //    TitleEnglish = (row["TitleEnglish"].ToString().Equals("") ? "" : aes.Decrypt(row["TitleEnglish"].ToString(), key, iv)),
    //            //    NameArabic = (row["NameArabic"].ToString().Equals("") ? "" : aes.Decrypt(row["NameArabic"].ToString(), key, iv)),
    //            //    Gender = (row["Gender"].ToString().Equals("") ? "" : aes.Decrypt(row["Gender"].ToString(), key, iv)),
    //            //    NationalityArabic = (row["NationalityArabic"].ToString().Equals("") ? "" : aes.Decrypt(row["NationalityArabic"].ToString(), key, iv)),
    //            //    Nationality = (row["Nationality"].ToString().Equals("") ? "" : aes.Decrypt(row["Nationality"].ToString(), key, iv)),
    //            //    NationalityCode = (row["NationalityCode"].ToString().Equals("") ? "" : aes.Decrypt(row["NationalityCode"].ToString(), key, iv)),
    //            //    PassportIssueDate = (row["PassportIssueDate"].ToString().Equals("") ? "" : aes.Decrypt(row["PassportIssueDate"].ToString(), key, iv)),
    //            //    PassportExpiryDate = (row["PassportExpiryDate"].ToString().Equals("") ? "" : aes.Decrypt(row["PassportExpiryDate"].ToString(), key, iv)),
    //            //    PlaceOfBirth = (row["PlaceOfBirth"].ToString().Equals("") ? "" : aes.Decrypt(row["PlaceOfBirth"].ToString(), key, iv)),
    //            //    PlaceOfBirthArabic = (row["PlaceOfBirthArabic"].ToString().Equals("") ? "" : aes.Decrypt(row["PlaceOfBirthArabic"].ToString(), key, iv)),
    //            //    OccupationCode = (row["OccupationCode"].ToString().Equals("") ? "" : aes.Decrypt(row["OccupationCode"].ToString(), key, iv)),
    //            //    OccupationEnglish = (row["OccupationEnglish"].ToString().Equals("") ? "" : aes.Decrypt(row["OccupationEnglish"].ToString(), key, iv)),
    //            //    OccupationArabic = (row["OccupationArabic"].ToString().Equals("") ? "" : aes.Decrypt(row["OccupationArabic"].ToString(), key, iv)),
    //            //    OccupationFieldCode = (row["OccupationFieldCode"].ToString().Equals("") ? "" : aes.Decrypt(row["OccupationFieldCode"].ToString(), key, iv)),
    //            //    CompanyNameArabic = (row["CompanyNameArabic"].ToString().Equals("") ? "" : aes.Decrypt(row["CompanyNameArabic"].ToString(), key, iv)),
    //            //    CompanyNameEnglish = (row["CompanyNameEnglish"].ToString().Equals("") ? "" : aes.Decrypt(row["CompanyNameEnglish"].ToString(), key, iv)),
    //            //    MaritalStatusCode = (row["MaritalStatusCode"].ToString().Equals("") ? "" : aes.Decrypt(row["MaritalStatusCode"].ToString(), key, iv)),
    //            //    HusbendIDNumber = (row["HusbendIDNumber"].ToString().Equals("") ? "" : aes.Decrypt(row["HusbendIDNumber"].ToString(), key, iv)),
    //            //    SponsorTypeCode = (row["SponsorTypeCode"].ToString().Equals("") ? "" : aes.Decrypt(row["SponsorTypeCode"].ToString(), key, iv)),
    //            //    SponsorUIDNO = (row["SponsorUIDNO"].ToString().Equals("") ? "" : aes.Decrypt(row["SponsorUIDNO"].ToString(), key, iv)),
    //            //    SponsorName = (row["SponsorName"].ToString().Equals("") ? "" : aes.Decrypt(row["SponsorName"].ToString(), key, iv)),
    //            //    ResidencyType = (row["ResidencyType"].ToString().Equals("") ? "" : aes.Decrypt(row["ResidencyType"].ToString(), key, iv)),
    //            //    PassportNumber = (row["PassportNumber"].ToString().Equals("") ? "" : aes.Decrypt(row["PassportNumber"].ToString(), key, iv)),
    //            //    PassportTypeCode = (row["PassportTypeCode"].ToString().Equals("") ? "" : aes.Decrypt(row["PassportTypeCode"].ToString(), key, iv)),
    //            //    QualificationLevelCode = (row["QualificationLevelCode"].ToString().Equals("") ? "" : aes.Decrypt(row["QualificationLevelCode"].ToString(), key, iv)),
    //            //    QualificationEnglish = (row["QualificationEnglish"].ToString().Equals("") ? "" : aes.Decrypt(row["QualificationEnglish"].ToString(), key, iv)),
    //            //    PassportCountryEnglish = (row["PassportCountryEnglish"].ToString().Equals("") ? "" : aes.Decrypt(row["PassportCountryEnglish"].ToString(), key, iv)),
    //            //    DegreeDescriptionArabic = (row["DegreeDescriptionArabic"].ToString().Equals("") ? "" : aes.Decrypt(row["DegreeDescriptionArabic"].ToString(), key, iv)),
    //            //    DegreeDescriptionEnglish = (row["DegreeDescriptionEnglish"].ToString().Equals("") ? "" : aes.Decrypt(row["DegreeDescriptionEnglish"].ToString(), key, iv)),
    //            //    FieldOfStudyCode = (row["FieldOfStudyCode"].ToString().Equals("") ? "" : aes.Decrypt(row["FieldOfStudyCode"].ToString(), key, iv)),
    //            //    FieldofStudyEnglish = (row["FieldofStudyEnglish"].ToString().Equals("") ? "" : aes.Decrypt(row["FieldofStudyEnglish"].ToString(), key, iv)),
    //            //    PlaceOfStudyArabic = (row["PlaceOfStudyArabic"].ToString().Equals("") ? "" : aes.Decrypt(row["PlaceOfStudyArabic"].ToString(), key, iv)),
    //            //    PlaceOfStudyEnglish = (row["PlaceOfStudyEnglish"].ToString().Equals("") ? "" : aes.Decrypt(row["PlaceOfStudyEnglish"].ToString(), key, iv)),
    //            //    GraduationDate = (row["GraduationDate"].ToString().Equals("") ? "" : aes.Decrypt(row["GraduationDate"].ToString(), key, iv)),
    //            //    MotherFullNameArabic = (row["MotherFullNameArabic"].ToString().Equals("") ? "" : aes.Decrypt(row["MotherFullNameArabic"].ToString(), key, iv)),
    //            //    MotherFullNameEnglish = (row["MotherFullNameEnglish"].ToString().Equals("") ? "" : aes.Decrypt(row["MotherFullNameEnglish"].ToString(), key, iv)),
    //            //    AddressTypeCode = (row["AddressTypeCode"].ToString().Equals("") ? "" : aes.Decrypt(row["AddressTypeCode"].ToString(), key, iv)),
    //            //    LocationCode = (row["LocationCode"].ToString().Equals("") ? "" : aes.Decrypt(row["LocationCode"].ToString(), key, iv)),
    //            //    EmirateCode = (row["EmirateCode"].ToString().Equals("") ? "" : aes.Decrypt(row["EmirateCode"].ToString(), key, iv)),
    //            //    EmiratesDescArabic = (row["EmiratesDescArabic"].ToString().Equals("") ? "" : aes.Decrypt(row["EmiratesDescArabic"].ToString(), key, iv)),
    //            //    EmiratesDescEnglish = (row["EmiratesDescEnglish"].ToString().Equals("") ? "" : aes.Decrypt(row["EmiratesDescEnglish"].ToString(), key, iv)),
    //            //    AreaCode = (row["AreaCode"].ToString().Equals("") ? "" : aes.Decrypt(row["AreaCode"].ToString(), key, iv)),
    //            //    AreaDescArabic = (row["AreaDescArabic"].ToString().Equals("") ? "" : aes.Decrypt(row["AreaDescArabic"].ToString(), key, iv)),
    //            //    AreaDescEnglish = (row["AreaDescEnglish"].ToString().Equals("") ? "" : aes.Decrypt(row["AreaDescEnglish"].ToString(), key, iv)),
    //            //    BuildingEnglish = (row["BuildingEnglish"].ToString().Equals("") ? "" : aes.Decrypt(row["BuildingEnglish"].ToString(), key, iv)),
    //            //    BuildingArabic = row["BuildingArabic"].ToString(),
    //            //    POBox = (row["POBox"].ToString().Equals("") ? "" : aes.Decrypt(row["POBox"].ToString(), key, iv)),
    //            //    ResPhoneNO = (row["ResPhoneNO"].ToString().Equals("") ? "" : aes.Decrypt(row["ResPhoneNO"].ToString(), key, iv)),
    //            //    CompanyNameEnglishWork = (row["CompanyNameEnglishWork"].ToString().Equals("") ? "" : aes.Decrypt(row["CompanyNameEnglishWork"].ToString(), key, iv)),
    //            //    CompanyNameArabicWork = (row["CompanyNameArabicWork"].ToString().Equals("") ? "" : aes.Decrypt(row["CompanyNameArabicWork"].ToString(), key, iv)),
    //            //    SwipeTime = ((DateTime)row["SwipeTime"]).ToString("ddMMyyyyhhmmsstt"),
    //            //    Mobile = (row["Mobile"].ToString().Equals("") ? "" : aes.Decrypt(row["Mobile"].ToString(), key, iv)),
    //            //    PharmacyID = int.Parse(pharmacyID),
    //            //    timestamp = DateTime.Now.ToString("ddMMyyyyhhmmsstt"),
    //            //    WorkAddressTypeCode = "",
    //            //    WorkLocationCode = "",
    //            //    WorkEmiratesCode = "",
    //            //    WorkCityCode = "",
    //            //    WorkAreaCode = "",
    //            //    WorkEmail = "",
    //            //    WorkMobile = "",
    //            //    WorkLandPhone = "",
    //            //    WorkBuildingArabic = "",
    //            //    WorkAreaDescEnglish = "",
    //            //    WorkPOBox = "",
    //            //    WorkStreetEnglish = "",
    //            //    WorkStreetArabic = "",
    //            //    WorkBuildingEnglish = "",
    //            //    WorkCityDescArabic = "",
    //            //    WorkCityDescEnglish = "",
    //            //    WorkEmiratesDescEnglish = "",
    //            //    WorkEmiratesDescArabic = "",
    //            //    CityCode = "",
    //            //    cityDescArabic = "",
    //            //    CityDescEnglish = "",
    //            //    StreetArabic = "",
    //            //    StreetEnglish = "",
    //            //    Email = "",
    //            //    Flat = "",
    //            //    FamilyID = "",
    //            //    DOB = (row["DOB"].ToString().Equals("") ? "" : aes.Decrypt(row["DOB"].ToString(), key, iv)),
    //            //    ResidenceNO = (row["ResidenceNO"].ToString().Equals("") ? "" : aes.Decrypt(row["ResidenceNO"].ToString(), key, iv)),
    //            //    ResidencyExpiryDate = (row["ResidencyExpiryDate"].ToString().Equals("") ? "" : aes.Decrypt(row["ResidencyExpiryDate"].ToString(), key, iv)),
    //            //    HomeEmirateEnglish = (row["HomeEmirateEnglish"].ToString().Equals("") ? "" : aes.Decrypt(row["HomeEmirateEnglish"].ToString(), key, iv)),
    //            //    HomeMobile = (row["Mobile"].ToString().Equals("") ? "" : aes.Decrypt(row["Mobile"].ToString(), key, iv))
    //            //   });
    //            var iData = new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(new
    //            {
    //                empName = firstname + " " + lastname,
    //                emiratesId = docnumber,
    //                nationality = nationality,
    //                birthDate = DateTime.Now,
    //                expiryDate = DateTime.Now,
    //                cardNo = cardnumber,
    //                gender = sex


    //            });

    //            System.IO.File.WriteAllText(Application.StartupPath + "\\ttt.txt", iData);
    //            //
    //            using (var streamWriter = new System.IO.StreamWriter(req.GetRequestStream()))
    //            {
    //                streamWriter.Write(iData);
    //            }

    //            res = (System.Net.HttpWebResponse)req.GetResponse();
    //            using (var streamReader = new System.IO.StreamReader(res.GetResponseStream()))
    //            {
    //                if (streamReader.ReadToEnd().Contains("Success"))
    //                {
    //                   // UpdateSyncSuccess(row);
    //                }
    //            }
    //        }
    //        catch (Exception ex)
    //        {


    //            this.Invoke(new Action(() =>
    //            {
    //                // System.Windows.Forms.MessageBox.Show(url);

    //                //System.Windows.Forms.MessageBox.Show(ex.Message);

    //                logs.WriteLines(ex.Message);
    //            }));
    //        }

    //        return null;

    //    }



        //     MMM.Readers.FullPage.ReaderSettings puSettings;


        CardPublicData publicData = null;
        delegate string HandleControls(int type);
        decimal count = 0;

        bool liecense = true;

        private int Datavall = 100;

        private bool GetDataVal()
        {
            return (Datavall > 0);
        }

        EIDAutoPoppulate.License.Dongle dongle = new License.Dongle();
        private void AutoRead()
        {
            
            try
            {

                   logs.WriteLines("11");

                // SetReader();

                //logs.WriteLines("12");

                int connectattemptcnt = 0;
                EIDAutoPoppulate.License.Dongle.WriteLog = true;
                while(isrunning)
                {
                    

                    if (count > 1000)
                    {
                        count = 1;
                        //if(!dongle.Liecensed())
                        //{
                        //    liecense = false;
                        //}
                        //else
                        //{
                        //    liecense = true;
                        //}
                    }
                    count += 1;

                    try
                    {
                        //if (liecense)
                        //{
                            CardReader reader = null;
                            if (ToolkitObj != null)
                            {
                                try
                                {
                                    //  System.Threading.Thread.Sleep(2000);

                                    for (; ; )
                                    {
                                        try
                                        {
                                            Thread.Sleep(500);

                                            connectattemptcnt += 1;

                                            reader = ToolkitObj.GetReaderWithEmiratesId();

                                            if (connectattemptcnt > 60)
                                            {
                                                ToolkitObj.Cleanup();
                                                connectattemptcnt = 0;
                                                ToolkitObj = new Toolkit(processMode, configParams);
                                            }

                                        }
                                        catch (ToolkitException tEx)
                                        {
                                            if (connectattemptcnt > 60)
                                            {
                                                ToolkitObj.Cleanup();
                                                connectattemptcnt = 0;
                                                ToolkitObj = new Toolkit(processMode, configParams);
                                            }
                                            idnumber = "";

                                        }
                                        catch (Exception ex)
                                        {
                                            if (connectattemptcnt > 60)
                                            {
                                                ToolkitObj.Cleanup();
                                                connectattemptcnt = 0;
                                                ToolkitObj = new Toolkit(processMode, configParams);
                                            }
                                            idnumber = "";
                                            ToolkitObj.Cleanup();
                                        }

                                        // final break
                                        break;
                                    }



                                    //    logs.WriteLines("GPVB211: " + reader.Name);
                                }
                                catch (AE.EmiratesId.IdCard.ToolkitException ex)
                                {

                                    //  logs.WriteLines("CFGGGG: " );

                                    idnumber = "";
                                }
                            }
                            // SetReader();
                            //  logs.WriteLines("13");
                            if (reader != null && idnumber == "")
                            {
                                logs.WriteLines("Connect: ");

                                // logs.WriteLines("15");
                                //if (RetryConnection(reader))
                                //{
                                //  logs.WriteLines("16");
                                for (; ; )
                                {
                                    try
                                    {
                                        reader.Connect();
                                    }
                                    catch { }

                                    break;
                                }
                                // logs.WriteLines("GPVB211: " + "CONNECTED");
                                string requestId = Helper.GenerateRequestId();
                                //  logs.WriteLines("GPVB211: " +requestId);

                                // Read public data from card
                                bool readNonModifiableData =
                                    Convert.ToBoolean(true);
                                bool readModifiableData =
                                    Convert.ToBoolean(true);
                                bool readPhotography =
                                    Convert.ToBoolean(true);
                                bool readSignatueImage =
                                    Convert.ToBoolean(true);
                                bool readAddress = Convert.ToBoolean(true);
                                //  logs.WriteLines("GPVB211: " + "PUBLIC DATA START");
                                publicData = reader.ReadPublicData(
                                    requestId,
                                    readNonModifiableData,
                                    readModifiableData,
                                    readPhotography,
                                    readSignatueImage,
                                    readAddress);
                                // logs.WriteLines("GPVB211: " + "END");
                                //  logs.WriteLines("GPVB211: " + publicData.IdNumber);
                                if (idnumber == publicData.IdNumber)
                                {

                                }
                                else
                                {

                                    idnumber = publicData.IdNumber;
                                //photofilename = SavePhoto(publicData);

                                Application.Run(new EIDScanV2.frmAlTayerNew(publicData));
                                //EIDScanV2.frmAlTayer frm = new EIDScanV2.frmAlTayer(publicData);
                                //frm.Show();


                                //if (autofill)
                                //{
                                //    string[] fileds = GetFileds(0);
                                //    try
                                //    {
                                //        foreach (string str in fileds)
                                //        {
                                //            if (str.StartsWith("[") && str.EndsWith("]"))
                                //            {
                                //                if (str.Equals("[TAB]"))
                                //                    System.Windows.Forms.SendKeys.SendWait("\t");
                                //                else if (str.Equals("[ENTER]"))
                                //                    System.Windows.Forms.SendKeys.SendWait("\r");
                                //                else if (str.Equals("[TIME STAMP]"))
                                //                {
                                //                    System.Windows.Forms.SendKeys.SendWait(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                                //                }
                                //                else
                                //                    System.Windows.Forms.SendKeys.Send(str.Replace("[", "").Replace("]", ""));
                                //            }
                                //            if (str.Equals("Photo"))
                                //            {

                                //                System.Windows.Forms.SendKeys.SendWait(photofilename);
                                //            }
                                //            if (str.Equals("First Name"))
                                //            {
                                //string value = GetValueFromID("Full Name English");
                                //System.Windows.Forms.SendKeys.SendWait(value.Remove(value.IndexOf(' ')));
                                //                //System.Windows.Forms.SendKeys.SendWait("\t");

                                //                //System.Windows.Forms.SendKeys.SendWait(value.Remove(0,value.IndexOf(' ')+1));  
                                //            }
                                //            if (str.Equals("Last Name"))
                                //            {
                                //                if (fileds.Contains("Middle Name"))
                                //                {
                                //string value = GetValueFromID("Full Name English");
                                //                    // System.Windows.Forms.SendKeys.SendWait(value.Remove(value.IndexOf(' ')));
                                //                    //System.Windows.Forms.SendKeys.SendWait("\t");

                                //                    string nvalue = value.Remove(0, (value.IndexOf(' ') + 1)).TrimStart(new char[1] { ' ' });
                                //                    if (!nvalue.Contains(' '))
                                //                        System.Windows.Forms.SendKeys.SendWait(nvalue);
                                //                    else
                                //                        System.Windows.Forms.SendKeys.SendWait(nvalue.Remove(0, nvalue.IndexOf(' ')).TrimStart(new char[1] { ' ' }));
                                //                }
                                //                else
                                //                {
                                //                    string value = GetValueFromID("Full Name English");
                                //                    System.Windows.Forms.SendKeys.SendWait(value.Remove(0, value.IndexOf(' ') + 1).TrimStart(new char[1] { ' ' }));
                                //                }
                                //            }
                                //            if (str.Equals("Middle Name"))
                                //            {

                                //                string value = GetValueFromID("Full Name");
                                //                // System.Windows.Forms.SendKeys.SendWait(value.Remove(value.IndexOf(' ')));
                                //                //System.Windows.Forms.SendKeys.SendWait("\t");

                                //                value = value.Remove(0, (value.IndexOf(' ') + 1)).TrimStart(new char[1] { ' ' });
                                //                if (value.Contains(' '))
                                //                    System.Windows.Forms.SendKeys.SendWait(value.Remove(value.IndexOf(' ')));
                                //                else
                                //                    System.Windows.Forms.SendKeys.SendWait(value);


                                //            }
                                //            else
                                //            {

                                //                System.Windows.Forms.SendKeys.SendWait(GetValueFromID(str));
                                //            }
                                //        }
                                //    }
                                //    catch (Exception ex) { logs.WriteLines("BMC4123: " + ex.Message); }
                                //}
                                //if (exporttoexcel)
                                //{
                                //    try
                                //    {
                                //        HandleControls del = new HandleControls(GetFName);
                                //        object filename = this.Invoke(del, new object[] { 0 });
                                //        //this.Invoke(delegate(){
                                //        //    ExportToExcel(fileds, folderexcel.Text + "\\" + DateTime.Now.ToString("ddMMyyyy") + ".xlsx")};);
                                //        ExportToExcel(GetFileds(1), filename.ToString() + "\\" + DateTime.Now.ToString("ddMMyyyy") + ".xlsx");
                                //    }
                                //    catch (Exception ex) { logs.WriteLines("CV2W4123: " + ex.Message); }
                                //}
                                //if (exporttopdf)
                                //{
                                //    try
                                //    {
                                //        HandleControls del = new HandleControls(GetFName);
                                //        object filename = this.Invoke(del, new object[] { 1 });
                                //        //this.Invoke(delegate(){
                                //        //    ExportToExcel(fileds, folderexcel.Text + "\\" + DateTime.Now.ToString("ddMMyyyy") + ".xlsx")};);
                                //        ExportToPDF(GetFileds(2), filename.ToString());
                                //    }
                                //    catch (Exception ex)
                                //    {
                                //        logs.WriteLines("GPVB211: " + ex.Message);
                                //    }
                                //}
                                //if (exporttotxt)
                                //{
                                //    try
                                //    {
                                //        HandleControls del = new HandleControls(GetFName);
                                //        object filename = this.Invoke(del, new object[] { 2 });
                                //        //this.Invoke(delegate(){
                                //        //    ExportToExcel(fileds, folderexcel.Text + "\\" + DateTime.Now.ToString("ddMMyyyy") + ".xlsx")};);
                                //        ExportToText(GetFileds(3), filename.ToString());
                                //    }
                                //    catch (Exception ex)
                                //    {
                                //        logs.WriteLines("LWXC345: " + ex.Message);
                                //    }
                                //}
                                //if (exporttoxml)
                                //{
                                //    try
                                //    {
                                //        HandleControls del = new HandleControls(GetFName);
                                //        object filename = this.Invoke(del, new object[] { 3 });
                                //        //this.Invoke(delegate(){
                                //        //    ExportToExcel(fileds, folderexcel.Text + "\\" + DateTime.Now.ToString("ddMMyyyy") + ".xlsx")};);
                                //        ExportToXML(GetFileds(4), filename.ToString());
                                //    }
                                //    catch (Exception ex)
                                //    {
                                //        logs.WriteLines(ex.Message);
                                //    }
                                //}
                                //if (odbc)
                                //{
                                //    try
                                //    {

                                //        ExportToODBC();
                                //    }
                                //    catch (Exception ex)
                                //    {
                                //        logs.WriteLines("XCVeW3190: " + ex.Message);
                                //    }
                                //}
                                photofilename = "";
                                }

                                //}
                                //else
                                //{
                                //    idnumber = "";
                                //}

                                logs.WriteLines("Disconnect");



                                Thread.Sleep(1000);

                                for (; ; )
                                {
                                    try
                                    {

                                        reader.Disconnect();
                                    }
                                    catch { }
                                    break;
                                }
                            }
                            else
                            {
                                if (reader == null)
                                    idnumber = "";
                            }
                        //}
                        //else
                        //{
                    ///  logs.WriteLines("Liecense Not Found");
                       //}
                    }
                    catch (Exception ex)
                    { logs.WriteLines("DB32S13 : " + ex.Message); idnumber = ""; }

                    if(!GetDataVal())
                    {
                        break;
                    }

                }
            }
            catch(Exception ex) {
                this.Invoke(new Action(() =>
                {

                    System.Windows.Forms.MessageBox.Show(ex.Message);
                }));
            }


            // Thread.Sleep(500);
            // 
        }
        ODBCSettings objOdbc = new ODBCSettings();
        DataSource datasource = new DataSource();
        private void ExportToODBC()
        {
            try
            {
                string strFields = "";
                string values = "";
                string[] strsplit = new string[1] { "[,,,]" };
                string[] strsplitFields = new string[1] { "[$$$$]" };
                foreach (string strMapping in objOdbc.FieldMapping.Split(strsplit, StringSplitOptions.RemoveEmptyEntries))
                {
                    if (!strFields.Equals(""))
                    {
                        strFields += ",";
                        values += ",";
                    }
                    strFields += strMapping.Split(strsplitFields, StringSplitOptions.RemoveEmptyEntries)[1];
                    values += "?";
                   // values += "@" + strMapping.Split(strsplitFields, StringSplitOptions.RemoveEmptyEntries)[1];
                }
                bool ext = false;
                using (System.Data.Odbc.OdbcConnection conex = new OdbcConnection(objOdbc.ConnectionString))
                {
                    using (OdbcCommand cmdex = new OdbcCommand("SELECT * FROM " + objOdbc.TableName + " WHERE IDNUMBER ='" + idnumber + "'", conex))
                    {
                        cmdex.CommandType = CommandType.Text;
                        try
                        {
                            conex.Open();
                            IDataReader rd = cmdex.ExecuteReader();
                            if (rd.Read())
                            {
                                ext = true;
                                this.Invoke(new Action(() =>
                                {
                                  //  System.Windows.Forms.MessageBox.Show("Customer information already exists with E-ID #" + idnumber);
                                }));
                            }
                            rd.Close();
                            conex.Close();
                        }
                        catch(Exception ex) {
                            ext = true;
                            this.Invoke(new Action(() =>
                            {                                
                               // System.Windows.Forms.MessageBox.Show("Error while checking duplicate:"+ex.Message);
                            }));

                        }
                    }
                }
                if (!ext)
                {
                    string Qry = "INSERT INTO " + objOdbc.TableName + "(" + strFields + ")VALUES(" + values + ")";
                    using (System.Data.Odbc.OdbcConnection con = new OdbcConnection(objOdbc.ConnectionString))
                    {
                        using (OdbcCommand cmd = new OdbcCommand(Qry, con))
                        {
                            using (DataTable dtFields = this.datasource.GetTableFields(null, null, objOdbc.ConnectionString, objOdbc.TableName,
                                (DataSource.DSNType)Enum.Parse(typeof(DataSource.DSNType), objOdbc.DsnType.ToString())))
                            {
                                DataRow dr = null;
                                foreach (string field in objOdbc.FieldMapping.Split(strsplit, StringSplitOptions.RemoveEmptyEntries))
                                {
                                    dr = dtFields.Select("ColumnName='" + field.Split(strsplitFields, StringSplitOptions.RemoveEmptyEntries)[1] + "'")[0];

                                    if (dr["DataType"].ToString().Equals("System.String"))
                                    {
                                        if ((field.Split(strsplitFields, StringSplitOptions.RemoveEmptyEntries)[0]).Equals("Photo Path"))
                                        {
                                            cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.NVarChar).Value = photofilename;
                                        }
                                        else
                                        {
                                            string str = field.Split(strsplitFields, StringSplitOptions.RemoveEmptyEntries)[0];
                                            if (str.Equals("First Name"))
                                            {
                                                string value = GetValueFromID("Full Name English");
                                                cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.NVarChar).Value = value.Remove(value.IndexOf(' '));
                                                // System.Windows.Forms.SendKeys.SendWait(value.Remove(value.IndexOf(' ')));
                                                //System.Windows.Forms.SendKeys.SendWait("\t");

                                                //System.Windows.Forms.SendKeys.SendWait(value.Remove(0,value.IndexOf(' ')+1));  
                                            }
                                            else if (str.Equals("Last Name"))
                                            {

                                                string value = GetValueFromID("Full Name English");
                                                cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.NVarChar).Value = value.Remove(0, value.IndexOf(' ') + 1).TrimStart(new char[1] { ' ' });
                                                // System.Windows.Forms.SendKeys.SendWait(value.Remove(0, value.IndexOf(' ') + 1).TrimStart(new char[1] { ' ' }));

                                            }
                                            else if (str.Equals("Middle Name"))
                                            {

                                                string value = GetValueFromID("Full Name");
                                                // System.Windows.Forms.SendKeys.SendWait(value.Remove(value.IndexOf(' ')));
                                                //System.Windows.Forms.SendKeys.SendWait("\t");

                                                value = value.Remove(0, (value.IndexOf(' ') + 1)).TrimStart(new char[1] { ' ' });
                                                if (value.Contains(' '))
                                                    cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.NVarChar).Value = value.Remove(value.IndexOf(' '));
                                                //  System.Windows.Forms.SendKeys.SendWait(value.Remove(value.IndexOf(' ')));
                                                else
                                                    cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.NVarChar).Value = value;
                                                // System.Windows.Forms.SendKeys.SendWait(value);


                                            }
                                            else
                                                cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.NVarChar).Value = GetValueFromID(field.Split(strsplitFields, StringSplitOptions.RemoveEmptyEntries)[0]);
                                        }
                                    }
                                    if (dr["DataType"].ToString().Equals("System.DateTime"))
                                    {
                                        DateTime dt;
                                        if (DateTime.TryParseExact(GetValueFromID(field.Split(strsplitFields, StringSplitOptions.RemoveEmptyEntries)[0]),
                                                                    "d/M/yyyy",
                                                                  System.Globalization.CultureInfo.InvariantCulture,
                                                                 System.Globalization.DateTimeStyles.None,
                                            out dt))
                                        {
                                            cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.DateTime).Value = dt;
                                        }
                                        else
                                        {
                                            cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.DateTime).Value = DateTime.MinValue;
                                        }
                                    }
                                    if (dr["DataType"].ToString().Equals("System.Byte[]"))
                                    {
                                        if (field.Split(strsplitFields, StringSplitOptions.RemoveEmptyEntries)[0].Equals("Photo"))
                                        {
                                            if (System.IO.File.Exists(photofilename))
                                            {
                                                using (var ms = new System.IO.MemoryStream())
                                                {
                                                    System.Drawing.Image.FromFile(photofilename).Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                                                    cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.Image).Value = ms.ToArray();
                                                }
                                            }
                                            else
                                                cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.Image).Value = DBNull.Value;
                                        }
                                        else
                                        {
                                            cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.Image).Value =
                                                Encoding.ASCII.GetBytes(GetValueFromID(field.Split(strsplitFields, StringSplitOptions.RemoveEmptyEntries)[0]));
                                        }
                                        // cmd.Parameters.Add("@" + filed, OdbcType.NVarChar).Value = GetValueFromID(filed);
                                    }
                                }
                            }
                            try
                            {
                                con.Open();
                                cmd.CommandType = CommandType.Text;
                                cmd.ExecuteNonQuery();

                                con.Close();

                                this.Invoke(new Action(() =>
                                {

                                   // System.Windows.Forms.MessageBox.Show("Customer information saved successfully");
                                }));
                            }
                            catch (Exception ex)
                            {
                                this.Invoke(new Action(() =>
                                {

                                  //  System.Windows.Forms.MessageBox.Show(ex.Message);
                                }));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            { 
            
            }
        }
        private void ExportToODBCPassport()
        {
            try
            {
                string strFields = "";
                string values = "";
                string[] strsplit = new string[1] { "[,,,]" };
                string[] strsplitFields = new string[1] { "[$$$$]" };
                foreach (string strMapping in objOdbc.FieldMapping.Split(strsplit, StringSplitOptions.RemoveEmptyEntries))
                {
                    if (!strFields.Equals(""))
                    {
                        strFields += ",";
                        values += ",";
                    }
                    strFields += strMapping.Split(strsplitFields, StringSplitOptions.RemoveEmptyEntries)[1];
                    values += "?";
                    // values += "@" + strMapping.Split(strsplitFields, StringSplitOptions.RemoveEmptyEntries)[1];
                }

                string Qry = "INSERT INTO " + objOdbc.TableName + "(" + strFields + ")VALUES(" + values + ")";
                using (System.Data.Odbc.OdbcConnection con = new OdbcConnection(objOdbc.ConnectionString))
                {
                    using (OdbcCommand cmd = new OdbcCommand(Qry, con))
                    {
                        using (DataTable dtFields = this.datasource.GetTableFields(null, null, objOdbc.ConnectionString, objOdbc.TableName,
                            (DataSource.DSNType)Enum.Parse(typeof(DataSource.DSNType), objOdbc.DsnType.ToString())))
                        {
                            if (dtFields != null)
                            {
                                DataRow dr = null;
                                foreach (string field in objOdbc.FieldMapping.Split(strsplit, StringSplitOptions.RemoveEmptyEntries))
                                {
                                    if (dtFields.Select("ColumnName='" + field.Split(strsplitFields, StringSplitOptions.RemoveEmptyEntries)[1] + "'").Length > 0)
                                    {
                                        dr = dtFields.Select("ColumnName='" + field.Split(strsplitFields, StringSplitOptions.RemoveEmptyEntries)[1] + "'")[0];


                                        if (dr["DataType"].ToString().Equals("System.DateTime"))
                                        {
                                            if (field.Split(strsplitFields, StringSplitOptions.RemoveEmptyEntries)[0].Equals("Date of Birth"))
                                            {
                                                DateTime dt;
                                                if (DateTime.TryParseExact(dob,
                                                                            "d-M-yy",
                                                                          System.Globalization.CultureInfo.InvariantCulture,
                                                                         System.Globalization.DateTimeStyles.None,
                                                    out dt))
                                                {
                                                    cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.DateTime).Value = dt;
                                                }
                                                else
                                                {
                                                    cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.DateTime).Value = DBNull.Value;
                                                }
                                            }
                                            else
                                            {
                                                cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.DateTime).Value = DBNull.Value;
                                            }
                                        }
                                        else if (dr["DataType"].ToString().Equals("System.Byte[]"))
                                        {
                                            if (field.Split(strsplitFields, StringSplitOptions.RemoveEmptyEntries)[0].Equals("Photo"))
                                            {
                                                if (System.IO.File.Exists(photofilename))
                                                {
                                                    using (var ms = new System.IO.MemoryStream())
                                                    {
                                                        System.Drawing.Image.FromFile(photofilename).Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                                                        cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.Image).Value = ms.ToArray();
                                                    }
                                                }
                                                else
                                                    cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.Image).Value = DBNull.Value;
                                            }
                                            else if (field.Split(strsplitFields, StringSplitOptions.RemoveEmptyEntries)[0].Equals("IR Image"))
                                            {
                                                if (irImage != null)
                                                {
                                                    using (var ms = new System.IO.MemoryStream())
                                                    {
                                                        irImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                                                        cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.Image).Value = ms.ToArray();
                                                    }
                                                }
                                                else
                                                    cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.Image).Value = DBNull.Value;
                                            }
                                            else if (field.Split(strsplitFields, StringSplitOptions.RemoveEmptyEntries)[0].Equals("Vis Image"))
                                            {
                                                if (visimage != null)
                                                {
                                                    using (var ms = new System.IO.MemoryStream())
                                                    {
                                                        visimage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                                                        cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.Image).Value = ms.ToArray();
                                                    }
                                                }
                                                else
                                                    cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.Image).Value = DBNull.Value;
                                            }
                                            else if (field.Split(strsplitFields, StringSplitOptions.RemoveEmptyEntries)[0].Equals("UV Image"))
                                            {
                                                if (uVimage != null)
                                                {
                                                    using (var ms = new System.IO.MemoryStream())
                                                    {
                                                        uVimage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                                                        cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.Image).Value = ms.ToArray();
                                                    }
                                                }
                                                else
                                                    cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.Image).Value = DBNull.Value;
                                            }
                                            else
                                            {

                                                cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.Image).Value =
                                                    DBNull.Value;
                                            }
                                            // cmd.Parameters.Add("@" + filed, OdbcType.NVarChar).Value = GetValueFromID(filed);
                                        }
                                        else
                                        {
                                            string str = field.Split(strsplitFields, StringSplitOptions.RemoveEmptyEntries)[0];
                                            if (str.Equals("First Name"))
                                            {
                                                cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.NVarChar).Value = firstname;
                                            }
                                            else if (str.Equals("ID Type"))
                                            {
                                                cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.NVarChar).Value = idtype;
                                                // System.IO.File.AppendAllText(filename, idtype);
                                            }
                                            else if (str.Equals("Full Name"))
                                            {
                                                cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.NVarChar).Value = firstname + " " + lastname;
                                                // System.IO.File.AppendAllText(filename, firstname + " " + lastname);
                                            }
                                            else if (str.Equals("Last Name"))
                                            {
                                                cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.NVarChar).Value = lastname;
                                            }
                                            else if (str.Equals("Nationality"))
                                            {
                                                cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.NVarChar).Value = nationality;
                                            }
                                            else if (str.Equals("Passport Number") || str.Equals("ID Number"))
                                            {
                                                cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.NVarChar).Value = docnumber;
                                            }
                                            else if (str.Equals("Date of Birth"))
                                            {
                                                cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.NVarChar).Value = dob;
                                            }
                                            else if (str.Equals("Nationality"))
                                            {
                                                cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.NVarChar).Value = nationality;
                                            }
                                            else if (str.Equals("Sex"))
                                            {
                                                cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.NVarChar).Value = sex;
                                            }
                                            else if (str.Equals("Photo Path"))
                                            {
                                                cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.NVarChar).Value = photofilename;
                                            }
                                            else if (str.Equals("IR Image Path"))
                                            {
                                                cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.NVarChar).Value = IRfilename;
                                            }
                                            else if (str.Equals("Vis Image Path"))
                                            {
                                                cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.NVarChar).Value = visfilename;
                                            }
                                            else if (str.Equals("UV Image Path"))
                                            {
                                                cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.NVarChar).Value = UVfilename;
                                            }
                                            else
                                            {
                                                cmd.Parameters.Add("@" + dr["ColumnName"].ToString(), OdbcType.NVarChar).Value = "NIL";
                                            }

                                        }
                                    }

                            }

                            }

                        }


                        try
                        {
                            con.Open();
                            cmd.CommandType = CommandType.Text;
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                }
            }
            catch(Exception ex)
            {

            }
        }
        private void ExportToXML(string[] fileds, string filename)
        {
            filename += "\\eid.xml";
            if(System.IO.File.Exists(filename))
                System.IO.File.Delete(filename);
            if (System.IO.File.Exists(filename))
            {
                try
                {

                    System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                    doc.Load(filename);

                    System.Xml.XmlElement eid = doc.CreateElement("EID");
                    doc.ChildNodes[1].AppendChild(eid);

                    foreach (string str in fileds)
                    {
                        if (str.StartsWith("[") && str.EndsWith("]"))
                        {

                        }
                        else if (str.Equals("Photo"))
                        {
                            System.Xml.XmlElement attribute = doc.CreateElement(str.Replace(" ", ""));
                            attribute.InnerText = photofilename;
                            eid.AppendChild(attribute);
                        }
                        else
                        {
                            System.Xml.XmlElement attribute = doc.CreateElement(str.Replace(" ", ""));
                            attribute.InnerText = GetValueFromID(str);
                            eid.AppendChild(attribute);
                        }
                    }

                    doc.Save(filename);
                }
                catch(Exception ex)
                {
                    logs.WriteLines(ex.Message);
                }
            }
            else
            {
                
                System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                System.Xml.XmlNode docNode = doc.CreateXmlDeclaration("1.0", "UTF-8", null);
                doc.AppendChild(docNode);

                System.Xml.XmlNode node = doc.CreateNode(System.Xml.XmlNodeType.Element, "EIDSCAN", "");
                doc.AppendChild(node);
                System.Xml.XmlElement eid = doc.CreateElement("EID");                
                node.AppendChild(eid);
                foreach (string str in fileds)
                {
                    if (str.StartsWith("[") && str.EndsWith("]"))
                    {

                    }
                    else if (str.Equals("Photo"))
                    {
                        System.Xml.XmlElement attribute = doc.CreateElement(str.Replace(" ", ""));
                        attribute.InnerText = photofilename;
                        eid.AppendChild(attribute);

                        //System.Xml.XmlNode evalue = doc.CreateNode(System.Xml.XmlNodeType.Attribute, "Photo", "http://namespace.123");
                        //evalue.Value = GetValueFromID(photofilename);
                        ////  node.AppendChild(evalue);
                        //node.Attributes.SetNamedItem(evalue);

                        //System.Xml.XmlAttribute photo = doc.CreateAttribute("Photo");
                        //photo.Value = photofilename;
                        //node.AppendChild(photo);
                    }
                    else
                    {
                        try
                        {

                            if (str.Equals("First Name"))
                            {
                                
                                string value = GetValueFromID("Full Name English");
                                System.Xml.XmlElement attribute = doc.CreateElement(str.Replace(" ", ""));
                                attribute.InnerText = value;
                                eid.AppendChild(attribute);

                                //  System.Windows.Forms.SendKeys.SendWait(value.Remove(value.IndexOf(' ')));
                                //System.Windows.Forms.SendKeys.SendWait("\t");

                                //System.Windows.Forms.SendKeys.SendWait(value.Remove(0,value.IndexOf(' ')+1));  
                            }
                            else if (str.Equals("Last Name"))
                            {
                                if (fileds.Contains("Middle Name"))
                                {
                                    string value = GetValueFromID("Full Name English");
                                    // System.Windows.Forms.SendKeys.SendWait(value.Remove(value.IndexOf(' ')));
                                    //System.Windows.Forms.SendKeys.SendWait("\t");

                                    string nvalue = value.Remove(0, (value.IndexOf(' ') + 1)).TrimStart(new char[1] { ' ' });
                                    if (!nvalue.Contains(' '))
                                    {
                                         value = GetValueFromID("Full Name English");
                                        System.Xml.XmlElement attribute = doc.CreateElement(str.Replace(" ", ""));
                                        attribute.InnerText = nvalue;
                                        eid.AppendChild(attribute);
                                    }
                                    else
                                    {
                                         value = GetValueFromID("Full Name English");
                                        System.Xml.XmlElement attribute = doc.CreateElement(str.Replace(" ", ""));
                                        attribute.InnerText = nvalue.Remove(0, nvalue.IndexOf(' ')).TrimStart(new char[1] { ' ' });
                                        eid.AppendChild(attribute);
                                        //  System.Windows.Forms.SendKeys.SendWait(nvalue.Remove(0, nvalue.IndexOf(' ')).TrimStart(new char[1] { ' ' }));
                                    }
                                }
                                else
                                {
                                    string value = GetValueFromID("Full Name English");
                                    value = GetValueFromID("Full Name English");
                                    System.Xml.XmlElement attribute = doc.CreateElement(str.Replace(" ", ""));
                                    attribute.InnerText = value.Remove(0, value.IndexOf(' ') + 1).TrimStart(new char[1] { ' ' });
                                    eid.AppendChild(attribute);
                                    //System.Windows.Forms.SendKeys.SendWait(value.Remove(0, value.IndexOf(' ') + 1).TrimStart(new char[1] { ' ' }));
                                }
                            }
                            else if (str.Equals("Middle Name"))
                            {

                                string value = GetValueFromID("Full Name");
                                // System.Windows.Forms.SendKeys.SendWait(value.Remove(value.IndexOf(' ')));
                                //System.Windows.Forms.SendKeys.SendWait("\t");

                                value = value.Remove(0, (value.IndexOf(' ') + 1)).TrimStart(new char[1] { ' ' });
                                if (value.Contains(' '))
                                {
                                    value = GetValueFromID("Full Name English");
                                    value = GetValueFromID("Full Name English");
                                    System.Xml.XmlElement attribute = doc.CreateElement(str.Replace(" ", ""));
                                    attribute.InnerText = value.Remove(value.IndexOf(' '));
                                    eid.AppendChild(attribute);
                                }
                                //   System.Windows.Forms.SendKeys.SendWait(value.Remove(value.IndexOf(' ')));
                                else
                                {
                                    value = GetValueFromID("Full Name English");
                                    value = GetValueFromID("Full Name English");
                                    System.Xml.XmlElement attribute = doc.CreateElement(str.Replace(" ", ""));
                                    attribute.InnerText = value;
                                    eid.AppendChild(attribute);
                                }
                                  //  System.Windows.Forms.SendKeys.SendWait(value);


                            }
                            else
                            {



                                System.Xml.XmlElement attribute = doc.CreateElement(str.Replace(" ", ""));
                                attribute.InnerText = GetValueFromID(str);
                                eid.AppendChild(attribute);
                            }
                          //  eid.SetAttribute(str.Replace(" ",""), GetValueFromID(str));
                            
                            //System.Xml.XmlAttribute evalue =new System.Xml.XmlAttribute( doc.CreateNode(System.Xml.XmlNodeType.Element, str.Replace(" ", ""), "http://namespace.123");
                            //evalue.Value = GetValueFromID(str);
                            //node.AppendChild(evalue);
                            //node.Attributes.Append(evalue);
                            //node.se

                            //System.Xml.XmlAttribute evalue = doc.CreateAttribute(str.Replace(" ",""));
                            //evalue.Value = GetValueFromID(str);
                            //node.AppendChild(evalue);
                        }
                        catch(Exception ex) 
                        {
                            this.Invoke(new Action(() =>
                            {

                                System.Windows.Forms.MessageBox.Show(ex.Message);
                            }));
                        }
                    }
                }

                doc.Save(filename);
            }

        }

        private void ExportToTextPassport(string[] fileds, string filename)
        {
            filename += "\\"+DateTime.Now.ToString("ddMMyyyy") + ".txt";

            if (!System.IO.File.Exists(filename))
            {
                using (System.IO.StreamWriter txtfile = new System.IO.StreamWriter(filename,true))
                {
                    
                }
                System.IO.File.CreateText(filename).Close();
            }
            foreach (string str in fileds)
            {
                if (str.StartsWith("[") && str.EndsWith("]"))
                {
                    if (str.Equals("[TAB]"))
                        System.IO.File.AppendAllText(filename, "\t");
                    else if (str.Equals("[ENTER]"))
                        System.IO.File.AppendAllText(filename, Environment.NewLine);
                    else if (str.Equals("[TIME STAMP]"))
                    {
                        System.IO.File.AppendAllText(filename, DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                    }
                    else
                        System.IO.File.AppendAllText(filename, str.Replace("[", "").Replace("]", ""));
                }
                else if (str.Equals("Photo"))
                {
                    System.IO.File.AppendAllText(filename, photofilename);
                }
                else
                {                    
                    if (str.Equals("First Name"))
                    {
                        System.IO.File.AppendAllText(filename, firstname);                       
                    }
                    if (str.Equals("IR Image"))
                    {
                        System.IO.File.AppendAllText(filename, IRfilename);
                    }
                    if (str.Equals("UV Image"))
                    {
                        System.IO.File.AppendAllText(filename, UVfilename);
                    }
                    if (str.Equals("Vis Image"))
                    {
                        System.IO.File.AppendAllText(filename, visfilename);
                    }
                    else if (str.Equals("ID Type"))
                    {
                        System.IO.File.AppendAllText(filename, idtype);                       
                    }
                    else if (str.Equals("Full Name"))
                    {
                        System.IO.File.AppendAllText(filename, firstname + " " + lastname);                       
                    }
                    else if (str.Equals("Last Name"))
                    {
                        System.IO.File.AppendAllText(filename, lastname);
                    }
                    else if (str.Equals("Nationality"))
                    {
                        System.IO.File.AppendAllText(filename, nationality);
                    }
                    else if (str.Equals("Passport Number") || str.Equals("ID Number"))
                    {
                        System.IO.File.AppendAllText(filename, docnumber);
                    }
                    else if (str.Equals("Date of Birth"))
                    {
                        System.IO.File.AppendAllText(filename, dob);
                    }
                    else if (str.Equals("Nationality"))
                    {
                        System.IO.File.AppendAllText(filename, nationality);
                    }
                    else if (str.Equals("Sex"))
                    {
                        System.IO.File.AppendAllText(filename, sex);
                    }
                    else
                    {
                        System.IO.File.AppendAllText(filename, "NIL");
                    }
                }
            }
        }
        
        private string GetFName(int type)
        {
            if (type == 0)
                return excellocation;
            if (type == 1)
                return pdflocation;
            if (type == 2)
                return textloacation;
            if (type == 3)
                return xmllocation;
            return "";           
        }
        private void ExportToText(string[] fileds, string filename)
        {
            filename += "\\" + DateTime.Now.ToString("ddMMyyyy") + ".txt";

            if (!System.IO.File.Exists(filename))
            {
                using (System.IO.StreamWriter txtfile = new System.IO.StreamWriter(filename, true))
                {

                }
                System.IO.File.CreateText(filename).Close();
            }
            foreach (string str in fileds)
            {
                if (str.StartsWith("[") && str.EndsWith("]"))
                {
                    if (str.Equals("[TAB]"))
                        System.IO.File.AppendAllText(filename, "\t");
                    else if (str.Equals("[ENTER]"))
                        System.IO.File.AppendAllText(filename, Environment.NewLine);
                    else if (str.Equals("[TIME STAMP]"))
                    {
                        System.IO.File.AppendAllText(filename, DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                    }
                    else
                        System.IO.File.AppendAllText(filename, str.Replace("[", "").Replace("]", ""));
                }
                else if (str.Equals("Photo"))
                {

                    System.IO.File.AppendAllText(filename, photofilename);
                }
                else
                    System.IO.File.AppendAllText(filename, GetValueFromID(str));
            }
        }
        private void ExportToPDFPassport(string[] fileds, string filename)
        {
            filename = filename + "\\" + docnumber + ".pdf";
            iTextSharp.text.Document doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 7f, 5f, 5f, 0f);
            iTextSharp.text.pdf.PdfWriter writer =
            iTextSharp.text.pdf.PdfWriter.GetInstance(doc, new System.IO.FileStream(filename, System.IO.FileMode.Create));
            doc.Open();
            // iTextSharp.text.Font mainFont = iTextSharp.text.FontFactory.GetFont("Segoe UI", 22, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#999")));
            iTextSharp.text.Font infoFont1 = iTextSharp.text.FontFactory.GetFont("Kalinga", 10, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#666")));
            iTextSharp.text.Font expHeadFond = iTextSharp.text.FontFactory.GetFont("Calibri (Body)", 12, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#000")));
            iTextSharp.text.pdf.PdfContentByte contentByte = writer.DirectContent;

            iTextSharp.text.pdf.PdfPTable modelInfoTable = new iTextSharp.text.pdf.PdfPTable(2);
            //modelInfoTable.
            int addcell = 0;
            float widthtop = 1f;         

            foreach (string strCol in fileds)
            {
                if (strCol.StartsWith("[") && strCol.EndsWith("]"))
                {
                    if (strCol.Equals("[TIME STAMP]"))
                    {
                        if (addcell > 0)
                            widthtop = 0f;
                        modelInfoTable.TotalWidth = 100f;
                        modelInfoTable.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                        iTextSharp.text.pdf.PdfPCell modelInfoCell1 = new iTextSharp.text.pdf.PdfPCell()
                        {
                            BorderWidthBottom = 1f,
                            BorderWidthTop = widthtop,
                            BorderWidthLeft = 0f,
                            BorderWidthRight = 1f
                        };

                        iTextSharp.text.pdf.PdfPCell modelInfoCell0 = new iTextSharp.text.pdf.PdfPCell()
                        {
                            BorderWidthBottom = 1f,
                            BorderWidthTop = widthtop,
                            BorderWidthLeft = 1f,
                            BorderWidthRight = 1f
                        };

                        iTextSharp.text.Phrase mainPharse1 = new iTextSharp.text.Phrase();
                        iTextSharp.text.Chunk mChunk1 = new iTextSharp.text.Chunk("Date Time:", infoFont1);
                        mainPharse1.Add(mChunk1);
                        modelInfoCell0.AddElement(mainPharse1);
                        modelInfoCell0.Padding = 5;
                        modelInfoTable.AddCell(modelInfoCell0);

                        iTextSharp.text.Phrase mainPharse = new iTextSharp.text.Phrase();
                        iTextSharp.text.Chunk mChunk = new iTextSharp.text.Chunk(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), infoFont1);
                        mainPharse.Add(mChunk);
                        modelInfoCell1.AddElement(mainPharse);
                        modelInfoCell1.Padding = 5;
                        modelInfoTable.AddCell(modelInfoCell1);

                        addcell += 1;
                    }
                }
                else if (strCol.Equals("Photo"))
                {

                    if (photofilename != "")
                    {
                        if (addcell > 0)
                            widthtop = 0f;
                        modelInfoTable.TotalWidth = 100f;
                        modelInfoTable.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                        iTextSharp.text.pdf.PdfPCell modelInfoCell0 = new iTextSharp.text.pdf.PdfPCell()
                        {
                            BorderWidthBottom = 1f,
                            BorderWidthTop = widthtop,
                            BorderWidthLeft = 1f,
                            BorderWidthRight = 1f
                        };
                        iTextSharp.text.pdf.PdfPCell modelInfoCell1 = new iTextSharp.text.pdf.PdfPCell()
                        {
                            BorderWidthBottom = 1f,
                            BorderWidthTop = widthtop,
                            BorderWidthLeft = 0f,
                            BorderWidthRight = 1f
                        };

                        iTextSharp.text.Phrase mainPharse1 = new iTextSharp.text.Phrase();
                        iTextSharp.text.Chunk mChunk1 = new iTextSharp.text.Chunk("Photo Path :", infoFont1);
                        mainPharse1.Add(mChunk1);
                        modelInfoCell0.AddElement(mainPharse1);
                        modelInfoCell0.Padding = 5;
                        modelInfoTable.AddCell(modelInfoCell0);

                        iTextSharp.text.Phrase mainPharse = new iTextSharp.text.Phrase();
                        iTextSharp.text.Chunk mChunk = new iTextSharp.text.Chunk(photofilename, infoFont1);
                        mainPharse.Add(mChunk);
                        modelInfoCell1.AddElement(mainPharse);
                        modelInfoCell1.Padding = 5;
                        modelInfoTable.AddCell(modelInfoCell1);

                        iTextSharp.text.Phrase mainPharse2 = new iTextSharp.text.Phrase();

                        iTextSharp.text.Chunk mChunk2 = new iTextSharp.text.Chunk("Photo :", infoFont1);
                        mainPharse2.Add(mChunk2);
                        iTextSharp.text.pdf.PdfPCell modelInfoCell4 = new iTextSharp.text.pdf.PdfPCell()
                        {
                            BorderWidthBottom = 1f,
                            BorderWidthTop = widthtop,
                            BorderWidthLeft = 1f,
                            BorderWidthRight = 1f
                        };
                        modelInfoCell4.AddElement(mainPharse2);
                        modelInfoCell4.Padding = 5;
                        modelInfoTable.AddCell(modelInfoCell4);

                        iTextSharp.text.Image jpg = iTextSharp.text.Image.GetInstance(photofilename);
                      //  jpg.Width = 100;

                        jpg.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                        jpg.ScaleToFit(140f, 120f);
                        iTextSharp.text.pdf.PdfPCell imageCell = new iTextSharp.text.pdf.PdfPCell(jpg)
                        {
                            BorderWidthBottom = 1f,
                            BorderWidthTop = widthtop,
                            BorderWidthLeft = 0f,
                            BorderWidthRight = 1f                      
                          
                        };
                        imageCell.Colspan = 2; // either 1 if you need to insert one cell                  
                        imageCell.Padding = 5;                        
                        imageCell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                        modelInfoTable.AddCell(imageCell);

                        addcell += 1;
                    }
                }
                else if (strCol.Equals("IR Image"))
                {

                    if (photofilename != "")
                    {
                        if (addcell > 0)
                            widthtop = 0f;
                        modelInfoTable.TotalWidth = 100f;
                        modelInfoTable.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                        iTextSharp.text.pdf.PdfPCell modelInfoCell0 = new iTextSharp.text.pdf.PdfPCell()
                        {
                            BorderWidthBottom = 1f,
                            BorderWidthTop = widthtop,
                            BorderWidthLeft = 1f,
                            BorderWidthRight = 1f
                        };
                        iTextSharp.text.pdf.PdfPCell modelInfoCell1 = new iTextSharp.text.pdf.PdfPCell()
                        {
                            BorderWidthBottom = 1f,
                            BorderWidthTop = widthtop,
                            BorderWidthLeft = 0f,
                            BorderWidthRight = 1f
                        };

                        iTextSharp.text.Phrase mainPharse1 = new iTextSharp.text.Phrase();
                        iTextSharp.text.Chunk mChunk1 = new iTextSharp.text.Chunk("IR Image Path :", infoFont1);
                        mainPharse1.Add(mChunk1);
                        modelInfoCell0.AddElement(mainPharse1);
                        modelInfoCell0.Padding = 5;
                        modelInfoTable.AddCell(modelInfoCell0);

                        iTextSharp.text.Phrase mainPharse = new iTextSharp.text.Phrase();
                        iTextSharp.text.Chunk mChunk = new iTextSharp.text.Chunk(IRfilename, infoFont1);
                        mainPharse.Add(mChunk);
                        modelInfoCell1.AddElement(mainPharse);
                        modelInfoCell1.Padding = 5;
                        modelInfoTable.AddCell(modelInfoCell1);

                        iTextSharp.text.Phrase mainPharse2 = new iTextSharp.text.Phrase();

                        iTextSharp.text.Chunk mChunk2 = new iTextSharp.text.Chunk("IR Image :", infoFont1);
                        mainPharse2.Add(mChunk2);
                        iTextSharp.text.pdf.PdfPCell modelInfoCell4 = new iTextSharp.text.pdf.PdfPCell()
                        {
                            BorderWidthBottom = 1f,
                            BorderWidthTop = widthtop,
                            BorderWidthLeft = 1f,
                            BorderWidthRight = 1f
                        };
                        modelInfoCell4.AddElement(mainPharse2);
                        modelInfoCell4.Padding = 5;
                        modelInfoTable.AddCell(modelInfoCell4);

                        iTextSharp.text.Image jpg = iTextSharp.text.Image.GetInstance(IRfilename);
                        //  jpg.Width = 100;

                        jpg.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                        jpg.ScaleToFit(140f, 120f);
                        iTextSharp.text.pdf.PdfPCell imageCell = new iTextSharp.text.pdf.PdfPCell(jpg)
                        {
                            BorderWidthBottom = 1f,
                            BorderWidthTop = widthtop,
                            BorderWidthLeft = 0f,
                            BorderWidthRight = 1f

                        };
                        imageCell.Colspan = 2; // either 1 if you need to insert one cell                  
                        imageCell.Padding = 5;
                        imageCell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                        modelInfoTable.AddCell(imageCell);

                        addcell += 1;
                    }
                }
                else if (strCol.Equals("UV Image"))
                {

                    if (photofilename != "")
                    {
                        if (addcell > 0)
                            widthtop = 0f;
                        modelInfoTable.TotalWidth = 100f;
                        modelInfoTable.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                        iTextSharp.text.pdf.PdfPCell modelInfoCell0 = new iTextSharp.text.pdf.PdfPCell()
                        {
                            BorderWidthBottom = 1f,
                            BorderWidthTop = widthtop,
                            BorderWidthLeft = 1f,
                            BorderWidthRight = 1f
                        };
                        iTextSharp.text.pdf.PdfPCell modelInfoCell1 = new iTextSharp.text.pdf.PdfPCell()
                        {
                            BorderWidthBottom = 1f,
                            BorderWidthTop = widthtop,
                            BorderWidthLeft = 0f,
                            BorderWidthRight = 1f
                        };

                        iTextSharp.text.Phrase mainPharse1 = new iTextSharp.text.Phrase();
                        iTextSharp.text.Chunk mChunk1 = new iTextSharp.text.Chunk("UV Image Path :", infoFont1);
                        mainPharse1.Add(mChunk1);
                        modelInfoCell0.AddElement(mainPharse1);
                        modelInfoCell0.Padding = 5;
                        modelInfoTable.AddCell(modelInfoCell0);

                        iTextSharp.text.Phrase mainPharse = new iTextSharp.text.Phrase();
                        iTextSharp.text.Chunk mChunk = new iTextSharp.text.Chunk(UVfilename, infoFont1);
                        mainPharse.Add(mChunk);
                        modelInfoCell1.AddElement(mainPharse);
                        modelInfoCell1.Padding = 5;
                        modelInfoTable.AddCell(modelInfoCell1);

                        iTextSharp.text.Phrase mainPharse2 = new iTextSharp.text.Phrase();

                        iTextSharp.text.Chunk mChunk2 = new iTextSharp.text.Chunk("UV Image :", infoFont1);
                        mainPharse2.Add(mChunk2);
                        iTextSharp.text.pdf.PdfPCell modelInfoCell4 = new iTextSharp.text.pdf.PdfPCell()
                        {
                            BorderWidthBottom = 1f,
                            BorderWidthTop = widthtop,
                            BorderWidthLeft = 1f,
                            BorderWidthRight = 1f
                        };
                        modelInfoCell4.AddElement(mainPharse2);
                        modelInfoCell4.Padding = 5;
                        modelInfoTable.AddCell(modelInfoCell4);

                        iTextSharp.text.Image jpg = iTextSharp.text.Image.GetInstance(UVfilename);
                        //  jpg.Width = 100;

                        jpg.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                        jpg.ScaleToFit(140f, 120f);
                        iTextSharp.text.pdf.PdfPCell imageCell = new iTextSharp.text.pdf.PdfPCell(jpg)
                        {
                            BorderWidthBottom = 1f,
                            BorderWidthTop = widthtop,
                            BorderWidthLeft = 0f,
                            BorderWidthRight = 1f

                        };
                        imageCell.Colspan = 2; // either 1 if you need to insert one cell                  
                        imageCell.Padding = 5;
                        imageCell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                        modelInfoTable.AddCell(imageCell);

                        addcell += 1;
                    }
                }
                else if (strCol.Equals("Vis Image"))
                {

                    if (photofilename != "")
                    {
                        if (addcell > 0)
                            widthtop = 0f;
                        modelInfoTable.TotalWidth = 100f;
                        modelInfoTable.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                        iTextSharp.text.pdf.PdfPCell modelInfoCell0 = new iTextSharp.text.pdf.PdfPCell()
                        {
                            BorderWidthBottom = 1f,
                            BorderWidthTop = widthtop,
                            BorderWidthLeft = 1f,
                            BorderWidthRight = 1f
                        };
                        iTextSharp.text.pdf.PdfPCell modelInfoCell1 = new iTextSharp.text.pdf.PdfPCell()
                        {
                            BorderWidthBottom = 1f,
                            BorderWidthTop = widthtop,
                            BorderWidthLeft = 0f,
                            BorderWidthRight = 1f
                        };

                        iTextSharp.text.Phrase mainPharse1 = new iTextSharp.text.Phrase();
                        iTextSharp.text.Chunk mChunk1 = new iTextSharp.text.Chunk("Visible Image Path :", infoFont1);
                        mainPharse1.Add(mChunk1);
                        modelInfoCell0.AddElement(mainPharse1);
                        modelInfoCell0.Padding = 5;
                        modelInfoTable.AddCell(modelInfoCell0);

                        iTextSharp.text.Phrase mainPharse = new iTextSharp.text.Phrase();
                        iTextSharp.text.Chunk mChunk = new iTextSharp.text.Chunk(visfilename, infoFont1);
                        mainPharse.Add(mChunk);
                        modelInfoCell1.AddElement(mainPharse);
                        modelInfoCell1.Padding = 5;
                        modelInfoTable.AddCell(modelInfoCell1);

                        iTextSharp.text.Phrase mainPharse2 = new iTextSharp.text.Phrase();

                        iTextSharp.text.Chunk mChunk2 = new iTextSharp.text.Chunk("Visible Image :", infoFont1);
                        mainPharse2.Add(mChunk2);
                        iTextSharp.text.pdf.PdfPCell modelInfoCell4 = new iTextSharp.text.pdf.PdfPCell()
                        {
                            BorderWidthBottom = 1f,
                            BorderWidthTop = widthtop,
                            BorderWidthLeft = 1f,
                            BorderWidthRight = 1f
                        };
                        modelInfoCell4.AddElement(mainPharse2);
                        modelInfoCell4.Padding = 5;
                        modelInfoTable.AddCell(modelInfoCell4);

                        iTextSharp.text.Image jpg = iTextSharp.text.Image.GetInstance(visfilename);
                        //  jpg.Width = 100;

                        jpg.Alignment = iTextSharp.text.Element.ALIGN_LEFT;
                        jpg.ScaleToFit(140f, 120f);
                        iTextSharp.text.pdf.PdfPCell imageCell = new iTextSharp.text.pdf.PdfPCell(jpg)
                        {
                            BorderWidthBottom = 1f,
                            BorderWidthTop = widthtop,
                            BorderWidthLeft = 0f,
                            BorderWidthRight = 1f

                        };
                        imageCell.Colspan = 2; // either 1 if you need to insert one cell                  
                        imageCell.Padding = 5;
                        imageCell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                        modelInfoTable.AddCell(imageCell);

                        addcell += 1;
                    }
                }
                else
                {
                    if (addcell > 0)
                        widthtop = 0f;
                    modelInfoTable.TotalWidth = 100f;
                    modelInfoTable.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                    iTextSharp.text.pdf.PdfPCell modelInfoCell1 = new iTextSharp.text.pdf.PdfPCell()
                    {
                        BorderWidthBottom = 1f,
                        BorderWidthTop = widthtop,
                        BorderWidthLeft = 0f,
                        BorderWidthRight = 1f
                    };

                    iTextSharp.text.pdf.PdfPCell modelInfoCell0 = new iTextSharp.text.pdf.PdfPCell()
                    {
                        BorderWidthBottom = 1f,
                        BorderWidthTop = widthtop,
                        BorderWidthLeft = 1f,
                        BorderWidthRight = 1f
                    };

                    iTextSharp.text.Phrase mainPharse1 = new iTextSharp.text.Phrase();
                    iTextSharp.text.Chunk mChunk1 = new iTextSharp.text.Chunk(strCol, infoFont1);
                    mainPharse1.Add(mChunk1);
                    modelInfoCell0.AddElement(mainPharse1);
                    modelInfoCell0.Padding = 5;
                    modelInfoTable.AddCell(modelInfoCell0);

                    iTextSharp.text.Phrase mainPharse = new iTextSharp.text.Phrase();
                    if (strCol.Equals("First Name"))
                    {
                        iTextSharp.text.Chunk mChunk = new iTextSharp.text.Chunk(firstname, infoFont1);
                        mainPharse.Add(mChunk);
                    }
                    else if (strCol.Equals("ID Type"))
                    {
                        iTextSharp.text.Chunk mChunk = new iTextSharp.text.Chunk(idtype, infoFont1);
                        mainPharse.Add(mChunk);
                    }
                    else if (strCol.Equals("Full Name"))
                    {
                        iTextSharp.text.Chunk mChunk = new iTextSharp.text.Chunk(firstname+" "+lastname, infoFont1);
                        mainPharse.Add(mChunk);
                    }
                    else if (strCol.Equals("Last Name"))
                    {
                        iTextSharp.text.Chunk mChunk = new iTextSharp.text.Chunk(lastname, infoFont1);
                        mainPharse.Add(mChunk);
                    }
                    else if (strCol.Equals("Nationality"))
                    {
                        iTextSharp.text.Chunk mChunk = new iTextSharp.text.Chunk(nationality, infoFont1);
                        mainPharse.Add(mChunk);
                    }
                    else if (strCol.Equals("Passport Number") || strCol.Equals("ID Number"))
                    {
                        iTextSharp.text.Chunk mChunk = new iTextSharp.text.Chunk(docnumber, infoFont1);
                        mainPharse.Add(mChunk);
                    }
                    else if (strCol.Equals("Date of Birth"))
                    {
                        iTextSharp.text.Chunk mChunk = new iTextSharp.text.Chunk(dob, infoFont1);
                        mainPharse.Add(mChunk);
                    }
                    else if (strCol.Equals("Nationality"))
                    {
                        iTextSharp.text.Chunk mChunk = new iTextSharp.text.Chunk(nationality, infoFont1);
                        mainPharse.Add(mChunk);
                    }
                    else if (strCol.Equals("Sex"))
                    {
                        iTextSharp.text.Chunk mChunk = new iTextSharp.text.Chunk(sex, infoFont1);
                        mainPharse.Add(mChunk);
                    }
                    else
                    {
                        iTextSharp.text.Chunk mChunk = new iTextSharp.text.Chunk("NIL", infoFont1);
                        mainPharse.Add(mChunk);
                    }
                   
                    
                    modelInfoCell1.AddElement(mainPharse);
                    modelInfoCell1.Padding = 5;
                    modelInfoTable.AddCell(modelInfoCell1);

                    addcell += 1;
                }
            }
            doc.Add(modelInfoTable);
            doc.Close();

        }
        private void ExportToPDF(string[] fileds, string filename)
        {
            filename = filename + "\\" + GetValueFromID("ID Number") + ".pdf";
            iTextSharp.text.Document doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 7f, 5f, 5f, 0f);
            iTextSharp.text.pdf.PdfWriter writer =
            iTextSharp.text.pdf.PdfWriter.GetInstance(doc, new System.IO.FileStream(filename, System.IO.FileMode.Create));
            doc.Open();
           // iTextSharp.text.Font mainFont = iTextSharp.text.FontFactory.GetFont("Segoe UI", 22, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#999")));
            iTextSharp.text.Font infoFont1 = iTextSharp.text.FontFactory.GetFont("Kalinga", 10, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#666")));
            iTextSharp.text.Font expHeadFond = iTextSharp.text.FontFactory.GetFont("Calibri (Body)", 12, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#000")));
            iTextSharp.text.pdf.PdfContentByte contentByte = writer.DirectContent;

            iTextSharp.text.pdf.PdfPTable modelInfoTable = new iTextSharp.text.pdf.PdfPTable(2);
            //modelInfoTable.
            int addcell = 0;
            float widthtop = 1f;
            foreach (string strCol in fileds)
            {
                if (strCol.StartsWith("[") && strCol.EndsWith("]"))
                {
                    if (strCol.Equals("[TIME STAMP]"))
                    {
                        if (addcell > 0)
                            widthtop = 0f;
                        modelInfoTable.TotalWidth = 100f;
                        modelInfoTable.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                        iTextSharp.text.pdf.PdfPCell modelInfoCell1 = new iTextSharp.text.pdf.PdfPCell()
                        {
                            BorderWidthBottom = 1f,
                            BorderWidthTop = widthtop,
                            BorderWidthLeft = 0f,
                            BorderWidthRight = 1f
                        };

                        iTextSharp.text.pdf.PdfPCell modelInfoCell0 = new iTextSharp.text.pdf.PdfPCell()
                        {
                            BorderWidthBottom = 1f,
                            BorderWidthTop = widthtop,
                            BorderWidthLeft = 1f,
                            BorderWidthRight = 1f
                        };

                        iTextSharp.text.Phrase mainPharse1 = new iTextSharp.text.Phrase();
                        iTextSharp.text.Chunk mChunk1 = new iTextSharp.text.Chunk("Date Time:", infoFont1);
                        mainPharse1.Add(mChunk1);
                        modelInfoCell0.AddElement(mainPharse1);
                        modelInfoCell0.Padding = 5;
                        modelInfoTable.AddCell(modelInfoCell0);

                        iTextSharp.text.Phrase mainPharse = new iTextSharp.text.Phrase();
                        iTextSharp.text.Chunk mChunk = new iTextSharp.text.Chunk(DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), infoFont1);
                        mainPharse.Add(mChunk);
                        modelInfoCell1.AddElement(mainPharse);
                        modelInfoCell1.Padding = 5;
                        modelInfoTable.AddCell(modelInfoCell1);

                        addcell += 1;
                    }
                }
                else if (strCol.Equals("Photo"))
                {
                    
                    if (photofilename != "")
                    {
                        if (addcell > 0)
                            widthtop = 0f;
                        modelInfoTable.TotalWidth = 100f;
                        modelInfoTable.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                        iTextSharp.text.pdf.PdfPCell modelInfoCell0 = new iTextSharp.text.pdf.PdfPCell()
                        {
                            BorderWidthBottom = 1f,
                            BorderWidthTop = widthtop,
                            BorderWidthLeft = 1f,
                            BorderWidthRight = 1f
                        };
                        iTextSharp.text.pdf.PdfPCell modelInfoCell1 = new iTextSharp.text.pdf.PdfPCell()
                        {
                            BorderWidthBottom = 1f,
                            BorderWidthTop = widthtop,
                            BorderWidthLeft = 0f,
                            BorderWidthRight = 1f
                        };

                        iTextSharp.text.Phrase mainPharse1 = new iTextSharp.text.Phrase();
                        iTextSharp.text.Chunk mChunk1 = new iTextSharp.text.Chunk("Photo Path :", infoFont1);
                        mainPharse1.Add(mChunk1);
                        modelInfoCell0.AddElement(mainPharse1);
                        modelInfoCell0.Padding = 5;
                        modelInfoTable.AddCell(modelInfoCell0);

                        iTextSharp.text.Phrase mainPharse = new iTextSharp.text.Phrase();
                        iTextSharp.text.Chunk mChunk = new iTextSharp.text.Chunk(photofilename, infoFont1);
                        mainPharse.Add(mChunk);
                        modelInfoCell1.AddElement(mainPharse);
                        modelInfoCell1.Padding = 5;
                        modelInfoTable.AddCell(modelInfoCell1);

                        iTextSharp.text.Phrase mainPharse2 = new iTextSharp.text.Phrase();
                        
                         iTextSharp.text.Chunk mChunk2 = new iTextSharp.text.Chunk("Photo :", infoFont1);
                        mainPharse2.Add(mChunk2);
                        iTextSharp.text.pdf.PdfPCell modelInfoCell4 = new iTextSharp.text.pdf.PdfPCell()
                        {
                            BorderWidthBottom = 1f,
                            BorderWidthTop = widthtop,
                            BorderWidthLeft = 1f,
                            BorderWidthRight = 1f
                        };
                        modelInfoCell4.AddElement(mainPharse2);
                        modelInfoCell4.Padding = 5;
                        modelInfoTable.AddCell(modelInfoCell4);

                        iTextSharp.text.Image jpg = iTextSharp.text.Image.GetInstance(photofilename);
                        iTextSharp.text.pdf.PdfPCell imageCell = new iTextSharp.text.pdf.PdfPCell(jpg)
                        {
                            BorderWidthBottom = 1f,
                            BorderWidthTop = widthtop,
                            BorderWidthLeft =0f,
                            BorderWidthRight = 1f
                        };
                        imageCell.Colspan = 2; // either 1 if you need to insert one cell                  
                        imageCell.Padding = 5;
                        imageCell.HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER;
                        modelInfoTable.AddCell(imageCell);

                        addcell += 1;
                    }
                }
                else
                {
                    if (addcell > 0)
                        widthtop = 0f;
                    modelInfoTable.TotalWidth = 100f;
                    modelInfoTable.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
                    iTextSharp.text.pdf.PdfPCell modelInfoCell1 = new iTextSharp.text.pdf.PdfPCell()
                    {
                        BorderWidthBottom = 1f,
                        BorderWidthTop = widthtop,
                        BorderWidthLeft = 0f,
                        BorderWidthRight =1f
                    };

                    iTextSharp.text.pdf.PdfPCell modelInfoCell0 = new iTextSharp.text.pdf.PdfPCell()
                    {
                        BorderWidthBottom = 1f,
                        BorderWidthTop = widthtop,
                        BorderWidthLeft = 1f,
                        BorderWidthRight =1f
                    };

                    iTextSharp.text.Phrase mainPharse1 = new iTextSharp.text.Phrase();
                    iTextSharp.text.Chunk mChunk1 = new iTextSharp.text.Chunk(strCol, infoFont1);
                    mainPharse1.Add(mChunk1);
                    modelInfoCell0.AddElement(mainPharse1);
                    modelInfoCell0.Padding = 5;
                    modelInfoTable.AddCell(modelInfoCell0);

                    iTextSharp.text.Phrase mainPharse = new iTextSharp.text.Phrase();
                    iTextSharp.text.Chunk mChunk = new iTextSharp.text.Chunk(GetValueFromID(strCol), infoFont1);
                    mainPharse.Add(mChunk);
                    modelInfoCell1.AddElement(mainPharse);
                    modelInfoCell1.Padding = 5;
                    modelInfoTable.AddCell(modelInfoCell1);

                    addcell += 1;
                }
            }
            doc.Add(modelInfoTable);
            doc.Close(); 
           
        }
        private void ExportToExcelPassport(string[] fileds, string filename)
        {
            // logs.WriteLines("00");
            int i = 1;
            char ch = 'A';
            Microsoft.Office.Interop.Excel.Application application1 = new Microsoft.Office.Interop.Excel.Application();
            //    logs.WriteLines("01");
            Microsoft.Office.Interop.Excel.Application application = null;
            object misValue = System.Reflection.Missing.Value;
            Microsoft.Office.Interop.Excel.Workbook xlWorkBook = null;
            Microsoft.Office.Interop.Excel.Worksheet xlWorkSheet = null;
            Microsoft.Office.Interop.Excel.Workbook workbook = null;
            Microsoft.Office.Interop.Excel.Worksheet sheet = null;
            //   logs.WriteLines("02");
            try
            {
                //    logs.WriteLines("03");
                if (!System.IO.File.Exists(filename))
                {


                    // logs.WriteLines("04");

                    xlWorkBook = application1.Workbooks.Add(misValue);


                    xlWorkSheet = (Microsoft.Office.Interop.Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);

                    //logs.WriteLines("05");

                    foreach (string strName in fileds)
                    {
                        try
                        {
                            if (strName.StartsWith("[") && strName.EndsWith("]"))
                            {
                                if (strName.Equals("[TIME STAMP]"))
                                {
                                    xlWorkSheet.Cells[1, ch.ToString()] = "Time Stamp";
                                    //  ((Microsoft.Office.Interop.Excel.Range)xlWorkSheet.Columns[1]).AutoFit();
                                    i += 1;
                                    ch++;
                                }
                                //else if (str.Equals("[ENTER]"))
                                //    System.Windows.Forms.SendKeys.SendWait("\r");
                                //else
                                //    System.Windows.Forms.SendKeys.Send(str.Replace("[", "").Replace("]", ""));
                            }
                            //else if (strName.Equals("Photo"))
                            //{
                            //    xlWorkSheet.Cells[1, ch.ToString()] =photofilename;
                            //    ((Microsoft.Office.Interop.Excel.Range)xlWorkSheet.Columns[1]).AutoFit();
                            //    i += 1;
                            //    ch++;
                            //}
                            else
                            {
                                xlWorkSheet.Cells[1, ch.ToString()] = strName.Replace("(", "").Replace(")", "");
                                //  ((Microsoft.Office.Interop.Excel.Range)xlWorkSheet.Columns[1]).AutoFit();
                                i += 1;
                                ch++;
                            }
                        }
                        catch (Exception ex)
                        {
                        }
                    }
                    //    logs.WriteLines("06");
                    xlWorkBook.SaveAs(filename, Microsoft.Office.Interop.Excel.XlFileFormat.xlOpenXMLWorkbook, misValue,
                   misValue, misValue, misValue, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                    xlWorkBook.Close(true, misValue, misValue);
                    application1.Quit();

                    System.Runtime.InteropServices.Marshal.ReleaseComObject(xlWorkSheet);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(xlWorkBook);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(application1);
                }
                //  logs.WriteLines("07");
                object _missingValue = System.Reflection.Missing.Value;
                application = new Microsoft.Office.Interop.Excel.Application();
                workbook = application.Workbooks.Open(filename,
                                                              _missingValue,
                                                              false,
                                                              _missingValue,
                                                              _missingValue,
                                                              _missingValue,
                                                              true,
                                                              _missingValue,
                                                              _missingValue,
                                                              true,
                                                              _missingValue,
                                                              _missingValue,
                                                              _missingValue);
                //Microsoft.Office.Interop.Excel.XlPlatform.xlWindows, "", true, false, 0, true, false, false);
                sheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.Sheets[1];




                //    logs.WriteLines("08");

                i = 0;
                int row = sheet.UsedRange.Rows.Count + 1;
                ch = 'A';
                foreach (string str in fileds)
                {
                    // logs.WriteLines("09");
                    if (str.StartsWith("[") && str.EndsWith("]"))
                    {
                        if (str.Equals("[TIME STAMP]"))
                        {
                            sheet.Cells[row, ch.ToString()] = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                            //   ((Microsoft.Office.Interop.Excel.Range)sheet.Columns[i]).AutoFit();
                            i += 1;
                            ch++;
                        }
                        //if (str.Equals("[TAB]"))
                        //    System.Windows.Forms.SendKeys.SendWait("\t");
                        //else if (str.Equals("[ENTER]"))
                        //    System.Windows.Forms.SendKeys.SendWait("\r");
                        //else
                        //    System.Windows.Forms.SendKeys.Send(str.Replace("[", "").Replace("]", ""));
                    }
                    else if (str.Equals("Photo"))
                    {
                        if (photofilename == "")
                            sheet.Cells[row, ch.ToString()] = photofilename;
                        else
                            sheet.Cells[row, ch.ToString()] = photofilename;
                        // ((Microsoft.Office.Interop.Excel.Range)sheet.Columns[i]).AutoFit();
                        i += 1;
                        ch++;
                    }
                    else if (str.Equals("IR Image"))
                    {
                        if (IRfilename == "")
                            sheet.Cells[row, ch.ToString()] = IRfilename;
                        else
                            sheet.Cells[row, ch.ToString()] = IRfilename;
                        // ((Microsoft.Office.Interop.Excel.Range)sheet.Columns[i]).AutoFit();
                        i += 1;
                        ch++;
                    }
                    else if (str.Equals("UV Image"))
                    {
                        if (UVfilename == "")
                            sheet.Cells[row, ch.ToString()] = UVfilename;
                        else
                            sheet.Cells[row, ch.ToString()] = UVfilename;
                        // ((Microsoft.Office.Interop.Excel.Range)sheet.Columns[i]).AutoFit();
                        i += 1;
                        ch++;
                    }
                    else if (str.Equals("Vis Image"))
                    {
                        if (visfilename == "")
                            sheet.Cells[row, ch.ToString()] = visfilename;
                        else
                            sheet.Cells[row, ch.ToString()] = visfilename;
                        // ((Microsoft.Office.Interop.Excel.Range)sheet.Columns[i]).AutoFit();
                        i += 1;
                        ch++;
                    }
                    else
                    {
                        if (str.Equals("First Name"))
                        {
                            sheet.Cells[row, ch.ToString()] =firstname;                           
                        }
                        else if (str.Equals("ID Type"))
                        {
                            sheet.Cells[row, ch.ToString()] = idtype;
                        }
                        else  if (str.Equals("Full Name"))
                        {
                            sheet.Cells[row, ch.ToString()] = firstname + " " + lastname;                            
                        }
                        else if (str.Equals("Last Name"))
                        {
                            sheet.Cells[row, ch.ToString()] = lastname;                            
                        }
                        else if (str.Equals("Nationality"))
                        {
                            sheet.Cells[row, ch.ToString()] = nationality;                            
                        }
                        else if (str.Equals("Passport Number") || str.Equals("ID Number"))
                        {
                            sheet.Cells[row, ch.ToString()] = docnumber;                              
                        }
                        else if (str.Equals("Date of Birth"))
                        {
                            sheet.Cells[row, ch.ToString()] = dob;                             
                        }
                        else if (str.Equals("Nationality"))
                        {
                            sheet.Cells[row, ch.ToString()] = nationality;
                        }
                        else if (str.Equals("Sex"))
                        {
                            sheet.Cells[row, ch.ToString()] = sex;
                        }
                        else
                        {
                            sheet.Cells[row, ch.ToString()] = "NIL";
                        }

                       // sheet.Cells[row, ch.ToString()] = GetValueFromID(str);
                        //   ((Microsoft.Office.Interop.Excel.Range)sheet.Columns[i]).AutoFit();
                        i += 1;
                        ch++;
                    }


                }
            }
            catch (Exception ex) { logs.WriteLines(ex.Message); }
            //      logs.WriteLines("10");
            workbook.Save();
            //    logs.WriteLines("001");
            workbook.Close();
            //   logs.WriteLines("002");
            application.Quit();
            // logs.WriteLines("003");

            System.Runtime.InteropServices.Marshal.ReleaseComObject(sheet);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(application);

            //  logs.WriteLines("004");
        }
        private void ExportToExcel(string[] fileds, string filename)
        {
           // logs.WriteLines("00");
            int i = 1;
            char ch = 'A';
            Microsoft.Office.Interop.Excel.Application application1 = new Microsoft.Office.Interop.Excel.Application();
         //  logs.WriteLines("01");
            Microsoft.Office.Interop.Excel.Application application = null;
            object misValue = System.Reflection.Missing.Value;
            Microsoft.Office.Interop.Excel.Workbook xlWorkBook = null;
            Microsoft.Office.Interop.Excel.Worksheet xlWorkSheet = null;
            Microsoft.Office.Interop.Excel.Workbook workbook = null;
            Microsoft.Office.Interop.Excel.Worksheet sheet = null;
           // logs.WriteLines("02");
            try
            {
         //    logs.WriteLines(filename);
                if (!System.IO.File.Exists(filename))
                {


                   // logs.WriteLines("04");

                    xlWorkBook = application1.Workbooks.Add(misValue);


                    xlWorkSheet = (Microsoft.Office.Interop.Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);

                    //logs.WriteLines("05");

                    foreach (string strName in fileds)
                    {
                        try
                        {
                            if (strName.StartsWith("[") && strName.EndsWith("]"))
                            {
                                if (strName.Equals("[TIME STAMP]"))
                                {
                                    xlWorkSheet.Cells[1, ch.ToString()] = "Time Stamp";
                                    //  ((Microsoft.Office.Interop.Excel.Range)xlWorkSheet.Columns[1]).AutoFit();
                                    i += 1;
                                    ch++;
                                }
                                //else if (str.Equals("[ENTER]"))
                                //    System.Windows.Forms.SendKeys.SendWait("\r");
                                //else
                                //    System.Windows.Forms.SendKeys.Send(str.Replace("[", "").Replace("]", ""));
                            }
                            //else if (strName.Equals("Photo"))
                            //{
                            //    xlWorkSheet.Cells[1, ch.ToString()] =photofilename;
                            //    ((Microsoft.Office.Interop.Excel.Range)xlWorkSheet.Columns[1]).AutoFit();
                            //    i += 1;
                            //    ch++;
                            //}
                            else
                            {
                                xlWorkSheet.Cells[1, ch.ToString()] = strName.Replace("(", "").Replace(")", "");
                                //  ((Microsoft.Office.Interop.Excel.Range)xlWorkSheet.Columns[1]).AutoFit();
                                i += 1;
                                ch++;
                            }
                        }
                        catch (Exception ex)
                        {
                            logs.WriteLines(ex.Message);
                        }
                    }
                //    logs.WriteLines("06");
                    xlWorkBook.SaveAs(filename, Microsoft.Office.Interop.Excel.XlFileFormat.xlOpenXMLWorkbook, misValue,
                   misValue, misValue, misValue, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
                    xlWorkBook.Close(true, misValue, misValue);
                    application1.Quit();

                    System.Runtime.InteropServices.Marshal.ReleaseComObject(xlWorkSheet);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(xlWorkBook);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(application1);
                }
              //  logs.WriteLines("07");
                object _missingValue = System.Reflection.Missing.Value;
                application = new Microsoft.Office.Interop.Excel.Application();
                workbook = application.Workbooks.Open(filename,
                                                              _missingValue,
                                                              false,
                                                              _missingValue,
                                                              _missingValue,
                                                              _missingValue,
                                                              true,
                                                              _missingValue,
                                                              _missingValue,
                                                              true,
                                                              _missingValue,
                                                              _missingValue,
                                                              _missingValue);
                //Microsoft.Office.Interop.Excel.XlPlatform.xlWindows, "", true, false, 0, true, false, false);
                sheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.Sheets[1];




              logs.WriteLines("08");

                i = 0;
                int row = sheet.UsedRange.Rows.Count + 1;
                ch = 'A';
                foreach (string str in fileds)
                {
                    logs.WriteLines("09");
                    if (str.StartsWith("[") && str.EndsWith("]"))
                    {
                        if (str.Equals("[TIME STAMP]"))
                        {
                            sheet.Cells[row, ch.ToString()] = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                            //   ((Microsoft.Office.Interop.Excel.Range)sheet.Columns[i]).AutoFit();
                            i += 1;
                            ch++;
                        }
                        //if (str.Equals("[TAB]"))
                        //    System.Windows.Forms.SendKeys.SendWait("\t");
                        //else if (str.Equals("[ENTER]"))
                        //    System.Windows.Forms.SendKeys.SendWait("\r");
                        //else
                        //    System.Windows.Forms.SendKeys.Send(str.Replace("[", "").Replace("]", ""));
                    }
                    else if (str.Equals("Photo"))
                    {
                        if (photofilename == "")
                            sheet.Cells[row, ch.ToString()] = SavePhoto(publicData);
                        else
                            sheet.Cells[row, ch.ToString()] = photofilename;
                        // ((Microsoft.Office.Interop.Excel.Range)sheet.Columns[i]).AutoFit();
                        i += 1;
                        ch++;
                    }
                    else
                    {
                        sheet.Cells[row, ch.ToString()] = GetValueFromID(str);
                        //   ((Microsoft.Office.Interop.Excel.Range)sheet.Columns[i]).AutoFit();
                        i += 1;
                        ch++;
                    }


                }
            }
            catch (Exception ex) { logs.WriteLines(ex.Message); }
          // logs.WriteLines("10");
            workbook.Save();
        //  logs.WriteLines("0000000000000001");
            workbook.Close();
        //   logs.WriteLines("----------------002");
            application.Quit();
         //  logs.WriteLines("---------------------003");

            System.Runtime.InteropServices.Marshal.ReleaseComObject(sheet);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
            System.Runtime.InteropServices.Marshal.ReleaseComObject(application);

          //  logs.WriteLines("004");
        }
        private string SavePhoto()
        {

            if (photoImage != null)
            {

                using (DataTable dt = ConnectionHelper.ExecuteDataTable("SELECT PhotoLocation FROM Settings"))
                {
                    if (dt.Rows.Count > 0)
                    {
                        if (!dt.Rows[0][0].ToString().Equals(""))
                        {
                            if (System.IO.Directory.Exists(dt.Rows[0][0].ToString()))
                            {
                                string photofilename = "";
                                if (docnumber != "")
                                    photofilename += docnumber + "_";
                                if (firstname != "")
                                    photofilename += firstname + "_";
                                if (lastname != "")
                                    photofilename += lastname;
                                photofilename = dt.Rows[0][0].ToString() + "\\" +
                                  photofilename + ".jpg";

                                if (System.IO.File.Exists(photofilename))
                                    return photofilename;
                                photoImage.Save(photofilename);
                                return photofilename;
                                //  System.Windows.Forms.SendKeys.SendWait(photofilename);
                            }
                        }
                    }
                }


            }
            
            return "";
        }
        private string SaveVisImage()
        {

            if (visimage != null)
            {

                using (DataTable dt = ConnectionHelper.ExecuteDataTable("SELECT VisImageLocation FROM Settings"))
                {
                    if (dt.Rows.Count > 0)
                    {
                        if (!dt.Rows[0][0].ToString().Equals(""))
                        {
                            if (System.IO.Directory.Exists(dt.Rows[0][0].ToString()))
                            {
                                string visimglocation = "";
                                if (docnumber != "")
                                    visimglocation += docnumber + "_";
                                if (firstname != "")
                                    visimglocation += firstname + "_";
                                if (lastname != "")
                                    visimglocation += lastname;
                                visimglocation = dt.Rows[0][0].ToString() + "\\" +
                                  visimglocation + ".jpg";

                                //if (System.IO.File.Exists(visimglocation))
                                //    return visimglocation;
                                visimage.Save(visimglocation);
                                return visimglocation;
                                //  System.Windows.Forms.SendKeys.SendWait(photofilename);
                            }
                        }
                    }
                }


            }

            return "";
        }
        private string SaveIRImage()
        {

            if (irImage != null)
            {

                using (DataTable dt = ConnectionHelper.ExecuteDataTable("SELECT IRImageLocation FROM Settings"))
                {
                    if (dt.Rows.Count > 0)
                    {
                        if (!dt.Rows[0][0].ToString().Equals(""))
                        {
                            if (System.IO.Directory.Exists(dt.Rows[0][0].ToString()))
                            {
                                string irimglocation = "";
                                if (docnumber != "")
                                    irimglocation += docnumber + "_";
                                if (firstname != "")
                                    irimglocation += firstname + "_";
                                if (lastname != "")
                                    irimglocation += lastname;
                                irimglocation = dt.Rows[0][0].ToString() + "\\IR" +
                                  irimglocation + ".jpg";

                                //if (System.IO.File.Exists(irimglocation))
                                //    return irimglocation;
                                irImage.Save(irimglocation);
                                return irimglocation;
                                //  System.Windows.Forms.SendKeys.SendWait(photofilename);
                            }
                        }
                    }
                }


            }

            return "";
        }
        private string SaveUVImage()
        {

            if (uVimage != null)
            {

                using (DataTable dt = ConnectionHelper.ExecuteDataTable("SELECT UVImageLocation FROM Settings"))
                {
                    if (dt.Rows.Count > 0)
                    {
                        if (!dt.Rows[0][0].ToString().Equals(""))
                        {
                            if (System.IO.Directory.Exists(dt.Rows[0][0].ToString()))
                            {
                                string uvimglocation = "";
                                if (docnumber != "")
                                    uvimglocation += docnumber + "_";
                                if (firstname != "")
                                    uvimglocation += firstname + "_";
                                if (lastname != "")
                                    uvimglocation += lastname;
                                uvimglocation = dt.Rows[0][0].ToString() + "\\UV" +
                                  uvimglocation + ".jpg";

                                //if (System.IO.File.Exists(uvimglocation))
                                //    return uvimglocation;
                                uVimage.Save(uvimglocation.Replace(" ","_"));
                                return uvimglocation;
                                //  System.Windows.Forms.SendKeys.SendWait(photofilename);
                            }
                        }
                    }
                }
            }
            return "";
        }
        private static string SavePhoto(CardPublicData publicData)
        {
            byte[] photoBytes = null;
            if (null != publicData.CardHolderPhoto)
            {
                 photoBytes = publicData.CardHolderPhoto.ToArray();              
            }
            if (photoBytes != null)
            {
                System.IO.MemoryStream ms = new System.IO.MemoryStream(photoBytes);
                using (DataTable dt = ConnectionHelper.ExecuteDataTable("SELECT PhotoLocation FROM Settings"))
                {
                    if (dt.Rows.Count > 0)
                    {
                        if (!dt.Rows[0][0].ToString().Equals(""))
                        {
                            if (System.IO.Directory.Exists(dt.Rows[0][0].ToString()))
                            {
                                string photofilename = dt.Rows[0][0].ToString() + "\\" +
                                   PublicDataUtils.RemoveCommas(publicData.NonModifiablePublicData.FullNameEnglish).Replace(" ", "_") + "_" + PublicDataUtils.RemoveCommas(publicData.IdNumber) + ".jpg";

                                //if (System.IO.File.Exists(photofilename))
                                //    return photofilename;
                                Image.FromStream(ms).Save(photofilename);
                                return photofilename;
                              //  System.Windows.Forms.SendKeys.SendWait(photofilename);
                            }
                        }
                    }
                }
                
                
            }
            return "";
        }

        private void SetReader()
        {
            //string rdName = GetReaderName();
            //if (!rdName.Equals(""))
            //{
            //    if (readernane != rdName)
            //    {
            //        readernane = rdName;
            //        reader = readerMgr.SelectReaderByName(readernane);
            //    }
            //}
        }
        private static string GetReaderName()
        {
            using (DataTable dt = ConnectionHelper.ExecuteDataTable("SELECT ReaderName FROM Settings"))
            {
                if (dt.Rows.Count > 0)
                {
                    return dt.Rows[0][0].ToString();
                }
                else
                    return "";

            }
        }
        string idnumber = "";
        private string GetValueFromID(string strName)
            {
            try
            {
                if (publicData is null) { return ""; }

                if (strName.Equals("ID Number"))
                {
                    return publicData.IdNumber;
                }
                else if (strName.Equals("Card Number"))
                {
                    return publicData.CardNumber;
                }
                else if (strName.Equals("PHOTO"))
                {
                    return photofilename;
                }
                else if (strName.Equals("ID Type"))
                {
                    return publicData.NonModifiablePublicData.IdType;
                }
                else if (strName.Equals("Issue Date"))
                {
                    return publicData.NonModifiablePublicData.IssueDate; 
                }
                else if (strName.Equals("Expiry Date"))
                {
                    return publicData.NonModifiablePublicData.ExpiryDate;
                }
                else if (strName.Equals("Title Arabic"))
                {
                    return publicData.NonModifiablePublicData.TitleArabic;
                }
                else if (strName.Equals("Full Name Arabic") || strName.Equals("Arabic Full Name"))
                {
                    return PublicDataUtils.RemoveCommas(publicData.NonModifiablePublicData.FullNameArabic);
                }
                else if (strName.Equals("Title English"))
                {
                    return publicData.NonModifiablePublicData.TitleEnglish;
                }
                else if (strName.Equals("Full Name English") || strName.Equals("Full Name"))
                {
                    return PublicDataUtils.RemoveCommas(publicData.NonModifiablePublicData.FullNameEnglish);
                }
                else if (strName.Equals("Gender") || strName.Equals("Sex"))
                {
                    return publicData.NonModifiablePublicData.Gender;
                }
                else if (strName.Equals("Nationality Arabic"))
                {
                    return publicData.NonModifiablePublicData.NationalityArabic;
                }
                else if (strName.Equals("Nationality English") || strName.Equals("Nationality"))
                {
                    return publicData.NonModifiablePublicData.NationalityEnglish;
                }
                else if (strName.Equals("Nationality Code"))
                {
                    return publicData.NonModifiablePublicData.NationalityCode;
                }
                else if (strName.Equals("Date Of Birth"))
                {
                    return publicData.NonModifiablePublicData.DateOfBirth;
                }
                else if (strName.Equals("Place Of Birth Arabic"))
                {
                    return publicData.NonModifiablePublicData.PlaceOfBirthArabic;
                }
                else if (strName.Equals("Place Of Birth English"))
                {
                    return publicData.NonModifiablePublicData.PlaceOfBirthEnglish;
                }
                else if (strName.Equals("Occupation Code"))
                {
                    return publicData.ModifiablePublicData.OccupationCode.ToString();
                }
                else if (strName.Equals("Occupation Arabic"))
                {
                    return publicData.ModifiablePublicData.OccupationArabic;
                }
                else if (strName.Equals("Occupation English"))
                {
                    return publicData.ModifiablePublicData.OccupationEnglish;
                }
                else if (strName.Equals("Family Id"))
                {
                    return publicData.ModifiablePublicData.FamilyId;
                }
                else if (strName.Equals("Occupation Type Arabic"))
                {
                    return publicData.ModifiablePublicData.OccupationTypeArabic;
                }
                else if (strName.Equals("Occupation Type English"))
                {
                    return publicData.ModifiablePublicData.OccupationTypeEnglish;
                }
                else if (strName.Equals("Occupation Field Code"))
                {
                    return publicData.ModifiablePublicData.OccupationFieldCode;
                }
                else if (strName.Equals("Company Name Arabic"))
                {
                    return publicData.ModifiablePublicData.CompanyNameArabic;
                }
                else if (strName.Equals("Company Name English"))
                {
                    return publicData.ModifiablePublicData.CompanyNameEnglish;
                }
                else if (strName.Equals("Marital Status"))
                {
                    return publicData.ModifiablePublicData.MaritalStatusCode;
                }
                else if (strName.Equals("Husband Id Number"))
                {
                    return publicData.ModifiablePublicData.HusbandIdNumber;
                }
                else if (strName.Equals("Sponsor Type Code"))
                {
                    return publicData.ModifiablePublicData.SponsorTypeCode;
                }
                else if (strName.Equals("Sponser Unified Number"))
                {
                    return publicData.ModifiablePublicData.SponsorUnifiedNumber;
                }
                else if (strName.Equals("Sponsor Name"))
                {
                    return publicData.ModifiablePublicData.SponsorName;
                }
                else if (strName.Equals("Residency Type Code"))
                {
                    return publicData.ModifiablePublicData.ResidencyTypeCode;
                }
                else if (strName.Equals("Residency Number"))
                {
                    return publicData.ModifiablePublicData.ResidencyNumber;
                }
                else if (strName.Equals("Residency Expiry Date"))
                {
                    return publicData.ModifiablePublicData.ResidencyExpiryDate;
                }
                else if (strName.Equals("Passport Number"))
                {
                    return publicData.ModifiablePublicData.PassportNumber;
                }
                else if (strName.Equals("Passport Type Code"))
                {
                    return publicData.ModifiablePublicData.PassportTypeCode;
                }
                else if (strName.Equals("Passport Country Code"))
                {
                    return publicData.ModifiablePublicData.PassportCountryCode;
                }
                else if (strName.Equals("Passport Country Arabic"))
                {
                    return publicData.ModifiablePublicData.PassportCountryArabic;
                }
                else if (strName.Equals("Passport Country English"))
                {
                    return publicData.ModifiablePublicData.PassportCountryEnglish;
                }
                else if (strName.Equals("Passport Issue Date"))
                {
                    return publicData.ModifiablePublicData.PassportIssueDate;
                }
                else if (strName.Equals("Passport Expiry Date"))
                {
                    return publicData.ModifiablePublicData.PassportExpiryDate;
                }
                else if (strName.Equals("Qualification Level Code"))
                {
                    return publicData.ModifiablePublicData.QualificationLevelCode;
                }
                else if (strName.Equals("Degree Description Arabic"))
                {
                    return publicData.ModifiablePublicData.DegreeDescriptionArabic;
                }
                else if (strName.Equals("Degree Description English"))
                {
                    return publicData.ModifiablePublicData.DegreeDescriptionEnglish;
                }
                else if (strName.Equals("Field Of Study Code"))
                {
                    return publicData.ModifiablePublicData.FieldOfStudyCode;
                }
                else if (strName.Equals("Field Of Study Arabic"))
                {
                    return publicData.ModifiablePublicData.FieldOfStudyArabic;
                }
                else if (strName.Equals("Field Of Study English"))
                {
                    return publicData.ModifiablePublicData.FieldOfStudyEnglish;
                }
                else if (strName.Equals("Place Of Study Arabic"))
                {
                    return publicData.ModifiablePublicData.PlaceOfStudyArabic;
                }
                else if (strName.Equals("Place Of Study English"))
                {
                    return publicData.ModifiablePublicData.PlaceOfStudyEnglish;
                }
                else if (strName.Equals("Date Of Graduation"))
                {
                    return publicData.ModifiablePublicData.DateOfGraduation;
                }
                else if (strName.Equals("Mother Full Name Arabic"))
                {
                    return publicData.ModifiablePublicData.MotherFullNameArabic;
                }
                else if (strName.Equals("MotherFullNameEnglish"))
                {
                    return publicData.ModifiablePublicData.QualificationLevelArabic;
                }
                else if (strName.Equals("Home Address Type"))
                {
                    return publicData.HomeAddress.AddressTypeCode;
                }
                else if (strName.Equals("Home Location Code"))
                {
                    return publicData.HomeAddress.LocationCode;
                }
                else if (strName.Equals("Home Emirate Code"))
                {
                    return publicData.HomeAddress.EmirateCode;
                }
                else if (strName.Equals("Home Emirate Arabic"))
                {
                    return publicData.HomeAddress.EmirateArabic;
                }
                else if (strName.Equals("Home Emirate English"))
                {
                    return publicData.HomeAddress.EmirateEnglish;
                }
                else if (strName.Equals("Home City Code"))
                {
                    return publicData.HomeAddress.CityCode;
                }
                else if (strName.Equals("Home City Arabic"))
                {
                    return publicData.HomeAddress.CityArabic;
                }
                else if (strName.Equals("Home City English"))
                {
                    return publicData.HomeAddress.CityEnglish;
                }
                else if (strName.Equals("Home Street Arabic"))
                {
                    return publicData.HomeAddress.StreetArabic;
                }
                else if (strName.Equals("Home Street English"))
                {
                    return publicData.HomeAddress.StreetEnglish;
                }
                else if (strName.Equals("Home Po Box"))
                {
                    return publicData.HomeAddress.PoBox;
                }
                else if (strName.Equals("Home Area Code"))
                {
                    return publicData.HomeAddress.AreaCode;
                }
                else if (strName.Equals("Home Area Arabic"))
                {
                    return publicData.HomeAddress.AreaArabic;
                }
                else if (strName.Equals("Home Area English"))
                {
                    return publicData.HomeAddress.AreaEnglish;
                }
                else if (strName.Equals("Home Building Name Arabic"))
                {
                    return publicData.HomeAddress.BuildingNameArabic;
                }
                else if (strName.Equals("Home Building Name English"))
                {
                    return publicData.HomeAddress.BuildingNameEnglish;
                }
                else if (strName.Equals("Home Land Phone Number"))
                {
                    return publicData.HomeAddress.LandPhoneNumber;
                }
                else if (strName.Equals("Home Mobile Phone Number") || strName.Equals("Mobile"))
                {
                    return publicData.HomeAddress.MobilePhoneNumber;
                }
                else if (strName.Equals("Home Email"))
                {
                    return publicData.HomeAddress.Email;
                }
                else if (strName.Equals("Home Flat Number"))
                {
                    return publicData.HomeAddress.FlatNumber;
                }
                else if (strName.Equals("Work Address Type Code"))
                {
                    return publicData.WorkAddress.AddressTypeCode;
                }
                else if (strName.Equals("Work Location Code"))
                {
                    return publicData.WorkAddress.LocationCode;
                }
                else if (strName.Equals("Work Emirate Code"))
                {
                    return publicData.WorkAddress.EmirateCode;
                }
                else if (strName.Equals("Work Emirate Arabic"))
                {
                    return publicData.WorkAddress.EmirateArabic;
                }
                else if (strName.Equals("Work Emirate English"))
                {
                    return publicData.WorkAddress.EmirateEnglish;
                }
                else if (strName.Equals("Work City Code"))
                {
                    return publicData.WorkAddress.CityCode;
                }
                else if (strName.Equals("Work City Arabic"))
                {
                    return publicData.WorkAddress.CityArabic;
                }
                else if (strName.Equals("Work City English"))
                {
                    return publicData.WorkAddress.CityEnglish;
                }
                else if (strName.Equals("Work Street Arabic"))
                {
                    return publicData.WorkAddress.StreetArabic;
                }
                else if (strName.Equals("Work Street English"))
                {
                    return publicData.WorkAddress.StreetEnglish;
                }
                else if (strName.Equals("Work PoBox"))
                {
                    return publicData.WorkAddress.PoBox;
                }
                else if (strName.Equals("Work Area Code"))
                {
                    return publicData.WorkAddress.AreaCode;
                }
                else if (strName.Equals("Work Area Arabic"))
                {
                    return publicData.WorkAddress.AreaArabic;
                }
                else if (strName.Equals("Work Area English"))
                {
                    return publicData.WorkAddress.AreaEnglish;
                }
                else if (strName.Equals("Work Building Name Arabic"))
                {
                    return publicData.WorkAddress.BuildingNameArabic;
                }
                else if (strName.Equals("Work Building Name English"))
                {
                    return publicData.WorkAddress.BuildingNameEnglish;
                }
                else if (strName.Equals("Work Land Phone Number"))
                {
                    return publicData.WorkAddress.LandPhoneNumber;
                }
                else if (strName.Equals("Work Mobile Phone Number"))
                {
                    return publicData.WorkAddress.MobilePhoneNumber;
                }
                else if (strName.Equals("Work Email"))
                {
                    return publicData.WorkAddress.Email;
                }
                else if (strName.Equals("Work Company Name Arabic"))
                {
                    return publicData.WorkAddress.CompanyNameArabic;
                }
                else if (strName.Equals("Work Company Name English"))
                {
                    return publicData.WorkAddress.CompanyNameEnglish;
                }
              

            }
            catch (Exception ex) { logs.WriteLines(ex.Message); }

            
                return "";
        }

        private string[] GetFileds(int type)
        {
            using (DataTable dt = ConnectionHelper.ExecuteDataTable("SELECT Fields, FieldsXML, FieldsTXT, FieldsPDF, FieldsExcel FROM Settings"))
            {
                if (type == 1)
                {
                    if (dt.Rows[0]["FieldsExcel"].ToString().Equals(""))
                    {
                        return null;
                    }
                    string[] str = new string[1] { ",_,$$###.^^^^@" };
                    return dt.Rows[0]["FieldsExcel"].ToString().Split(str, StringSplitOptions.None);
                }
                else if (type == 2)
                {
                    if (dt.Rows[0]["FieldsPDF"].ToString().Equals(""))
                    {
                        return null;
                    }
                    string[] str = new string[1] { ",_,$$###.^^^^@" };
                    return dt.Rows[0]["FieldsPDF"].ToString().Split(str, StringSplitOptions.None);
                }
                else if (type == 3)
                {
                    if (dt.Rows[0]["FieldsTXT"].ToString().Equals(""))
                    {
                        return null;
                    }
                    string[] str = new string[1] { ",_,$$###.^^^^@" };
                    return dt.Rows[0]["FieldsTXT"].ToString().Split(str, StringSplitOptions.None);
                }
                else if (type == 4)
                {
                    if (dt.Rows[0]["FieldsXML"].ToString().Equals(""))
                    {
                        return null;
                    }
                    string[] str = new string[1] { ",_,$$###.^^^^@" };
                    return dt.Rows[0]["FieldsXML"].ToString().Split(str, StringSplitOptions.None);
                }
                else
                {
                    if (dt.Rows[0]["Fields"].ToString().Equals(""))
                    {
                        return null;
                    }
                    string[] str = new string[1] { ",_,$$###.^^^^@" };
                    return dt.Rows[0]["Fields"].ToString().Split(str, StringSplitOptions.None);
                }
            }
        }

        
        private bool _isrunning=true;

        public bool isrunning
        {
            get { return _isrunning; }
            set
            {
                _isrunning = value;
            }
        }
        //private bool RetryConnection(PCSCReader reader)
        //{
        //    try
        //    {
        //        reader.Connect(readerMgr.Context);
        //        reader.ExtractATR();

        //        return reader.IsConnected();

        //    }
        //    catch (MiddlewareException ex)
        //    {
        //        logs.WriteLines(ex.Message);
        //        //ex.printStackTrace();
        //    }
        //    return false;
        //}

        private void button3_Click(object sender, EventArgs e)
        {
            PhotoLocation Obj = new PhotoLocation();
            Obj.ShowDialog();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkAutoFill.Checked)
            //{
            //    groupBox1.Enabled = true;
            //   // autofill = true;
            //}
            //else
            //{
            //    groupBox1.Enabled = false;
            //}
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            //if (ChkExportPdf.Checked)
            //{
            //   // groupBox4.Enabled = true;
            //}
            //else
            //{
            //   // groupBox4.Enabled = false;
            //}
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkExportExcel.Checked)
            //{
            //    groupBox3.Enabled = true;
            //}
            //else
            //{
            //    groupBox3.Enabled = false;
            //}
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkExportTxt.Checked)
            //{
            //  //  groupBox5.Enabled = true;
            //}
            //else
            //{
            //    //groupBox5.Enabled = false;
            //}
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkExportXml.Checked)
            //{
            //    //groupBox6.Enabled = true;
            //}
            //else
            //{
            //  //  groupBox6.Enabled = false;
            //}
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkOdbc.Checked)
            //{
            //    groupBox7.Enabled = true;
            //}
            //else
            //{
            //    groupBox7.Enabled = false;
            //}
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 Obj = new Form1();
            Obj.ShowDialog();

            using (DataTable dtSettings = ConnectionHelper.ExecuteDataTable("SELECT * FROM Settings"))
            {
                //if (dtSettings.Rows.Count > 0)
                //{
                //    if (dtSettings.Rows[0]["AutoFill"].ToString() == "1")
                //    {
                //        chkAutoFill.Checked = true;
                //    }
                //}
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            AutoRead();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            System.Data.SQLite.SQLiteCommand cmd=new System.Data.SQLite.SQLiteCommand();
            cmd.CommandText = "UPDATE Settings SET TextFileLocation=@TextFileLocation, XmlLocation=@XmlLocation, PdfLocation=@PdfLocation, ExcelLocation=@ExcelLocation, ExportToTxt=@ExportToTxt, ExportToXml=@ExportToXml, ExportToExcel=@ExportToExcel, ExportToPdf=@ExportToPdf, AutoFill=@AutoFill, ODBC=@ODBC";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.Add("@TextFileLocation", DbType.String).Value = "";
            cmd.Parameters.Add("@XmlLocation", DbType.String).Value = "";
            cmd.Parameters.Add("@PdfLocation", DbType.String).Value = "";
            cmd.Parameters.Add("@ExcelLocation", DbType.String).Value = "";
            //cmd.Parameters.Add("@ExportToTxt", DbType.Int16).Value = (chkExportTxt.Checked ? 1 : 0);
            //cmd.Parameters.Add("@ExportToXml", DbType.Int16).Value = (chkExportXml.Checked ? 1 : 0);
            //cmd.Parameters.Add("@ExportToExcel", DbType.Int16).Value = (chkExportExcel.Checked ? 1 : 0);
            //cmd.Parameters.Add("@ExportToPdf", DbType.Int16).Value = (ChkExportPdf.Checked ? 1 : 0);
            //cmd.Parameters.Add("@AutoFill", DbType.Int16).Value = (chkAutoFill.Checked ? 1 : 0);
            //cmd.Parameters.Add("@ODBC", DbType.Int16).Value = (chkOdbc.Checked ? 1 : 0);
            ConnectionHelper.ExecuteNonQuery(cmd);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
               // excelFolder.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                //pdfFolder.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
             //   textFolder.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
              //  xmlFolder.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e) 
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                //e.Cancel = true;
                formClosing();
                //this.WindowState = FormWindowState.Minimized;
                //this.ShowInTaskbar = false;
                //this.Hide();

            }
        }

        private void notifyIcon1_DoubleClick(object sender, EventArgs e)
        {
            this.Visible = true;
            this.WindowState = FormWindowState.Normal;
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Visible = true;
            this.WindowState = FormWindowState.Normal;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You sure you want to exit E-ID Scan", "Exit E-ID Scan", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                isrunning = false;
                string msg = "";
                Datavall = 0;
                Thread.Sleep(1000);
                Application.Exit();

                Application.ExitThread();

                Environment.Exit(0);

            }
        }
      //  private static readonly WndProcDelegateType _reference = MyWndProc;
        private void button8_Click(object sender, EventArgs e)
        {
            ODBC.Odbc obj = new ODBC.Odbc();
            obj.ShowDialog();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button11_Click(object sender, EventArgs e)
        {

        }

        private void buttons1_Click(object sender, EventArgs e)
        {
            EIDAutoPoppulate.SelectReader Obj2 = new SelectReader();
            Obj2.ShowDialog();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Form1 Obj = new Form1();
            Obj.type = "AutoFill";
            Obj.ShowDialog();
            if (Obj.DialogResult == DialogResult.OK)
                autofill = true;
        }

        private void button8_Click_1(object sender, EventArgs e)
        {
            EIDAutoPoppulate.ODBC.Odbc ObjOdbc = new Odbc();
            ObjOdbc.ShowDialog();

            using (DataTable dtOdbc = ConnectionHelper.ExecuteDataTable("SELECT * FROM OdbcSettings"))
            {
                objOdbc.ConnectionString = dtOdbc.Rows[0]["ConnectionString"].ToString();
                objOdbc.TableName = dtOdbc.Rows[0]["TableName"].ToString();
                objOdbc.FieldMapping = dtOdbc.Rows[0]["FieldMapping"].ToString();
                objOdbc.OdbcName = dtOdbc.Rows[0]["OdbcName"].ToString();
                objOdbc.DsnType = dtOdbc.Rows[0]["DSNType"].ToString();
                odbc = true;
            }
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            Form1 Obj = new Form1();
            Obj.type = "PDF";
            Obj.ShowDialog();
            if (Obj.DialogResult == DialogResult.OK)
                exporttopdf = true;
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            Form1 Obj = new Form1();
            Obj.type = "Excel";
            Obj.ShowDialog();

            if (Obj.DialogResult == DialogResult.OK)
                exporttoexcel = true;
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            Form1 Obj = new Form1();
            Obj.type = "Text File";
            Obj.ShowDialog();

            if (Obj.DialogResult == DialogResult.OK)
                exporttotxt = true;
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            Form1 Obj = new Form1();
            Obj.type = "XML";
            Obj.ShowDialog();

            if (Obj.DialogResult == DialogResult.OK)
                exporttoxml = true;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {

        }




        #region AccessIS
        private MainForm frontend;

        // Delegate definitions
        private delegate void updateTextBox(string text);
        private delegate void updateDisplayMrz(int status);
        private delegate void updatedReaderButtonStatus(bool enableReader, bool disableReader);
        private delegate void disableButtons();
        private delegate void msrDelegate(ref UInt32 Parameter, [MarshalAs(UnmanagedType.LPStr)] StringBuilder data, int dataSize);
        private delegate void msrConnectionDelegate(ref UInt32 Parameter, bool connectionStatus);

        public delegate void HandleData();

        public HandleData HandleReadData;


        // Callback delegates
        private msrDelegate msrData;
        private msrConnectionDelegate msrDataConnection;

        ////////////////////////////////////////////////////////////////////////
        // Function name   : ViewModel
        // Description     : Constructor
        //                 : 
        // Return type     : 
        // Argument        : Frontend - Form Class
        ////////////////////////////////////////////////////////////////////////
        //public AccessIDViewModel(MainForm fe)
        //{

        //    try
        //    {
        //        // Get Form class as we need to update when data arrives
        //        frontend = fe;

        //        // create the delegates for the callback functions
        //        msrData = new msrDelegate(msrCallback);
        //        msrDataConnection = new msrConnectionDelegate(msrConnectionCallback);
        //    }
        //    catch (Exception ex)
        //    {

        //    }

        //}


        ////////////////////////////////////////////////////////////////////////
        // Function name   : initialiseReader
        // Description     : Intialise scanner for reading. 
        //					
        //                 : 
        // Return type     : void 
        // Argument        : 
        //////////////////////////////////////////////////////////////////////// 
        public void initialiseReader()
        {
            try
            {

                UInt32 Val = 0;
                initialiseMsr(true);

                // register image and MRZ callback functions
                registerMSRCallback(msrData, ref Val);
                registerMSRConnectionCallback(msrDataConnection, ref Val);

                //frontend.Text = getDeviceName();
            }
            catch (Exception ex)
            {

            }

        }




        ////////////////////////////////////////////////////////////////////////
        // Function name   : startMsr
        // Description     : enables MSR for reading. 
        //					
        //                 : 
        // Return type     : void 
        // Argument        : 
        //////////////////////////////////////////////////////////////////////// 
        public void startMsr()
        {
            try
            {
                Boolean status = enableMSR();
            }
            catch (Exception ex)
            {

            }
        }


        ////////////////////////////////////////////////////////////////////////
        // Function name   : stopMsr
        // Description     : disbale MSR.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : 
        //////////////////////////////////////////////////////////////////////// 
        public void stopMsr()
        {
            try
            {
                Boolean status = disableMSR();
            }
            catch (Exception ex)
            {

            }

        }



        //////////////////////////////////////////////////////////////////////////////////
        //
        //       Defines the delgate functions used be invoke function of control
        //                    
        //////////////////////////////////////////////////////////////////////////////////

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateTextBox
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - track data from the scanner  
        //////////////////////////////////////////////////////////////////////// 
        private void updateDialogName(string text)
        {
            //  frontend.Text = text;
        }


        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateDataType
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - track data from the scanner  
        //////////////////////////////////////////////////////////////////////// 
        private void updateDataType(string text)
        {
            // frontend.dataType.Text = text;
        }


        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateTrackOne
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - track data from the scanner 
        //////////////////////////////////////////////////////////////////////// 
        private void updateTrackOne(string text)
        {
            // frontend.lineOneData.Text = text;
        }


        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateTrackTwo
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - track data from the scanner 
        //////////////////////////////////////////////////////////////////////// 
        private void updateTrackTwo(string text)
        {
            //   frontend.lineTwoData.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateTrackThree
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - track data from the scanner 
        //////////////////////////////////////////////////////////////////////// 
        private void updateTrackThree(string text)
        {
            //frontend.lineThreeData.Text = text;
        }


        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateAccountNumber
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - track data from the scanner 
        //////////////////////////////////////////////////////////////////////// 
        private void updateAccountNumber(string text)
        {
            //frontend.accountNumber.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateCardHolder
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - track data from the scanner 
        //////////////////////////////////////////////////////////////////////// 
        private void updateCardHolder(string text)
        {
            //frontend.cardHolder.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateExpiryDate
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - track data from the scanner 
        //////////////////////////////////////////////////////////////////////// 
        private void updateExpiryDate(string text)
        {
            //frontend.expiryDate.Text = text;
        }


        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateServiceCode
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - track data from the scanner 
        //////////////////////////////////////////////////////////////////////// 
        private void updateServiceCode(string text)
        {
            //frontend.serviceCode.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updatePvv
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - track data from the scanner 
        //////////////////////////////////////////////////////////////////////// 
        private void updatePvv(string text)
        {
            //frontend.pVV.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateDiscretionaryData
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - track data from the scanner 
        //////////////////////////////////////////////////////////////////////// 
        private void updateDiscretionaryData(string text)
        {
            //frontend.discretionaryData.Text = text;
        }


        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateDocumentType
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Document Type
        //////////////////////////////////////////////////////////////////////// 
        private void updateDocumentType(string text)
        {
            //frontend.mrzType.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateDocumentNumber
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Document Number
        //////////////////////////////////////////////////////////////////////// 
        private void updateDocumentNumber(string text)
        {
            //frontend.mrzDocumentNumber.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateFirstName
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - First Name
        //////////////////////////////////////////////////////////////////////// 
        private void updateFirstName(string text)
        {
            //frontend.mrzFirstName.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateLastName
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Last Name 
        //////////////////////////////////////////////////////////////////////// 
        private void updateLastName(string text)
        {
            //frontend.mrzLastName.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateDOB
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Last Name 
        //////////////////////////////////////////////////////////////////////// 
        private void updateDOB(string text)
        {
            //frontend.mrzDOB.Text = text;
        }


        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateDOE
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Last Name 
        //////////////////////////////////////////////////////////////////////// 
        private void updateDOE(string text)
        {
            // frontend.mrzDOE.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateIssuingState
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Last Name 
        //////////////////////////////////////////////////////////////////////// 
        private void updateIssuingState(string text)
        {
            //frontend.mrzIssuingState.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateNationality
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Last Name 
        //////////////////////////////////////////////////////////////////////// 
        private void updateNationality(string text)
        {
            //frontend.mrzNationality.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateGender
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Last Name 
        //////////////////////////////////////////////////////////////////////// 
        private void updateGender(string text)
        {
            //frontend.mrzGender.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateOptionalDataOne
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Last Name 
        //////////////////////////////////////////////////////////////////////// 
        private void updateOptionalDataOne(string text)
        {
            //frontend.mrzOptionalOne.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateOptionalDataOne
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Last Name 
        //////////////////////////////////////////////////////////////////////// 
        private void updateOptionalDataTwo(string text)
        {
            //frontend.mrzOptionalTwo.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateDisplayMRZStatus
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the display status from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Last Name 
        //////////////////////////////////////////////////////////////////////// 
        private void updateDisplayMRZStatus(int status)
        {
            //frontend.displayMRZStatus(status);
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updatedClearMRZStatus
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to hide the status from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Last Name 
        //////////////////////////////////////////////////////////////////////// 
        private void updatedHideMRZStatus(int status)
        {
            // frontend.hideMRZStatus() ;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updatedClearMRZStatus
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to hide the status from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Last Name 
        //////////////////////////////////////////////////////////////////////// 
        private void updatedButtonStatus(bool enableReader, bool disableReader)
        {
            //frontend.changeReaderButtonState(enableReader,disableReader) ;
        }



        ////////////////////////////////////////////////////////////////////////
        // Function name   : msrDataDisplay
        // Description     : Display all the MSR data in the frontend , when available
        //					
        //                 : 
        // Return type     : void 
        // Argument        : 
        //////////////////////////////////////////////////////////////////////// 
        private void msrDataDisplay()
        {
            //string trackOne = getTrackOneData();
            //frontend.lineOneData.Invoke(new updateTextBox(updateTrackOne), trackOne);

            //string trackTwo = getTrackTwoData();
            //frontend.lineTwoData.Invoke(new updateTextBox(updateTrackTwo), trackTwo);

            //string trackThree = getTrackThreeData();
            //frontend.lineThreeData.Invoke(new updateTextBox(updateTrackThree), trackThree);

            //string accountNumber = getAccountNumber();
            //frontend.accountNumber.Invoke(new updateTextBox(updateAccountNumber), accountNumber);

            //string cardHolder = getCardHolder();
            //frontend.cardHolder.Invoke(new updateTextBox(updateCardHolder), cardHolder);

            //string expiryDate = getExpiryDate();
            //frontend.expiryDate.Invoke(new updateTextBox(updateExpiryDate), expiryDate);

            //string serviceCode = getServiceCode();
            //frontend.serviceCode.Invoke(new updateTextBox(updateServiceCode), serviceCode);

            //string pvv = getPvv();
            //frontend.pVV.Invoke(new updateTextBox(updatePvv), pvv);

            //string discretionaryData = getDiscretionaryData();
            //frontend.discretionaryData.Invoke(new updateTextBox(updateDiscretionaryData), discretionaryData);
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : mrzDataDisplay
        // Description     : Display all the MRZ data in the front end. when available
        //					
        //                 : 
        // Return type     : void 
        // Argument        : 
        //////////////////////////////////////////////////////////////////////// 



        private void mrzDataDisplay()
        {
            try
            {
                string trackOne = getLineOneData();
                //  frontend.lineOneData.Invoke(new updateTextBox(updateTrackOne), trackOne);

                string trackTwo = getLineTwoData();
                //  frontend.lineTwoData.Invoke(new updateTextBox(updateTrackTwo), trackTwo);

                string trackThree = getLineThreeData();
                // frontend.lineThreeData.Invoke(new updateTextBox(updateTrackThree), trackThree);
                if (frontend == null)
                {

                }
                idtype = getDocumentType();
                //   frontend.mrzType.Invoke(new updateTextBox(updateDocumentType), documentType) ;

                docnumber = getDocumentNumber();
                //  frontend.mrzDocumentNumber.Invoke(new updateTextBox(updateDocumentNumber), documentNumber);

                firstname = getFirstName().TrimEnd(new char[1] { ' ' });
                //  frontend.mrzFirstName.Invoke(new updateTextBox(updateFirstName), firstName);

             lastname = getLastName().TrimEnd(new char[1] { ' ' });
                //   frontend.mrzLastName.Invoke(new updateTextBox(updateLastName), lastName);

                dob = getDateOfBirth().TrimEnd(new char[1] { ' ' });
                // frontend.mrzDOB.Invoke(new updateTextBox(updateDOB), dateOfBirth);

                dateofexpiry = getDateOfExpiry().TrimEnd(new char[1] { ' ' });
                //  frontend.mrzDOE.Invoke(new updateTextBox(updateDOE), dateOfExpiry);

                issuingState = getIssuingState().TrimEnd(new char[1] { ' ' });
                // frontend.mrzIssuingState.Invoke(new updateTextBox(updateIssuingState), issuingState);

                nationality = getNationality().TrimEnd(new char[1] { ' ' });
                //  frontend.mrzNationality.Invoke(new updateTextBox(updateNationality), nationality);

                sex = getGender().TrimEnd(new char[1] { ' ' });
                //frontend.mrzGender.Invoke(new updateTextBox(updateGender), gender);

                string optionalDataOne = getOptionalDataOne();
                // frontend.mrzOptionalOne.Invoke(new updateTextBox(updateOptionalDataOne), optionalDataOne);

                string optionalDataTwo = getOptionalDataTwo();
                //  frontend.mrzOptionalTwo.Invoke(new updateTextBox(updateOptionalDataTwo), optionalDataTwo);

                int failureStatus = getMrzFailureStatus();
                //  frontend.Invoke( new updateDisplayMrz(updateDisplayMRZStatus),failureStatus) ;
            }
            catch (Exception ex)
            {

            }

        }




        ////////////////////////////////////////////////////////////////////////
        // Function name   : clearDataDisplay
        // Description     : Clear  all data from the front end display
        //					
        //                 : 
        // Return type     : void 
        // Argument        : 
        //////////////////////////////////////////////////////////////////////// 
        public void clearDataDisplay()
        {

            //// Common display
            //frontend.lineOneData.Invoke(new updateTextBox(updateTrackOne), "");
            //frontend.lineTwoData.Invoke(new updateTextBox(updateTrackTwo), "");
            //frontend.lineThreeData.Invoke(new updateTextBox(updateTrackThree), "");

            //frontend.dataType.Invoke(new updateTextBox(updateDataType), "");

            ////  Clear MSR display
            //frontend.lineOneData.Invoke(new updateTextBox(updateTrackOne), "");
            //frontend.lineTwoData.Invoke(new updateTextBox(updateTrackTwo), "");
            //frontend.lineThreeData.Invoke(new updateTextBox(updateTrackThree), "");
            //frontend.accountNumber.Invoke(new updateTextBox(updateAccountNumber), "");
            //frontend.cardHolder.Invoke(new updateTextBox(updateCardHolder), "");
            //frontend.expiryDate.Invoke(new updateTextBox(updateExpiryDate), "");
            //frontend.serviceCode.Invoke(new updateTextBox(updateServiceCode), "");
            //frontend.pVV.Invoke(new updateTextBox(updatePvv), "");
            //frontend.discretionaryData.Invoke(new updateTextBox(updateDiscretionaryData), "");

            //  Clear MRZ display
            //frontend.mrzType.Invoke(new updateTextBox(updateDocumentType), "");
            //frontend.mrzDocumentNumber.Invoke(new updateTextBox(updateDocumentNumber), "");
            //frontend.mrzFirstName.Invoke(new updateTextBox(updateFirstName), "");
            //frontend.mrzLastName.Invoke(new updateTextBox(updateLastName), "");
            //frontend.mrzDOB.Invoke(new updateTextBox(updateDOB), "");
            //frontend.mrzDOE.Invoke(new updateTextBox(updateDOE), "");
            //frontend.mrzIssuingState.Invoke(new updateTextBox(updateIssuingState), "");
            //frontend.mrzNationality.Invoke(new updateTextBox(updateNationality), "");
            //frontend.mrzGender.Invoke(new updateTextBox(updateGender), "");
            //frontend.mrzOptionalOne.Invoke(new updateTextBox(updateOptionalDataOne), "");
            //frontend.mrzOptionalTwo.Invoke(new updateTextBox(updateOptionalDataTwo), "");
        }


        //////////////////////////////////////////////////////////////////////////////////
        //
        //                  Define callback functions
        //                    
        //////////////////////////////////////////////////////////////////////////////////

        ////////////////////////////////////////////////////////////////////////
        // Function name   : msrConnectionCallback
        // Description     : This functions is registered as a callback. It is run by the
        //                   msr dll when a unit is connected/disconnected
        //					
        //                 : 
        // Return type     : void 
        // Argument        : ref UInt32  - paramter registered by user.
        //                 : bool        - Connection status
        //////////////////////////////////////////////////////////////////////// 
        private void msrConnectionCallback(ref UInt32 Parameter, bool connectionStatus)
        {
            try
            {
                string deviceName;

                if (connectionStatus == true)
                {
                    deviceName = getDeviceName();
                    //   frontend.Invoke(new updatedReaderButtonStatus(updatedButtonStatus), false, true);
                    msrData = new msrDelegate(msrCallback);
                }
                else
                {
                    deviceName = "";
                    this.clearDataDisplay();
                    //frontend.Invoke(new updateDisplayMrz(updatedHideMRZStatus), 0);
                    //frontend.Invoke(new updatedReaderButtonStatus(updatedButtonStatus), false, false);
                }
            }
            catch (Exception ex)
            {

            }

            // frontend.Invoke(new updateTextBox(updateDialogName), deviceName);

        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : msrCallback
        // Description     : Ths functions is registered as a callback. It is run by the
        //                   msr dll when data is available.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : ref UInt32        - paramter registered by user.
        //                 : StringBuilder     - data pointer
        //                 : int               - data size 
        //////////////////////////////////////////////////////////////////////// 
        private void msrCallback(ref UInt32 Parameter, [MarshalAs(UnmanagedType.LPStr)] StringBuilder data, int dataSize)
        {
            try
            {
                PacketType currentPacket = getPacketType();

                this.clearDataDisplay();

                // frontend.Invoke(new updateDisplayMrz(updatedHideMRZStatus), 0);

                // Make sure the text box update is running in the same thread as the form ;
                // frontend.dataType.Invoke(new updateTextBox(updateDataType), currentPacket.ToString());

                if (currentPacket == PacketType.MRZ)
                {
                    this.mrzDataDisplay();
                    HandleReadData();
                }
                else
                {
                    this.msrDataDisplay();
                }
            }
            catch (Exception ex)
            { }
        }


        // Location of the DLL required
        const String DLL_LOCATION = "Access_IS_MSR.dll";

        enum PacketType { MRZ = 0, MSR };


        //// DLL function signatures
        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        private static extern void initialiseMsr(bool managedCode);

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        private static extern void msrRelease();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        private static extern Boolean enableMSR();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        private static extern Boolean disableMSR();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        private static extern PacketType getPacketType();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.LPStr)]
        private static extern string getDeviceName();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.LPStr)]
        private static extern string getTrackOneData();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.LPStr)]
        private static extern string getTrackTwoData();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.LPStr)]
        private static extern string getTrackThreeData();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.LPStr)]
        private static extern string getAccountNumber();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.LPStr)]
        private static extern string getCardHolder();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.LPStr)]
        private static extern string getExpiryDate();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.LPStr)]
        private static extern string getServiceCode();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.LPStr)]
        private static extern string getPvv();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.LPStr)]
        private static extern string getDiscretionaryData();


        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.LPStr)]
        private static extern string getLineOneData();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.LPStr)]
        private static extern string getLineTwoData();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.LPStr)]
        private static extern string getLineThreeData();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.LPStr)]
        private static extern string getDocumentType();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.LPStr)]
        private static extern string getDocumentNumber();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.LPStr)]
        private static extern string getFirstName();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.LPStr)]
        private static extern string getLastName();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.LPStr)]
        private static extern string getDateOfBirth();


        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.LPStr)]
        private static extern string getDateOfExpiry();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.LPStr)]
        private static extern string getIssuingState();

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_DoubleClick(object sender, EventArgs e)
        {
            MessageBox.Show(idnumber.ToString() + "_" + isrunning.ToString() + "_" + count.ToString());
        }

        private string Export_SQLLITE_Table_ROW_0(String _Table_Name)
        {
            try
            {
                String _Query_String_Fields, _Query_String_Values;
                DataTable dt = new DataTable();
                dt = ConnectionHelper.ExecuteDataTable("SELECT * from " + _Table_Name);
                if (dt.Rows.Count > 0)
                {
                    _Query_String_Fields = "Insert into " + _Table_Name + "(";
                    _Query_String_Values = " Values('";
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        _Query_String_Fields = _Query_String_Fields + dt.Columns[i].ColumnName;
                        _Query_String_Values = _Query_String_Values + dt.Rows[0][i].ToString();
                        if (i == dt.Columns.Count - 1)
                        {
                            _Query_String_Values = _Query_String_Values + "')";
                            _Query_String_Fields = _Query_String_Fields + ")";
                        }
                        else
                        {
                            _Query_String_Values = _Query_String_Values + "','";
                            _Query_String_Fields = _Query_String_Fields + ",";
                        }
                    }

                    return _Query_String_Fields + _Query_String_Values;

                }
                else
                {
                    return "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return "";
            }

        }

        private void btnExportSettings_Click(object sender, EventArgs e)
        {

            String _Table_Settings="", _Table_OdbcSettings="", _Final_String;
            _Table_Settings = Export_SQLLITE_Table_ROW_0("Settings");
            _Table_OdbcSettings = Export_SQLLITE_Table_ROW_0("OdbcSettings");
            _Final_String=_Table_Settings + ";$;$;$;$;" + _Table_OdbcSettings;
            if (_Table_Settings.Equals("")  && _Table_OdbcSettings.Equals("") )
            {
                MessageBox.Show("Operation Failed");
            }
            else
            {
               if (folderBrowserExport.ShowDialog()==DialogResult.OK)
                {
                    System.IO.File.WriteAllText(folderBrowserExport.SelectedPath + "\\" + "EIDScan.config", _Final_String);
                    MessageBox.Show("Completed");
                }
            }
        }

        private void btnImportSettings_Click(object sender, EventArgs e)
        {
            if(OpenFileImport.ShowDialog()==DialogResult.OK)
            {
                String _Final_String;
                String[] _Table_Qeries_Array, _Split_String_Array= { ";$;$;$;$;" };

                _Final_String = System.IO.File.ReadAllText(OpenFileImport.FileName);
                _Table_Qeries_Array = _Final_String.Split(_Split_String_Array,StringSplitOptions.RemoveEmptyEntries);

                if (_Table_Qeries_Array.Length<=0)
                {
                    MessageBox.Show("Error. Invalid File");
                    return;
                }

                if (_Table_Qeries_Array.Length>0)
                {
                    ConnectionHelper.ExecuteNonQuery("Delete From Settings");
                    ConnectionHelper.ExecuteNonQuery(_Table_Qeries_Array[0]);
                }
                if (_Table_Qeries_Array.Length > 1)
                {
                    ConnectionHelper.ExecuteNonQuery("Delete From OdbcSettings");
                    ConnectionHelper.ExecuteNonQuery(_Table_Qeries_Array[1]);
                }
                MessageBox.Show("Completed");

            }
        }
        private void formClosing()
        {
            this.WindowState = FormWindowState.Minimized;
            this.ShowInTaskbar = false;
            this.Hide();
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            formClosing();
        }

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.LPStr)]
        private static extern string getNationality();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.LPStr)]
        private static extern string getGender();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.LPStr)]
        private static extern string getOptionalDataOne();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.LPStr)]
        private static extern string getOptionalDataTwo();

        [DllImport(DLL_LOCATION, CharSet = CharSet.Ansi, CallingConvention = CallingConvention.StdCall)]
        private static extern int getMrzFailureStatus();

        [DllImport(DLL_LOCATION, CallingConvention = CallingConvention.StdCall)]
        private static extern Boolean registerMSRCallback(msrDelegate Callback, ref UInt32 Parameter);

        [DllImport(DLL_LOCATION, CallingConvention = CallingConvention.StdCall)]
        private static extern Boolean registerMSRConnectionCallback(msrConnectionDelegate Callback, ref UInt32 Parameter);


        #endregion
    }
}
