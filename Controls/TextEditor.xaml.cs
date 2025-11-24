using System.IO;
using System.Text;
using System.Windows.Controls;
namespace ModPad.Controls
{
    public partial class TextEditor : TabContentControl
    {
        public TextEditor()
        {
            InitializeComponent();
        }

        public void LoadFile(string filePath)
        {
            string text = File.ReadAllText(filePath, Encoding.UTF8);
            EditorBox.Text = text;
        }

        public string GetText()
        {
            return EditorBox.Text;
        }
    }
}
