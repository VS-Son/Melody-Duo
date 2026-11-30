# Tools — công cụ & script tiện ích

Thư mục làm việc cho các công cụ nhỏ: script tự động hoá, tool hỗ trợ làm game, xử lý file hàng loạt, cấu hình máy.

## Quy ước
- Trả lời bằng tiếng Việt; code và comment trong code bằng tiếng Anh.
- Mỗi tool một thư mục con, có `README.md` ngắn: tool làm gì, cách chạy, ví dụ.
- Ưu tiên Python (chạy `python -P`) hoặc PowerShell; ghi rõ thư viện cần cài.
- Không xóa/ghi đè file của người dùng khi chưa hỏi; với thao tác hàng loạt, chạy thử trên vài file trước.
- Không lưu mật khẩu, token, key vào file trong thư mục này.

## Môi trường
- Windows 11, PowerShell 5.1 + Git Bash, Python 3.12.
- Tool có sẵn khác: `C:\Users\Admin\Tools\APK Installer Tool\`

## Dự án: Melody-Duo (game Unity)
- Unity 2022.3.62f3; Unity project nằm trong thư mục con `Melody Duo/`.
- Đọc `README.md` trước khi làm (cấu trúc, cấu hình Git, quyết định đã chốt).
- Lịch sử các phiên: `NHAT-KY.md`.
- Thao tác Unity Editor qua Unity MCP (skill `unity-mcp-skill`) nếu đã cài package.
- Không commit keystore, mật khẩu ký app, `google-services.json`.

## Tự động lưu lại sau mỗi phiên
- Khi trong phiên có thay đổi tool hoặc quyết định mới: trước khi kết thúc câu trả lời cuối, thêm một mục ở đầu `NHAT-KY.md` (của dự án hoặc tool tương ứng) (ngày, yêu cầu, việc đã làm, việc còn dở) và cập nhật `README.md` nếu kiến trúc/quyết định thay đổi. Không cần hỏi lại người dùng.
- Tool mới → tạo thư mục con riêng với `README.md` + `NHAT-KY.md` theo cùng mẫu.
