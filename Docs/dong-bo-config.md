# Đồng bộ config từ Google Sheets vào Unity

Designer sửa Google Sheet → trong Unity bấm **Tools ▸ Config ▸ Update All** → dữ liệu vào asset của game.

## Cách dùng

| Việc | Làm thế nào |
|---|---|
| Cập nhật | `Tools ▸ Config ▸ Update All`. Hộp thoại báo từng bảng: `updated`, `no changes`, hoặc `N error(s), not updated` (chi tiết ở Console) |
| Ghi lại dù dữ liệu không đổi | `Tools ▸ Config ▸ Force Update All` |
| Thêm/sửa bảng | `Tools ▸ Config ▸ Settings` → `Assets/Editor/Config/ConfigSyncSettings.asset` |
| Chạy tự động (máy build) | `Unity -batchmode -quit -projectPath "Melody Duo" -executeMethod MelodyDuo.EditorTools.Config.ConfigSync.UpdateAllBatch` (lỗi → exit code 1) |

**Yêu cầu:** bảng phải chia sẻ "Bất kỳ ai có đường liên kết đều xem được". Bảng riêng tư thì Google trả trang đăng nhập; tool báo `not CSV` và không ghi gì.

## Luồng xử lý (`Assets/Editor/Config/ConfigSync.cs`)

```
1. Tải     Sheet Url → https://docs.google.com/spreadsheets/d/<id>/export?format=csv&gid=<tab>
2. Đọc     CSV → dòng 1 là tên cột → mỗi dòng sau thành một object (SongData…)
           cột khớp field cùng tên (không phân biệt hoa thường)
3. Kiểm    lỗi kiểu dữ liệu (số, true/false, enum) + luật riêng của bảng (Validate)
4. Ghi     có lỗi → KHÔNG ghi, liệt kê lỗi ở Console
           không lỗi + dữ liệu đổi → ghi asset, lưu hash + thời điểm
           không lỗi + dữ liệu y hệt lần trước → không ghi (Git không báo thay đổi giả)
```

### Tại sao làm vậy

| Quyết định | Lý do |
|---|---|
| Game đọc **asset**, không đọc Google Sheet lúc chạy | Không cần mạng; không bị Google giới hạn lượt gọi; designer sửa nhầm không làm hỏng game của người chơi; asset vào Git nên xem được ai đổi gì và quay lại được |
| Khớp cột **theo tên**, không theo vị trí | Designer chèn/đổi thứ tự cột không làm lệch dữ liệu |
| Cột thừa chỉ cảnh báo, field thiếu cột để mặc định | Sheet có thể có cột ghi chú của designer; thêm field mới trong code trước khi có cột cũng không lỗi |
| Có lỗi là **huỷ cả bảng** | Không bao giờ có asset nửa cũ nửa mới |
| Đọc số bằng `InvariantCulture` | Máy cài tiếng Việt dùng dấu phẩy thập phân; đọc theo máy thì `1.5` thành sai |
| So hash trước khi ghi | Bấm Update nhiều lần không tạo commit rác |
| Bộ đọc CSV tự viết (`CsvReader.cs`) | Không thêm thư viện; xử lý đúng ô có dấu phẩy, xuống dòng, dấu `"` như Google xuất ra |

### Chuyển đổi ô → field

| Kiểu field | Ô hợp lệ | Ô trống |
|---|---|---|
| `string` | bất kỳ (cắt khoảng trắng hai đầu) | `""` |
| `int`, `long`, `float`, `double` | `12`, `1.5` | 0 |
| `bool` | `TRUE`/`FALSE`, `1`/`0`, `yes`/`no`, `x` | false |
| `enum` | tên giá trị, không phân biệt hoa thường | giá trị đầu tiên |

## Thêm một bảng mới (ví dụ bảng Booster)

1. Tạo class dòng và class bảng trong `Assets/Scripts/Config/`, **mỗi class bảng một file trùng tên** (nếu không Unity mất dữ liệu asset):

```csharp
[Serializable] public class BoosterData { public string id; public string name; public int price; }

[CreateAssetMenu(menuName = "ScriptableObjects/BoosterConfig")]
public class BoosterConfig : SheetTable<BoosterData>
{
    protected override void Validate(List<BoosterData> list, List<string> errors)
    {
        // luật riêng: id trống, id trùng, giá âm…
    }
}
```

2. `Create ▸ ScriptableObjects ▸ BoosterConfig` trong `Assets/Config/`.
3. `Tools ▸ Config ▸ Settings` → thêm dòng: Name, Sheet Url (link tab, có `gid=`), Target = asset vừa tạo.
4. `Update All`.

## Bảng hiện có

| Bảng | Sheet | Asset | Class |
|---|---|---|---|
| Songs | tab gid=0 của bảng bài hát | `Assets/Config/SongConfig.asset` | `SongConfig` / `SongData` |

Luật của Songs: `id` không trống, không trùng; `name`, `fileAudio`, `fileData` không trống; `difficulty` ≥ 0; bài `Currency` phải có `price`.

## Giới hạn và bước tiếp

- **Số dòng trong thông báo lỗi** tính theo thứ tự dòng dữ liệu; nếu sheet có ô xuống dòng hoặc dòng trống ở giữa thì số dòng có thể lệch.
- **Chưa kiểm tra file nhạc/MIDI/ảnh có tồn tại** (`fileAudio`, `fileData`, `imagePreview`), vì project chưa có thư mục nhạc. Khi có, thêm vào `SongConfig.Validate`.
- **Bảng riêng tư:** đổi bước 1 sang Google Sheets API với service account (file key JSON để **ngoài repo**, không commit). Bước 2–4 giữ nguyên.
- **Đổi config không cần build lại:** Remote Config (Firebase / Unity / JSON trên CDN), dùng asset này làm giá trị mặc định.
