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

## Dùng Codex cùng Claude
- Codex CLI đi kèm app Codex (Microsoft Store), **không** có trong PATH. Lấy đường dẫn (thư mục có số phiên bản, đổi khi app cập nhật):
  ```powershell
  $cx = Join-Path (Get-AppxPackage OpenAI.Codex).InstallLocation 'app\resources\codex.exe'
  & $cx login status
  ```
- Codex dùng chung Unity MCP (`http://127.0.0.1:8080/mcp`): khai báo trong `.codex/config.toml` của repo và trong cấu hình chung của Codex (tên `unityMCP`). `AGENTS.md` là bản sao của `CLAUDE.md` — sửa file này thì chép sang file kia.
- Bản Codex này **không** có lệnh `mcp-server`, nên không gắn Codex vào Claude dạng MCP được. Claude gọi Codex qua `& $cx exec -s read-only "<yêu cầu>"` (chạy từ thư mục gốc repo).
- Trong sandbox `read-only`, Codex gọi Unity MCP được nhưng lệnh shell của nó lỗi `CreateProcessWithLogonW failed: 267`.
- Hai agent không cùng sửa một scene/prefab một lúc (Unity chỉ có một Editor, dễ ghi đè nhau).
- Codex tạo ảnh được (`image_generation` đang bật) khi chạy `-s workspace-write`; ở chế độ này lệnh shell của Codex chạy bình thường.

## Quy trình dựng UI (chốt 2026-11-30)
**Chia việc**
- **Claude** dựng chính: Canvas, prefab, layout qua Unity MCP; gán sprite; kiểm tra co giãn.
- **Codex** chỉ tạo ảnh: gen ảnh theo đặc tả, tách thành từng ảnh thành phần, giao cho Claude. Codex không sửa scene/prefab.

**Các bước**
1. Claude viết đặc tả ảnh cho màn hình: danh sách thành phần, tên file, kích thước pixel chính xác, có/không 9-slice, nền trong suốt.
2. Claude gọi `codex exec -s workspace-write` để Codex gen và tách ảnh vào `ArtSource/UI/<Screen>/` (ảnh gốc, ngoài `Assets/`).
3. Claude kiểm tra từng ảnh:
   - **Sai kích thước** hoặc sai nội dung/phong cách → yêu cầu Codex **gen lại**. Không phóng to/thu nhỏ để chữa.
   - **Lỗi khi tách** (viền thừa, nhiễu alpha, dính phần tử bên cạnh, mép răng cưa) → Claude tự sửa bằng Python (Pillow/numpy).
4. Claude chép ảnh đạt vào `Melody Duo/Assets/Art/UI/<Screen>/`, import dạng Sprite (đặt border nếu 9-slice), rồi gán.

**Quy tắc dựng**
- Tách chi tiết: mỗi thành phần (nền, panel, khung, nút, icon, nhãn chữ…) là một GameObject riêng, đặt tên rõ ràng. Phần dùng lại thì làm prefab riêng, ghép thành màn hình bằng nested prefab.
- Chữ dùng TextMeshPro, không vẽ chữ vào ảnh.
- Canvas Scaler: *Scale With Screen Size*; độ phân giải tham chiếu theo hướng màn hình đã chốt. Dùng anchor và layout group, không đặt toạ độ cứng. Bọc nội dung trong vùng Safe Area.
- Dựng xong: kiểm tra co giãn ở nhiều tỉ lệ điện thoại (16:9, 19.5:9, 20:9, tablet 4:3) và vùng tai thỏ/Safe Area. Chụp lại để soát.

**Design gốc:** `ArtSource/UI/_Design/design_v1.png` (10 màn, màn hình dọc). Màn hình khoá dọc, Canvas tham chiếu 1080×1920.

