using System;
using System.Collections.Generic;
using System.Text;
using System.Data ;
using System.Collections;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using System.Data.OleDb;
using System.Drawing.Imaging;
using System.Data.Odbc;
using Ini;
using System.Runtime.Serialization;
using OAKControls;

namespace EIDAutoPoppulate.ODBC
{
    [Serializable()]
    public class DataSource : ISerializable
    {
        private string _connectionString = "";

        private string _query = "";
        private string _custquery = "";
        public string database = "";
        public string connectionStringPart = "";
        [NonSerialized()]
        public int currentRecord = -1;
        public int currentRecord_PrintSelction = 0;
        [NonSerialized()]
        private DataTable dataContainer;

        public IDbConnection con;
        public bool PKFieldExists = false;

        public ArrayList tblArray;
        public ArrayList fldArray;
        public List<fieledStructure> fieldList;
        //public PKField PKFieldObj
        //{
        //    get {return _PKFieldObj; }
        //    set { _PKFieldObj = value;
        //    if (_PKFieldObj.PKType == null)
        //    {
        //    }
        //    }
        //}
        public PKField PKFieldObj = new PKField();

        [Serializable()]
        public struct PKField
        {
            public string PKName;
            public string PKValue;
            private string _PKType;
            public string PKType
            {
                get {
                    if (_PKType == null)
                    {
                    }
                    return _PKType; }
                set
                {
                    _PKType = value;
                    if (_PKType == null)
                    {
                    }
                }
            }
            
        }

        public struct LViewItemImageDetails
        {
            public string name;
            public int rowIndex;
            public byte[] imageByte;

        }
        public enum CameraType
        {
            DirectShow = 0,
            Twain = 1,
            Fingerprint=2,
            Signature=3
        }
        public enum CameraType2
        {
            DirectShow = 0,
            Twain = 1
        }
        private string _datasourcename = "";
        public string DataSourceName
        {
            get { return _datasourcename; }
            set { _datasourcename = value; }
        }
        private List<Column> photoFieldList = new List<Column>();
        public List<Column> PhotoFieldList
        {
            get
            {
                return photoFieldList;
            }
            set
            {
                photoFieldList = value;
            }

        }
        //private List<FingerprintInfo> _FingerprintSourceList = new List<FingerprintInfo>();
        //public List<FingerprintInfo> FingerprintSourceList
        //{
        //    get
        //    {
        //        return _FingerprintSourceList;
        //    }
        //    set
        //    {
        //        _FingerprintSourceList = value;
        //    }
        //}
        //private List<ImageSourceInfo> _ImageSourceList = new List<ImageSourceInfo>();
        //public List<ImageSourceInfo> ImageSourceList
        //{
        //    get
        //    {
        //        return _ImageSourceList;
        //    }
        //    set
        //    {
        //        _ImageSourceList = value;
        //    }
        //}

        //private List<SignatureInfo> _SignatureSourceList = new List<SignatureInfo>();
        //public List<SignatureInfo> SignatureSourceList
        //{
        //    get
        //    {
        //        return _SignatureSourceList;
        //    }
        //    set
        //    {
        //        _SignatureSourceList = value;
        //    }
        //}
        private List<Column> textFieldList = new List<Column>();
        public List<Column> TextFieldList
        {
            get
            {
                return textFieldList;
            }
            set
            {
                textFieldList = value;
            }
        }
        //For Enabling Multiselect feature
        private bool _MultiSelect = false;
        public bool MultiRowSelect
        {
            get
            {
                return _MultiSelect;
            }
            set
            {
                _MultiSelect = value;

            }
        }
        private ArrayList _ListRowIndex = new ArrayList();
        public ArrayList ListRowIndexes
        {
            get
            {
                return _ListRowIndex;
            }
            set
            {
                _ListRowIndex = value;

            }
        }
        // End Multiselect feature
        private List<QueryClass> querryArray = new List<QueryClass>();
        public List<QueryClass> QuerryList
        {
            get
            {
                return querryArray;
            }
            set
            {
                querryArray = value;
            }
        }



        public List<LViewImage> imageList = new List<LViewImage>();

        List<LViewItemImageDetails> ImageDetalisList = new List<LViewItemImageDetails>();      //For Storing Image details of listviewItem

        private string _PKFieldName = "Person_ID";
        public string PKFieldName
        {
            get { return _PKFieldName; }
            set {
                _PKFieldName = value;

                if (this.PKFieldObj.PKValue == null)
                {
                }
            }
        }


        public DataSource ( )
        {
            PKField temp = new PKField();
            temp.PKName = "Person_ID";
            temp.PKType = "System.String";
            this.PKFieldObj = temp;
          
        }

        public struct LViewImage
        {
            public int imageListindex;
            public int row;
            public int column;
            public byte[] imageByte;
        }

        public struct FieldValues
        {
            public string Name;
            public object Value;
            public string type;
        }
        //public struct SignatureDetails
        //{
        //    private Color _LineColor;
        //    private string _LineWidth;
        //    private string _ImageWidth;
        //    private string _ImageHeight;
        //    private System.Drawing.Imaging.ImageFormat _ImageFormat;
        //    private string _ImageAspectRatio;

        //    public Color LineColor
        //    {
        //        get
        //        {
        //            return _LineColor;
        //        }
        //        set
        //        {
        //            _LineColor = value;
        //        }
        //    }
        //    public string LineWidth
        //    {
        //        get
        //        {
        //            return _LineWidth;
        //        }
        //        set
        //        {
        //            _LineWidth = value;
        //        }
        //    }

        //    public string ImageWidth
        //    {
        //        get
        //        {
        //            return _ImageWidth;
        //        }
        //        set
        //        {
        //            _ImageWidth = value;
        //        }
        //    }
        //    public string ImageHeight
        //    {
        //        get
        //        {
        //            return _ImageHeight;
        //        }
        //        set
        //        {
        //            _ImageHeight = value;
        //        }
        //    }

        //    public System.Drawing.Imaging.ImageFormat ImageFormat
        //    {
        //        get
        //        {
        //            return _ImageFormat;
        //        }
        //        set
        //        {
        //            _ImageFormat = value;
        //        }
        //    }
        //    public string ImageAspectRatio
        //    {
        //        get
        //        {
        //            return _ImageAspectRatio;
        //        }
        //        set
        //        {
        //            _ImageAspectRatio = value;
        //        }
        //    }
        //}

        public struct fieledStructure
        {
            public string _Name;
            public string type;

            public string Name
            {
                get
                {
                    return _Name;
                }
                set
                {
                    _Name = value;
                }
            }
            public string Type
            {
                get
                {
                    return type;
                }
                set
                {
                    type = value;
                }
            }
            //System.Type typeName;

            //public TypeCode GetTypecode ( )
            //{
            //    return System.Type.GetTypeCode(typeName);
            //}
        } ;
        /// <summary>
        /// 
        /// Get/Set the document's license details
        /// </summary>
        /// 
        private bool _keyPresent = false;
        public bool KeyPresent
        {
            get
            {
                return _keyPresent;
            }
            set
            {
                _keyPresent = value;

            }
        }

        /// <summary>
        /// 
        /// Get/Set the Software version details
        /// </summary>
        /// 
        private int _Version = 0;    //0: Demo  ,1:Lite  , 2: Professional
        public int Version
        {
            get
            {
                return _Version;
            }
            set
            {
                _Version = value;

            }
        }
        private int userLevel = 0;
        public int UserLevel
        {
            get
            {
                return userLevel;
            }
            set
            {
                userLevel = value;
            }
        }

        private string[] _Permissions;
        public string[] Permissions
        {
            get
            {
                return _Permissions;
            }
            set
            {
                _Permissions = value;
            }
        }

        private bool _EnablePrintStatus = false;
        public bool EnablePrintStatus
        {
            get
            {
                return _EnablePrintStatus;
            }
            set
            {
                _EnablePrintStatus = value;

            }
        }


        private string _DateTimeField_PStatus = "";
        public string DateTimeField_PStatus
        {
            get
            {
                return _DateTimeField_PStatus;
            }
            set
            {
                _DateTimeField_PStatus = value;

            }
        }

        private string _TextField_PStatus = "";
        public string TextField_PStatus
        {
            get
            {
                return _TextField_PStatus;
            }
            set
            {
                _TextField_PStatus = value;

            }
        }

        private bool _MarkAllStatus = false;
        public bool MarkAllStatus
        {
            get
            {
                return _MarkAllStatus;
            }
            set
            {
                _MarkAllStatus = value;

            }
        }

        private bool _UnMarkAllStatus = false;
        public bool UnMarkAllStatus
        {
            get
            {
                return _UnMarkAllStatus;
            }
            set
            {

                _UnMarkAllStatus = value;

            }
        }

        //private bool _UseInputForm = false;
        //public bool UseInputForm
        //{
        //    get
        //    {
        //        return _UseInputForm;
        //    }
        //    set
        //    {

        //        _UseInputForm = value;

        //    }
        //}

        private ArrayList _Fields;
        public ArrayList Fields
        {
            get
            {
                return _Fields;
            }
            set
            {
                _Fields = value;
            }
        }

        private bool _IsPhotoIncluded = true;
        public bool IsPhotoIncluded
        {
            get
            {
                return _IsPhotoIncluded;
            }
            set
            {
                _IsPhotoIncluded = value;
            }
        }


        private string _NumberOfRecords = "";
        public string NumberOfRecords
        {
            get
            {
                return _NumberOfRecords;
            }
            set
            {
                _NumberOfRecords = value;
            }
        }


        private bool _IsDirty = false;
        public bool IsDirty
        {
            get
            {
                return _IsDirty;
            }
            set
            {
                _IsDirty = value;
            }
        }




        //private string folderPath = "";
        //public string FolderPath
        //{
        //    get
        //    {
        //        return folderPath;
        //    }
        //    set
        //    {
        //        folderPath = value;
        //    }
        //}

        private bool _UseCustomQuery = false;
        public bool UseCustomQuery
        {
            get
            {
                return _UseCustomQuery;
            }
            set
            {
                _UseCustomQuery = value;
            }
        }

        private List<Column> _ColumnList;
        public List<Column> ColumnList
        {
            get
            {
                return _ColumnList;
            }
            set
            {
                _ColumnList = value;
            }
        }

        private List<fieledStructure> _FieldsList;
        public List<fieledStructure> FieldsList
        {
            get
            {
                return _FieldsList;
            }
            set
            {
                _FieldsList = value;
            }
        }

        private string _DSN = "InstaID";
        public string DSN
        {
            get
            {
                return _DSN;
            }
            set
            {

                _DSN = value;

            }
        }

        private DSNType _DataSourseType = DSNType.Access;
        public DSNType DataSourseType
        {
            get
            {
                return _DataSourseType;
            }
            set
            {

                _DataSourseType = value;

            }
        }

        private string _UID = "";
        public string UID
        {
            get
            {
                return _UID;
            }
            set
            {

                _UID = value;

            }
        }
        private string _PWD = "";
        public string PWD
        {
            get
            {
                return _PWD;
            }
            set
            {

                _PWD = value;

            }
        }

        private string _TableName = "tbl_PERSON";
        public string TableName
        {
            get
            {
                return _TableName;
            }
            set
            {

                _TableName = value;

                //Query = "select ";
                //for (int i = 0; i < Fields.Count; i++)
                //{
                //    Query += Fields[i] + ",";
                //}
                //Query = Query.TrimEnd(new char[] {','}) +  " from " + _TableName;
            }
        }

        /// <summary>
        /// Get/Set the connection string used with the control
        /// </summary>
        public string connectionString
        {
            get
            {
                return _connectionString;
            }
            set
            {
                _connectionString = value;
                //if (con.State == ConnectionState.Open)
                //    con.Close();
                //con.ConnectionString = value;
            }
        }
        public string ConnectionString
        {
            get
            {
                return _connectionString;
            }
            set
            {
                _connectionString = value;
                //if (con.State == ConnectionState.Open)
                //    con.Close();
                //con.ConnectionString = value;
            }
        }
        /// <summary>
        /// Get/Set the query to execute on the database 
        /// </summary>
        public string Query
        {
            get
            {
                return _query;
            }
            set
            {
                _query = value;
            }
        }

        public string custQuery
        {
            get
            {
                return _custquery;
            }
            set
            {
                _custquery = value;
            }
        }

        /// <summary>
        /// Get/Set the sorting order in query to execute on the database 
        /// </summary>
        private string _SortOrder = "";
        public string SortOrder
        {
            get
            {
                return _SortOrder;
            }
            set
            {
                _SortOrder = value;
            }
        }


        private string _customQuery = "";

        public string CustomQuery
        {
            get
            {
                return _customQuery;
            }
            set
            {
                _customQuery = value;
            }
        }
        private string _customQuery1 = "";

        public string CustomQuery1
        {
            get
            {
                return _customQuery1;
            }
            set
            {
                _customQuery1 = value;
            }
        }
        private string _customQuery2 = "";

