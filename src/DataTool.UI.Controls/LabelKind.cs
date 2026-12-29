namespace DataTool.UI.Controls
{
    /// <summary>Cỡ chữ của TextLabel. Mỗi kiểu ứng với style DT.Text.{Kind} trong Styles.xaml.</summary>
    public enum LabelKind
    {
        Body,
        PageTitle,
        SectionTitle,
        Caption,
        Overline
    }

    /// <summary>Màu chữ của TextLabel. Default là màu sẵn có của Kind.</summary>
    public enum LabelTone
    {
        Default,
        Strong,
        Muted,
        Primary,
        Success,
        Warning,
        Danger
    }
}