**Công cụ**
| Công cụ | Việc |
|---|---|
| `ArtSource/UI/_Specs/batchNN_*.md` | Đặc tả ảnh cho từng đợt: tên file, kích thước, viền 9-slice. |
| `scripts/codex-art.ps1 -Spec <spec> [-Only "a.png,b.png" -Note "..."]` | Gọi Codex gen ảnh theo đặc tả (kèm design làm mẫu). Log ghi ra `_Specs/<spec>.log`. |
| `python -P scripts/ui_art_check.py <spec> [--fix] [--only=a.png,b.png]` | Kiểm tra ảnh: `REGEN` (sai kích thước/thiếu/nền giả) → gọi Codex gen lại; `--fix` tự dọn mảnh rời, nhiễu alpha; `WARN` → xem bằng mắt. **Ảnh có quầng sáng (làn, đích chạm, tia sáng) cố ý có alpha mờ, nên đừng `--fix` các ảnh này.** |
| `python -P scripts/ui_art_sheet.py <out.png> <folder>...` | Ghép ảnh lên nền ô caro để soát bằng mắt. Ảnh dài/mảnh bị thu rất nhỏ, nên phải ghép lên nền thật ở cỡ lớn hơn rồi mới kết luận. |
| `python -P scripts/ui_preview_sheet.py` | Ghép ảnh xem trước các máy thành 1 tấm (`Melody Duo/Temp/UIPreview/sheets/`). |
| Unity menu **Melody Duo → UI → Build All** | Khoá dọc → tạo font TMP → dựng prefab Common → dựng prefab màn hình → dựng `Assets/Scenes/Main.unity`. Chạy lại để gán ảnh mới. |
| Unity menu **Melody Duo → UI → 3b. Wire Screen Flow** | Gắn component điều khiển (chuyển màn, tab, toggle) vào prefab màn hình. Build All tự chạy bước này sau khi dựng prefab. |
| Unity menu **Melody Duo → UI → Capture Device Previews** | Render từng màn ở 5 kích thước máy, có giả lập tai thỏ (vạch đỏ), ra `Temp/UIPreview/`. |
| Unity menu **Melody Duo → UI → Reimport UI Sprites** | Import lại sprite (sau khi sửa `ui_sprite_borders.json`). |

**Cấu trúc trong Unity**
- `Assets/Art/UI/<Common|Loading|Home|…>/`: sprite đã duyệt. `Assets/Art/UI/ui_sprite_borders.json`: viền 9-slice (UISpriteImporter tự áp dụng).
- **Quy tắc prefab (chốt 2026-12-03):** chỉ làm prefab cho phần dùng ở **nhiều màn**, cùng mẫu dòng danh sách (sau này code sinh từ dữ liệu). Phần chỉ một màn dùng thì dựng thẳng trong màn đó (hàm dựng trong `UIBuilder`), không tạo prefab.
- `Assets/Prefabs/UI/Common/` (dùng chung): Btn_PillYellow, Btn_Icon, CurrencyCounter, ProgressBar, TabButton và 3 thanh trên cùng: `ScreenHeader` (nút back + băng tiêu đề), `TopBar` (BackButton mặc định ẩn, CoinCounter, GemCounter, SettingsButton), `GameplayHUD` (Pause, thanh tiến độ có 3 mốc sao, điểm).
- **Lớp `UI Common` (chốt 2026-12-03, người dùng tự thêm trong scene):** Canvas có 2 lớp: `UI Screens` (các màn, có `ScreenManager`) và `UI Common` nằm trên (có `CommonUI` + `SafeArea`).
  - Các thanh trên cùng **không nằm trong màn nào**. `UI Common` giữ một instance cho mỗi thanh: `TopBarHome`, `TopBarShop` (override: bật Back, ẩn Settings, căn giữa 2 ô tiền), `Header`, `GameplayHUD`.
  - Mỗi màn khai báo trong `ScreenView` trường `bar` (`CommonBar`: None / TopBarHome / TopBarShop / Header / GameplayHud), kèm `title` nếu dùng Header. Khi chuyển màn, `ScreenManager.ScreenShown` báo cho `CommonUI` để bật đúng thanh và đổi tiêu đề. Loading và Result không có thanh.
  - Nút trên các thanh được nối trong scene (`BuildCommonLayer` trong `UIBuilder.Flow.cs`). `GameplayDemo` lấy thanh tiến độ và điểm từ `CommonUI.Instance`.
  - Nội dung các màn vẫn chừa chỗ cho thanh ở trên (vị trí cũ), vì thanh của `UI Common` cũng nằm trong vùng SafeArea giống hệt.
