namespace DataTool.UI.Controls
{
    /// <summary>Kiểu của ActionButton. Mỗi kiểu ứng với style DT.Button.{Kind} trong Styles.xaml.</summary>
    public enum ButtonKind
    {
        /// <summary>Nút chính, nền màu chủ đạo.</summary>
        Primary,
        /// <summary>Nút phụ, nền trắng có viền.</summary>
        Secondary,
        /// <summary>Nền xanh lá.</summary>
        Success,
        /// <summary>Nền đỏ, cho thao tác xoá hoặc thay đổi dữ liệu.</summary>
        Danger,
        /// <summary>Chỉ có chữ, không nền không viền.</summary>
        Text,
        /// <summary>Nút tròn nhỏ chỉ có icon.</summary>
        Icon
    }
}
