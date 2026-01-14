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

namespace EIDScanV2
{
    public partial class frmAlTayer : Form
    {

        private CardPublicData pb1;
        public frmAlTayer(CardPublicData pb2)
        {
            InitializeComponent();
            pb1 = pb2;
        }

        private void frmAlTayer_Load(object sender, EventArgs e)
        {
            string value = "";

            //First Name
            value = GetValueFromID("Full Name English");
            txtFirstName.Text = value.Remove(value.IndexOf(' '));

            //MiddleName
            value = GetValueFromID("Full Name English");
            value = value.Remove(0, (value.IndexOf(' ') + 1)).TrimStart(new char[1] { ' ' });
            if (value.Contains(' '))
                txtMiddleName.Text = value.Remove(value.IndexOf(' '));
            else
                txtMiddleName.Text = value;

            //Last Name
                value = GetValueFromID("Full Name English");
                string nvalue = value.Remove(0, (value.IndexOf(' ') + 1)).TrimStart(new char[1] { ' ' });
            if (!nvalue.Contains(' '))
                txtLastName.Text = nvalue;
            else
                txtLastName.Text = nvalue.Remove(0, nvalue.IndexOf(' ')).TrimStart(new char[1] { ' ' });

            //Email
            value = GetValueFromID("Home Email");
            if (value == "") { value = GetValueFromID("Work Email"); }
            txtEmail.Text = value;

            //Name on Passport
            value = GetValueFromID("Full Name English");
            txtNameOnPassport.Text = value;

            //Passport No
            value = GetValueFromID("Passport Number");
            txtPassportNo.Text = value;

            //Passport Expiry
            value = GetValueFromID("Passport Expiry Date");
            txtPassportExpiry.Text = value;

            //UAE National
            value = GetValueFromID("Nationality");
            txtUAENational.Text = value;

            //EID Number
            value = GetValueFromID("ID Number");
            txtEIDNumber.Text = value;

            //Gender
            value = GetValueFromID("Gender");
            txtGender.Text = value;

            //DOB
            value = GetValueFromID("Date Of Birth");
            txtDOB.Text = value;

            //Marital Status
            value = GetValueFromID("Marital Status");
            txtMaritalStatus.Text = value;

            //Educational Qualification
            value = GetValueFromID("Degree Description English");
            txtEducationalQualification.Text = value;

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
            string _TempStr="";
            string filename =Application.StartupPath  +"/" + "PDF" + "/" + txtEIDNumber.Text + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf" ;

            iTextSharp.text.Document document = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 25f, 25f, 25f, 25f);
            iTextSharp.text.pdf.PdfWriter writer =
            iTextSharp.text.pdf.PdfWriter.GetInstance(document, new System.IO.FileStream(filename, System.IO.FileMode.Create));

            MemoryStream ms = new MemoryStream();
            //PdfWriter writer = PdfWriter.GetInstance(document, ms); //efr
            PdfContentByte cb;

            PdfPTable table;
            PdfPCell cell;   

            document.Open();
            cb = writer.DirectContent;

            //Add logo
            //string sImgPath =Application.StartupPath + @"\al-tayer-logo.jpg";
            //iTextSharp.text.Image pic = iTextSharp.text.Image.GetInstance(sImgPath);
            //pic.ScaleAbsolute(110, 40);
            //pic.Alignment = iTextSharp.text.Image.ALIGN_CENTER;
            //document.Add(pic);

            //Add Line
            table = new PdfPTable(1);
            table.WidthPercentage = 100.0F;
            addLinePDF(table);
            document.Add(table);

            //Details
            table = new PdfPTable(2);
            table.WidthPercentage = 100.0F;
            table.HorizontalAlignment = 1;
            table.SpacingBefore = 9.0F;

            AddCellTablePDF("First Name", txtFirstName.Text,table,false);
            AddCellTablePDF("Middle Name", txtMiddleName.Text, table, false);
            AddCellTablePDF("Last Name", txtLastName.Text, table, false);
            AddCellTablePDF("Email", txtEmail.Text, table, false);
            AddCellTablePDF("Name on Passport", txtNameOnPassport.Text, table, false);
            AddCellTablePDF("Passport Number", txtPassportNo.Text, table, false);
            AddCellTablePDF("Passport Expiry", txtPassportExpiry.Text, table, false);
            AddCellTablePDF("Nationality", txtUAENational.Text, table, false);
            AddCellTablePDF("Emirates ID Number", txtEIDNumber.Text, table, false);
            AddCellTablePDF("Gender", txtGender.Text, table, false);
            AddCellTablePDF("Date of Birth", txtDOB.Text, table, false);
            AddCellTablePDF("Marital Status", txtMaritalStatus.Text, table, false);
            AddCellTablePDF("Educational Qualification", txtEducationalQualification.Text, table, true);

