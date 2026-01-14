using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AE.EmiratesId.IdCard.DataModels;
using AE.EmiratesId.IdCard;
using EIDAToolkitApp;
using System.IO;
using iTextSharp.text.pdf;
using iTextSharp.text;

namespace EIDScanV2
{
    public partial class frmAlTayerNew : Form
    {

        private CardPublicData pb1;
        public frmAlTayerNew(CardPublicData pb2)
        {
            InitializeComponent();
            pb1 = pb2;
        }

        private void frmAlTayer_Load(object sender, EventArgs e)
        {
            if (pb1 == null) { return; }

            string value = "";

            string defaultDate = DateTime.Now.ToString( "yyyy-MM-dd");

            ////Arabic Name
            ////value = GetValueFromID("Full Name English");
            ////txtFullNameArabic.Text = value;

            // 1. EID Number
            value = GetValueFromID("ID Number");
            txtEIDNumber.Text = value;

            // 2. EID Issue
            value = GetValueFromID("Issue Date");
            if(value.Length>4)
            {
                dtpEIDIssueDate.Value = DateTime.ParseExact(value, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                dtpEIDIssueDate.Checked = true;
            }
            else
            {
                dtpEIDIssueDate.Value = DateTime.ParseExact(defaultDate, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                dtpEIDIssueDate.Checked = false;
            }

            // 3. EID Expiry
            value = GetValueFromID("Expiry Date");
            if (value.Length > 4)
            {
                dtpEIDExpiryDate.Value = DateTime.ParseExact(value, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                dtpEIDExpiryDate.Checked = true;
            }
            else
            {
                dtpEIDExpiryDate.Value = DateTime.ParseExact(defaultDate, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                dtpEIDExpiryDate.Checked = false;
            }

            // 4. Full Name English
            value = GetValueFromID("Full Name English");
            txtFullNameEnglish.Text = value;

            // 5. Nationalilty
            value = GetValueFromID("Nationality");
            txtUAENational.Text = value;

            // 6. DOB
            value = GetValueFromID("Date Of Birth");
            if (value.Length > 4)
            {
                dtpDateofBirth.Value = DateTime.ParseExact(value, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                dtpDateofBirth.Checked = true;
            }
            else
            {
                dtpDateofBirth.Value = DateTime.ParseExact(defaultDate, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                dtpDateofBirth.Checked = false;
            }

            // 7. Passport No
            value = GetValueFromID("Passport Number");
            txtPassportNo.Text = value;

            // 8. Passport Country
            value = GetValueFromID("Passport Country English");
            txtPassportCountry.Text = value;

            // 9. Passport Issue Date
            value = GetValueFromID("Passport Issue Date");
            if (value.Length > 4)
            {
                dtpPassportIssueDate.Value = DateTime.ParseExact(value, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                dtpPassportIssueDate.Checked = true;
            }
            else
            {
                dtpPassportIssueDate.Value = DateTime.ParseExact(defaultDate, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                dtpPassportIssueDate.Checked = false;
            }

            // 10. Passport Expiry Date
            value = GetValueFromID("Passport Expiry Date");
            if (value.Length > 4)
            {
                dtpPassportExpiryDate.Value = DateTime.ParseExact(value, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                dtpPassportExpiryDate.Checked = true;
            }
            else
            {
                dtpPassportExpiryDate.Value = DateTime.ParseExact(defaultDate, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                dtpPassportExpiryDate.Checked = false;
            }

            // 11. Mobile No
            value = GetValueFromID("Home Mobile Phone Number");
            if (value == "") { value = GetValueFromID("Work Mobile Phone Number"); }
            txtMobileNo.Text = value;

            // 12. Email
            value = GetValueFromID("Home Email");
            if (value == "") { value = GetValueFromID("Work Email"); }
            txtEmail.Text = value;

            if (pb1.HolderSignatureImage!=null)
            {
                Byte[] photo = pb1.HolderSignatureImage.ToArray();

                //pbPhoto.BackgroundImage = pb1.HolderSignatureImage;



                System.IO.MemoryStream ms;
                 ms  = new System.IO.MemoryStream(photo);
                pbPhoto.Image = System.Drawing.Image.FromStream(ms);
                pbPhoto.Update();



            }

        }

        private string GetValueFromID(string strName)
        {
            try
            {
                if (pb1 is null) { return ""; }

                if (strName.Equals("ID Number"))
                {
                    return pb1.IdNumber;
                }
                else if (strName.Equals("Card Number"))
                {
                    return pb1.CardNumber;
                }
                //else if (strName.Equals("PHOTO"))
                //{
                //    return photofilename;
                //}
                else if (strName.Equals("ID Type"))
                {
                    return pb1.NonModifiablePublicData.IdType;
                }
                else if (strName.Equals("Issue Date"))
                {
                    return pb1.NonModifiablePublicData.IssueDate;
                }
                else if (strName.Equals("Expiry Date"))
                {
                    return pb1.NonModifiablePublicData.ExpiryDate;
                }
                else if (strName.Equals("Title Arabic"))
                {
                    return pb1.NonModifiablePublicData.TitleArabic;
                }
                else if (strName.Equals("Full Name Arabic") || strName.Equals("Arabic Full Name"))
                {
                    return RemoveCommas(pb1.NonModifiablePublicData.FullNameArabic);
                }
                else if (strName.Equals("Title English"))
                {
                    return pb1.NonModifiablePublicData.TitleEnglish;
                }
                else if (strName.Equals("Full Name English") || strName.Equals("Full Name"))
                {
                   return RemoveCommas(pb1.NonModifiablePublicData.FullNameEnglish);
                }
                else if (strName.Equals("Gender") || strName.Equals("Sex"))
                {
                    return pb1.NonModifiablePublicData.Gender;
                }
                else if (strName.Equals("Nationality Arabic"))
                {
                    return pb1.NonModifiablePublicData.NationalityArabic;
                }
                else if (strName.Equals("Nationality English") || strName.Equals("Nationality"))
                {
                    return pb1.NonModifiablePublicData.NationalityEnglish;
                }
                else if (strName.Equals("Nationality Code"))
                {
                    return pb1.NonModifiablePublicData.NationalityCode;
                }
                else if (strName.Equals("Date Of Birth"))
                {
                    return pb1.NonModifiablePublicData.DateOfBirth;
                }
                else if (strName.Equals("Place Of Birth Arabic"))
                {
                    return pb1.NonModifiablePublicData.PlaceOfBirthArabic;
                }
                else if (strName.Equals("Place Of Birth English"))
                {
                    return pb1.NonModifiablePublicData.PlaceOfBirthEnglish;
                }
                else if (strName.Equals("Occupation Code"))
                {
                    return pb1.ModifiablePublicData.OccupationCode.ToString();
                }
                else if (strName.Equals("Occupation Arabic"))
                {
                    return pb1.ModifiablePublicData.OccupationArabic;
                }
                else if (strName.Equals("Occupation English"))
                {
                    return pb1.ModifiablePublicData.OccupationEnglish;
                }
                else if (strName.Equals("Family Id"))
                {
                    return pb1.ModifiablePublicData.FamilyId;
                }
                else if (strName.Equals("Occupation Type Arabic"))
                {
                    return pb1.ModifiablePublicData.OccupationTypeArabic;
                }
                else if (strName.Equals("Occupation Type English"))
                {
                    return pb1.ModifiablePublicData.OccupationTypeEnglish;
                }
                else if (strName.Equals("Occupation Field Code"))
                {
                    return pb1.ModifiablePublicData.OccupationFieldCode;
                }
                else if (strName.Equals("Company Name Arabic"))
                {
                    return pb1.ModifiablePublicData.CompanyNameArabic;
                }
                else if (strName.Equals("Company Name English"))
                {
                    return pb1.ModifiablePublicData.CompanyNameEnglish;
                }
                else if (strName.Equals("Marital Status"))
                {
                    return pb1.ModifiablePublicData.MaritalStatusCode;
                }
                else if (strName.Equals("Husband Id Number"))
                {
                    return pb1.ModifiablePublicData.HusbandIdNumber;
                }
                else if (strName.Equals("Sponsor Type Code"))
                {
                    return pb1.ModifiablePublicData.SponsorTypeCode;
                }
                else if (strName.Equals("Sponser Unified Number"))
                {
                    return pb1.ModifiablePublicData.SponsorUnifiedNumber;
                }
                else if (strName.Equals("Sponsor Name"))
                {
                    return pb1.ModifiablePublicData.SponsorName;
                }
                else if (strName.Equals("Residency Type Code"))
                {
                    return pb1.ModifiablePublicData.ResidencyTypeCode;
                }
                else if (strName.Equals("Residency Number"))
                {
                    return pb1.ModifiablePublicData.ResidencyNumber;
                }
                else if (strName.Equals("Residency Expiry Date"))
                {
                    return pb1.ModifiablePublicData.ResidencyExpiryDate;
                }
                else if (strName.Equals("Passport Number"))
                {
                    return pb1.ModifiablePublicData.PassportNumber;
                }
                else if (strName.Equals("Passport Type Code"))
                {
                    return pb1.ModifiablePublicData.PassportTypeCode;
                }
                else if (strName.Equals("Passport Country Code"))
                {
                    return pb1.ModifiablePublicData.PassportCountryCode;
                }
                else if (strName.Equals("Passport Country Arabic"))
                {
                    return pb1.ModifiablePublicData.PassportCountryArabic;
                }
                else if (strName.Equals("Passport Country English"))
                {
                    return pb1.ModifiablePublicData.PassportCountryEnglish;
                }
                else if (strName.Equals("Passport Issue Date"))
                {
                    return pb1.ModifiablePublicData.PassportIssueDate;
                }
                else if (strName.Equals("Passport Expiry Date"))
                {
                    return pb1.ModifiablePublicData.PassportExpiryDate;
                }
                else if (strName.Equals("Qualification Level Code"))
                {
                    return pb1.ModifiablePublicData.QualificationLevelCode;
                }
                else if (strName.Equals("Degree Description Arabic"))
                {
                    return pb1.ModifiablePublicData.DegreeDescriptionArabic;
                }
                else if (strName.Equals("Degree Description English"))
                {
                    return pb1.ModifiablePublicData.DegreeDescriptionEnglish;
                }
                else if (strName.Equals("Field Of Study Code"))
                {
                    return pb1.ModifiablePublicData.FieldOfStudyCode;
                }
                else if (strName.Equals("Field Of Study Arabic"))
                {
                    return pb1.ModifiablePublicData.FieldOfStudyArabic;
                }
                else if (strName.Equals("Field Of Study English"))
                {
                    return pb1.ModifiablePublicData.FieldOfStudyEnglish;
                }
                else if (strName.Equals("Place Of Study Arabic"))
                {
                    return pb1.ModifiablePublicData.PlaceOfStudyArabic;
                }
                else if (strName.Equals("Place Of Study English"))
                {
                    return pb1.ModifiablePublicData.PlaceOfStudyEnglish;
                }
                else if (strName.Equals("Date Of Graduation"))
                {
                    return pb1.ModifiablePublicData.DateOfGraduation;
                }
                else if (strName.Equals("Mother Full Name Arabic"))
                {
                    return pb1.ModifiablePublicData.MotherFullNameArabic;
                }
                else if (strName.Equals("MotherFullNameEnglish"))
                {
                    return pb1.ModifiablePublicData.QualificationLevelArabic;
                }
                else if (strName.Equals("Home Address Type"))
                {
                    return pb1.HomeAddress.AddressTypeCode;
                }
                else if (strName.Equals("Home Location Code"))
                {
                    return pb1.HomeAddress.LocationCode;
                }
                else if (strName.Equals("Home Emirate Code"))
                {
                    return pb1.HomeAddress.EmirateCode;
                }
                else if (strName.Equals("Home Emirate Arabic"))
                {
                    return pb1.HomeAddress.EmirateArabic;
                }
                else if (strName.Equals("Home Emirate English"))
                {
                    return pb1.HomeAddress.EmirateEnglish;
                }
                else if (strName.Equals("Home City Code"))
                {
                    return pb1.HomeAddress.CityCode;
                }
                else if (strName.Equals("Home City Arabic"))
                {
                    return pb1.HomeAddress.CityArabic;
                }
                else if (strName.Equals("Home City English"))
                {
                    return pb1.HomeAddress.CityEnglish;
                }
                else if (strName.Equals("Home Street Arabic"))
                {
                    return pb1.HomeAddress.StreetArabic;
                }
                else if (strName.Equals("Home Street English"))
                {
                    return pb1.HomeAddress.StreetEnglish;
                }
                else if (strName.Equals("Home Po Box"))
                {
                    return pb1.HomeAddress.PoBox;
                }
                else if (strName.Equals("Home Area Code"))
                {
                    return pb1.HomeAddress.AreaCode;
                }
                else if (strName.Equals("Home Area Arabic"))
                {
                    return pb1.HomeAddress.AreaArabic;
                }
                else if (strName.Equals("Home Area English"))
                {
                    return pb1.HomeAddress.AreaEnglish;
                }
                else if (strName.Equals("Home Building Name Arabic"))
                {
                    return pb1.HomeAddress.BuildingNameArabic;
                }
                else if (strName.Equals("Home Building Name English"))
                {
                    return pb1.HomeAddress.BuildingNameEnglish;
                }
                else if (strName.Equals("Home Land Phone Number"))
                {
                    return pb1.HomeAddress.LandPhoneNumber;
                }
                else if (strName.Equals("Home Mobile Phone Number") || strName.Equals("Mobile"))
                {
                    return pb1.HomeAddress.MobilePhoneNumber;
                }
                else if (strName.Equals("Home Email"))
                {
                    return pb1.HomeAddress.Email;
                }
                else if (strName.Equals("Home Flat Number"))
                {
                    return pb1.HomeAddress.FlatNumber;
                }
                else if (strName.Equals("Work Address Type Code"))
                {
                    return pb1.WorkAddress.AddressTypeCode;
                }
                else if (strName.Equals("Work Location Code"))
                {
                    return pb1.WorkAddress.LocationCode;
                }
                else if (strName.Equals("Work Emirate Code"))
                {
                    return pb1.WorkAddress.EmirateCode;
                }
                else if (strName.Equals("Work Emirate Arabic"))
                {
                    return pb1.WorkAddress.EmirateArabic;
                }
                else if (strName.Equals("Work Emirate English"))
                {
                    return pb1.WorkAddress.EmirateEnglish;
                }
                else if (strName.Equals("Work City Code"))
                {
                    return pb1.WorkAddress.CityCode;
                }
                else if (strName.Equals("Work City Arabic"))
                {
                    return pb1.WorkAddress.CityArabic;
                }
                else if (strName.Equals("Work City English"))
                {
                    return pb1.WorkAddress.CityEnglish;
                }
                else if (strName.Equals("Work Street Arabic"))
                {
                    return pb1.WorkAddress.StreetArabic;
                }
                else if (strName.Equals("Work Street English"))
                {
                    return pb1.WorkAddress.StreetEnglish;
                }
                else if (strName.Equals("Work PoBox"))
                {
                    return pb1.WorkAddress.PoBox;
                }
                else if (strName.Equals("Work Area Code"))
                {
                    return pb1.WorkAddress.AreaCode;
                }
                else if (strName.Equals("Work Area Arabic"))
                {
                    return pb1.WorkAddress.AreaArabic;
                }
                else if (strName.Equals("Work Area English"))
                {
                    return pb1.WorkAddress.AreaEnglish;
                }
                else if (strName.Equals("Work Building Name Arabic"))
                {
                    return pb1.WorkAddress.BuildingNameArabic;
                }
                else if (strName.Equals("Work Building Name English"))
                {
                    return pb1.WorkAddress.BuildingNameEnglish;
                }
                else if (strName.Equals("Work Land Phone Number"))
                {
                    return pb1.WorkAddress.LandPhoneNumber;
                }
                else if (strName.Equals("Work Mobile Phone Number"))
                {
                    return pb1.WorkAddress.MobilePhoneNumber;
                }
                else if (strName.Equals("Work Email"))
                {
                    return pb1.WorkAddress.Email;
                }
                else if (strName.Equals("Work Company Name Arabic"))
                {
                    return pb1.WorkAddress.CompanyNameArabic;
                }
                else if (strName.Equals("Work Company Name English"))
                {
                    return pb1.WorkAddress.CompanyNameEnglish;
                }


            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }


            return "";
        }

        private  String RemoveCommas(String source)
        {
            if (",,".Equals(source))
                return "";
            else if (source == null)
                return "";
            return source.Replace(",", " ").Replace("  ", " ");
        }


        private void ExportPDF()
        {
            string _TempStr = "";
            //string filename =Application.StartupPath  +"/" + "PDF" + "/" + txtEIDNumber.Text + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf" ;

            //PdfReader reader = new PdfReader(SaveFileDialog.FileName + @"C:\EIDSCAN\Template\Contract.pdf");
            PdfReader reader = new PdfReader(Application.StartupPath + @"\Template\Contract.pdf");

            //SaveFileDialog fd;
            //fd = new SaveFileDialog();
            //fd.FileName = "Contract EID_" + txtEIDNumber.Text + DateTime.Now.ToString(" ddMMyyyy hhmmss") + ".pdf";
            //fd.Filter = "PDF Files (*.pdf)|*.pdf";
            //fd.FilterIndex = 1;
            //fd.ShowDialog();

            //  msg += "5";
            //string filename = SaveFileDialog.FileName + @"\bin\Debug\PDF\Contract EID_" + txtEIDNumber.Text + DateTime.Now.ToString(" ddMMyyyy hhmmss") + ".pdf";
            string filename = SaveFileDialog.FileName + @"C:\EIDSCAN\PDF\Contract EID_" + txtEIDNumber.Text + DateTime.Now.ToString(" ddMMyyyy hhmmss") + ".pdf";

            //string filename = Application.StartupPath + @"\bin\Debug\PDF\Contract EID_" + txtEIDNumber.Text + DateTime.Now.ToString(" ddMMyyyy hhmmss") + ".pdf";

            PdfStamper stamper = new PdfStamper(reader, new System.IO.FileStream(filename, System.IO.FileMode.Create));
            //PdfStamper stamper = new PdfStamper(reader, new System.IO.FileStream(fd.FileName, System.IO.FileMode.Create));
            MessageBox.Show("Selected template save to PDF folder", "Export to PDF ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // msg += "6";
            PdfContentByte overContent = stamper.GetOverContent(1);

            //iTextSharp.text.FontFactory.RegisterDirectories();
            ////string fontLoc = @"C:\Windows\Fonts\Arial.ttf"; // ma
            //string fontLoc = Application.StartupPath + @"\fonts\ARIAL.TTF";
            //BaseFont baseFont = BaseFont.CreateFont(fontLoc, BaseFont.CP1257, BaseFont.EMBEDDED);



            string fontLoc = Application.StartupPath + @"\Fonts\arialuni.ttf";
            BaseFont baseFont = BaseFont.CreateFont(fontLoc, BaseFont.CP1257, BaseFont.EMBEDDED);
            iTextSharp.text.Font fontNormal = new iTextSharp.text.Font(FontFactory.GetFont(fontLoc, 12, iTextSharp.text.Font.NORMAL));


            iTextSharp.text.Font infoFont1 = iTextSharp.text.FontFactory.GetFont("Kalinga", 10, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#666")));
            iTextSharp.text.Font expHeadFond = iTextSharp.text.FontFactory.GetFont("Calibri (Body)", 12, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#000")));
            iTextSharp.text.pdf.PdfPTable modelInfoTable = new iTextSharp.text.pdf.PdfPTable(2);
            modelInfoTable.TotalWidth = 100f;
            modelInfoTable.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
            //iTextSharp.text.pdf.PdfPCell modelInfoCell1 = new iTextSharp.text.pdf.PdfPCell()
            //{
            //    BorderWidthBottom = 1f,
            //    BorderWidthTop = 0f,
            //    BorderWidthLeft = 0f,
            //    BorderWidthRight = 1f
            //};

            iTextSharp.text.pdf.PdfPCell modelInfoCell0 = new iTextSharp.text.pdf.PdfPCell()
            {
                BorderWidthBottom = 1f,
                BorderWidthTop = 0f,
                BorderWidthLeft = 1f,
                BorderWidthRight = 1f
            };

            iTextSharp.text.Phrase mainPharse1 = new iTextSharp.text.Phrase();           
            iTextSharp.text.Chunk mChunk1 = new iTextSharp.text.Chunk("First Name", infoFont1);          
            mainPharse1.Add(mChunk1);
            modelInfoCell0.AddElement(mainPharse1);
            modelInfoCell0.Padding = 5;
            modelInfoTable.AddCell(modelInfoCell0);

            // iTextSharp.text.Phrase mainPharse = new iTextSharp.text.Phrase("شـأة: بنك االمارات دبي الوطني", fontNormal);
            // iTextSharp.text.Chunk mChunk = new iTextSharp.text.Chunk("شـأة: بنك االمارات دبي الوطني", fontNormal);
            // iTextSharp.text.Chunk mChunk = new iTextSharp.text.Chunk("Ssdfsdf", fontNormal);
            //mainPharse.Add(mChunk);
            //iTextSharp.text.Phrase mainPharse = new iTextSharp.text.Phrase("sdfsdfdfsd", fontNormal);
            //iTextSharp.text.pdf.PdfPCell modelInfoCell1 = new iTextSharp.text.pdf.PdfPCell(mainPharse);
            //modelInfoCell1.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
            //modelInfoCell1.AddElement(mainPharse);
            ////modelInfoCell1.AddElement(mainPharse);
            ////modelInfoCell1.Padding = 5;
            //modelInfoTable.AddCell(modelInfoCell1);

            //modelInfoTable.WriteSelectedRows(0, 20, 200, 535, overContent);

            //BaseFont basefont = BaseFont.CreateFont
            //    (fontLoc, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
            //iTextSharp.text.Font tahomaFont = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.NORMAL, BaseColor.RED);
            ////set the direction of text.
            //ColumnText ct = new ColumnText(overContent);
            //ct.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
            ////set the position of text in page.
            //ct.SetSimpleColumn(100, 100, 500, 400, 24, Element.ALIGN_RIGHT);
            //var chunk = new Chunk(txtFullNameArabic.Text + " Vivek test", tahomaFont);
            //ct.AddElement(chunk);


            //var ct = new ColumnText(overContent);
            //ct.Alignment = Element.ALIGN_LEFT;
            //ct.SetSimpleColumn(70, 36, PageSize.A4.Width - 36, PageSize.A4.Height - 300);
            //PdfPTable nTbl  = new PdfPTable(2);
            ////create column sizes 
            //Single[] rows= { 135.0F, 145.0F};
            ////set row width 
            //nTbl.SetTotalWidth(rows);

            //AddCellTablePDF("شـأة: بنك االمارات دبي الوطني", " اسم المنشـأة: بنك االمارات دبي الوطني", nTbl, false);
            //AddCellTablePDF("Full Name", txtFullNameEnglish.Text, nTbl, false);

            //nTbl.AddCell(" اسم المنشـأة: بنك االمارات دبي الوطني", fontNormal);
            //nTbl.AddCell(new Paragraph("HPOBM00017", FontFactory.GetFont("Arial", 15)));

            //coords x=300,y=300
            //  nTbl.WriteSelectedRows(0, 50, 40, 835, stamper.GetOverContent(1))
            //nTbl.WriteSelectedRows(0, 20, 100, 535, overContent);





            overContent.BeginText();
            overContent.SetTextMatrix(178, 337);
            overContent.SetFontAndSize(baseFont, 12);
            overContent.ShowText(txtFullNameEnglish.Text);
            overContent.EndText();

            overContent.BeginText();
            overContent.SetTextMatrix(178, 310);
            overContent.SetFontAndSize(baseFont, 12);
            overContent.ShowText(txtPassportNo.Text);
            overContent.EndText();

            overContent.BeginText();
            overContent.SetTextMatrix(163, 275);
            overContent.SetFontAndSize(baseFont, 12);
            overContent.ShowText("-"); //KAQ
            overContent.EndText();

            overContent.BeginText();
            overContent.SetTextMatrix(200, 249);
            overContent.SetFontAndSize(baseFont, 12);
            overContent.ShowText("-"); //EQ
            overContent.EndText();

            overContent.BeginText();
            overContent.SetTextMatrix(160, 221);
            overContent.SetFontAndSize(baseFont, 12);
            overContent.ShowText(dtpDateofBirth.Text);
            overContent.EndText();

            overContent.BeginText();
            overContent.SetTextMatrix(160, 195);
            overContent.SetFontAndSize(baseFont, 12);
            overContent.ShowText("-"); //POB
            overContent.EndText();

            overContent.BeginText();
            overContent.SetTextMatrix(220, 165);
            overContent.SetFontAndSize(baseFont, 12);
            overContent.ShowText("-"); //A & P OF R
            overContent.EndText();

            overContent.BeginText();
            overContent.SetTextMatrix(220, 155);
            overContent.SetFontAndSize(baseFont, 12);
            overContent.ShowText("-"); //CONTINUE
            overContent.EndText();

            overContent.BeginText();
            overContent.SetTextMatrix(220, 145);
            overContent.SetFontAndSize(baseFont, 12);
            overContent.ShowText("-"); //CONTINUE
            overContent.EndText();

            overContent.BeginText();
            overContent.SetTextMatrix(183, 109);
            overContent.SetFontAndSize(baseFont, 12);
            overContent.ShowText("-"); //INSURANCE
            overContent.EndText();

            overContent.BeginText();
            overContent.SetTextMatrix(225, 618);
            overContent.SetFontAndSize(baseFont, 12);
            overContent.ShowText("");
            overContent.EndText();

            PdfContentByte overContent3 = stamper.GetOverContent(3);

            if(pbPhoto.Image!=null)
            {
                MemoryStream ms = new MemoryStream();
                pbPhoto.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                byte[] buff = ms.GetBuffer();

                iTextSharp.text.Jpeg img;
                img = new iTextSharp.text.Jpeg(ms.ToArray());
                img.ScaleAbsolute(90, 30);
                img.SetAbsolutePosition(100, 570);
                overContent3.AddImage(img);
            }






            //using (System.IO.Stream inputImageStream = new System.IO.FileStream(Application.StartupPath + @"//images//test.jpg", FileMode.Open, FileAccess.Read, FileShare.Read))
            //using (System.IO.Stream inputImageStream = ImageToStream(pbPhoto.Image,
            //                           System.Drawing.Imaging.ImageFormat.Jpeg))
            //{
            //    iTextSharp.text.Image image = iTextSharp.text.Image.GetInstance(inputImageStream);
            //    image.SetAbsolutePosition(225, 635);
            //    image.ScaleToFit(100, 100);
            //    overContent.AddImage(image);
            //}


            stamper.Close();
            reader.Close();

            System.Diagnostics.Process.Start(filename);

        }

        private void ExportPDFS()
        {
            string _TempStr = "";
            
            PdfReader reader = new PdfReader(Application.StartupPath + @"\Template\Insured Service.pdf");
                        
            string filename = SaveFileDialog.FileName + @"C:\EIDSCAN\PDF\Insured Service EID_" + txtEIDNumber.Text + DateTime.Now.ToString(" ddMMyyyy hhmmss") + ".pdf";
            PdfStamper stamper = new PdfStamper(reader, new System.IO.FileStream(filename, System.IO.FileMode.Create));
            MessageBox.Show("Selected template save to PDF folder", "Export to PDF ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            PdfContentByte overContent = stamper.GetOverContent(1);

            string fontLoc = Application.StartupPath + @"\Fonts\arialuni.ttf";
            BaseFont baseFont = BaseFont.CreateFont(fontLoc, BaseFont.CP1257, BaseFont.EMBEDDED);
            iTextSharp.text.Font fontNormal = new iTextSharp.text.Font(FontFactory.GetFont(fontLoc, 12, iTextSharp.text.Font.NORMAL));

            iTextSharp.text.Font infoFont1 = iTextSharp.text.FontFactory.GetFont("Kalinga", 10, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#666")));
            iTextSharp.text.Font expHeadFond = iTextSharp.text.FontFactory.GetFont("Calibri (Body)", 12, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#000")));
            iTextSharp.text.pdf.PdfPTable modelInfoTable = new iTextSharp.text.pdf.PdfPTable(2);
            modelInfoTable.TotalWidth = 100f;
            modelInfoTable.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;

            iTextSharp.text.pdf.PdfPCell modelInfoCell0 = new iTextSharp.text.pdf.PdfPCell()
            {
                BorderWidthBottom = 1f,
                BorderWidthTop = 0f,
                BorderWidthLeft = 1f,
                BorderWidthRight = 1f
            };

            iTextSharp.text.Phrase mainPharse1 = new iTextSharp.text.Phrase();
            iTextSharp.text.Chunk mChunk1 = new iTextSharp.text.Chunk("First Name", infoFont1);
            mainPharse1.Add(mChunk1);
            modelInfoCell0.AddElement(mainPharse1);
            modelInfoCell0.Padding = 5;
            modelInfoTable.AddCell(modelInfoCell0);

            overContent.BeginText();
            overContent.SetTextMatrix(210, 547);
            overContent.SetFontAndSize(baseFont, 12);
            overContent.ShowText(txtFullNameEnglish.Text);// Name
            overContent.EndText();

            overContent.BeginText();
            overContent.SetTextMatrix(390, 480);
            overContent.SetFontAndSize(baseFont, 12);
            overContent.ShowText(dtpEIDIssueDate.Text); //Start date
            overContent.EndText();

            overContent.BeginText();
            overContent.SetTextMatrix(55, 480);
            overContent.SetFontAndSize(baseFont, 12);
            overContent.ShowText(txtEIDNumber.Text); //E-ID
            overContent.EndText();

            overContent.BeginText();
            overContent.SetTextMatrix(207, 270);
            overContent.SetFontAndSize(baseFont, 12);
            overContent.ShowText(txtFullNameArabic.Text); //Company Name
            overContent.EndText();

            overContent.BeginText();
            overContent.SetTextMatrix(207, 249);
            overContent.SetFontAndSize(baseFont, 12);
            overContent.ShowText(txtMobileNo.Text); //Tell No
            overContent.EndText();

            overContent.BeginText();
            overContent.SetTextMatrix(55, 193);
            overContent.SetFontAndSize(baseFont, 12);
            overContent.ShowText(txtUAENational.Text); //Nationality
            overContent.EndText();

            overContent.BeginText();
            overContent.SetTextMatrix(480, 193);
            overContent.SetFontAndSize(baseFont, 12);
            overContent.ShowText(dtpDateofBirth.Text); //DOB
            overContent.EndText();

            PdfContentByte overContent3 = stamper.GetOverContent(3);

            //if (pbPhoto.Image != null) //Signature image
            //{
            //    MemoryStream ms = new MemoryStream();
            //    pbPhoto.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
            //    byte[] buff = ms.GetBuffer();

            //    iTextSharp.text.Jpeg img;
            //    img = new iTextSharp.text.Jpeg(ms.ToArray());
            //    img.ScaleAbsolute(90, 30);
            //    img.SetAbsolutePosition(100, 570);
            //    overContent.AddImage(img);
            //}

            stamper.Close();
            reader.Close();

            System.Diagnostics.Process.Start(filename);

        }

        public Stream ImageToStream(System.Drawing.Image image, System.Drawing.Imaging.ImageFormat format)
        {
            MemoryStream ms = new MemoryStream();
            image.Save(ms, format);
            return ms;
        }

        private void addLinePDF(PdfPTable pTable)
        {
            iTextSharp.text.Font infoFont10 = iTextSharp.text.FontFactory.GetFont("Kalinga", 10, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#000")));
            iTextSharp.text.Phrase phrase = null;
            PdfPCell cell;
            phrase = new iTextSharp.text.Phrase(" ", infoFont10);
            cell = new PdfPCell(phrase);
            cell.BorderWidthLeft = 0;
            cell.BorderWidthRight = 0;
            cell.BorderWidthTop = 1;
            cell.BorderWidthBottom = 0;

            cell.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
            cell.BorderColorTop = iTextSharp.text.BaseColor.BLACK;
            cell.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
            cell.BorderColorBottom = iTextSharp.text.BaseColor.WHITE;
            pTable.AddCell(cell);
        }

        private void AddCellTablePDF(string fieldName, string fieldValue, PdfPTable pTable,bool pAddBoarderBottom)
        {
            iTextSharp.text.Phrase phrase = null;
            PdfPCell cell;

            string fontLoc = Application.StartupPath + @"\\fonts\\arabtype.ttf";

            //Font
            iTextSharp.text.Font infoFont10 = iTextSharp.text.FontFactory.GetFont(fontLoc, 10, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#000")));
            iTextSharp.text.Font infoFont10Bold = iTextSharp.text.FontFactory.GetFont(fontLoc, 10, 1, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#000")));
            iTextSharp.text.Font infoFont12 = iTextSharp.text.FontFactory.GetFont(fontLoc, 12, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#000")));
            iTextSharp.text.Font infoFont12Bold = iTextSharp.text.FontFactory.GetFont(fontLoc, 12, 1, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#000")));
            iTextSharp.text.Font infoFont14 = iTextSharp.text.FontFactory.GetFont(fontLoc, 14, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#000")));
            iTextSharp.text.Font infoFont14Bold = iTextSharp.text.FontFactory.GetFont(fontLoc, 14, 1, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#000")));

            iTextSharp.text.Font expHeadFond = iTextSharp.text.FontFactory.GetFont(fontLoc, 12, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#000")));

            phrase = new iTextSharp.text.Phrase(fieldName, infoFont10);
            cell = new PdfPCell(phrase);
            cell.PaddingTop = 10;
            cell.PaddingLeft = 5;
            cell.MinimumHeight = 30.0f;
            cell.BorderWidthTop = 0.5F;
            cell.BorderWidthLeft = 0.5F;
            cell.BorderWidthRight = 0.5F;
            if (pAddBoarderBottom)
                cell.BorderWidthBottom = 0.5F;
            else
                cell.BorderWidthBottom = 0.0F;

            pTable.AddCell(cell);

            phrase = new iTextSharp.text.Phrase(fieldValue, infoFont10Bold);
            cell = new PdfPCell(phrase);
            cell.PaddingTop = 10;
            cell.PaddingLeft = 5;
            cell.MinimumHeight = 30.0f;
            cell.BorderWidthTop = 0.5F;
            cell.BorderWidthLeft = 0.0F;
            cell.BorderWidthRight = 0.5F;
            if (pAddBoarderBottom)
                cell.BorderWidthBottom = 0.5F;
            else
                cell.BorderWidthBottom = 0.0F;
            pTable.AddCell(cell);
        }

        private void btnExportToPDF_Click(object sender, EventArgs e)
        {
            if (RBtnContractPDF.Checked == true)
            {
                try
                {
                    ExportPDF();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
            else if (RBtnInsuredServicePDF.Checked == true)
            {
                try
                {
                    ExportPDFS();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
            else
            {
                MessageBox.Show("Please Choice Template Option", "Export to PDF ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        //private void button1_Click(object sender, EventArgs e)
        //{
        //    this.Close();
        //}

        //Not using
        private void ExportPDF_Shijo() 
        {
            //string filename = "";
            //filename = @"E:\IDVision\Shinoj\Desktop SVS\Temp\" + "222" + ".pdf";
            //iTextSharp.text.Document doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 25f, 25f, 25f, 25f);
            //iTextSharp.text.pdf.PdfWriter writer =
            //iTextSharp.text.pdf.PdfWriter.GetInstance(doc, new System.IO.FileStream(filename, System.IO.FileMode.Create));
            //doc.Open();
            //// iTextSharp.text.Font mainFont = iTextSharp.text.FontFactory.GetFont("Segoe UI", 22, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#999")));
            //iTextSharp.text.Font infoFont1 = iTextSharp.text.FontFactory.GetFont("Kalinga", 10, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#666")));
            //iTextSharp.text.Font infoFont1Bold = iTextSharp.text.FontFactory.GetFont("Kalinga", 10, 1, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#666")));
            //iTextSharp.text.Font expHeadFond = iTextSharp.text.FontFactory.GetFont("Calibri (Body)", 12, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#000")));
            //iTextSharp.text.pdf.PdfContentByte contentByte = writer.DirectContent;

            //iTextSharp.text.Image image = iTextSharp.text.Image.GetInstance(@"E:\IDVision\Shinoj\SourceCodes\Al Tayer\EIDScanV2\bin\Debug\al-tayer-logo.jpg");
            //image.Alignment = iTextSharp.text.Image.ALIGN_CENTER;
            //image.WidthPercentage = 100.0f;
            //doc.Add(image);

            //iTextSharp.text.pdf.PdfPTable pTable = new iTextSharp.text.pdf.PdfPTable(1);
            //pTable.TotalWidth = 100f;
            //iTextSharp.text.pdf.PdfPCell pCell = new iTextSharp.text.pdf.PdfPCell();
            //pCell.BorderWidth = 0;
            //pTable.AddCell(pCell);
            //doc.Add(pTable);

            //iTextSharp.text.pdf.PdfPTable modelInfoTable = new iTextSharp.text.pdf.PdfPTable(2);
            ////modelInfoTable.
            //int addcell = 0;
            //float widthtop = 1f;

            //modelInfoTable.WidthPercentage = 100.0f;
            //modelInfoTable.HorizontalAlignment = iTextSharp.text.Element.ALIGN_LEFT;
            //iTextSharp.text.pdf.PdfPCell modelInfoCell1 = new iTextSharp.text.pdf.PdfPCell()
            //{
            //    BorderWidthBottom = 1f,
            //    BorderWidthTop = widthtop,
            //    BorderWidthLeft = 0f,
            //    BorderWidthRight = 1f
            //};

            //iTextSharp.text.pdf.PdfPCell modelInfoCell0 = new iTextSharp.text.pdf.PdfPCell()
            //{
            //    BorderWidthBottom = 1f,
            //    BorderWidthTop = widthtop,
            //    BorderWidthLeft = 1f,
            //    BorderWidthRight = 1f
            //};

            //iTextSharp.text.Phrase mainPharse1 = new iTextSharp.text.Phrase();
            //iTextSharp.text.Chunk mChunk1 = new iTextSharp.text.Chunk("First Name", infoFont1);
            //mainPharse1.Add(mChunk1);
            //modelInfoCell0.AddElement(mainPharse1);
            //modelInfoCell0.Padding = 5;
            //modelInfoTable.AddCell(modelInfoCell0);

            //iTextSharp.text.Phrase mainPharse = new iTextSharp.text.Phrase();

            //iTextSharp.text.Chunk mChunk = new iTextSharp.text.Chunk("Shinoj", infoFont1Bold);
            //mainPharse.Add(mChunk);

            //modelInfoCell1.AddElement(mainPharse);
            //modelInfoCell1.Padding = 5;
            //modelInfoTable.AddCell(modelInfoCell1);

            //doc.Add(modelInfoTable);
            //doc.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void TestBtn_Click(object sender, EventArgs e)
        {
            //SaveFileDialog fd;
            //fd = new SaveFileDialog();
            ////fd.FileName = "Contract EID_" + txtEIDNumber.Text + DateTime.Now.ToString(" ddMMyyyy hhmmss") + ".pdf";
            //fd.Filter = "PDF Files (*.pdf)|*.pdf";
            //fd.FilterIndex = 1;
            //fd.ShowDialog();
        }


        //private void button2_Click(object sender, EventArgs e)
        //{
        //    StringBuilder sb;
        //    sb = new StringBuilder();
        //    String drStr;

        //    //string IDNumber, EIDIssueDate, EIDExpiryDate, FullNameEnglish, NationalityEnglish;
        //    //string DateofBirth, PassportNumber, MobileNumber, Email, PassportCountryEnglish;
        //    //string PassportIssueDate, PassportExpiryDate, CompanyNameEnglish, VisaIssueDate;
        //    //string VisaExpiryDate, EmployeeSalary;

        //    sb.Append("IDNumber, EIDIssueDate, EIDExpiryDate, FullNameEnglish, NationalityEnglish,");
        //    sb.Append("DateofBirth, PassportNumber, MobileNumber, Email, PassportCountryEnglish,");
        //    sb.Append("PassportIssueDate, PassportExpiryDate, CompanyNameEnglish, VisaIssueDate,");
        //    sb.Append("VisaExpiryDate, EmployeeSalary");

        //    sb.AppendLine("");

        //    sb.Append(txtEIDNumber.Text + "," + (dtpEIDIssueDate.Checked ? dtpEIDIssueDate.Text:"") + "," + (dtpEIDExpiryDate.Checked ? dtpEIDExpiryDate.Text : "") + "," + txtFullNameEnglish.Text + "," + txtUAENational.Text + ", ");
        //    sb.Append((dtpDateofBirth.Checked ? dtpDateofBirth.Text : "") + ", " + txtPassportNo.Text + ", " + txtMobileNo.Text + ", " + txtEmail.Text + ", " + txtPassportCountry.Text + ",");
        //    //sb.Append((dtpPassportIssueDate.Checked ? dtpPassportIssueDate.Text : "") + ", " + (dtpPassportExpiryDate.Checked ? dtpPassportExpiryDate.Text : "") + ", " + txtCompanyName.Text + ", " + (dtpVisaIssueDate.Checked ? dtpVisaIssueDate.Text : "") + ",");

        //    string filename = Application.StartupPath + "/" + "CSV" + "/" + DateTime.Now.ToString("ddMMMyyyyHHmmss") + ".csv";

        //    StreamWriter sw = new StreamWriter(filename);
        //    sw.Write(sb.ToString());
        //    sw.Close();

        //    System.Diagnostics.Process.Start(filename);

        //}
    }

}
