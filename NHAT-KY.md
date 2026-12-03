# Nhật ký — Melody-Duo

## 2026-11-30 — Dựng 7 màn còn lại
**Yêu cầu:** làm tiếp các màn chưa làm (Songs, Gameplay, Level Complete, Shop, Settings, Event, Rank) theo `design_v1.png`.

**Đã làm:**
- Codex gen 27 ảnh mới:
  - `_Specs/batch04a_menus.md`: nền menu, nút tròn vàng, icon support/privacy/restore/chồng xu/đĩa nhạc, vương miện hạng 1-2-3, vòng hạng xanh, 4 ảnh bìa.
  - `batch04b_gameplay_result.md`: nền gameplay, 2 làn, 2 đích chạm, 2 thẻ nốt, tia chạm, cụm 3 sao, băng rôn lớn, huy hiệu New Record, sao rỗng lớn.
  - Không ảnh nào sai kích thước. Đã dọn nhiễu cho 2 thẻ nốt. Ảnh có quầng sáng giữ nguyên, không dọn.
- Làn nhạc: Claude tưởng bản đầu quá mảnh nên bảo Codex gen lại. Thực ra lỗi là do ảnh thu nhỏ trên bảng soát quá bé. Bản gen lại quá mờ, nên giữ bản đầu; bản gen lại cất ở `ArtSource/UI/_Archive/Gameplay_lanes_v2/`.
- Code:
  - `UIBuilder` thành `partial`, thêm `UIBuilder.Screens.cs` với 9 prefab dùng lại (`Prefabs/UI/Parts/`) và 7 prefab màn hình. `Main.unity` có đủ 9 màn, mặc định chỉ bật Home.
  - Script runtime `ToggleSwitch`. Material chữ viền hồng (`Fredoka-Bold SDF Outline Pink`) dùng cho "Perfect x32" và "Level Complete".
  - Danh sách Songs, Shop, Event, Rank là ScrollRect.
- `ui_art_check.py`: thêm `--only=`.
- Đã chụp 5 máy. Sửa chữ tràn ở Level Complete ("New Record!", "Level Complete" tự co cỡ chữ) và mô tả Event bị cắt (giờ đủ 2 dòng). Các màn khác đúng bố cục.

**Còn dở:**
- Code điều khiển: chuyển màn (back, nav, Play → Gameplay → Result), tab, toggle lưu cài đặt, nốt rơi theo nhạc.
- Màn Shop, Settings, Event, Rank trong design chỉ có nửa trên, phần dưới đang để trống.
- Tên logo "Duet Tiles"/Melody Duo.
- Chưa commit phần này (nhánh `feature/ui-home`).

## 2026-11-30 — Home screen v2
**Yêu cầu:** sửa màn Home theo design mới `Neon Rhythm Game Home Screen.png`.

**Đã làm:**
- Design lưu ở `ArtSource/UI/_Design/home_v2.png`. Nền Home cũ cất ở `ArtSource/UI/_Archive/Home_v1/`.
- Codex gen 11 ảnh (`_Specs/batch03_home_v2.md`): nền có mây, 2 thẻ nghiêng 3D, 2 tia sáng, nốt xanh, khung Song List, khung bìa, nút play tròn, nhãn độ khó (9-slice), bìa "Sunset Harmony". Không ảnh nào phải gen lại. Hai tia sáng có nhiễu, đã dọn bằng `--fix`.
- `UIBuilder`: viết lại `BuildHomeScreen` theo toạ độ đo từ design (×1.148). Thêm prefab `Home/SongListPanel`, bỏ nút Songs. Play to hơn, nav 4 ô 229×252, ô tiền to hơn. Phần Hero co theo khoảng trống giữa thanh trên và khung Song List.
- So với design ở 16:9: đã chỉnh đế phát sáng, ảnh bìa và ô nav. Chụp lại 5 máy: bố cục đúng, không có gì bị che.

- Theo yêu cầu, hai thẻ nhạc trên Home quay lại bản cũ v1 (`tile_card_blue/pink`, xoay +9°/−9°). Ảnh thẻ v2 (`tile_slab_*`) vẫn giữ trong `Home/` nhưng không dùng. Đã chụp lại 5 máy, bố cục đúng.

- Người dùng chỉnh tay trong scene `Main` (chưa lưu): chip "Normal" có `pixelsPerUnitMultiplier` = 1.28, nhãn "Normal" phủ kín chip, điểm Best Score dùng material viền. Người dùng cũng đã xoá ngôi sao trên chip, nhưng Claude dò sót (bộ lọc bỏ qua thay đổi cấp GameObject, `m_IsActive` và object bị xoá) nên lần build lại làm ngôi sao xuất hiện lại. Đã sửa: bỏ hẳn ngôi sao khỏi chip trong `UIBuilder`. Cả 4 thay đổi giờ nằm trong code.
- Bài học: trước khi Build All lên scene có chỉnh tay, phải dò đủ thay đổi bằng `GetPropertyModifications` (không lọc `m_IsActive`), `GetRemovedGameObjects`, `GetAddedGameObjects`, `GetAdded/RemovedComponents`.
- Commit `8420159` trên nhánh `feature/ui-home`, đã push lên origin. Chưa merge vào `main`.

**Còn dở:** các màn còn lại, code điều khiển màn hình, tên logo, merge `feature/ui-home` → `main` (tạo PR hoặc merge).

