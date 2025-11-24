using System;
using System.IO;
using System.Text;
using System.Windows.Controls;
namespace ModPad.Controls
{
    public partial class BinaryEditor : TabContentControl
    {
        private byte[] _bytes = Array.Empty<byte>();

        public BinaryEditor()
        {
            InitializeComponent();
        }

        public void LoadFile(string filePath)
        {
            _bytes = File.ReadAllBytes(filePath);
            HexBox.Text = BytesToHex(_bytes);
        }

        public byte[] GetBytes()
        {
            try
            {
                return HexToBytes(HexBox.Text);
            }
            catch
            {
                return _bytes; // Return last valid bytes if parse error
            }
        }

        private string BytesToHex(byte[] bytes)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                if (i % 16 == 0) sb.AppendLine();
                sb.AppendFormat(""{0:X2} "", bytes[i]);
            }
            return sb.ToString();
        }

        private byte[] HexToBytes(string hex)
        {
            string[] parts = hex.Split(new char[] { ' ', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            byte[] bytes = new byte[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                bytes[i] = Convert.ToByte(parts[i], 16);
            }
            return bytes;
        }
    }
}