        public string CustomQuery2
        {
            get
            {
                return _customQuery2;
            }
            set
            {
                _customQuery2 = value;
            }
        }
        private string _customQuery3 = "";

        public string CustomQuery3
        {
            get
            {
                return _customQuery3;
            }
            set
            {
                _customQuery3 = value;
            }
        }
        //public abstract string DisplayName
        //{
        //    get;
        //}
        //public abstract void GetTables ();
        //public abstract void cmdOpen ( IDbCommand cmdFunction );
        //public abstract void cmdClose ( IDbCommand cmdFunction );
        //public abstract void connCheck ( );

        ////public abstract void LoadDatabseToListView ( );
        //public abstract void FillTreeView ( TreeViewMS.TreeViewMS treeViewMS1);
        ////public abstract bool save_Employee ( BizDraw.Employee.Employee employee );
        //public abstract bool save_ToDatabase ( List<FieldValues> FSValues );
        //public abstract bool DeleteRecordFromDatabase(string PKValue);
        //public abstract void GetTableFields ( string tabNode );
        ////public abstract void LoadFieldList ( );
        //public abstract List<fieledStructure> GetCurrentFields ( string tabNode, string[] array );
        //public abstract Bitmap GetPhoto ( string field );

        /// <summary>
        /// Return a new (not opened) conenction
        /// </summary>
        /// <returns></returns>
        //public abstract IDbConnection GetConnection();

        ///// <summary>
        ///// Return a new (not opened) conenction
        ///// </summary>
        ///// <returns></returns>
        //public abstract IDbDataAdapter GetAdatpter();

        /// <summary>
        /// Return the value of the specified fillColor in the current row
        /// </summary>
        /// <param name="fillColor">fillColor's name</param>
        /// <returns></returns>
        public string GetValue ( string field )
        {
            try
            {
                if (dataContainer == null)
                {
                    BeginInitialize();
                }
                object result = dataContainer.Rows[currentRecord][field];
                if (result == DBNull.Value)
                    return string.Empty;
                else
                    return result.ToString();
            }
            catch (Exception)
            {
                return "";
            }
        }

        public string GetValue(string field,int recordNum)
        {
            try
            {
                if (dataContainer == null)
                {
                    BeginInitialize();
                }
                object result = dataContainer.Rows[recordNum][field];
                if (result == DBNull.Value)
                    return string.Empty;
                else
                    return result.ToString().Trim();
            }
            catch (Exception)
            {
                return "";
            }
        }


        public DataTable GetValueFromDatabase ( string pkFieldName, string pkFieldValue, string pkFieldType )
        {
            DataTable dt = new DataTable();
            OdbcCommand cmd = new OdbcCommand();

            ArrayList tblArray = new ArrayList();
            OdbcConnection conn = new OdbcConnection(connectionString);
            string tableTemp = "";

            try
            {

                cmd = new OdbcCommand();
                string query = "";

                if (this.DataSourseType == DSNType.Excel)
                    tableTemp = "[" + this.TableName + "]";
                else
                    tableTemp = this.TableName;

                if (IsString(pkFieldType))
                    query = "select * from " + tableTemp + " where " + pkFieldName + "='" + pkFieldValue + "'";
                else
                    query = "select * from " + tableTemp + " where " + pkFieldName + "=" + pkFieldValue;

                cmd = new OdbcCommand(query, conn);

                conn.Open();
                OdbcDataReader dr;
                dr = cmd.ExecuteReader();
                dt = new DataTable();
                dt.Load(dr);



            }
            catch (Exception)
            {
            }
            finally
            {
                conn.Close();
            }
            return dt;
        }

        public void ConnectTODSN ( string ConnectionString )
        {

        }

        public bool DeleteRecordFromDatabase ( PKField PKFieldObj )
        {
            OdbcConnection conn = new OdbcConnection(this.connectionString);
            OdbcCommand com = conn.CreateCommand();

            string tableTemp = "";

            if (this.DataSourseType == DSNType.Excel)
                tableTemp = "[" + this.TableName + "]";
            else
                tableTemp = this.TableName;

            try
            {
                //cmdOpen(com);
                conn.Open();

                if (IsString(PKFieldObj.PKType))
                    com.CommandText = "Delete from " + tableTemp + " where " + PKFieldName + "='" + PKFieldObj.PKValue + "'";
                else
                    com.CommandText = "Delete from " + tableTemp + " where " + PKFieldName + "=" + PKFieldObj.PKValue;
                com.ExecuteNonQuery();

            }
            catch (Exception exp)
            {
                return false;
            }
            finally
            {
                conn.Close();
            }
            return true;
        }
        //        //public overri

        //public void RunQuery ( string query)
        //{
        //    string tableName,fulQuery;

        //    OdbcConnection conn;
        //    try
        //    {

        //        fulQuery = this.Query + " where " + query;



        //         //FillListViewFromDataReader(l




        //        con.Close();
        //    }
        //    catch (Exception ex)
        //    {
        //        //MessageBox.Show(ex.Message);
        //    }
        //    //return fieldList;
        //}


        private bool ISBoolean ( string typeString )
        {
            bool result = false;
            switch (typeString)
            {

                case "System.Boolean":
                result = true;
                break;
                default:

                break;
            }
            return result;

        }
        private bool ISDateTime ( string typeString )
        {
            bool result = false;
            switch (typeString)
            {

                case "System.DateTime":
                result = true;
                break;
                default:

                break;
            }
            return result;

        }

        private bool IsString ( string typeString )
        {
            bool result = false;
            switch (typeString)
            {
                case "System.String":
                result = true;
                break;
                default:

                break;
            }
            return result;
        }

        private bool IsNumber ( string typeString )
        {
            bool result = false;
            switch (typeString)
            {
                case "System.Int16":
                case "System.Int32":
                case "System.Double":
                result = true;
                break;
                default:

                break;
            }
            return result;
        }

        public List<fieledStructure> GetCurrentFields ( string[] array )
        {
            string tableName;
            OdbcConnection conn;
            fieledStructure fieldStruct = new fieledStructure();
            fieldList = new List<fieledStructure>();
            try
            {
                
                DSNType dSNType = this.DataSourseType;
                tableName = this.TableName;
                OdbcCommand cmd = new OdbcCommand();
                ArrayList tblArray = new ArrayList();
                conn = new OdbcConnection(connectionString);

                if (dSNType == DSNType.Excel)
                    cmd = new OdbcCommand("select * from [" + tableName + "]", conn);
                else
                    cmd = new OdbcCommand("select * from " + tableName, conn);
                conn.Open();

                OdbcDataReader dr;
                dr = cmd.ExecuteReader();
                DataTable schTable = dr.GetSchemaTable();

                fldArray = new ArrayList();
                foreach (string str in array)
                {
                    DataRow[] datRow = schTable.Select("ColumnName = '" + str + "'");
                    if (datRow != null & datRow.Length > 0)
                    {
                        fieldStruct.Name = str;
                        //fieldStruct.type = ((OdbcType)System.Convert.ToInt32(datrow["ProviderType"].ToString())).ToString();
                        fieldStruct.type = datRow[0]["DataType"].ToString();
                        fieldList.Add(fieldStruct);
                        //datRow[0][""]
                    }
                }


                con.Close();
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }
            return fieldList;
        }

        //public void FillTextFields (ComboBox combo )
        //{
        //   // List<Column> columnlist = new List<Column>();
        //   //columnlist= this.GetTextFields();
        //   //for (int i = 0; i < columnlist.Count; i++)
        //   //{
        //   //    combo.Items.Add(
        //   //}



        //}


        public void LoadFieldList ( )
        {
            List<fieledStructure> tempFSList = new List<fieledStructure>();
            List<fieledStructure> tempPKList = new List<fieledStructure>();
            IniFile ini = new IniFile(System.IO.Path.GetDirectoryName(Application.ExecutablePath) + "\\DBConfig.ini");
            //string[] fields = ini.IniReadValue("Info", "Fields").Split(new char[] { ',' });
            string[] fields = this.GetFieldString().Split(new char[] { ',' });

            tempFSList = GetCurrentFields(fields);

            //for (int i = 0; i < fieldArray.Length; i++)
            //    tempFSList[i] = fieldList.([fieldArray[i].ToString()];
            tempPKList = GetPrimaryKeyFieldsList();
            foreach (fieledStructure fldStr in tempPKList)
            {
                fieledStructure result = tempFSList.Find(delegate( fieledStructure fs )
                {
                    return (fs.Name == fldStr.Name & fs.type == fldStr.type);
                });

                if (result.Name == null)

                    tempFSList.Add(fldStr);

            }

            //tempFSList.AddRange(GetPrimaryKeyFieldsList());

            this.FieldsList = tempFSList;


        }

        //public void GetFiledList ( )
        //{
        //    List<fieledStructure> tempFSList = new List<fieledStructure>();
        //    IniFile ini = new IniFile(System.IO.Path.GetDirectoryName(Application.ExecutablePath) + "\\DBConfig.ini");
        //    string[] fields = ini.IniReadValue("Info", "Fields").Split(new char[] { ',' });

        //    tempFSList = GetCurrentFields(fields);

        //    //for (int i = 0; i < fieldArray.Length; i++)
        //    //    tempFSList[i] = fieldList.([fieldArray[i].ToString()];

        //    tempFSList.AddRange(GetPrimaryKeyFieldsList());

        //    this.FieldsList = tempFSList;
        //}
        //public void GetTables ( ListView myList, string connectionString, DSNType type )
        public void GetTables(ComboBox myList, string connectionString, DSNType type)
        {

            myList.DataSource = null;
            //myList.Items.Clear();
            //myList.View = View.Details;
            ArrayList tblArray = new ArrayList();
            OdbcConnection conn = new OdbcConnection(connectionString);
            try
            {
                conn.Open();
                DataTable schTable1 = conn.GetSchema(OdbcMetaDataCollectionNames.Tables);
                DataTable schTable2 = conn.GetSchema(OdbcMetaDataCollectionNames.Views);
                schTable1.Merge(schTable2);
                if (type == DSNType.SQL)
                {
                    try
                    {
                        foreach (DataRow row in schTable1.Rows)
                        {
                            row[2] = "[" + row[1].ToString() + "].[" + row[2].ToString() + "]";
                        }
                    }
                    catch (Exception ex) { MessageBox.Show(ex.Message); }
                }
                DataView dv1 = schTable1.DefaultView;
                if (type == DSNType.Access | type == DSNType.SQL | type == DSNType.Oracle)
                {
                    dv1.RowFilter = " TABLE_TYPE = 'TABLE' or TABLE_TYPE = 'View'";
                }
                dv1.Sort = "TABLE_TYPE,TABLE_NAME Asc";
                DataTable dtNew = dv1.ToTable();
               myList.ValueMember = type.ToString();
               // myList.ValueMember = "TABLE_NAME";
                myList.DisplayMember = "TABLE_NAME";
                myList.DataSource = dtNew;

                if (this.TableName != "")
                {
                    try
                    {
                        if (dtNew.Select("TABLE_NAME='" + this.TableName + "'").Length > 0)
                            myList.SelectedValue = this.TableName;
                    }
                    catch { }
                }
                //foreach (DataRow datRow in schTable1.Rows)
                //{
                //    if (type == DSNType.Access | type == DSNType.SQL | type == DSNType.Oracle)
                //    {
                //        if (datRow["TABLE_TYPE"].ToString() == "TABLE")
                //        {
                //            ListViewItem litem;
                //            if (datRow[1].ToString() != "")
                //                litem = new ListViewItem(datRow[1].ToString() + "." + datRow["TABLE_NAME"].ToString());
                //            else
                //                litem = new ListViewItem(datRow["TABLE_NAME"].ToString());
                //            litem.Tag = type.ToString();
                //            litem.SubItems.Add(type.ToString());
                //            myList.Items.Add(litem);
                            
                //        }
                //    }
                //    else
                //    {
                //        ListViewItem litem = new ListViewItem(datRow["TABLE_NAME"].ToString());
                //        litem.Tag = type.ToString();
                //        litem.SubItems.Add(type.ToString());
                //        myList.Items.Add(litem);
                //    }

                //}

                //DataTable schTable2 = conn.GetSchema(OdbcMetaDataCollectionNames.Views);


                //foreach (DataRow datRow in schTable2.Rows)
                //{
                //    //myList.Items.Add(new ListViewItem(datRow["TABLE_NAME"].ToString()));
                //    ListViewItem litem;
                //    if (datRow[1].ToString() != "")
                //        litem = new ListViewItem(datRow[1].ToString() + "." + datRow["TABLE_NAME"].ToString());
                //    else
                //        litem = new ListViewItem(datRow["TABLE_NAME"].ToString());
                //    litem.Tag = type.ToString();
                //    litem.SubItems.Add(type.ToString());
                //    myList.Items.Add(litem);
                //}

               // myList.Sort();
                }
            catch (Exception ex)
            {
                MessageBox.Show(connectionString);
                MessageBox.Show(ex.Message);

            }
            finally
            {
                conn.Close();
            }
        }
        public enum DSNType : int
        {
            Excel,
            Access,
            SQL,
            CSV,
            Oracle,
            NotSupported
        };