## 2026-11-30 — Dựng UI đợt 1 (bộ chung + Loading + Home) theo design
**Yêu cầu:** dựng UI theo `Neon Duet Tiles UI Pack.png`. Claude dựng Canvas/prefab/layout (tách chi tiết từng thành phần), Codex gen và tách ảnh, Claude kiểm tra rồi gán ảnh, cuối cùng kiểm tra co giãn trên điện thoại.

**Đã làm:**
- Chốt mặc định: màn hình dọc, khoá Portrait, Canvas tham chiếu 1080×1920. Đợt 1 làm bộ thành phần chung, màn Loading và màn Home.
- Design lưu ở `ArtSource/UI/_Design/design_v1.png`. Đặc tả ảnh: `_Specs/batch01_common.md` (46 ảnh) và `batch02_loading_home.md` (10 ảnh).
- Codex gen đủ 56 ảnh qua `scripts/codex-art.ps1`. Kiểm tra bằng `ui_art_check.py`: không ảnh nào phải gen lại, 3 ảnh có nhiễu alpha đã dọn bằng `--fix`. Đã soát bằng mắt trên nền ô caro (`ui_art_sheet.py`).
- Unity:
  - Import TMP Essentials. Font Fredoka SemiBold/Bold (OFL) cùng material viền tím.
  - `UISpriteImporter` đọc viền 9-slice từ `ui_sprite_borders.json`.
  - `UIBuilder` dựng 10 prefab Common, 2 prefab màn hình và scene `Main.unity` (đã đặt làm scene đầu trong Build Settings).
  - `SafeAreaFitter` và `CanvasAspectMatcher` lo phần co giãn.
- `UIDevicePreview` chụp 5 máy (16:9, 18:9, 19.5:9, 20:9, 4:3) có giả lập tai thỏ. Bố cục đúng. Đã sửa lỗi nốt nhạc đè lên logo ở màn Loading.
- Cài thêm `fonttools` (pip, user) để tách font tĩnh.
- `.gitignore`: bỏ qua log Codex và `*.check.json`.

**Còn dở:**
- Các màn còn lại: Songs, Gameplay, Level Complete, Shop, Settings, Event, Rank. Ảnh dùng chung cho các màn này phần lớn đã có trong bộ Common. Cần thêm ảnh bìa bài hát, nền gameplay, làn nhạc, hiệu ứng "Perfect", cụm 3 sao kết quả, hộp quà shop, đĩa nhạc event, huy hiệu rank 1-2-3.
- Chưa có code điều khiển màn hình (chuyển màn, nút bấm, chạy thanh loading).
- Logo ghi "Duet Tiles" theo design, còn tên dự án là Melody Duo. Chờ người dùng chốt.
- Chưa commit.

## 2026-11-30 — Kết nối Codex với Claude để dựng UI
**Yêu cầu:** chạy Codex để phối hợp với Claude khi dựng UI.

**Đã làm:**
- Người dùng thêm `.codex/config.toml` (Codex → UnityMCP) và `AGENTS.md` (bản sao `CLAUDE.md`).
- Tìm thấy Codex CLI 0.171.0-alpha.13.2 bên trong app Codex (Store): `<InstallLocation>\app\resources\codex.exe`. CLI đã đăng nhập bằng ChatGPT. Máy chưa có Node/npm.
- Bản CLI này không có lệnh `mcp-server`, nên không đăng ký Codex làm MCP cho Claude được. Chọn cách Claude gọi `codex exec`.
- Đã chạy thử `codex exec -s read-only`: Codex đọc được trạng thái Unity qua unityMCP (SampleScene, sẵn sàng). Lệnh shell của Codex trong sandbox read-only lỗi `CreateProcessWithLogonW failed: 267`.
- README: thêm mục "Dùng Codex cùng Claude".
- Chốt quy trình dựng UI (README, mục "Quy trình dựng UI"). Claude dựng Canvas, prefab, layout và tách từng thành phần. Codex gen ảnh và tách ảnh. Claude kiểm tra ảnh: lỗi tách thì tự sửa, sai kích thước thì bảo Codex gen lại. Dựng xong thì kiểm tra co giãn trên điện thoại.
- Đã thử `codex exec -s workspace-write`: Codex gen ảnh nút Play 512×512 có nền trong suốt. Ở chế độ này không gặp lỗi 267. Ảnh thử có viền trong suốt thừa và vài điểm nhiễu ở góc. Bên Claude có sẵn Python 3.12, Pillow 13 và numpy để dọn ảnh.
- Project đang để tự xoay màn hình (cho phép cả dọc lẫn ngang). Có TextMeshPro 3.0.7.

**Còn dở:**
- Chốt hướng màn hình (dọc/ngang) và độ phân giải tham chiếu, chọn màn UI đầu tiên.
- Chưa commit `.codex/`, `AGENTS.md`.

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

- Sửa lỗi "Failed to register with Claude Code" của MCP for Unity: trong cửa sổ MCP có 2 override sai (Claude CLI path = `CLAUDE.md`, Client project dir = `Melody Duo/.claude`). Đã xoá 2 EditorPrefs `MCPForUnity.ClaudeCliPath` / `MCPForUnity.ClientProjectDir` → plugin tự dò `~/.local/bin/claude.exe`, đăng ký thành công (local scope, project `C:/Users/Admin/Melody-Duo`).

**Còn dở:**
- Phiên Claude cũ chưa nạp công cụ UnityMCP (đã gọi thẳng HTTP); cần `/mcp` reconnect hoặc mở lại Claude Code.
- Quyết định có bật Git LFS không.
- Chưa commit các thay đổi trên.
