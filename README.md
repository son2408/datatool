# DataTool

Ứng dụng desktop WPF (.NET Framework 4.8) để chạy các tác vụ xử lý dữ liệu.

## Cấu trúc solution

| Project | Vai trò |
|---|---|
| `DataTool.UI.Themes` | Theme dùng chung (màu, font, style) dựa trên MaterialDesignInXamlToolkit. Nạp bằng `Themes/Theme.xaml`. |
| `DataTool.UI.Controls` | Bộ component dùng chung cho mọi màn hình, xem mục "Component giao diện". |
| `DataTool.App` | Ứng dụng WPF (MVVM, CommunityToolkit.Mvvm). |
| `DataTool.Core` | ITask, TaskBase, TaskRegistry (tự quét tác vụ), TaskRunner (chạy nền, huỷ, ghi log file), `ProvinceProfile` (cấu hình một tỉnh). netstandard2.0, không phụ thuộc giao diện. |
| `DataTool.Configuration` | Đọc/ghi file cấu hình tỉnh `.yml` (giữ nguyên comment và thứ tự khoá khi lưu), thiết lập người dùng (`settings.yml`). netstandard2.0. |

Sắp thêm: `DataTool.VBDLIS`, `DataTool.ConsoleDemo`.

## Cấu hình tỉnh

Mỗi tỉnh là một file `.yml` trong một thư mục (chọn trong màn hình Cấu hình), ví dụ `gla_64.yml`:

```yaml
service_key: "GLA"
repository_backend: "VDFS"
#solr
solr_uri: "http://host:8696/solr"
solr_key: "GLALIS"
...
```

Thư mục đang dùng và tỉnh đang chọn được ghi nhớ trong `%AppData%\DataTool\settings.yml`.
Xoá một tỉnh trong app sẽ chuyển file vào thư mục con `_deleted`, không xoá hẳn.

## Trạng thái

- Cấu hình tỉnh: đọc/ghi file `.yml` thật.
- Giám sát đồng bộ vnlis hằng ngày: đọc `monitor_vnlis_hangngay` qua `DataTool.App/Vbdlis/GiamSatVnlisHangNgay.cs`.
  Ngưỡng dừng, ngưỡng cảnh báo và thời gian tự tải lại đặt bằng nút "Cấu hình" trên màn hình này, lưu trong `settings.yml`; mặc định ở file trên.
  Biểu đồ tổng hồ sơ chờ (chờ đồng bộ + chờ xoá) 24 giờ lấy số liệu từ hàm `LayLichSu` trong cùng file; hàm trả về rỗng thì biểu đồ để trống.
- Tác vụ: 2 tác vụ VBDLIS **giả lập** (`DataTool.App/Services/SampleTaskCatalog.cs`), sẽ chuyển sang
  project `DataTool.VBDLIS` (class implement `ITask`) ở bước sau.

## Component giao diện

Màn hình chỉ ghép component và truyền thuộc tính, không tự viết style. Sửa giao diện thì sửa một chỗ:
màu ở `DataTool.UI.Themes/Themes/Colors.xaml`, cỡ chữ ở `FontSizes.xaml`, nút ở `Styles.xaml`, từng component ở `DataTool.UI.Controls/Themes`.

| Component | Dùng cho | Thuộc tính chính |
| --- | --- | --- |
| `PageLayout` | Khung trang | `Description`, `Toolbar`, `Actions`, `Error`, `Footer` |
| `MasterDetail` | Danh sách và chi tiết, tự xếp dọc khi hẹp | `Detail`, `StackWidth` |
| `ScrollArea`, `Divider` | Vùng cuộn, đường kẻ | |
| `SectionCard` | Thẻ | `Header`, `Icon`, `HeaderActions`, `Background` |
| `DataTable` | Bảng | `HeaderBackground`, `HeaderForeground`, `EmptyText`; mỗi cột có `DataTable.Align`, `DataTable.IsStrong`, `DataTable.HeaderToolTip` |
| `ActionButton` | Nút | `Kind` (Primary, Secondary, Success, Danger, Text, Icon), `Icon`, `IsSpinning` |
| `TextLabel` | Chữ | `Kind` (PageTitle, SectionTitle, Body, Caption, Overline), `Tone` (Muted, Primary, Success, Warning, Danger) |
| `StatusBadge`, `StatusBanner` | Nhãn, khung thông báo | `Status` (Info, Success, Warning, Danger), `Icon` |
| `FilterChip` | Nút lọc có số đếm | `Status`, `Count`, `IsChecked` |
| `MetricBar`, `ValueRow` | Thanh số liệu, dòng nhãn và giá trị | `Label`, `Value` |
| `TimeLineChart` | Biểu đồ đường theo thời gian | `Points`, `From`, `To`, `MaxGap`, `Unit`, `EmptyText` |
| `FormField`, `SelectField`, `SwitchField`, `UnitField`, `PathBox`, `SearchBox`, `SearchPicker` | Ô nhập | `Label`, `Hint`, `Text` |
| `LogViewer`, `ProgressPanel`, `ConfirmDialog`, `InputDialog` | Log, tiến trình, hộp thoại | |

Ví dụ một màn hình mới có bảng:

```xml
<controls:PageLayout Description="Danh sách hồ sơ">
    <controls:PageLayout.Actions>
        <controls:ActionButton Kind="Primary" Icon="Refresh" Content="Tải lại" Command="{Binding ReloadCommand}" />
    </controls:PageLayout.Actions>

    <controls:DataTable ItemsSource="{Binding HoSo}">
        <controls:DataTable.Columns>
            <DataGridTextColumn Header="Mã" Width="120" Binding="{Binding Ma}" controls:DataTable.IsStrong="True" />
            <DataGridTextColumn Header="Tên" Width="*" Binding="{Binding Ten}" />
            <DataGridTextColumn Header="Số lượng" Width="100" Binding="{Binding SoLuong}" controls:DataTable.Align="Right" />
        </controls:DataTable.Columns>
    </controls:DataTable>
</controls:PageLayout>
```

## Build

Cần Windows với Visual Studio 2022 (hoặc .NET SDK 6+):

```
dotnet build DataTool.sln
```

Chạy `src/DataTool.App/bin/Debug/net48/DataTool.exe`.

## Ảnh chụp giao diện

`DataTool.exe --screenshots <thư mục>` mở các màn hình với dữ liệu mẫu và lưu PNG.
Trên GitHub Actions, bước này chỉ chạy khi commit có chữ `[screenshots]` hoặc chạy workflow thủ công;
ảnh được giữ 1 ngày.