        public enum DataType : int
        {
            Text,
            Memo,
            IntegerNumber,
            Number,
            DateTime,
            BLOB,
        };

        public DSNType GetDSNType ( string driverName )
        {
            switch (driverName)
            {
                case "Microsoft Excel Driver (*.xls)":
                case "Microsoft Excel Driver (*.xls, *.xlsx, *.xlsm, *.xlsb)":
                case "Microsoft Excel-Treiber (*.xls)":
                case "Driver do Microsoft Excel(*.xls)":
                return DSNType.Excel;
                break;

                case "Microsoft Access Driver (*.mdb, *.accdb)":
                case "Microsoft Access Driver (*.mdb)":
                case "Microsoft Access-Treiber (*.mdb)":
                case "Driver do Microsoft Access (*.mdb)":
                case "Microsoft Access Driver (*.MDB)":  
                return DSNType.Access;
                break;

                case "SQL Native Client":
                case "SQL Server":
                case "SQL Server Native Client 10.0":
                return DSNType.SQL;
                break;

                case "Microsoft Text-Treiber (*.txt; *.csv)":
                case "Microsoft Text Driver (*.txt; *.csv)":
                case "Microsoft Access Text Driver (*.txt, *.csv)":
                case "Driver da Microsoft para arquivos texto (*.txt; *.csv)":
                return DSNType.CSV;
                break;

                case "Microsoft ODBC for Oracle":  
                return DSNType.Oracle;
                break;

                default:
                if (driverName.ToUpper().Contains("ORACLE"))
                    return DSNType.Oracle;
                else
                return DSNType.NotSupported;
                break;
            }

        }

        public void InitializeFields ( )
        {
            //Iniitalize Fields List
            ArrayList temp = new ArrayList();
            temp.Add("Photo");
            temp.Add("Person_ID");
            temp.Add("First_Name");
            temp.Add("Last_Name");
            temp.Add("Employee_Number");
            temp.Add("Title");
            temp.Add("Department");
            temp.Add("Address");
            temp.Add("City");
            temp.Add("State");
            temp.Add("Province");
            temp.Add("Zip_Code");
            temp.Add("Country");
            temp.Add("Company");
            temp.Add("Office");
            temp.Add("Assistant");
            temp.Add("Home_Phone");
            temp.Add("Fax");
            temp.Add("Work_Phone");
            temp.Add("email_Address");
            temp.Add("Pager");
            temp.Add("Mobile");
            temp.Add("Postal_Code");
            temp.Add("Social_Security");
            temp.Add("Date_Of_Birth");
            temp.Add("Home_Phone");
            temp.Add("Sex");
            temp.Add("Height");
            temp.Add("Weight");
            temp.Add("Hair_Color");
            temp.Add("Eye_Color");

            this.Fields = temp;

            this.TableName = "tbl_PERSON";
            //Initialize filedsStructre list

            //List<fieledStructure> FSList = new List<fieledStructure>();
            //fieledStructure FS = new fieledStructure();


        }
        public List<fieledStructure> GetTableFields_ExcelCSV ( )
        {
            fieledStructure FS = new fieledStructure();
            List<fieledStructure> result = new List<fieledStructure>();
            OdbcConnection con = new OdbcConnection(this.connectionString);
            //con.ConnectionString = ;        
            con.Open();
            ArrayList ar = new ArrayList();
            OdbcCommand com = con.CreateCommand();
            if (this.DataSourseType == DSNType.Excel)
                com.CommandText = "Select * from [" + this.TableName + "]";
            else
                com.CommandText = "Select * from " + this.TableName;
            OdbcDataReader reader = com.ExecuteReader(CommandBehavior.KeyInfo);
            DataTable schemaTable = reader.GetSchemaTable();
            //PKFieldName = "";
            //PKFieldObj = new PKField();
            // PKFieldExists = false;
            foreach (DataRow row in schemaTable.Rows)
            {
                //if ((bool)row["AllowDBNull"] == false & (bool)row["IsAutoIncrement"] == false)
                //{
                    FS.Name = row["ColumnName"].ToString();
                    FS.type = row["DataType"].ToString();
                    //ar.Add();
                    result.Add(FS);

                    //     PKFieldExists = true;
                    //PKFieldName = schemaTable.Rows[0]["ColumnName"].ToString();
                    //PKFieldObj.PKName = schemaTable.Rows[0]["ColumnName"].ToString();
                    //PKFieldObj.PKType = schemaTable.Rows[0]["DataType"].ToString();
                //}
            }




            //for (int i = 0; i < reader.FieldCount; i++)
            //    //if (reader.GetName(i).GetType().ToString() == typeInfo)
            //        result.Add(new Column(reader.GetName(i))); 
            reader.Close();
            reader = null;
            com.Dispose();
            con.Close();
            return result;


        }
        //public ArrayList GetTableFields_ExcelCSV ( string ConnectionString, string tableName, DSNType dSNType )
        //{
        //    OdbcCommand cmd = new OdbcCommand();
        //    myList.Items.Clear();
        //    combo.DataSource = null;
        //    combo.Items.Clear();
        //    ArrayList fields = new ArrayList();

        //    fieledStructure fs;

        //    ArrayList tblArray = new ArrayList();
        //    OdbcConnection conn = new OdbcConnection(ConnectionString);

        //    if (dSNType == DSNType.Excel)
        //        cmd = new OdbcCommand("select * from [" + tableName + "]", conn);
        //    else
        //        cmd = new OdbcCommand("select * from " + tableName, conn);

        //    conn.Open();
        //    OdbcDataReader dr;
        //    dr = cmd.ExecuteReader();
        //    DataTable schTable = dr.GetSchemaTable();

        //    foreach (DataRow datrow in schTable.Rows)
        //    {
        //        ListViewItem item = new ListViewItem(datrow["ColumnName"].ToString());
        //        item.Tag = datrow["DataType"].ToString();
        //        myList.Items.Add(item);

        //        if (datrow["DataType"].ToString() != "System.Byte[]")
        //        {
        //            fs = new fieledStructure();
        //            fs.Name = datrow["ColumnName"].ToString();
        //            fs.Type = datrow["DataType"].ToString();
        //            fields.Add(fs);

        //        }
        //    }
        //    conn.Close();
        //    if (fields.Count > 0)
        //    {
        //        combo.DataSource = fields;
        //        combo.DisplayMember = "Name";
        //        combo.ValueMember = "Type";
        //    }

        //}

        //public void GetTableFields ( ListView myList, ComboBox combo, string ConnectionString, string tableName, DSNType dSNType )
        public DataTable GetTableFields(ListView myList, ComboBox combo, string ConnectionString, string tableName, DSNType dSNType)
        {
            OdbcCommand cmd = new OdbcCommand();
            OdbcDataReader dr;
            //myList.Items.Clear();
            //combo.DataSource = null;
            //combo.Items.Clear();
            ArrayList fields = new ArrayList();

            fieledStructure fs;

            ArrayList tblArray = new ArrayList();
            OdbcConnection conn = new OdbcConnection(ConnectionString);

            if (dSNType == DSNType.Excel)
                cmd = new OdbcCommand("select * from [" + tableName + "]", conn);
            else
                cmd = new OdbcCommand("select * from " + tableName, conn);
            try
            {

                using (OdbcConnection connection =
                        new OdbcConnection(ConnectionString))
                {
                    conn.Open();

                    dr = cmd.ExecuteReader();
                    return dr.GetSchemaTable();

                    //foreach (DataRow datrow in schTable.Rows)
                    //{
                    //    //ListViewItem item = new ListViewItem(datrow["ColumnName"].ToString());
                    //    //item.Tag = datrow["DataType"].ToString();
                    //    //myList.Items.Add(item);
                    //    if (this.fieldList != null)
                    //    {
                    //        if (this.fieldList.Contains(new fieledStructure() { Name = datrow["ColumnName"].ToString(), Type = datrow["DataType"].ToString() }))
                    //        {
                    //          //  item.Selected = true;
                    //        }
                    //    }
                    //        if (datrow["DataType"].ToString() != "System.Byte[]")
                    //        {
                    //            fs = new fieledStructure();
                    //            fs.Name = datrow["ColumnName"].ToString();
                    //            fs.Type = datrow["DataType"].ToString();
                    //            fields.Add(fs);

                    //        }
                       
                    //}

                    if (fields.Count > 0)
                    {
                        //combo.DataSource = fields;
                        //combo.DisplayMember = "Name";
                        //combo.ValueMember = "Type";
                    }

                    //dr.Dispose();
                   // dr.Close();
                }
            }
               
            catch (Exception)
            {
              //  throw;
            }
            finally
            {
                
                
                //cmd.Dispose();
                //conn.Dispose();
                //conn.Close();
            }

            return null;

        }


