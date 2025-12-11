using CsWin32.RawPrinterHelper;
using System.Text;

string escPosCommand = "\x1B\x40\n\x1B\x21\x08\x1D\x21\x11\x1B\x61\x01" +
    "github.com/cancakar35" +
    "\n\n\n\n\n\n\n\n\n\n\x1D\x21\x00\x1B\x21\x00\x1D\x56\x00";

RawPrinterHelper.SendBytesToPrinter("80mm Series Printer", Encoding.ASCII.GetBytes(escPosCommand), "Default");
