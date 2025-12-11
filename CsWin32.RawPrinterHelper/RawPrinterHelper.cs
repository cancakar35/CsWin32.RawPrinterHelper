using System.Runtime.InteropServices;
using Windows.Win32;
using Windows.Win32.Graphics.Printing;

namespace CsWin32.RawPrinterHelper
{
    public class RawPrinterHelper
    {
        public static bool SendBytesToPrinter(string printerName, ReadOnlySpan<byte> bytes, string? docName = null)
        {
            bool result = false;
            if (PInvoke.OpenPrinterA(printerName, out var hPrinter, null))
            {
                IntPtr pAnsiRaw = Marshal.StringToHGlobalAnsi("RAW");
                IntPtr pAnsiDocName = Marshal.StringToHGlobalAnsi(docName ?? "Default");
                try
                {
                    var docInfo = new DOC_INFO_1A
                    {
                        pDatatype = new Windows.Win32.Foundation.PSTR(pAnsiRaw),
                        pDocName = new Windows.Win32.Foundation.PSTR(pAnsiDocName),
                        pOutputFile = null
                    };
                    if (PInvoke.StartDocPrinterA(hPrinter, 1, docInfo) != 0)
                    {
                        if (PInvoke.StartPagePrinter(hPrinter))
                        {
                            result = PInvoke.WritePrinter(hPrinter, bytes, out _);
                            PInvoke.EndPagePrinter(hPrinter);
                        }
                        PInvoke.EndDocPrinter(hPrinter);
                    }
                }
                finally
                {
                    Marshal.FreeHGlobal(pAnsiRaw);
                    Marshal.FreeHGlobal(pAnsiDocName);
                    hPrinter.Close();
                }
            }

            return result;
        }
    }
}
