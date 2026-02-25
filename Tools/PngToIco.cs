using System;
using System.Drawing;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        string src = args[0];
        string dst = args[1];
        
        using (Bitmap bmp = new Bitmap(src))
        {
             // Resume a standard size for icon
             using (Bitmap resized = new Bitmap(bmp, new Size(256, 256)))
             {
                 IntPtr hIcon = resized.GetHicon();
                 using (Icon icon = Icon.FromHandle(hIcon))
                 {
                     using (FileStream fs = new FileStream(dst, FileMode.Create))
                     {
                         icon.Save(fs);
                     }
                 }
                 Console.WriteLine("Icon created.");
             }
        }
    }
}
