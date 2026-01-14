using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace EIDAutoPoppulate.Debug
{
   public class logs
    {
        public static void WriteLines(string line)
        {
            try
            {
                using (System.IO.StreamWriter file =
               new System.IO.StreamWriter(Application.StartupPath + "\\logs\\errlog_" + DateTime.Now.ToString("ddMMyyyy") + ".txt", true))
                {
                    file.WriteLine(line);
                }
            }
            catch { }
        }
    }
}
