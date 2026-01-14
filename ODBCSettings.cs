using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EIDAutoPoppulate.ODBC
{
  public class ODBCSettings
    {
        public string TableName { get; set; }
        public string FieldMapping { get; set; }
        public string ConnectionString { get; set; }
        public string DisplayOrderID { get; set; }
        public string OdbcName { get; set; }
        public string DsnType { get; set; }
    }
}