        public void GetTableTextFieldsTOCombobox_Ukey ( ComboBox combo, string ConnectionString, string tableName, DSNType dSNType )
        {
            using (OdbcConnection conn =
                       new OdbcConnection(ConnectionString))
            {
                OdbcCommand cmd = new OdbcCommand();

                combo.DataSource = null;
                combo.Items.Clear();
                ArrayList fields = new ArrayList();

                fieledStructure fs;

                ArrayList tblArray = new ArrayList();
                //OdbcConnection conn = new OdbcConnection(ConnectionString);

                if (dSNType == DSNType.Excel)
                    cmd = new OdbcCommand("select * from [" + tableName + "]", conn);
                else
                    cmd = new OdbcCommand("select * from " + tableName, conn);

                conn.Open();
                OdbcDataReader dr;
                dr = cmd.ExecuteReader();
                DataTable schTable = dr.GetSchemaTable();

                foreach (DataRow datrow in schTable.Rows)
                {

                    if (datrow["DataType"].ToString() != "System.Byte[]")
                    {
                        fs = new fieledStructure();
                        fs.Name = datrow["ColumnName"].ToString();
                        fs.Type = datrow["DataType"].ToString();
                        fields.Add(fs);

                    }
                }
                //conn.Close();
                cmd.Dispose();
                dr.Dispose();
                if (fields.Count > 0)
                {
                    combo.DataSource = fields;
                    combo.DisplayMember = "Name";
                    combo.ValueMember = "Type";
                    if (this.PKFieldName != "")
                    {
                        if (schTable.Select("ColumnName='" + this.PKFieldName + "'").Length > 0)
                        {
                            foreach (object objitem in combo.Items)
                            {
                                if (objitem.ToString().Equals(this.PKFieldName))
                                    combo.SelectedItem = objitem;
                            }
                        }
                    }
                }
            }

        }
        public void GetTableTextFieldsTOCombobox_Text ( ComboBox combo, string ConnectionString, string tableName, DSNType dSNType )
        {
            using (OdbcConnection conn =
                       new OdbcConnection(ConnectionString))
            {
                OdbcCommand cmd = new OdbcCommand();

                combo.DataSource = null;
                combo.Items.Clear();
                ArrayList fields = new ArrayList();

                fieledStructure fs;

                ArrayList tblArray = new ArrayList();
                //OdbcConnection conn = new OdbcConnection(ConnectionString);

                if (dSNType == DSNType.Excel)
                    cmd = new OdbcCommand("select * from [" + tableName + "]", conn);
                else
                    cmd = new OdbcCommand("select * from " + tableName, conn);

                conn.Open();
                OdbcDataReader dr;
                dr = cmd.ExecuteReader();
                DataTable schTable = dr.GetSchemaTable();

                foreach (DataRow datrow in schTable.Rows)
                {

                    if (datrow["DataType"].ToString() == "System.String")
                    {
                        fs = new fieledStructure();
                        fs.Name = datrow["ColumnName"].ToString();
                        fs.Type = datrow["DataType"].ToString();
                        fields.Add(fs);

                    }
                }
                //conn.Close();
                cmd.Dispose();
                dr.Dispose();
                if (fields.Count > 0)
                {
                    combo.DataSource = fields;
                    combo.DisplayMember = "Name";
                    combo.ValueMember = "Type";
                }
            }
        }
        public void GetTableTextFieldsTOCombobox_DateTime ( ComboBox combo, string ConnectionString, string tableName, DSNType dSNType )
        {
            using (OdbcConnection conn =
                       new OdbcConnection(ConnectionString))
            {
                OdbcCommand cmd = new OdbcCommand();

                combo.DataSource = null;
                combo.Items.Clear();
                ArrayList fields = new ArrayList();

                fieledStructure fs;

                ArrayList tblArray = new ArrayList();
                //OdbcConnection conn = new OdbcConnection(ConnectionString);

                if (dSNType == DSNType.Excel)
                    cmd = new OdbcCommand("select * from [" + tableName + "]", conn);
                else
                    cmd = new OdbcCommand("select * from " + tableName, conn);

                conn.Open();
                OdbcDataReader dr;
                dr = cmd.ExecuteReader();
                DataTable schTable = dr.GetSchemaTable();

                foreach (DataRow datrow in schTable.Rows)
                {

                    if (datrow["DataType"].ToString() == "System.DateTime")
                    {
                        fs = new fieledStructure();
                        fs.Name = datrow["ColumnName"].ToString();
                        fs.Type = datrow["DataType"].ToString();
                        fields.Add(fs);

                    }
                }
                //conn.Close();
                cmd.Dispose();
                dr.Dispose();
                if (fields.Count > 0)
                {
                    combo.DataSource = fields;
                    combo.DisplayMember = "Name";
                    combo.ValueMember = "Type";
                }
            }

        }
        public bool GetTableFields_Modify ( ListView myList, string ConnectionString, string tableName, DSNType dSNType )
        {
            bool result = true;
            string type = "";
            OdbcCommand cmd = new OdbcCommand();
            myList.Items.Clear();
            myList.View = View.Details;
            OdbcDataReader dr;
            OdbcConnection conn = new OdbcConnection(ConnectionString);

            ArrayList tblArray = new ArrayList();


            if (dSNType == DSNType.Excel)
                cmd = new OdbcCommand("select * from [" + tableName + "]", conn);
            else
                cmd = new OdbcCommand("select * from " + tableName, conn);
            try
            {

                conn.Open();

                dr = cmd.ExecuteReader();
                DataTable schTable = dr.GetSchemaTable();


                foreach (DataRow datrow in schTable.Rows)
                {
                    ListViewItem item = new ListViewItem();
                    item.Text = datrow["ColumnName"].ToString();
                    type = ((OdbcType)System.Convert.ToInt32(datrow["ProviderType"].ToString())).ToString().ToUpper();
                    //OleDbType tr = System.Data.OleDb.OleDbType(System.Convert.ToInt32(datrow["ProviderType"].ToString()));
                    item.SubItems.Add(type);
                    if (type == "NVARCHAR")
                        item.SubItems.Add(datrow["ColumnSize"].ToString());
                    //item.Tag = datrow["DataType"].ToString();
                    myList.Items.Add(item);

                }
                //foreach (DataRow myField in schemaTable.Rows)
                //{
                //    foreach (DataColumn myProperty in schemaTable.Columns)
                //    {
                //        sb.Append(myProperty.ColumnName + " = " + myField[myProperty].ToString() + Environment.NewLine);
                //    }

                //    // report
                //    MessageBox.Show(sb.ToString(), "Field Information");

                //    // burn the reader
                //    rdr.Close();

                //    // exit 
                //    return;
                //}
                myList.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);

                dr.Close();

            }
            catch (Exception)
            {
                result = false;
            }
            finally
            {
                conn.Close();

            }
            return result;
        }
        public string GetImageFileName ( string field )
        {
            string result;
            try
            {

                if (dataContainer == null)
                {
                    BeginInitialize();
                }

                result = dataContainer.Rows[currentRecord][field].ToString();
                if (result == null)
                    result = "";


                return result;
            }
            catch (Exception)
            {
                return "";
            }


        }
        public Bitmap GetPhoto ( string field )
        {
            Bitmap resultBitmap;
            try
            {

                if (dataContainer == null)
                {
                    BeginInitialize();
                }
                //currentRecord = 1;

                byte[] result = (byte[])dataContainer.Rows[currentRecord][field];

                //MemoryStream ms = new MemoryStream(result);
                //Image img = Image.FromStream(ms);
                if (result == null)
                    resultBitmap = null;
                else
                {
                    ImageConverter c = new ImageConverter();
                     Image img =  (Image)c.ConvertFrom(result);
                     resultBitmap = (Bitmap)img;
                    //resultBitmap = (Bitmap)Image.FromStream(new MemoryStream(result));
                }

                return resultBitmap;
            }
            catch (Exception)
            {
                return null;
            }


        }
        internal bool IsMultiRowValid ( )
        {
            if (currentRecord_PrintSelction < this.ListRowIndexes.Count)
                return true;
            else
                return false;
        }
        internal void MoveNext_PrintSelection ( )
        {
            try
            {
                this.currentRecord_PrintSelction++;
                currentRecord = Convert.ToInt32(this.ListRowIndexes[currentRecord_PrintSelction]);

            }
            catch (Exception)
            {

            }
        }
        /// <summary>
        /// Moves the next record
        /// </summary>
        public void MoveNext ( )
        {
            currentRecord++;
        }
        private string AddPKFields ( )
        {
            string qString = "";
            List<fieledStructure> PKList = GetPrimaryKeyFieldsList();
            for (int i = 0; i < PKList.Count; i++)
            {
                if (!qString.Contains(PKList[i].Name))
                    qString += "," + PKList[i].Name;
            }
            return qString;
        }

        private void FillListViewFromDataReader ( ref OAKControls.OAKListView myList, OdbcDataReader reader )
        {
            int listViewCounter = 0;

            Bitmap defaultImage = new Bitmap(32, 32);

            MemoryStream ms = new MemoryStream();
            byte[] imgArray, tempImageArray;
            tempImageArray = new byte[0];
            //List<LViewImage> imageList = new List<LViewImage>();
            imageList.Clear();

            Image img;

            LViewImage imageDetails = new LViewImage();

            myList.Items.Clear();
            myList.Columns.Clear();
            ImageList imglist = new ImageList();
            imglist.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;

            imglist.Images.Clear();
            if (this.IsPhotoIncluded)
                myList.SmallImageList = imglist;
            else
                myList.SmallImageList = null;
            imglist.ImageSize = new Size(32, 32);
            myList.View = View.Details;
            myList.BeginUpdate();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                ColumnHeader col = myList.Columns.Add(reader.GetName(i), 30, HorizontalAlignment.Center);
                col.Name = reader.GetName(i);
            }

