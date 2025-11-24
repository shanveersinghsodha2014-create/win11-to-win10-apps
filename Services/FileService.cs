using System;
using System.IO;
namespace ModPad.Services
{
    public class FileService
    {
        public bool IsBinaryFile(string filePath)
        {
            try
            {
                using (var fs = File.OpenRead(filePath))
                {
                    int length = (int)Math.Min(1024, fs.Length);
                    byte[] buffer = new byte[length];
                    fs.Read(buffer, 0, length);
                    foreach (byte b in buffer)
                    {
                        if (b == 0) return true; // null byte detected, likely binary
                    }
                }
            }
            catch
            {
                return true; // If error, treat as binary
            }
            return false;
        }
    }
}
