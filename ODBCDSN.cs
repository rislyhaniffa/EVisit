using System;
using System.Runtime.InteropServices;
using System.Collections.Generic;

namespace EIDAutoPoppulate.ODBC
{
	/// <summary>
	/// Summary description for ODBCDSN.
	/// </summary>
    /// 
	public class ODBCDSN
	{

		private string m_DSNName = null;
		private string m_DSNDriverName = null;
		private string m_DSNDescription = null;
		private string m_DSNServerName = null;
		private string m_DSNDrivr = null;
        private string m_DSNUID = null;
        private string m_DSNPWD = null;

		private ODBCDSN(string dsnName, string dsnDriverName,
			string description, string server, string driver,string userID,string password)
		{
			m_DSNName = dsnName;
			m_DSNDriverName = dsnDriverName;
			m_DSNDescription = description;
			m_DSNServerName = server;
			m_DSNDrivr = driver;
            m_DSNUID = userID;
            m_DSNPWD = password;
		}

		public static ODBCDSN ParseForODBCDSN(string dsnName, string dsnDriverName,
			string []dsnElements, string[] dsnElmVals)
		{
			ODBCDSN odbcdsn = null;

			if (dsnElements != null && dsnElmVals != null)
			{
				int i=0;
				string description = null;
				string server = null;
				string driver = null;
                string userID = null;
                string password = null;

				// For each element defined for a typical DSN get
				// its value.
				foreach (string dsnElement in dsnElements)
				{
					switch (dsnElement.ToLower())
					{
						case "description":
							description = dsnElmVals[i];
							break;
						case "server":
							server = dsnElmVals[i];
							break;
						case "driver":
							driver = dsnElmVals[i];
							break;
                        case "uid": case "userid": case "lastuser":
                            userID = dsnElmVals[i];
                            break;
                        case "pwd":
                            password = dsnElmVals[i];
                            break;
					}
					i++;
				}
				odbcdsn = new ODBCDSN(dsnName, dsnDriverName, 
					description, server, driver,userID,password); 
			}
			return odbcdsn;
		}

        public string GetDSNUserID ( )
        {
            return m_DSNUID;
        }

        public string GetDSNPassword ( )
        {
            return m_DSNPWD;
        }

		public string GetDSNName()
		{
			return m_DSNName;
		}

		public string GetDSNDriverName()
		{
			return m_DSNDriverName;
		}

		public string GetDSNDescription()
		{
			return m_DSNDescription;
		}

		public string GetDSNServerName()
		{
			return m_DSNServerName;
		}

		public string GetDSNDriverPath()
		{
			return m_DSNDrivr;
		}

		public override string ToString()
		{
			return GetDSNName();
		}
	}
    
}
