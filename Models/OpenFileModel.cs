using System.Windows.Controls;
using ModPad.Controls;
namespace ModPad.Models
{
    public class OpenFileModel
    {
        public string? FilePath { get; set; }
        public TabItem? TabItem { get; set; }
        public TabContentControl? ContentControl { get; set; }
    }
}
