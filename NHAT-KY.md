# Nhật ký — Melody-Duo

## 2026-11-29 — Thiết lập repo ban đầu
**Yêu cầu:** bổ sung những thứ còn thiếu cho dự án mới trước khi bắt đầu.

**Đã làm:**
- `.gitignore`: đổi pattern neo gốc (`/[Ll]ibrary/`) thành `**/...` để vẫn đúng khi Unity project nằm trong thư mục con `Melody Duo/`; thêm `.idea/`, `.vscode/`, file OS, keystore/`google-services.json`, `.claude/settings.local.json`.
- Thêm `.gitattributes` (line ending, Unity Smart Merge, binary; Git LFS để sẵn nhưng tắt).
- Thêm `.editorconfig`.
- Viết lại `README.md` (Unity 2022.3.62f3, cách tạo project, cấu hình Smart Merge).
- Sửa `CLAUDE.md`: thay phần "APK Installer Tool" (chép nhầm) bằng thông tin dự án Melody-Duo.

- Người dùng tạo Unity project `Melody Duo/` bằng Unity Hub (template 2D, 2022.3.62f3). Đã kiểm tra: Force Text, Visible Meta Files, chế độ 2D đều đúng; Git chỉ nhận `Assets/`, `Packages/`, `ProjectSettings/`.
- Đã cấu hình Smart Merge trong `.git/config` của repo.

- Người dùng tự cài Unity MCP; server `UnityMCP` (127.0.0.1:8080) nối đúng instance "Melody Duo".
- Đổi build target StandaloneWindows64 → **Android** qua `manage_build` (console không lỗi).

**Còn dở:**
- Phiên Claude cũ chưa nạp công cụ UnityMCP (đã gọi thẳng HTTP); cần `/mcp` reconnect hoặc mở lại Claude Code.
- Quyết định có bật Git LFS không.
- Chưa commit các thay đổi trên.