            while (reader.Read())
            {

                ListViewItem lItem = new ListViewItem();

                if (reader[0].ToString() != "System.Byte[]")
                {
                    if (reader[0].GetType() == typeof(DateTime))
                    {
                        lItem.Text = ((DateTime)reader[0]).ToShortDateString();
                    }
                    else
                        lItem.Text = (reader[0].ToString());
                }
                else
                {
                    if (reader.GetValue(0) != null)
                    {
                        try
                        {
                            lItem.Text = "";
                           
                            tempImageArray = (byte[])reader[0];
                            //MemoryStream mstemp = new MemoryStream((byte[])reader[0]);
                            //mstemp.Read(tempImageArray,0,(int)mstemp.Length);
                                  ImageConverter c = new ImageConverter();
                                  img =(Image) c.ConvertFrom(tempImageArray);

                            //using (var ms2 = new MemoryStream(tempImageArray))
                            //using (var bmp = Image.FromStream(ms2))
                            //{
                            //    // do something with the bitmap
                            //}

                            //MemoryStream stream = new MemoryStream();
                            //stream.Write(tempImageArray, 0, tempImageArray.Length);
                            //stream.Position = 0;
                            ////Bitmap bitmap = new Bitmap(stream);
                            //img = Image.FromStream(stream, true, true);
                          

                        }
                        catch (Exception)
                        {

                            img = (Image)defaultImage;
                        }

                        imglist.Images.Add(img);


                        imageDetails.row = listViewCounter;
                        imageDetails.column = 0;
                        imageDetails.imageListindex = imglist.Images.Count - 1;
                        imageDetails.imageByte = (byte[])reader[0];
                        imageList.Add(imageDetails);


                        //LViewItemImageDetails LVIDetails = new LViewItemImageDetails();
                        //LVIDetails.imageByte = tempImageArray;
                        //LVIDetails.rowIndex=lsi

                    }
                }
                for (int i = 1; i < reader.FieldCount; i++)
                {


                    if (reader[i].ToString() != "System.Byte[]")
                    {
                        if (reader[i].GetType() == typeof(DateTime))
                        {
                            lItem.SubItems.Add(((DateTime)reader[i]).ToShortDateString());
                        }
                        else
                            lItem.SubItems.Add(reader[i].ToString());
                    } 
                    else if (reader.GetValue(i) != null)
                    {
                        try
                        {
                            //lItem.SubItems[i].Text = "";

                            //int FileSize = reader.GetInt32(reader.GetOrdinal());
                            //rawData = new byte[FileSize];
                            //myData.GetBytes(myData.GetOrdinal("file"), 0, rawData, 0, FileSize);

                            //  byte[] re= (byte[])reader[i];
                            //MemoryStream ms2 = new MemoryStream(re);


                            //ms2.Write(re, 0, re.l);

                            tempImageArray = (byte[])reader[i];
                            //Bitmap logoBitmap = (Bitmap)Bitmap.FromStream(ms2, true);
                            ImageConverter c = new ImageConverter();
                            img = (Image)c.ConvertFrom(tempImageArray);
                            //img = Image.FromStream(new MemoryStream((byte[])reader[i]));
                        }
                        catch (Exception)
                        {

                            img = (Image)defaultImage;
                        }


                        //Image thumb = img.GetThumbnailImage(50, 50, null, new IntPtr());
                        imglist.Images.Add(img);
                        imageDetails.row = listViewCounter;
                        imageDetails.column = i;
                        imageDetails.imageByte = (byte[])reader[i];
                        imageDetails.imageListindex = imglist.Images.Count - 1;
                        imageList.Add(imageDetails);
                        lItem.SubItems.Add(" ");


                    }
                }
                try
                {
                    if (PKFieldObj.PKName != null)
                    {
                        if (reader[PKFieldName] != null)
                            PKFieldObj.PKValue = reader[PKFieldName].ToString();
                        else
                            PKFieldObj.PKValue = "";
                        lItem.Tag = PKFieldObj;

                    }

                }
                catch (Exception)
                {
                }
               
                myList.Items.Add(lItem);
               

                listViewCounter++;

                int rCount = myList.Items.Count;

                //if (rCount % 2 == 1)
                //{
                //    lItem.BackColor = Color.LightBlue;
                //    //lItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(234)))), ((int)(((byte)(189)))));
                //}
                //else
                //{
                //    lItem.BackColor = Color.White;
                //}
            }
            myList.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
            //for (int i = 0; i < myList.Items.Count; i++)
            //    for (int j = 0; j < myList.Columns.Count; j++)
            for (int i = 0; i < imageList.Count; i++)
            {
                try
                {

                    OAKListView.LV_ITEM lvit = new OAKListView.LV_ITEM();
                    // Row
                    lvit.iItem = imageList[i].row;
                    // Column
                    lvit.iSubItem = imageList[i].column;

                    lvit.mask = OAKListView.LVIF_IMAGE;
                    // Image index on imagelist
                    lvit.iImage = imageList[i].imageListindex;
                    OAKListView.SendMessage(myList.Handle, OAKListView.LVM_SETITEM, 0, ref lvit);

                }
                catch (Exception)
                {


                }
            }
            myList.EndUpdate();
        }

        private void FillGridViewFromDataReader ( DataGridView myList, OdbcDataReader reader )
        {


            int listViewCounter = 0;
           
            MemoryStream ms = new MemoryStream();
            byte[] imgArray, tempImageArray;
            tempImageArray = new byte[20000];
           

            DataGridViewCheckBoxColumn ch1 = new DataGridViewCheckBoxColumn();
           
            myList.Columns.Add(ch1);           
            ch1.Name = "Print";
            ch1.Width = 50;
            for (int i = 0; i < reader.FieldCount; i++)
            {
               
                if (reader.GetFieldType(i).ToString() != "System.Byte[]")
                {
                    DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                    col.Name = reader.GetName(i);
                    myList.Columns.Add(col);
                }
                else
                {
                    DataGridViewImageColumn col = new DataGridViewImageColumn();
                    col.Name = reader.GetName(i);
                    myList.Columns.Add(col);
                }
               
            }

           
            while (reader.Read())
            {
                DataGridViewRow row = new DataGridViewRow();
                row = (DataGridViewRow)myList.Rows[0].Clone();
                try
                {

                   
                    for (int i = 0; i < reader.FieldCount; i++)
                    {

                        row.Cells[i + 1].Value = reader[i].ToString();
                    }
                    ((DataGridViewCheckBoxCell)row.Cells[0]).Value = true;
                    myList.Rows.Add(row);

                }
                catch (Exception)
                {

                    //throw;
                }

                
            }
        }
        private void FillGridViewFromDataReader(DataGridView myList, OdbcDataReader reader,DataTable dtFields,string imagepath)
        {
            int listViewCounter = 0;

            MemoryStream ms = new MemoryStream();
            byte[] imgArray, tempImageArray;
            tempImageArray = new byte[20000];

            myList.Columns.Clear();
            myList.Rows.Clear();
            DataGridViewCheckBoxColumn ch1 = new DataGridViewCheckBoxColumn();

            myList.Columns.Add(ch1);
            ch1.Name = "Print";
            ch1.Width = 50;

            DataColumn clm = new DataColumn("Print", typeof(bool));
            clm.DefaultValue = true;
            this.dataContainer.Columns.Add(clm);

           
            for (int i = 0; i < dtFields.Rows.Count; i++)
            {
                if (dtFields.Rows[i]["FieldType"].ToString() != "Image")
                {
                    DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                    col.Name = dtFields.Rows[i]["FLDName"].ToString();
                    myList.Columns.Add(col);
                }
                else
                {
                    DataGridViewImageColumn col = new DataGridViewImageColumn();
                    col.Name = dtFields.Rows[i]["FLDName"].ToString();
                    myList.Columns.Add(col);
                }
            }

            int rowindex = 0;
            while (reader.Read())
            {
                DataGridViewRow row = new DataGridViewRow();
                row = (DataGridViewRow)myList.Rows[0].Clone();
                try
                {
                    for (int i = 0; i < dtFields.Rows.Count; i++)
                    {
                        if (dtFields.Rows[i]["FieldType"].ToString() != "Image")
                        {
                            try
                            {
                                row.Cells[i + 1].Value = reader[dtFields.Rows[i]["DataField"].ToString()].ToString();// dtFields.Rows[i]["DataField"].ToString();
                            }
                            catch (Exception ex2)
                            {
                            }

                        }
                        else
                        {
                            if (imagepath.Contains(dtFields.Rows[i]["FLDName"].ToString()))
                            {
                                if (imagepath.Contains("[$$$$$_@2B]"))
                                {
                                    string[] strfname = imagepath.Split(new string[] { "[$$$$$_@2B]" }, StringSplitOptions.RemoveEmptyEntries);
                                    foreach (string str in strfname)
                                    {
                                        if (str.StartsWith("@@@@@@@@@@@@@@" + dtFields.Rows[i]["FLDName"].ToString() + "____"))
                                        {
                                            string filename = str.Replace("@@@@@@@@@@@@@@" + dtFields.Rows[i]["FLDName"].ToString() + "____", "");
                                            filename = filename.Replace("[[[[" + dtFields.Rows[i]["DataField"].ToString() + "]]]]", reader[dtFields.Rows[i]["DataField"].ToString()].ToString());
                                            if (System.IO.File.Exists(filename))
                                            {
                                                row.Cells[i + 1].Value = System.Drawing.Image.FromFile(filename).GetThumbnailImage(50, 50, null, IntPtr.Zero);
                                            }
                                            else
                                            {
                                            }

                                        }
                                    }
                                }
                                else
                                {
                                    string filename = imagepath.Replace("@@@@@@@@@@@@@@" + dtFields.Rows[i]["FLDName"].ToString() + "____", "");
                                    filename = filename.Replace("[[[[" + dtFields.Rows[i]["DataField"].ToString() + "]]]]", reader[dtFields.Rows[i]["DataField"].ToString()].ToString());
                                    if (System.IO.File.Exists(filename))
                                    {
                                        row.Cells[i + 1].Value = System.Drawing.Image.FromFile(filename).GetThumbnailImage(50, 50, null, IntPtr.Zero);;
                                    }
                                    else
                                    {
                                    }
                                }
                            }
                            else
                            {
                                row.Cells[i + 1].Value = dtFields.Rows[i]["DataField"];
                                // row.Cells[i + 1].Value = dtFields.Rows[i]["DataField"].ToString();
                            }
                        }
                    }
                    ((DataGridViewCheckBoxCell)row.Cells[0]).Value = true;
                    ((DataGridViewCheckBoxCell)row.Cells[0]).Tag = rowindex;
                    //((DataGridViewCheckBoxCell)row.Cells[0]).on
                    rowindex += 1;
                    myList.Rows.Add(row);
                   // myList.CellContentClick += new DataGridViewCellEventArgs(Print_ValueChanged);
                }
                catch (Exception ex)
                {

                    //throw;
                }
            }
        }
        //private void Print_ValueChanged(int colindex, int rowindex)
        //{

        //}
        public void UpdatePrintValue(DataGridViewCheckBoxCell cell)
        {
            this.dataContainer.Rows[int.Parse(cell.Tag.ToString())]["Print"] = Convert.ToBoolean(cell.EditedFormattedValue);
        }
        public bool GetPrintValue(int rowindex)
        {
            return (bool)dataContainer.Rows[rowindex]["Print"];
        }
        public DataTable GetDataTable()
        {
            return dataContainer;
        }
        public bool GetPrintValueWhilePrinting(int rowindex)
        {
            if (dataContainer.Columns.Contains("Print"))
            {
                return (bool)dataContainer.Rows[rowindex]["Print"];
            }
            else
            {
                return true;
            }
        }
        public void list_DataView ( DataGridView myList, string tablename )
        {
            OdbcConnection con = new OdbcConnection(this.connectionString);
            con.Open();
            OdbcCommand com = con.CreateCommand();
            com.CommandText = this.Query;

            OdbcDataReader reader = com.ExecuteReader();
            FillGridViewFromDataReader(myList, reader);

            con.Close();
            com.Dispose();
            reader.Close();

        }
        public void list_DataView_QkSearch(DataGridView myList, string tablename, DataTable dtSearchFlds,string imagepath)
        {
            try
            {
                OdbcConnection con = new OdbcConnection(this.connectionString);
                con.Open();
                OdbcCommand com = con.CreateCommand();
                if (UseCustomQuery)
                    com.CommandText = this.Query + " where " + this.CustomQuery + this.SortOrder;
                else
                    //com.CommandText = this.Query + " order by ROW_NUMBER() OVER  (ORDER BY (SELECT 0)) desc"; ;
                    com.CommandText = this.custQuery;
                //   com.CommandText = this.Query;

                OdbcDataReader reader = com.ExecuteReader();

                FillGridViewFromDataReader(myList, reader, dtSearchFlds, imagepath);

                con.Close();
                com.Dispose();
                reader.Close();
            }
            catch { }

        }
        public void list_DataView ( ref OAKControls.OAKListView myList, string tablename )
        {

            OdbcConnection con = new OdbcConnection(this.connectionString);
            try
            {

                con.Open();
                OdbcCommand com = con.CreateCommand();
               
                com.CommandText = CreateCompleteQuery(this.GetFieldString_FullList());

                OdbcDataReader reader = com.ExecuteReader();

                FillListViewFromDataReader(ref myList, reader);
                com.Dispose();
                reader.Close();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            finally
            {
                con.Close();


            }
        }
        public bool list_DataView ( ref OAKControls.OAKListView myList )
        {
            bool result = true;

            OdbcConnection con = new OdbcConnection(this.connectionString);
            try
            {

                con.Open();
                OdbcCommand com = con.CreateCommand();
                com.CommandText = CreateCompleteQuery(this.GetFieldString_FullList());

                OdbcDataReader reader = com.ExecuteReader();

                FillListViewFromDataReader(ref myList, reader);
                result = true;
                com.Dispose();
                reader.Close();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                result = false;
            }
            finally
            {
                con.Close();


            }
            return result;
        }
        public void list_DataView_CustomQuery ( ref OAKControls.OAKListView myList, string tablename )
        {
            OdbcConnection con = new OdbcConnection(this.connectionString);

            try
            {

                con.Open();
                OdbcCommand com = con.CreateCommand();
                com.CommandText = this.Query + " where "+  this.CustomQuery + this.SortOrder;

                OdbcDataReader reader = com.ExecuteReader();

                FillListViewFromDataReader(ref myList, reader);

                com.Dispose();
                reader.Close();

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            finally
            {
                con.Close();

            }
        }

        public void SetConnectionString ( )
        {
            this.connectionString = "DSN=" + this.DSN + "; UID=" + this.UID + "; PWD=" + this.PWD;
        }
        //DSN=smart Time; UID=sa; PWD=
        public void CreateQuery ( string fieldStringList )
        {
            if (this.DataSourseType == DSNType.Excel)
            {
                this.Query = "select * from [" + this.TableName + "]";
                this.custQuery = "select top 100 * from [" + this.TableName + "]";
            }
            else if (this.DataSourseType == DSNType.CSV)
            {
                this.Query = "select * from " + this.TableName + "";
                this.custQuery = "select top 100 * from " + this.TableName + "";
            }
            else if (this.DataSourseType == DSNType.Oracle)
            {
                this.Query = "select * from " + this.TableName + "";
                this.custQuery = "select * from " + this.TableName + " where rownum <= 100";
            }
            else
            {
                this.Query = "select " + this.NumberOfRecords + fieldStringList + " from " + this.TableName;
                this.custQuery = "select top 100 " + this.NumberOfRecords + fieldStringList + " from " + this.TableName;
            }
        }
        public string CreateCompleteQuery ( string fieldStringList )
        {
            string result = "";

            try
            {
                if (this.DataSourseType == DSNType.Excel)
                    result = "select top 100 * from [" + this.TableName + "]";
                else if (this.DataSourseType == DSNType.CSV)
                    result = "select top 100 * from " + this.TableName + "";
                else if (this.DataSourseType == DSNType.Oracle)
                    result = "select " + this.NumberOfRecords + fieldStringList + " from " + this.TableName + " where rownum <= 100";
                else
                    //result = "select top 100 " + this.NumberOfRecords + fieldStringList + " from " + this.TableName + " order by ROW_NUMBER() OVER  (ORDER BY (SELECT 0)) desc"; ;
                    result = "select top 100 " + this.NumberOfRecords + fieldStringList + " from " + this.TableName ;
            }
            catch (Exception)
            {


            }
            return result;

        }
        public string PKFilefValueString = "";
        public string GetCompleteFieldString ( )
        {
            string result = "";
            if (this.FieldsList != null)
            {
                for (int i = 0; i < this.FieldsList.Count; i++)
                {
                    result += ((fieledStructure)FieldsList[i]).Name + ",";
                    PKFilefValueString += "?,";
                }
                result = result.TrimEnd(new char[] { ',' });
            }
            //else
            //    result = "*";
            return result;
        }


        public void ArrangeFieldList ( )
        {
            ArrayList fieldArray = new ArrayList();
            List<fieledStructure> dupFS = new List<fieledStructure>();
            List<fieledStructure> fieldList = this.FieldsList;
            this.IsPhotoIncluded = false;
            int count = fieldList.Count;
            for (int i = 0; i < count; i++)
            {
                if (fieldList[i].type == "System.Byte[]")
                {
                    this.IsPhotoIncluded = true;
                    dupFS.Add(fieldList[i]);
                    fieldList.Remove(fieldList[i]);
                    i--;
                    count--;
                }
            }
            if (fieldList.Count != 0)
            {
                for (int i = 0; i < fieldList.Count; i++)
                {

                    dupFS.Add(fieldList[i]);
                    //fieldList.Remove(fieldList[i]);
                    //i--;
                }

            }
            this.FieldsList = dupFS;
            for (int i = 0; i < this.FieldsList.Count; i++)
                fieldArray.Add(this.FieldsList[i].Name);

            this.Fields = fieldArray;
        }


        public string GetFieldString ( )
        {
            string result = "";
            if (this.Fields != null)
            {
                for (int i = 0; i < this.Fields.Count; i++)
                {
                    //if (this.FieldsList[i].Type != "System.Byte[]")
                    result += this.Fields[i] + ",";
                        //result += this.FieldsList[i].Name.ToString() + ",";
                }
                result = result.TrimEnd(new char[] { ',' });
            }
            //else
            //    result = "*";
            return result;
        }
        public string GetFieldString_FullList ( )
        {
            string result = "";
            if (this.FieldsList != null)
            {
                for (int i = 0; i < this.FieldsList.Count; i++)
                {
                    //if (this.FieldsList[i].Type != "System.Byte[]")
                        result += this.FieldsList[i].Name + ",";
                }
                result = result.TrimEnd(new char[] { ',' });
            }
            //else
            //    result = "*";
            return result;
        }

        /// <summary>
        /// Gets the number of records
        /// </summary>
        public int RowsCount
        {
            get
            {
                if (dataContainer == null)
                    BeginInitialize();
                return this.dataContainer.Rows.Count;
            }
        }



        //public bool CanConnect()
        //{
        //    //bool result = false;
        //    //OdbcConnection con = GetConnection();
        //    //con.ConnectionString = ConnectionString;
        //    //try
        //    //{
        //    //    con.Open();
        //    //    result = true;
        //    //}
        //    //finally
        //    //{
        //    //    if (con.State == ConnectionState.Open)
        //    //        con.Close();


        //    //}
        //    //return result;
        //}

        //public void OpenConnection (IDbConnection connection )
        //{

        //    try
        //    {
        //        if (connection.State == ConnectionState.Open)
        //            connection.Close();

        //        connection.Open();

        //    }
        //    catch (Exception exp)
        //    {
        //        //MessageBox.Show(exp.ToString());
        //    }

        //}

        //public void CloseConnection ( IDbConnection connection )
        //{

        //    try
        //    {
        //        if (connection == null)
        //            return;

        //        if (connection.State == ConnectionState.Open)
        //            connection.Close();



        //    }
        //    catch (Exception exp)
        //    {
        //        //MessageBox.Show(exp.ToString());
        //    }

        //}

        //public DataSet ConvertDataReaderToDataSet ( System.Data.OleDb.OleDbDataReader reader )
        //{


        //}



        //public DataTable GetSchema ( )
        //{
        //    DataTable result = new DataTable();
        //    IDbConnection con = GetConnection();
        //    con.ConnectionString = ConnectionString;
        //    con.Open();
        //    IDbCommand com = con.CreateCommand();
        //    com.CommandText = this.Query;
        //    IDataReader reader = com.ExecuteReader(CommandBehavior.SchemaOnly);
        //    result = reader.GetSchemaTable();
        //    reader.Close();
        //    reader = null;
        //    com.Dispose();
        //    con.Close();
        //    return result;
        //}
        /// <summary>
        /// Returns all the fields of the Query
        /// </summary>
        /// <returns></returns>
        public DataSet GetFields ( )
        {
            DataSet result = new DataSet();
            OdbcConnection con = new OdbcConnection(this.connectionString);
            con.ConnectionString = connectionString;
            con.Open();
            OdbcCommand com = con.CreateCommand();
            com.CommandText = this.Query;
            OdbcDataReader reader = com.ExecuteReader(CommandBehavior.SchemaOnly);

            result = ConvertDataReaderToDataSet(reader);
            //for (int i = 0; i < reader.FieldCount; i++)
            //    if (reader.GetName(i).GetType().ToString() == typeInfo)
            //        result.Add(new Column(reader.GetName(i)));


            reader.Close();
            reader = null;
            com.Dispose();
            con.Close();
            return result;
        }

        private DataSet ConvertDataReaderToDataSet ( OdbcDataReader reader )
        {
            //throw new NotImplementedException();

            DataSet dataSet = new DataSet();


            DataTable schemaTable = reader.GetSchemaTable();

            DataTable dataTable = new DataTable();

            DataColumn column = new DataColumn("Field", typeof(string));
            dataTable.Columns.Add(column);
            column = new DataColumn("Type", typeof(string));
            dataTable.Columns.Add(column);


            //for (int i = 0; i <= schemaTable.Rows.Count - 1; i++)
            //{
            //    DataRow tempRow = dataTable.NewRow();
            //    DataRow dataRow = schemaTable.Rows[i];

            //    //string columnName = dataRow["ColumnName"].ToString();

            //    //DataColumn column = new DataColumn(columnName, dataRow["DataType"].GetType());



            //    if( reader.Read())
            //    tempRow["Type"] = reader.GetName(i).GetType().ToString().Remove(0, 7);
            //    tempRow["Field"] = dataRow["ColumnName"].ToString();
            //    //dataTable.Rows[i][0] = dataRow["ColumnName"].ToString();

            //    dataTable.Rows.Add(tempRow);
            //}
            foreach (DataRow row in schemaTable.Rows)
            {
                DataRow tempRow = dataTable.NewRow();
                foreach (DataColumn col in schemaTable.Columns)
                {
                    tempRow["Type"] = col.DataType.ToString();
                    tempRow["Field"] = row[col];
                    //Console.WriteLine(col.ColumnName + " = " + row[col]);

                }
                dataTable.Rows.Add(tempRow);
            }

            dataSet.Tables.Add(dataTable);
            return dataSet;
        }


        public bool ISPKFieldExists ( )
        {
            if (PKFieldExists)
                return true;
            else
                return false;
        }

        public void LoadPKSetting ( PKField resultPKField )
        {
            //this.PKFieldObj = new BizDraw.Data.DataSource.PKField();  
            this.PKFieldExists = true;
            this.PKFieldName = resultPKField.PKName;
            this.PKFieldObj.PKName = resultPKField.PKName;
            this.PKFieldObj.PKType = resultPKField.PKType;
        }

        public void PKDefaultSetting ( )
        {
            this.PKFieldObj = new PKField();
            this.PKFieldExists = false;
            this.PKFieldName = "";
            this.PKFieldObj.PKName = "";
            this.PKFieldObj.PKType = "";
        }
        public List<fieledStructure> GetPrimaryKeyFieldsList ( )
        {
            fieledStructure FS = new fieledStructure();
            List<fieledStructure> result = new List<fieledStructure>(); 
            OdbcConnection con = new OdbcConnection(this.connectionString);
            //con.ConnectionString = ; 
           
                con.Open();
            
         
            ArrayList ar = new ArrayList();
            OdbcCommand com = con.CreateCommand();
            if (this.DataSourseType == DSNType.Excel)
                com.CommandText = "Select * from [" + this.TableName + "]";
            else
                com.CommandText = "Select * from " + this.TableName;
            OdbcDataReader reader = com.ExecuteReader(CommandBehavior.KeyInfo);
            DataTable schemaTable = reader.GetSchemaTable();
            //PKFieldName = "";
            //PKFieldObj = new PKField();
            // PKFieldExists = false;
            foreach (DataRow row in schemaTable.Rows)
            {
                if ((bool)row["AllowDBNull"] == false & (bool)row["IsAutoIncrement"] == false)
                {
                    FS.Name = row["ColumnName"].ToString();
                    FS.type = row["DataType"].ToString();
                    //ar.Add();
                    result.Add(FS);

                    //     PKFieldExists = true;
                    //PKFieldName = schemaTable.Rows[0]["ColumnName"].ToString();
                    //PKFieldObj.PKName = schemaTable.Rows[0]["ColumnName"].ToString();
                    //PKFieldObj.PKType = schemaTable.Rows[0]["DataType"].ToString();
                }
            }




            //for (int i = 0; i < reader.FieldCount; i++)
            //    //if (reader.GetName(i).GetType().ToString() == typeInfo)
            //        result.Add(new Column(reader.GetName(i))); 
            com.Dispose();
            reader.Close();
            reader = null;
            //com.Dispose();
            con.Close();
            return result;


        }
        public string getDisplayType_Modify ( DbType typeName )
        {
            string result = "";
            switch (typeName)
            {
                case DbType.StringFixedLength:
                result = "VARCHAR";
                break;
                case DbType.Binary:
                result = "LONGBINARY";
                break;
                case DbType.DateTime:
                result = "DATETIME";
                break;
                case DbType.Int32:
                result = "INTEGER";
                break;
                case DbType.Double:
                result = "DOUBLE";
                break;
                case DbType.String:
                result = "LONGCHAR";
                break;

            }
            return result;
        }

        public string GetOdbcType_Modify ( DataType dataType, DSNType dsn )
        {
            OdbcType result_Odbc = new OdbcType();
            string result = "";

            switch (dataType)
            {
                case DataType.Text:
                if (dsn == DSNType.Access)
                    result = OdbcType.Text.ToString();
                else if (dsn == DSNType.Oracle)
                    result = "NVarChar2";
                else
                    result = OdbcType.NVarChar.ToString();
                break;
                case DataType.BLOB:
                if (dsn == DSNType.Oracle)
                    result = "LONG RAW ";
                else
                    //    result = OdbcType.NVarChar.ToString();
                    //break;
                    result = OdbcType.Image.ToString();
                break;
                case DataType.DateTime:
                if (dsn == DSNType.Oracle)
                    result = OdbcType.Date.ToString();
                else
                    result = OdbcType.DateTime.ToString();
                break;
                case DataType.IntegerNumber:
                result = OdbcType.Int.ToString();
                break;
                case DataType.Number:
                if (dsn == DSNType.Access)
                    result = OdbcType.Double.ToString();
                else if (dsn == DSNType.Oracle)
                    result = "Number";
                else
                    result = OdbcType.Decimal.ToString();
                break;
                case DataType.Memo:
                if (dsn == DSNType.Access)
                    result = "Memo";
                else if (dsn == DSNType.Oracle)
                    result = "LONG ";
                else
                    result = OdbcType.NText.ToString();

                break;

            }
            return result;
        }
        public OdbcType GetOdbcTypeFromType ( string type )
        {
            OdbcType result = new OdbcType();
            switch (type)
            {
                case "System.Boolean":
                result = OdbcType.Bit;
                break;
                case "System.Byte":
                result = OdbcType.Binary;
                break;

                case "System.Byte[]":
                result = OdbcType.Image;
                break;

                case "System.DateTime":
                result = OdbcType.DateTime;
                break;

                case "System.Decimal":
                result = OdbcType.Decimal;
                break;

                case "System.Double":
                result = OdbcType.Double;
                break;

                case "System.Guid":
                result = OdbcType.UniqueIdentifier;
                break;

                case "System.Int16":
                result = OdbcType.SmallInt;
                break;

                case "System.Int32":
                result = OdbcType.Int;
                break;

                case "System.Int64":
                result = OdbcType.BigInt;
                break;

                //case typeof(object).ToString():
                //result=OdbcType.o
                //break;

                case "System.String":
                result = OdbcType.NVarChar;
                break;

                //default:
                //break;
            }
            return result;
        }

        public DbType getDbType_Modify ( string typeName )
        {
            DbType result = new DbType();

            switch (typeName)
            {
                case "VARCHAR":
                result = DbType.StringFixedLength;
                break;
                case "LONGBINARY":
                result = DbType.Binary;
                break;
                case "DATETIME":
                result = DbType.DateTime;
                break;
                case "INTEGER":
                result = DbType.Int32;
                break;
                case "DOUBLE":
                result = DbType.Double;
                break;
                case "LONGCHAR":
                result = DbType.String;
                break;

            }
            return result;
        }
        public byte[] GetBytes ( string field )
        {
            byte[] resultArray;
            try
            {

                if (dataContainer == null)
                {
                    BeginInitialize();
                }
                //currentRecord = 1;

                resultArray = (byte[])dataContainer.Rows[currentRecord][field];


                return resultArray;
            }
            catch (Exception)
            {
                return null;
            }


        }

        public ColumnType GetColumnTypeFromSytemType ( string typeName )
        {
            ColumnType result = new ColumnType();
            switch (typeName)
            {
                case "System.Boolean":
                result = ColumnType.Boolean;
                break;
                case "System.Byte":
                result = ColumnType.Text;
                break;

                case "System.Byte[]":
                result = ColumnType.Photo;
                break;

                case "System.DateTime":
                result = ColumnType.DateTime;
                break;

                case "System.Decimal":
                result = ColumnType.Real;
                break;

                case "System.Double":
                result = ColumnType.Real;
                break;

                case "System.Guid":
                result = ColumnType.Text;
                break;

                case "System.Int16":
                result = ColumnType.Integer;
                break;

                case "System.Int32":
                result = ColumnType.Integer;
                break;

                case "System.Int64":
                result = ColumnType.Integer;
                break;

                //case typeof(object).ToString():
                //result=OdbcType.o
                //break;

                case "System.String":
                result = ColumnType.Text;
                break;
            }
            return result;
        }

        public OdbcType GetdbTypeFromDisplayType ( string typeName )
        {
            OdbcType type = new OdbcType();
            switch (typeName)
            {
                case "Text":
                type = OdbcType.NVarChar;
                break;
                case "Photo":
                type = OdbcType.Image;
                break;
                case "DateTime":
                type = OdbcType.DateTime;
                break;
                case "IntegerNumber":
                type = OdbcType.Int;
                break;
                case "Number":
                type = OdbcType.Double;
                break;
                case "Memo":
                type = OdbcType.Text;
                break;

            }
            return type;
        }

        public string GetDisplayTypeFromDbType ( OdbcType typeName )
        {
            string result = "";
            switch (typeName)
            {
                case OdbcType.NVarChar:
                result = "Text";
                break;
                case OdbcType.Image:
                result = "Photo";
                break;
                case OdbcType.DateTime:
                result = "DateTime";
                break;
                case OdbcType.Int:
                result = "IntegerNumber";
                break;
                case OdbcType.Double:
                result = "Number";
                break;
                case OdbcType.Text:
                result = "Memo";
                break;

            }
            return result;
        }
        public void updateQuery_ToDataSource ( string query, string queryName, string[] argumentList, bool useInoutForm, string sortOrder )
        {
            int tempIndex;
            QueryClass queryClassObj = new QueryClass();
            queryClassObj.Query = query;
            queryClassObj.SortOrder = sortOrder;
            queryClassObj.QueryName = queryName;
            queryClassObj.inputArgList = argumentList;
            queryClassObj.UseInputForm = useInoutForm;
            tempIndex= this.GetQueryIndex(queryName);
            if (tempIndex != -1)
                this.QuerryList[tempIndex] = queryClassObj;
        }
        public void saveQuery_ToDataSource ( string query, string queryName, string[] argumentList,bool useInoutForm,string sortOrder )
        {         
            QueryClass queryClassObj = new QueryClass();
            queryClassObj.Query = query;
            queryClassObj.SortOrder = sortOrder;
            queryClassObj.QueryName = queryName;
            queryClassObj.inputArgList =argumentList;
            queryClassObj.UseInputForm = useInoutForm;      
            this.QuerryList.Add(queryClassObj);
        }

        public bool save_ToDatabase ( List<FieldValues> FSValuesList, int addEditStatus, PKField pkFieldObj )
        {
            bool result = true;
            bool AddPkeyValue = false;
            OdbcConnection conn = new OdbcConnection(this.connectionString);
            OdbcCommand com = conn.CreateCommand();
            OdbcParameter parameter;
            string querry1, querry2, tempQuery, tableTemp;
            int i;
            try
            {
                tempQuery = "";
                querry1 = "";
                com.Parameters.Clear();
                if (this.DataSourseType == DSNType.Excel)
                    tableTemp = "[" + this.TableName + "]";
                else
                    tableTemp = this.TableName;

                PKFilefValueString = "";
                if (addEditStatus == 1)
                    tempQuery = "update " + tableTemp + " set ";
                else
                    tempQuery = "insert into " + tableTemp + " (";

                //+this.GetCompleteFieldString();
                //if (!querry1.Contains("Person_ID"))
                //{
                //    querry1 += ",Person_ID";
                //    AddPkeyValue = true;
                //}


                querry2 = ") values(";
                for (i = 0; i < FSValuesList.Count; i++)
                {
                    if (FSValuesList[i].Value != null)
                    {
                        if (IsNumber(FSValuesList[i].type) & FSValuesList[i].Value.ToString() == "")
                            continue;
                        else if (FSValuesList[i].Value.ToString() == "")
                            continue;

                        if (addEditStatus == 0)
                        {
                            querry1 += FSValuesList[i].Name + ",";
                            querry2 += "?,";
                        }
                        else
                        {
                            querry1 += FSValuesList[i].Name + "=?,";
                        }
                        parameter = com.CreateParameter();
                        parameter.ParameterName = "@param" + i;
                        parameter.Value = FSValuesList[i].Value;
                        parameter.OdbcType = GetOdbcTypeFromType(FSValuesList[i].type);
                        com.Parameters.Add(parameter);
                    }
                    //else
                    //{
                    //    querry1 += FSValuesList[i].Name + ",";
                    //}
                }
                querry1 = querry1.TrimEnd(new char[] { ',' });


                //for (i = 0; i < this.FieldsList.Count; i++)


                //if (AddPkeyValue)
                // querry2 += "?,";
                //querry2 += PKFilefValueString.TrimEnd(new char[] { ',' });
                if (addEditStatus == 0)
                    querry1 = tempQuery + querry1 + querry2.TrimEnd(new char[] { ',' }) + ")";
                else
                {
                    if (querry1 != "")
                    {
                        if (IsString(pkFieldObj.PKType))
                            querry1 = tempQuery + querry1 + " where " + this.PKFieldName + "='" + pkFieldObj.PKValue + "'";
                        else
                            querry1 = tempQuery + querry1 + " where " + this.PKFieldName + "=" + pkFieldObj.PKValue;
                    }
                    else
                        return true;
                }



                conn.Open();
                //cmdOpen(com);
                com.CommandText = querry1;

           //     MessageBox.Show(querry1);

                //for (i = 0; i < c.Count; i++)
                //{

                //               //parameter.
                //    parameter = com.CreateParameter();
                //    parameter.ParameterName = "@param" + i;
                //    parameter.Value = FSValuesList[i].Value;
                //    parameter.OdbcType  = GetOdbcTypeFromType(FSValuesList[i].type);
                //    com.Parameters.Add(parameter);

                //    //if (FSValuesList[i].type == "Photo")
                //    //{

                //    //}
                //    //else if (FSValuesList[i].type == "Text")
                //    //    {
                //    //        //querry1 += "'" + +"',";
                //    //        querry2 += "'" + FSValuesList[i].Value.ToString() + "',";
                //    //    }
                //    //else if (FSValuesList[i].type == "Number")
                //    //    {
                //    //        querry2 += FSValuesList[i].Value.ToString() + ",";
                //    //    }
                //    ////else if (FSValuesList[i].type == "DateTime")
                //    ////    {
                //    ////        querry2 += "'#" + FSValuesList[i].Value.ToString() + "#',";
                //    ////    }
                //    //else 
                //    //    //if (FSValues.type == "Real")
                //    //    {
                //    //        querry2 += "'" + FSValuesList[i].Value.ToString() + "',";
                //    //    }
                //}

                com.ExecuteNonQuery();
                //cmdClose(com);
                conn.Close();
                com.Dispose();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                result = false;
            }
            finally
            {
                //this.con.Close();
            }
            return result;
        }


        public string GetSystemType ( OleDbType type )
        {
            string typeName = "";
            switch (type)
            {
                case OleDbType.VarChar:
                case OleDbType.WChar:
                case OleDbType.VarWChar:
                case OleDbType.Char:
                typeName = "Text";
                break;
                case OleDbType.Binary:
                typeName = "Photo";
                break;
                case OleDbType.Date:
                typeName = "DateTime";
                break;
                case OleDbType.Integer:
                typeName = "Number";
                break;
                case OleDbType.Double:
                case OleDbType.Decimal:
                typeName = "Real";
                break;

            }
            return typeName;

        }
        public int GetRecordNumber()
        {
            return this.dataContainer.Rows.Count;
        }
        public DataRow SelectRecord(int recordcount)
        {
            return dataContainer.Rows[recordcount];
        }
        public void LoadTextAndPhotoFileds ( )
        {
            try
            {
                PhotoFieldList = this.GetPhotoFields();
                TextFieldList = this.GetTextFields();
            }
            catch (Exception)
            {

            }
        }


        public List<Column> GetPhotoFields ( )
        {
            List<Column> result = new List<Column>();
            OdbcConnection con = new OdbcConnection();
            con.ConnectionString = connectionString;
            con.Open();
            OdbcCommand com = con.CreateCommand();
            this.CreateQuery(" * ");
            com.CommandText = this.Query;
            OdbcDataReader reader = com.ExecuteReader(CommandBehavior.SchemaOnly);


            DataTable schemaTable = reader.GetSchemaTable();
            //result.Add(new Column("None"));
            foreach (DataRow datRow in schemaTable.Rows)
            {
                if (datRow[5].ToString() == "System.Byte[]")
                    result.Add(new Column(datRow[0].ToString()));
            }

            com.Dispose();
            reader.Close();
            reader = null;
            con.Close();
            return result;
        }
        public List<Column> GetTextFields ( )
        {
          //  List<Column> result = new List<Column>();
          //  OdbcConnection con = new OdbcConnection();
          //  con.ConnectionString = connectionString;
          //  con.Open();
          //  OdbcCommand com = con.CreateCommand();
          //  com.CommandText = this.Query;
          //  OdbcDataReader reader = com.ExecuteReader(CommandBehavior.SchemaOnly);

          //  DataTable schemaTable = reader.GetSchemaTable();


          //  var lines = new List<string>();

          //  //string[] columnNames = schemaTable.Columns.Cast<DataColumn>().
          //  //                                  Select(column => column.ColumnName).
          //  //                                  ToArray();

          //  //var header = string.Join(",", columnNames);
          //  //lines.Add(header);

          //  var valueLines = schemaTable.AsEnumerable()
          //                     .Select(row => string.Join(",", row.ItemArray));
          //  lines.AddRange(valueLines);

          ////  File.WriteAllLines("excel1.csv", lines);

          //  //result.Add(new Column(""));
          //  foreach (DataRow datRow in schemaTable.Rows)
          //  {
          //      if (datRow[5].ToString() != "System.Byte[]")
          //          result.Add(new Column(datRow[0].ToString(), GetColumnTypeFromSytemType(datRow[5].ToString())));
          //  }

          //  com.Dispose();
          //  reader.Close();
          //  reader = null;
            
          //  con.Close();
          //  return result;
            return null;
        }
        public int GetNonPrintedRowsCount ( )
        {
            int resultCount = 0;
            //OdbcConnection con = new OdbcConnection();
            OdbcConnection con = new OdbcConnection(this.connectionString);
            //con.ConnectionString = this.ConnectionString;
            try
            {
              
                con.Open();
                OdbcCommand com = con.CreateCommand();
                if (UseCustomQuery)
                    com.CommandText = this.Query + " where " + this.CustomQuery + " and (" + this.TextField_PStatus + "='0' OR " + this.TextField_PStatus + "='' OR " + this.TextField_PStatus + " is null) " + this.SortOrder;
                else
                {
                    if (this.DataSourseType == DSNType.Oracle)
                    {
                        com.CommandText = this.custQuery + " and (" + this.TextField_PStatus + "='0' OR " + this.TextField_PStatus + "='' OR " + this.TextField_PStatus + " is null)";
                    }
                    else
                        com.CommandText = this.custQuery + " where (" + this.TextField_PStatus + "='0' OR " + this.TextField_PStatus + "='' OR " + this.TextField_PStatus + " is null)";
                    //com.CommandText = this.Query + " where (" + this.TextField_PStatus + "='0' OR " + this.TextField_PStatus + "='' OR " + this.TextField_PStatus + " is null)";
                    
                }
                //string str = CreateCompleteQuery(this.GetFieldString_FullList());
                OdbcDataAdapter da = new OdbcDataAdapter();
                da.SelectCommand = com;
                //OdbcDataReader reader = com.ExecuteReader();
                DataSet ds = new DataSet();
                da.Fill(ds);
                if (ds != null)
                    resultCount = ds.Tables[0].Rows.Count;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
            }
            finally
            {
                con.Close();
            }
            return resultCount;
        }
        public List<Column> GetFields ( string typeInfo )
        {
            List<Column> result = new List<Column>();
            OdbcConnection con = new OdbcConnection();
            con.ConnectionString = connectionString;
            con.Open();
            OdbcCommand com = con.CreateCommand();
            com.CommandText = this.Query;
            OdbcDataReader reader = com.ExecuteReader(CommandBehavior.SchemaOnly);


            //DataTable schemaTable = reader.GetSchemaTable();
            //result.Add(new Column("None"));
            //foreach (DataRow datRow in schemaTable.Rows)
            //{
            //    if (datRow[5].ToString() == typeInfo)
            //        result.Add(new Column(datRow[0].ToString()));
            //}



            for (int i = 0; i < reader.FieldCount; i++)
                if (reader.GetName(i).GetType().ToString() == typeInfo)
                    result.Add(new Column(reader.GetName(i)));

            reader.Close();
            reader = null;
            com.Dispose();
            con.Close();
            return result;
        }
        /// <summary>
        /// Initializes the data
        /// </summary>
        private void BeginInitialize ( )
        {

            ////OdbcConnection con = new OdbcConnection();
            //OdbcConnection con = new OdbcConnection(this.connectionString);
            ////con.ConnectionString = this.ConnectionString;
            //try
            //{

            //    con.Open();
            //    OdbcCommand com = con.CreateCommand();
            //    if (UseCustomQuery)
            //        com.CommandText = this.Query + " where " + this.CustomQuery+this.SortOrder;
            //    else
            //        //com.CommandText = this.Query + " order by ROW_NUMBER() OVER  (ORDER BY (SELECT 0)) desc"; ;
            //        com.CommandText = this.custQuery  ;
            //    //com.CommandText = this.Query;
            //    //string str = CreateCompleteQuery(this.GetFieldString_FullList());
            //    OdbcDataAdapter da = new OdbcDataAdapter();
            //    da.SelectCommand = com;
            //    //OdbcDataReader reader = com.ExecuteReader();
            //    DataSet ds = new DataSet();
            //    da.Fill(ds);





            //    var lines = new List<string>();

            //    //string[] columnNames = ds.Tables[0].Columns.Cast<DataColumn>().
            //    //                                  Select(column => column.ColumnName).
            //    //                                  ToArray();

            //    //var header = string.Join(",", columnNames);
            //    //lines.Add(header);

            //    var valueLines = ds.Tables[0].AsEnumerable()
            //                       .Select(row => string.Join(",", row.ItemArray));
            //    lines.AddRange(valueLines);

            ////    File.WriteAllLines("excel.csv", lines);


            //    this.dataContainer = ds.Tables[0];
            //    com.Dispose();
                
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
            //finally
            //{
            //    con.Close();
            //}
        }

        public void FillContainerTable ( )
        {
            BeginInitialize();
        }

        public void EndInitialize ( )
        {
            dataContainer.Dispose();
            this.dataContainer = null;
            this.currentRecord = 0;
        }

        public bool IsDataBaseConnected ( )
        {
            if (this.dataContainer != null)
            {
                //if (this.dataContainer.Rows.Count > 0)
                //    return true;
                //else
                  //  return false;
                return true;
            }
            else
                return false;
        }
        public override string ToString ( )
        {
            return "Type : ";
            //this.DisplayName + " \n\r " + "Chaîne de connection : " + this.ConnectionString;
        }
        public bool IsValid ( )
        {
            if (string.IsNullOrEmpty(this.connectionString) || string.IsNullOrEmpty(this.Query))
                return false;
            else
                return true;
        }
        internal bool MarkAllPrintStatus ( bool status, string textField, string oneOrAll )
        {
            bool result = true;
            bool AddPkeyValue = false;
            OdbcConnection conn = new OdbcConnection(this.connectionString);
            OdbcCommand com = conn.CreateCommand();
            OdbcParameter parameter;
            string tempQuery, tableTemp;
            int i;
            try
            {

                tempQuery = "";
                com.Parameters.Clear();

                if (this.DataSourseType == DSNType.Excel)
                    tableTemp = "[" + this.TableName + "]";
                else
                    tableTemp = this.TableName;
                if (oneOrAll == "1")
                {
                    tempQuery = "update " + tableTemp + " set " + textField + "=?," + this.DateTimeField_PStatus + "=?" + " where " + PKFieldObj.PKName + "=?";
                }
                else     //All
                {                   
                    
                    tempQuery = "update " + tableTemp + " set " + textField + "=?,"+this.DateTimeField_PStatus+"=?";
                    if (UseCustomQuery)
                        tempQuery += " where " + this.CustomQuery ;
                }


                parameter = com.CreateParameter();
                parameter.ParameterName = "@paramText";
                if(status)
                parameter.Value = "1";
                else
                    parameter.Value = "0";
                parameter.OdbcType = OdbcType.NChar;
                com.Parameters.Add(parameter);

                parameter = com.CreateParameter();
                parameter.ParameterName = "@paramDate"; 
                if(!status)
                    parameter.Value = DBNull.Value;
                else
                    parameter.Value = DateTime.Today.Date;
                parameter.OdbcType = OdbcType.DateTime;
                com.Parameters.Add(parameter);

                if (oneOrAll == "1")       //Add parameter for one
                {
                    parameter = com.CreateParameter();
                    parameter.ParameterName = "@paramPKValue";
                    parameter.Value = GetValue(this.PKFieldObj.PKName);
                    parameter.OdbcType = GetOdbcTypeFromType(this.PKFieldObj.PKType);
                    com.Parameters.Add(parameter);

                }
                //parameter = com.CreateParameter();
                //parameter.ParameterName = "@paramPKValue";
                //parameter.Value = GetValue(this.PKFieldObj.PKName);
                //parameter.OdbcType = GetOdbcTypeFromType(this.PKFieldObj.PKType);
                //com.Parameters.Add(parameter);

                conn.Open();
                //cmdOpen(com);
                com.CommandText = tempQuery;
                com.ExecuteNonQuery();
                //cmdClose(com);
                conn.Close();
                com.Dispose();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                result = false;
            }
            finally
            {
                conn.Close();
            }
            return result;
        }


        internal bool UpdatePrintStatus ( bool status, string dataTimeField, string textField )
        {
            bool result = true;
            bool AddPkeyValue = false;
            OdbcConnection conn = new OdbcConnection(this.connectionString);
            OdbcCommand com = conn.CreateCommand();
            OdbcParameter parameter;
            string tempQuery, tableTemp;
            int i;
            try
            {


                tempQuery = "";

                com.Parameters.Clear();

                if (this.DataSourseType == DSNType.Excel)
                    tableTemp = "[" + this.TableName + "]";
                else
                    tableTemp = this.TableName;

                tempQuery = "update " + tableTemp + " set " + dataTimeField + "=?," + textField + "=? where " + this.PKFieldObj.PKName + "=?";

                parameter = com.CreateParameter();
                parameter.ParameterName = "@paramDateTime";
                parameter.Value = System.DateTime.Now;
                parameter.OdbcType = OdbcType.DateTime;
                com.Parameters.Add(parameter);

                parameter = com.CreateParameter();
                parameter.ParameterName = "@paramText";
                parameter.Value = status;
                parameter.OdbcType = OdbcType.Int;
                com.Parameters.Add(parameter);

                parameter = com.CreateParameter();
                parameter.ParameterName = "@paramPKValue";
                parameter.Value = GetValue(this.PKFieldObj.PKName);
                parameter.OdbcType = GetOdbcTypeFromType(this.PKFieldObj.PKType);
                com.Parameters.Add(parameter);

                conn.Open();
                //cmdOpen(com);
                com.CommandText = tempQuery;
                com.ExecuteNonQuery();
                //cmdClose(com);
                conn.Close();
                com.Dispose();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                result = false;
            }
            finally
            {
                conn.Close();
            }
            return result;
        }


        internal bool IsRowValid ( )
        {
            if (currentRecord < RowsCount)
                return true;
            else
                return false;
        }

        internal bool IsRowValidEqual()
        {
            if (currentRecord == RowsCount)
                return true;
            else
                return false;
        }


        #region ISerializable Members




        public DataSource ( SerializationInfo info, StreamingContext context )
        {
            try
            {
              //  this.FingerprintSourceList = info.GetValue("FingerprintSourceList", typeof(List<FingerprintInfo>)) as List<FingerprintInfo>;
            }
            catch (Exception)
            {

            }
            try
            {
                this.database = info.GetString("database");
            }
            catch (Exception)
            {

            }
            try
            {
                this.DataSourceName = info.GetString("DataSourceName");
            }
            catch (Exception)
            {

            }
            try
            {
                //this.ImageSourceList = info.GetValue("ImageSourceList", typeof(List<ImageSourceInfo>)) as List<ImageSourceInfo>;
            }
            catch (Exception)
            {

            }
            try
            {
              // this.SignatureSourceList = info.GetValue("SignatureSourceList", typeof(List<SignatureInfo>)) as List<SignatureInfo>;
            }
            catch (Exception)
            {

            }
            try
            {
                this.ColumnList = info.GetValue("ColumnList", typeof(List<Column>)) as List<Column>;
            }
            catch (Exception)
            {
              
            }
            try
            {
                this.connectionString = info.GetString("ConnectionString");
            }
            catch (Exception)
            {
            }
            try
            {
                this.CustomQuery = info.GetString("CustomQuery");
            }
            catch (Exception)
            {
              
            }
            try
            {
                this.DataSourseType = (DSNType)info.GetValue("DataSourseType", typeof(DSNType));
            }
            catch (Exception)
            {
              
            }
            try
            {
                this.PKFieldExists = info.GetBoolean("PKFieldExists");
            }
            catch (Exception)
            {
            
            }
            try
            {
                this.PKFieldName = info.GetString("PKFieldName");
            }
            catch (Exception)
            {
              
            }
            try
            {
                this.PKFieldObj = (PKField)info.GetValue("PKFieldObj", typeof(PKField));
                if (this.PKFieldObj.PKType == null)
                {
                }
            }
            catch (Exception)
            {
              
            }
            try
            {
                this.DSN = info.GetString("DSN");
            }
            catch (Exception)
            {
               
            }
            try
            {
                this.Fields = (ArrayList)info.GetValue("Fields", typeof(ArrayList));
            }
            catch (Exception)
            {
               
            }
            try
            {
                this.IsPhotoIncluded = info.GetBoolean("IsPhotoIncluded");
            }
            catch (Exception)
            {
             
            }
            try
            {
                this.PWD = info.GetString("PWD");
            }
            catch (Exception)
            {
            }
            try
            {
                this.Query = info.GetString("Query");
            }
            catch (Exception)
            {
            }
            try
            {
                this.custQuery = info.GetString("custQuery");
            }
            catch (Exception)
            {
            }
            try
            {
                this.TableName = info.GetString("TableName");
            }
            catch (Exception)
            {
            }
            try
            {
                this.UID = info.GetString("UID");
            }
            catch (Exception)
            {
            }

            try
            {
                this.QuerryList = (List<QueryClass>)info.GetValue("QuerryList", typeof(List<QueryClass>));
            }
            catch (Exception)
            {

            }
          
        }
        #endregion



        #region ISerializable Members

        void ISerializable.GetObjectData ( SerializationInfo info, StreamingContext context )
        {
            try
            {
                info.AddValue("ColumnList", this.ColumnList);
                info.AddValue("DataSourceName", this.DataSourceName);
                info.AddValue("database", this.database);
                info.AddValue("ConnectionString", this.connectionString);
                info.AddValue("CustomQuery", this.CustomQuery);
                //info.AddValue("CustomQuery", this.SortOrder);
                info.AddValue("DataSourseType", this.DataSourseType);
                info.AddValue("DSN", this.DSN);
                info.AddValue("Fields", this.Fields);
                info.AddValue("PKFieldExists", this.PKFieldExists);
                info.AddValue("PKFieldName", this.PKFieldName);
                info.AddValue("PKFieldObj", this.PKFieldObj);
                if (PKFieldObj.PKType == null)
                {
                }
                info.AddValue("IsPhotoIncluded", this.IsPhotoIncluded);
                info.AddValue("PWD", this.PWD);
                info.AddValue("Query", this.Query);
                info.AddValue("custQuery", this.custQuery);
                info.AddValue("TableName", this.TableName);
                info.AddValue("UID", this.UID);
                // info.AddValue("SignatureSourceList", this.SignatureSourceList);
                // info.AddValue("ImageSourceList", this.ImageSourceList);
             //   info.AddValue("FingerprintSourceList", this.FingerprintSourceList);
                //try
                //{
                info.AddValue("QuerryList", this.QuerryList);


                //}
                //catch (Exception)
                //{


                //}
            }
            catch 
            { }
           
        }

        #endregion





        internal void DeleteQueryList ( string queryName )
        {

            QueryClass resultObj = this.QuerryList.Find(delegate( QueryClass temp )
            {
                return (temp.QueryName == queryName);
            });
            if (resultObj != null)
                this.QuerryList.Remove(resultObj);
        }

        internal void LoadQueryList ( ToolStripComboBox comboBox,string queryName )
        {
            comboBox.Items.Clear(); 
            comboBox.Items.Add("None");
            for (int i = 0; i < this.QuerryList.Count; i++)
            {                  
               
                comboBox.Items.Add(((QueryClass)this.QuerryList[i]).QueryName);
            }
            if (queryName != "")
            {
                int index = comboBox.FindString(queryName);
                comboBox.SelectedIndex = index;
            }
            //comboBox.ComboBox.DataSource = this.QuerryList;
            //comboBox.ComboBox.DisplayMember = "QueryName";
            //comboBox.ComboBox.di = "QueryName";
        }

        internal QueryClass GetQuery ( string name )
        {
               QueryClass resultObj = this.QuerryList.Find(delegate( QueryClass temp )
                    {
                        return (temp.QueryName == name);
                    });
               return resultObj;  
        }
        internal int GetQueryIndex ( string name )
        {
            int result = -1;
            result = this.QuerryList.FindIndex(delegate( QueryClass temp )
             {
                 return (temp.QueryName == name);
             });
            return result;
        }


        internal void ClearPrintSelectionCounter()
        {
            try
            {
                this.currentRecord_PrintSelction = 0;
                currentRecord = Convert.ToInt32(this.ListRowIndexes[currentRecord_PrintSelction]);

            }
            catch (Exception)
            {

            }
        }

        internal void ClearNonPrintRows()
        {
            try
            {
                System.Data.DataRow[] rows = this.dataContainer.Select("Print=0");

                foreach (DataRow row in rows)
                {
                    this.dataContainer.Rows.Remove(row);
                }
            }
            catch (Exception ex) { MessageBox.Show("Code 50:" + ex.Message); }
        }

        internal void ClearNonPrintRows(DataSet ds)
        {
            try
            {
                System.Data.DataRow[] rows = ds.Tables[0].Select("Print=0");

                foreach (DataRow row in rows)
                {
                    ds.Tables[0].Rows.Remove(row);
                }
            }
            catch (Exception ex) { MessageBox.Show("Code 53:" + ex.Message); }
        }
    }

    [Serializable()]
    public class QueryClass
    {
        public QueryClass ( )
        {

        }

        public string[] inputArgList = new string[3];
        private string _SortOrder = "";
        public string SortOrder
        {
            get
            {
                return _SortOrder;
            }
            set
            {
                _SortOrder = value;
            }
        }

        private string _QueryName = "";
        public string QueryName
        {
            get
            {
                return _QueryName;
            }
            set
            {
                _QueryName = value;
            }
        }

        private string _Query = "";
        public string Query
        {
            get
            {
                return _Query;
            }
            set
            {
                _Query = value;
            }
        }

        private string _custquery = "";
        public string custQuery
        {
            get
            {
                return _custquery;
            }
            set
            {
                _custquery = value;
            }
        }

        private bool _UseInputForm = false;
        public bool UseInputForm
        {
            get
            {
                return _UseInputForm;
            }
            set
            {

                _UseInputForm = value;

            }
        }
    }

}