            document.Add(table);

            document.Close();

            System.Diagnostics.Process.Start(filename);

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

            //Font
            iTextSharp.text.Font infoFont10 = iTextSharp.text.FontFactory.GetFont("Kalinga", 10, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#000")));
            iTextSharp.text.Font infoFont10Bold = iTextSharp.text.FontFactory.GetFont("Kalinga", 10, 1, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#000")));
            iTextSharp.text.Font infoFont12 = iTextSharp.text.FontFactory.GetFont("Kalinga", 12, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#000")));
            iTextSharp.text.Font infoFont12Bold = iTextSharp.text.FontFactory.GetFont("Kalinga", 12, 1, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#000")));
            iTextSharp.text.Font infoFont14 = iTextSharp.text.FontFactory.GetFont("Kalinga", 14, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#000")));
            iTextSharp.text.Font infoFont14Bold = iTextSharp.text.FontFactory.GetFont("Kalinga", 14, 1, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#000")));

            iTextSharp.text.Font expHeadFond = iTextSharp.text.FontFactory.GetFont("Calibri (Body)", 12, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#000")));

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
            try
            {
                ExportPDF();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //Not using
        private void ExportPDF_Shijo() 
        {
            string filename = "";
            filename = @"E:\IDVision\Shinoj\Desktop SVS\Temp\" + "222" + ".pdf";
            iTextSharp.text.Document doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 25f, 25f, 25f, 25f);
            iTextSharp.text.pdf.PdfWriter writer =
            iTextSharp.text.pdf.PdfWriter.GetInstance(doc, new System.IO.FileStream(filename, System.IO.FileMode.Create));
            doc.Open();
            // iTextSharp.text.Font mainFont = iTextSharp.text.FontFactory.GetFont("Segoe UI", 22, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#999")));
            iTextSharp.text.Font infoFont1 = iTextSharp.text.FontFactory.GetFont("Kalinga", 10, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#666")));
            iTextSharp.text.Font infoFont1Bold = iTextSharp.text.FontFactory.GetFont("Kalinga", 10, 1, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#666")));
            iTextSharp.text.Font expHeadFond = iTextSharp.text.FontFactory.GetFont("Calibri (Body)", 12, new iTextSharp.text.BaseColor(System.Drawing.ColorTranslator.FromHtml("#000")));
            iTextSharp.text.pdf.PdfContentByte contentByte = writer.DirectContent;

            iTextSharp.text.Image image = iTextSharp.text.Image.GetInstance(@"E:\IDVision\Shinoj\SourceCodes\Al Tayer\EIDScanV2\bin\Debug\al-tayer-logo.jpg");
            image.Alignment = iTextSharp.text.Image.ALIGN_CENTER;
            image.WidthPercentage = 100.0f;
            doc.Add(image);

            iTextSharp.text.pdf.PdfPTable pTable = new iTextSharp.text.pdf.PdfPTable(1);
            pTable.TotalWidth = 100f;
            iTextSharp.text.pdf.PdfPCell pCell = new iTextSharp.text.pdf.PdfPCell();
            pCell.BorderWidth = 0;
            pTable.AddCell(pCell);
            doc.Add(pTable);

            iTextSharp.text.pdf.PdfPTable modelInfoTable = new iTextSharp.text.pdf.PdfPTable(2);
            //modelInfoTable.
            int addcell = 0;
            float widthtop = 1f;

            modelInfoTable.WidthPercentage = 100.0f;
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
            iTextSharp.text.Chunk mChunk1 = new iTextSharp.text.Chunk("First Name", infoFont1);
            mainPharse1.Add(mChunk1);
            modelInfoCell0.AddElement(mainPharse1);
            modelInfoCell0.Padding = 5;
            modelInfoTable.AddCell(modelInfoCell0);

            iTextSharp.text.Phrase mainPharse = new iTextSharp.text.Phrase();

            iTextSharp.text.Chunk mChunk = new iTextSharp.text.Chunk("Shinoj", infoFont1Bold);
            mainPharse.Add(mChunk);

            modelInfoCell1.AddElement(mainPharse);
            modelInfoCell1.Padding = 5;
            modelInfoTable.AddCell(modelInfoCell1);

            doc.Add(modelInfoTable);
            doc.Close();
        }


    }

}