- `Assets/Prefabs/UI/ListItems/` (mẫu dòng danh sách): SongRow, ShopPackRow, SettingsRow (toggle / giá trị / link), EventCard, RankRow (hạng 1-3 dùng vương miện, "You" có dải highlight).
- Dựng tại chỗ, không có prefab: khung Song List và ô nav (Home), nút vuông và dòng kết quả (Result), băng tiêu đề (trong ScreenHeader), công tắc ToggleSwitch (trong SettingsRow). Ảnh bìa bài hát để ở `Assets/Art/UI/Covers/`.
- Home theo design `ArtSource/UI/_Design/home_v2.png` (thay bản trong `design_v1.png`): không còn nút Songs, mà vào danh sách bài qua khung Song List.
- 10 màn trong `Main.unity` (`Canvas/UI Screens`): Loading, Home, Songs, Gameplay, Result (Level Complete), Shop, Settings, Event, Rank, ActionPhase. Mặc định chỉ bật Home. Code bố cục 7 màn sau nằm ở `Assets/Editor/UI/UIBuilder.Screens.cs`.
- Gameplay (bản v2, design `ArtSource/UI/_Design/gameplay_v2.png`, code bố cục `UIBuilder.Gameplay.cs`, ảnh mới ở `Art/UI/Gameplay/`):
  - Dùng chung nền hồ hoàng hôn, bục và hoa anh đào với Action Phase; thêm 2 loa (loa phải là ảnh lật).
  - Không còn làn: nốt rơi tự do. `Playfield` gồm `Pads` (2 nút chạm, neo đáy), `HitEffects` (`Splash_Pink`) và `SampleNotes` (nốt minh hoạ; nốt đang chạm neo đáy theo nút). Code gameplay sau này sẽ thay `SampleNotes` bằng nốt sinh theo nhạc.
  - `GameplayHUD` (trong UI Common): nút pause vuông tím, khung kính có bìa bài + thanh tiến độ có 3 mốc sao, ô điểm.
  - Ảnh gameplay cũ (làn, đích chạm, `bg_gameplay`, `hit_spark`) đã xoá khỏi `Assets` và `ArtSource`.
