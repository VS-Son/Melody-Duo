# Melody-Duo

Game Unity (mobile). Repo: https://github.com/VS-Son/Melody-Duo

## Thông tin
- **Unity:** 2022.3.62f3 (giống các dự án khác trên máy)
- **Thư mục Unity project:** `Melody Duo/` (thư mục con của repo, cùng cách bố trí với Duet-Beat, The-Last-Winter)
- **Nền tảng đích:** Android (đã Switch Platform ngày 2026-11-29)

## Bắt đầu
1. Unity Hub → **New project** → chọn editor 2022.3.62f3, template (2D/3D) →
   Location: `C:\Users\Admin\Melody-Duo`, Project name: `Melody Duo`.
2. Mở project một lần để Unity sinh `Assets/`, `Packages/`, `ProjectSettings/`.
3. Kiểm tra `git status`: **không** được thấy `Library/`, `Temp/`, `Logs/`, `UserSettings/`.
4. (Tuỳ chọn) Thêm Unity MCP vào `Packages/manifest.json`:
   `"com.coplaydev.unity-mcp": "https://github.com/CoplayDev/unity-mcp.git?path=/MCPForUnity#main"`

> Project đã tạo (template 2D) ngày 2026-11-29; Smart Merge đã cấu hình trên máy này.

## Cấu hình Git một lần trên máy (khi clone sang máy khác)
Bật Unity Smart Merge cho scene/prefab (`.gitattributes` đã khai báo `merge=unityyamlmerge`):
```
git config merge.unityyamlmerge.name "Unity SmartMerge"
git config merge.unityyamlmerge.driver "'C:/Program Files/Unity/Hub/Editor/2022.3.62f3/Editor/Data/Tools/UnityYAMLMerge.exe' merge -p %O %B %A %A"
```
Trong Unity: **Edit → Project Settings → Editor**: *Version Control* = Visible Meta Files, *Asset Serialization* = Force Text.

## File trong repo
| File | Mục đích |
|---|---|
| `.gitignore` | Bỏ qua file sinh tự động của Unity/IDE, keystore. Pattern dùng `**/` nên chạy đúng cả khi project ở thư mục con. |
| `.gitattributes` | Chuẩn hoá xuống dòng, Smart Merge cho YAML, đánh dấu binary. Git LFS đang **tắt** (xem ghi chú trong file). |
| `.editorconfig` | Định dạng code C# (4 space, UTF-8, LF). |
| `NHAT-KY.md` | Nhật ký các phiên làm việc. |

## Lưu ý
- Keystore Android (`*.keystore`, `*.jks`) và mật khẩu **không** commit — giữ ngoài repo.
