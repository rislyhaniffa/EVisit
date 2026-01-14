using System;
using System.Collections.Generic;
using System.Text;

using System.Runtime.InteropServices;


namespace BizDraw.Data
{
    internal sealed class NativeMethods
    {
        private NativeMethods ( )
        {
        }

        #region Macros

        internal static bool SQL_SUCCEEDED ( short rc )
        {
            return (((rc) & (~1)) == 0);
        }



        #endregion






        #region Functions

        [DllImport("odbc32.dll")]
        internal static extern short SQLAllocEnv ( out IntPtr EnvironmentHandle );

        [DllImport("odbc32.dll")]
        internal static extern short SQLAllocConnect ( IntPtr EnvironmentHandle, out IntPtr ConnectionHandle );

        [DllImport("odbc32.dll", EntryPoint = "SQLDriverConnectW", CharSet = CharSet.Unicode)]
        internal static extern short SQLDriverConnect ( IntPtr hdbc, IntPtr hwnd, string szConnStrIn, short cbConnStrIn, System.Text.StringBuilder szConnStrOut, short cbConnStrOutMax, out short pcbConnStrOut, ushort fDriverCompletion );

        [DllImport("odbc32.dll")]
        internal static extern short SQLDisconnect ( IntPtr ConnectionHandle );

        [DllImport("odbc32.dll")]
        internal static extern short SQLFreeConnect ( IntPtr ConnectionHandle );

        [DllImport("odbc32.dll")]
        internal static extern short SQLFreeEnv ( IntPtr EnvironmentHandle );



        #endregion


        #region Constants



        // ODBC Driver prompt options
        internal const ushort
            SQL_DRIVER_PROMPT = 2;
        internal const ushort
            SQL_DRIVER_COMPLETE = 3;
        internal const ushort
            SQL_DRIVER_COMPLETE_REQUIRED = 1;

        // ODBC return values
        internal const short
            SQL_NO_DATA = 100;

        #endregion
    }
}