- `Assets/Prefabs/UI/Screens/Screen_*.prefab`: mỗi màn gồm `Background` (tràn viền, cover) và `SafeArea` (chứa nội dung), ghép từ prefab Common/ListItems (nested).
- `Assets/Scripts/UI/Layout/`: `SafeAreaFitter`, `CanvasAspectMatcher` (máy dài hơn 9:16 → match width, máy rộng hơn → match height).
- `Assets/Editor/UI/`: `UIBuilder` (bố cục viết bằng code, **prefab sinh ra sẽ bị ghi đè khi build lại**, nên muốn sửa bố cục thì sửa trong code), `UIBuilderKit`, `UISpriteImporter`, `UIDevicePreview`.
- **Điều khiển màn hình** (`Assets/Scripts/UI/Flow/`, chốt 2026-12-03):
  - `ScreenManager` (namespace `UI.Flow`, cùng `ScreenId`, `NavAction`) nằm trên `Canvas/UI Screens`. Mỗi lúc chỉ bật 1 màn, có lịch sử để quay lại, màn mới hiện dần (fade 0.15 s). Nút back của Android (Escape) gọi `Back`; khi đang ở màn gốc thì không làm gì. Khi chạy game, màn đầu là Loading; trong Editor, scene vẫn chỉ bật Home.
  - Mỗi màn có `ScreenView` (`ScreenId`). `NavButton` gắn lên Button, có 4 kiểu: `Push` (mở màn mới, Back quay về màn cũ), `Replace` (thay màn hiện tại, không lưu vào lịch sử), `Root` (xoá lịch sử) và `Back`.
  - Luồng: Loading → Home (Root). Từ Home: Settings, Shop (nút + ở 2 ô tiền), Play (vào Gameplay), khung Song List (vào Songs; nút play trên ảnh bìa vào Gameplay), Shop, Event, Reward (tạm mở Event), Rank. Play ở mỗi dòng Songs → Gameplay. Gameplay → Result (Replace). Ở Result: Home → Root Home, Retry → Gameplay, Next → Songs (đều Replace). Nút Pause tạm thời là Back, vì chưa có menu pause.
  - **Action Phase** (màn chuẩn bị chơi, design `ArtSource/UI/_Design/action_phase.png`, ảnh `Art/UI/ActionPhase/`, code bố cục `UIBuilder.ActionPhase.cs`):
    - Gồm thẻ bài hát, chọn booster (nam châm có huy hiệu xem quảng cáo, tim x2 bị khoá), nút Tune (mở Settings), nút Theme (chưa nối), 2 nút chạm kèm băng "Hold & Drag to Play", bục và hoa anh đào.
    - Thanh trên cùng là `TopBarAction` trong UI Common: nút pause (Back) và ô xu.
    - Play ở Home, nút play trên bìa và Play ở các dòng Songs đều mở Action Phase.
    - `HoldToStart` + `HoldPad`: máy cảm ứng phải giữ cả 2 nút 0.3 s; chuột (Editor/PC) chỉ cần 1 nút. Xong thì `Replace` sang Gameplay, nên Back/Pause ở Gameplay về màn trước Action Phase.
    - `ScreenId.ActionPhase` và `CommonBar.TopBarAction` thêm ở **cuối** enum, vì prefab lưu enum theo chỉ số.
  - `GameplayDemo` là bản tạm: chạy thanh tiến độ và điểm trong 6 s rồi sang Result. Bỏ đi khi có gameplay thật.
  - `TabGroup` (Songs, Shop, Rank) đổi sprite `tab_on/off` và màu chữ. Sự kiện `onSelected(int)` để sau này lọc nội dung.
  - `PrefToggle` + `GameSettings` lưu Music, SFX, Vibration vào PlayerPrefs (`settings.*`).
  - Code gắn component nằm ở `UIBuilder.Flow.cs`, tách khỏi code bố cục. Tìm object theo đường dẫn; đổi tên object trong bố cục thì build sẽ báo lỗi rõ ràng.
- **Chỉnh tay trong Editor sẽ bị Build All ghi đè.** Nếu đã chỉnh tay (trong scene hoặc prefab), trước khi build lại phải dò đủ mọi loại thay đổi (thuộc tính, `m_IsActive`, object hoặc component bị thêm/xoá) rồi đưa vào `UIBuilder`.
- Nếu scene `Main` đang có thay đổi chưa lưu khi chạy Build All, `BuildMainScene` lưu một bản sao vào `Temp/MainBeforeBuild_<thời gian>.unity` trước khi dựng lại, để còn lấy lại phần chỉnh tay.
- **Bẫy:** khi cửa sổ Unity không được focus, sửa file `.cs` từ ngoài thì Unity **không tự biên dịch lại**, và chạy menu vẫn ra code cũ. Phải gọi `CompilationPipeline.RequestScriptCompilation()` (qua `execute_code`) rồi chờ `Library/ScriptAssemblies/Assembly-CSharp-Editor.dll` có giờ sửa mới hơn file `.cs`.
- Ảnh chụp mặc định của `manage_camera` không có Canvas Overlay; muốn soát UI thì dùng menu **Capture Device Previews**.
- Font: Fredoka SemiBold/Bold (OFL, tách tĩnh từ variable font bằng `fonttools`), TMP dynamic; material `Fredoka-Bold SDF Outline` cho chữ viền tím.

## Lưu ý
- Keystore Android (`*.keystore`, `*.jks`) và mật khẩu **không** commit — giữ ngoài repo.
