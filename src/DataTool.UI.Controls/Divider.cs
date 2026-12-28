using System.Windows.Controls;

namespace DataTool.UI.Controls
{
    /// <summary>Đường kẻ ngang ngăn các nhóm nội dung.</summary>
    public class Divider : Border
    {
        public Divider()
        {
            SetResourceReference(StyleProperty, "DT.Divider");
        }
    }
}
