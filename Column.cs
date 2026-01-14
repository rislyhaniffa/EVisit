using System;
using System.Collections.Generic;
using System.Text;

namespace EIDAutoPoppulate.ODBC
{
    [Serializable]
    [System.Runtime.InteropServices.ComVisible(true)]
    public enum ColumnType
    {
        Text,
        Integer,
        Money,
        Real,
        DateTime,
        Boolean,
        Photo
    }
    [Serializable]
    [System.Runtime.InteropServices.ComVisible(true)]
public class Column
    {
       
        private string _name;
        private ColumnType _type = ColumnType.Text ;
        
        public Column()
        {
        }
        public Column(string name)
        {
            Name = name;
        }
        public Column ( string name, ColumnType type )
        {
            Name = name;
            Type = type;
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
        public ColumnType Type
        {
            get { return _type; }
            set { _type = value; }
        }
    }
}
