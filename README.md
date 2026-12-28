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

5. Import gói Asset Store **không có trong Git** (repo công khai, giấy phép Asset Store không cho đăng lại):
   - **Maestro - Midi Player Tool Kit - Free** (https://assetstore.unity.com/packages/tools/audio/midi-tool-kit-free-107994), bản 2.22.0 → `Assets/MidiPlayer/` (đã có trong `.gitignore`).
   Code dùng MPTK sẽ không biên dịch được trên máy chưa import gói này.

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
| `NHAT-KY.md` | Nhật ký các phiên làm việc (chỉ có trên máy, không đưa lên Git). |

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
| Unity menu **Melody Duo → UI → Reimport UI Sprites** | Import lại sprite (sau khi sửa `ui_sprite_borders.json`). |

**Cấu trúc trong Unity**
- `Assets/Art/UI/<Common|Loading|Home|…>/`: sprite đã duyệt. `Assets/Art/UI/ui_sprite_borders.json`: viền 9-slice (UISpriteImporter tự áp dụng).
- **Quy tắc prefab (chốt 2026-12-03):** chỉ làm prefab cho phần dùng ở **nhiều màn**, cùng mẫu dòng danh sách. Phần chỉ một màn dùng thì nằm thẳng trong prefab màn đó.
- **Bỏ UIBuilder, tự làm hệ thống UI (chốt 2026-12-03):**
  - Đã xoá code dựng UI tự động (`UIBuilder*`, `UIBuilderKit`, `UIDevicePreview`) và code chuyển màn cũ (`ScreenManager`, `ScreenView`, `CommonUI`, `NavButton`, `LoadingScreen`, `GameplayDemo`, `HoldToStart`).
  - Scene `Main.unity` chỉ còn `Main Camera` và `EventSystem`. Canvas, các màn và lớp UI Common đã xoá. Bản sao trước khi xoá: `Melody Duo/Temp/MainBeforeUIRemoval_20261203_234316.unity` (Temp không vào Git).
  - Người dùng tự code hệ thống quản lý UI mới. Từ giờ prefab được sửa tay trực tiếp, không còn bị build ghi đè.
- `Assets/Prefabs/UI/Common/` (dùng chung): Btn_PillYellow, Btn_Icon, CurrencyCounter, ProgressBar, TabButton, `ScreenHeader` (nút back + băng tiêu đề), `TopBar` (hàng `Left` chứa BackButton, HomeButton, AvatarButton, CoinCounter, GemCounter, SettingsButton, **xếp tay**: người dùng đã tắt HorizontalLayoutGroup và tự đặt vị trí; Back, Home, Avatar dùng chung ô trái (mỗi màn chỉ bật một). Theo design `_Design/top_bar_v2.png` (2026-12-16): Back = `btn_square_purple` + `icon_arrow_back`; Home = `btn_square_purple` + `icon_home` (icon có sẵn từ 30/11, khớp mẫu `_Design/btn_home_ref.png`), gọi `TopBarCommon.OnClickHome` → HomeScreen; Avatar = `btn_square_purple` + Mask tròn `avatar_mask` + `avatar_default` + viền `avatar_ring`, gọi `OnClickAvatar` (chưa có màn hồ sơ). Cờ trên `UIScreen`: `back`, `home`, `avatar`, `coin`, `gem`, `setting`, `gameplayHUD`; `avatar` bật ở Home, Shop, Event, Rank; `home` chưa bật ở màn nào), `GameplayHUD` (Pause, bìa + thanh tiến độ có 3 mốc sao, điểm).
  - Trước đây các thanh trên cùng (TopBar, Header, GameplayHUD) nằm ở lớp `UI Common` riêng, không nằm trong màn; nội dung các màn vẫn chừa chỗ ở trên cho thanh.
- `Assets/Prefabs/UI/ListItems/` (mẫu dòng danh sách): SongRow, ShopPackRow, SettingsRow (toggle / giá trị / link), EventCard, RankRow (hạng 1-3 dùng vương miện, "You" có dải highlight).
- `Assets/Prefabs/UI/Screens/*_Screen.prefab` (vd. `Home_Screen.prefab`): 10 màn Loading, Home, Songs, Gameplay, Result, Shop, Settings, Event, Rank, ActionPhase. Mỗi màn gồm `Background` (tràn viền) và `SafeArea` (nội dung), ghép từ prefab Common/ListItems. Các component chuyển màn cũ đã gỡ khỏi prefab.
- Home theo design `ArtSource/UI/_Design/home_v3.png` (chốt 2026-12-13, thay home_v2): Home không còn thanh trên riêng (coin, Settings thuộc `Common_Root/TopBar`, nút Settings nền `btn_square_purple`); `SongHeader` (tên bài, ca sĩ, nút Prev/Next); `Main` co giãn giữa header và nút Play, chứa `Carousel` (3 bìa, vòng đĩa, đế sáng, sóng âm) và `SongInfo` (chip độ khó, sao, Best Score); `PlayButton` và `AllSongsButton` neo đáy. Ảnh batch09 ở `Art/UI/Home/` (`bg_home_v3`, `orbit_dial`, `glow_platform`, `waveform_*`, `cover_frame_glow/side`, `btn_outline_purple` 9-slice 56, `icon_list`, `icon_dropdown`, `title_line`). Action Phase theo `_Design/action_phase_v2.png`, Gameplay theo `_Design/gameplay_v3.png` (chốt 2026-12-14). Hai màn dùng chung nền `ActionPhase/bg_stage_v2` (chân trời 68%). Action Phase: 2 pad `PadBlue`/`PadPink` trong suốt (alpha 0, bỏ hình tile 2026-12-16), chỉ còn là vùng giữ `HoldPad` để vào Gameplay, đừng tắt Image; `tap_lines` (lật ngang cho bên phải), gợi ý chỉ còn chữ + sparkle (bỏ `hint_banner`). Gameplay: nốt dẹt `note_flat_*`, nốt giữ `note_hold_*` (9-slice) + đầu nốt, pad chạm `hit_pad_*`, hiệu ứng `hit_beam_*`, `lane_divider` ở giữa, `Combo` (TMP) dưới HUD, `HitEffects/Judgement` (PERFECT + tap_lines); bỏ loa. `SampleNotes` chỉ là nốt minh hoạ. Tile gameplay không phải UI (chốt 2026-12-16): `Canvas_UI` giữ Screen Space - Overlay (Built-in RP, không có camera stack). Skin tile: gói art `Assets/TileTrioL3` (một player chung `TileTrioL3.TrioTilePlayer`, mỗi skin `<Skin>/Motion.json` + Sprites + prefab `<Skin>_L3`; 4 skin Fire, Ice, BlackHole, Galaxy; dựng lại prefab bằng `Tools > Tile Trio L3 > Build prefabs`). Danh sách skin: `Assets/Config/TileSkinConfig.asset` (`Gameplay.TileSkinConfig`: id, displayName, resourcePath; mặc định Galaxy). Prefab nạp qua Resources: `Assets/Resources/Tiles/<Skin>.prefab` là prefab variant của `<Skin>_L3`, để chỉ skin đang dùng được nạp. Skin theo từng làn (2026-12-16): mỗi làn ưu tiên skin người chơi chọn cho làn đó (`Gameplay.TileSkinSelection.Get(lane)` / `Set(lane, id)`, PlayerPrefs `TileSkin_0`, `TileSkin_1`; thay cho `SelectedId` cũ), nếu chưa chọn thì giữ skin của tile đặt trong scene, tile thiếu thì dùng mặc định trong config. Đổi skin mặc định của một làn = thay instance prefab trong `GameplayWorld` (kéo `Resources/Tiles/<Skin>` vào) và gán lại mảng `tiles`. Nền và tile gameplay đặt sẵn trong scene Main ở object `GameplayWorld` (`Gameplay.GameplayWorld`: `background` = SpriteRenderer `bg_stage_v2` order -100 z = 1, `tiles` = `Tile_L`, `Tile_R` là instance của `Resources/Tiles/Galaxy`, SortingGroup order 10). `GameplayWorld` là `[ExecuteAlways]`: ở Edit mode tự gọi `Awake` của `TrioTilePlayer` để dựng hình xem trước (HideFlags.DontSave, không lưu vào scene, xoá ở OnDisable / trước Play; menu chuột phải **Rebuild Tile Preview**); khi Play tự ẩn trong `Awake`. `GameplayScreen` (`skinConfig`, `tileAnchors`, `tileWidthScale`) tìm `GameplayWorld` trong scene; Open: đổi tile của làn nào khác skin mong muốn (huỷ instance, tạo từ Resources, `Resources.UnloadUnusedAssets`), hiện `GameplayWorld`, phủ nền kín camera, đặt tile theo rect màn hình của `Pads/PadBlue`, `PadPink` (ảnh pad tắt, chỉ làm neo) chiếu xuống z = 0 bằng Main Camera, rộng = pad × `tileWidthScale` 1.1; Close: ẩn. `Gameplay_Screen/Background` (UI) tắt. Thứ tự vẽ: nền world → tile → toàn bộ UI Overlay. Gameplay lấy `GameplayScreen.Tiles` (`TrioTilePlayer[]`) rồi gọi `Tap()` / `BeginHold()` / `EndHold()` (hoặc tắt `automaticTime` và gọi `Advance(dt)` theo đồng hồ nhạc). Mỗi skin có Sprite Atlas V2 `<Skin>/<Skin>_Atlas.spriteatlasv2` (padding 4, không xoay/tight, max 2048, Android/iOS ASTC 6×6). Gói thêm skin mới: art xuất theo định dạng Trio (khung 448×352, gốc (224,197), PPU 100, cạnh chia hết cho 4), thêm thư mục skin, build prefab, tạo variant trong `Resources/Tiles`, thêm dòng vào config, tạo atlas. `Common_Root/GameplayHUD`: Pause, thanh tiến độ dài `hud_progress_track`/`hud_progress_fill` (9-slice) với 3 sao (sao chưa đạt `icon_star_purple`), ScorePill; bỏ `Panel` và `Cover`. Ảnh bìa bài hát ở `Assets/Art/UI/Covers/`. Result theo `_Design/result_win_v2.png` và `_Design/result_lose_v2.png` (chốt 2026-12-14): một prefab hai trạng thái, `ResultScreen.Show(ResultData)` đổi nền (`bg_result_win`/`bg_result_lose`), tiêu đề, sao (`result_star_gold`/`result_star_empty`), bật `winOnly` (NEW RECORD `ribbon_new_record`, thưởng coin, Next Song/Replay) hoặc `loseOnly` (Best Score, Song Progress với `progress_fill_pink`, Retry/All Songs). Menu chuột phải component **Preview/Win**, **Preview/Lose** để xem từng trạng thái. Coin lấy từ TopBar (`coin` = true).
- Customize theo `_Design/customize_v1.png` (2026-12-17): `LanePreview` (2 tile đang dùng; bấm tile để chọn làn cần sửa, `SwapButton` đổi skin hai làn), `Tabs` (Tile, Note, Theme), `Panel/Page_*`. Danh sách trang Tile là EnhancedScroller (2026-12-20) trên `Panel/Page_Tile`: mỗi hàng là `Assets/Prefabs/ListItems/TileSkinRow.prefab` (`TileSkinRowView`, 2 ô `TileSkinCell.prefab`, kệ, vạch kẻ ẩn ở hàng cuối), số hàng tự tính từ `TileSkinConfig.skins` theo thứ tự trong config, chỉ dựng các hàng thấy trên màn; thêm skin chỉ cần thêm vào config. Nút ô gọi `TileSkinRowView.OnClickSkin/OnClickUpgrade(slot)` → sự kiện → `CustomizeScreen`; `TileSkinCell.SkinId` đổi theo dữ liệu khi hàng được tái sử dụng. Tên, ảnh, kiểu mở khoá, giá/level, số mũi tên lấy từ `TileSkinConfig.asset`. Nút hiện Equipped theo làn đang chọn. Mở khoá: `TileSkinProgress.IsUnlocked/Unlock/TryBuy` (PlayerPrefs `TileSkinUnlocked_<id>`); bấm giá coin là mua và gắn ngay, thiếu coin thì nút rung; Watch Ad tạm thời mở khoá ngay (chưa có SDK, TODO trong `OnClickSkin`); skin đang trên làn được tính là đã sở hữu. Skin có `resourcePath` rỗng (Aqua, Rose) chưa có tile gameplay: Gameplay giữ tile trong scene. Skin đang dùng của một làn: `GameplayWorld.SkinIdForLane`.
- Tile chuyển động trong Customize (2026-12-17): nguồn TileLab Full-60fps, chỉ clip Idle, sheet ở `Assets/TileIdle/<Skin>/` (đừng chuyển vào `Art/UI`: UISpriteImporter ép sprite đơn). `TileSkinEntry.idlePath` → `Resources/UI/TileIdle/<Skin>.asset` (`TileIdleAnimation`); `TileIdleView` nạp bất đồng bộ khi mở màn, hiện `icon` trong lúc chờ, khung giữ lại khi đi giữa các màn menu (anim không chạy lại), `TileIdleView.ReleaseHidden()` giải phóng view đang ẩn khi mở Action Phase/Gameplay hoặc khi máy thiếu RAM. Mỗi tile có Canvas con riêng để đổi khung không dựng lại cả màn. Khung rộng 224 px, neo giữa, cách đáy 72 px. Không nhấp nhô (2026-12-17): Aqua, Rose dùng ảnh tĩnh (`idlePath` rỗng), Fire, Ice bù bằng `bodyOffsets`. Chỉ dùng cho UI, Gameplay vẫn dùng `TrioTilePlayer`. Game đặt 60 fps ở `Core/AppFrameRate`.
- `GameplayWorld` (scene Main: nền world + 2 tile `TrioTilePlayer`) dùng chung cho Action Phase và Gameplay (2026-12-19): màn gọi `Show(skinConfig, anchors)` khi Open, `Hide()` khi Close; cỡ tile cố định `GameplayWorld.tileScale` (0.35, chung cho cả hai màn), tâm tile đặt theo rect UI neo; kéo tile trái phải qua `GameplayWorld.BeginDrag/Drag` (mỗi tile giới hạn trong nửa màn của làn), giải thích chi tiết ở `Docs/logic-keo-tile.md` (Action Phase: 2 pad; Gameplay: `tileAnchors`, đặt trùng pad Action Phase; từ Action Phase sang Gameplay tile giữ vị trí ngang đã kéo; Action Phase load sẵn Gameplay khi mở, ngón đang giữ pad kéo tiếp trong Gameplay). Nền UI của hai màn tắt để thấy nền world.
- Config từ Google Sheets (2026-12-20): `Tools ▸ Config ▸ Update All` tải từng tab (CSV công khai) theo `Assets/Editor/Config/ConfigSyncSettings.asset`, khớp cột theo tên vào `SheetTable<TRow>` (`Assets/Scripts/Config/`), có lỗi thì không ghi, dữ liệu y cũ thì không ghi. Bảng bài hát → `Assets/Config/SongConfig.asset`. Màn Songs hiện danh sách từ asset này bằng EnhancedScroller v2 (`Assets/Plugins/EnhancedScroller v2/`, gói Asset Store đã mua, chỉ phần lõi; chỉ tạo các dòng đang thấy, dòng là `SongRowView : EnhancedScrollerCellView` trên `SongRow.prefab`); yêu thích, bài đã chọn, điểm cao nhất ở `Gameplay/SongPrefs`. Home và Action Phase hiện bài đang chọn qua `UI/Widgets/SongInfoView` (bìa tạm, tên độ khó ở `SongConfig`). Chi tiết, cách thêm bảng: `Docs/dong-bo-config.md`.
- Popup (2026-12-17): thêm giá trị vào cuối `UIPopupType`, prefab ở `Resources/UI/Popup_Root/`, khai báo trong `Config/PopupUIConfig.asset`, mở bằng `UIManager.OpenPopup`. Popup nâng cấp tile: dữ liệu ở `TileSkinEntry.levels` (icon, `idlePath`, `previewPath`, giá), cấp lưu qua `TileSkinProgress`, coin qua `PlayerWallet`. Ảnh popup sinh từ `scripts/draw_popup_art.py`. Khung hình xem trước đóng gói bằng `scripts/pack_tile_previews.py` từ TileLab-UI-v2 (448 px, ASTC 5×5, đã cắt phần trống nên cần `pixelScale`, `anchor`).
- `Assets/Scripts/UI/Layout/`: `SafeAreaFitter`, `SafeAreaBottomExtend` (thanh nằm ngoài SafeArea, neo đáy: tự cao thêm phần lề an toàn dưới, đẩy nội dung lên; `reachBottom[]` kéo các object như highlight xuống tận đáy màn hình; dùng cho BottomNav Home), `CanvasAspectMatcher` (máy dài hơn 9:16 → match width, máy rộng hơn → match height).
- `Assets/Scripts/UI/Core/` (người dùng viết): `UIBase` (`UIScreen`/`UIPopup`/`UICommon`), `UIManager` (nạp prefab từ `Resources/UI/Screen_Root/` theo config ScriptableObject trong `Assets/Config/`; script các class config ở `Assets/Scripts/UI/Config/`, mỗi class phải nằm ở file trùng tên, nếu không asset sẽ mất dữ liệu khi lưu, enum `UIScreenType`). `Assets/Scripts/UI/State/UIStateMachine`: `ChangeState`, `BackState`. **UI Common:** prefab ở `Resources/UI/Common/Xxx_Common.prefab`, script `Scripts/UI/Common Root/XxxCommon : UICommon`, khai báo trong `CommonUIConfig`; mỗi màn liệt kê common cần hiện trong trường `commons` của `UIScreen`, `UIManager.OpenScreen` tự bật/tắt (vd. Home → `NavBar`). Thêm giá trị mới vào **cuối** `UIScreenType` vì config lưu enum dạng số.
- `Assets/Scripts/UI/Screen Root/`: mỗi màn một script `XxxScreen : UIScreen` gắn ở gốc prefab `Xxx_Screen`, tham chiếu nối sẵn trong prefab. Nút: mỗi script màn/common có hàm public `OnClickXxx()`; trong `On Click ()` của Button kéo gốc prefab của màn đó vào ô Object rồi chọn hàm. Không `AddListener` trong code, không dùng component riêng cho nút. Nút cần tham số (vd. hàng thứ mấy) dùng hàm `OnClickXxx(int)` và điền số trong Inspector. Tab: mỗi tab gọi `TabGroup.Select(i)` / `NavTabBar.Select(i)`; `TabGroup.On Selected` nối vào `XxxScreen.OnTabSelected(int)` (dynamic). Khi gán enum `UIScreenType` bằng code editor, dùng `intValue`, không dùng `enumValueIndex` (lệch do `None = -1`).
- `Assets/Scripts/UI/Widgets/`: `ToggleSwitch`, `TabGroup` (đổi sprite `tab_on/off` và màu chữ; tab gọi `Select(i)` từ On Click (), sự kiện `onSelected(int)`), `PrefToggle` + `GameSettings` (lưu Music, SFX, Vibration vào PlayerPrefs `settings.*`; Toggle On Value Changed → `PrefToggle.Save` + `ToggleSwitch.Apply`, dynamic bool), `HoldPad` (nút chạm thu nhỏ khi giữ), `NavTabBar` (thanh tab liền: bấm tab bật `Highlight` của tab đó, ẩn `Divider` sát nó; dùng cho BottomNav Home, design `_Design/bottom_nav_v3.png`; BottomNav nằm ngoài SafeArea, sát đáy, full ngang; 5 tab Shop, Customize, Home, Event, Rank (Customize và Event đổi chỗ 2026-12-16; thứ tự `NavTabBar.tabs` và số `Select(i)` khớp vị trí): tab Reward đổi thành Customize 2026-12-16, icon `nav_icon_customize` (bảng màu + cọ, batch15), chữ cỡ 38 cho vừa tab, nút gọi `NavBarCommon.OnClickCustomize` → CustomizeScreen). Không phụ thuộc hệ thống chuyển màn.
- `Assets/Editor/UI/UISpriteImporter.cs`: tự đặt import sprite và viền 9-slice theo `ui_sprite_borders.json`.
- **Bẫy:** khi cửa sổ Unity không được focus, sửa file `.cs` từ ngoài thì Unity **không tự biên dịch lại**. Phải gọi `CompilationPipeline.RequestScriptCompilation()` (qua `execute_code`) rồi chờ `Library/ScriptAssemblies/` có giờ sửa mới hơn file `.cs`.
- Ảnh chụp mặc định của `manage_camera` không có Canvas Overlay.
- Font: Fredoka SemiBold/Bold (OFL, tách tĩnh từ variable font bằng `fonttools`), TMP dynamic; material `Fredoka-Bold SDF Outline` cho chữ viền tím.

## Gameplay nốt nhạc (từ 2026-12-21)
Bài 1–3 người dùng tự viết theo bài; phần còn lại (clock, nốt rơi, chấm, session) đã làm xong ngày 2026-12-23 để nốt rơi được. Còn `TODO (Bài 7)`: pause/thua/hồi sinh (tua lại). Giải thích công thức nốt rơi: `Docs/cong-thuc-not-roi.md`.
- `Scripts/Song/Config/`: `SongConfig` (sheet), `SongEmbedded` (bài nhúng sẵn: id + mp3 + MIDI `.bytes`, asset `Config/Song/SongEmbedded.asset`, file ở `Assets/Song_Embedded/Believer/`).
- `Scripts/Song/Chart/` (bài 1–2): `NoteData`, `MidiChartReader` (MPTK, file duy nhất biết MPTK), `ChartMarker`, `ChartBuilder` (cao độ → 6 cột, 3 mỗi làn: 96 trái ngoài, 97 trái giữa, 98 trái trong, 99 phải trong, 100 phải giữa, 101 phải ngoài; `NoteData.lane` 0/1 + `column` Inner/Middle/Outer; marker `STAR <cao độ>`; pitch 0/1/2 chưa rõ nghĩa, bị bỏ qua), `SongChart`.
- `Scripts/Song/Loading/` (bài 3): `SongFileLoader` (nhúng sẵn → cache → tải link), `SongCache`, `SongFiles`.
- `Scripts/Gameplay/Clock/SongClock`: giờ bài hát `Now` theo `AudioSettings.dspTime` (nhạc `PlayScheduled` sau lead-in; mỗi frame cộng deltaTime rồi kéo nhẹ về dspTime, lệch > 50 ms thì nhảy hẳn), `Pause/Resume/Seek`, `outputLatency` để hiệu chỉnh.
- `Scripts/Gameplay/Notes/`: `NoteSpawner` (vị trí = hitY + (time − Now) × speed; camera đứng; màn hình chia 6 làn đều nhau như gói skin nốt (180 px mỗi làn, tâm x = ±0.47/±1.41/±2.34), nốt giữa mỗi bên đứng yên ở tâm làn 1/4, 2 nốt cạnh cách nó laneWidth × (2 − `laneOffset`) (thanh kéo 0.5–1.5 trong Inspector, mặc định 1 = làn đều, tăng = co vào, giảm = giãn ra; vùng bắt nốt chỉnh riêng bằng `HitJudge.catchWidth`, tỉ lệ so với bề rộng tile, có khung Gizmos khi Play); hit line = tâm tile + 0.2; `SpriteMask` dưới hit line ẩn phần nốt dài đã trôi qua khi đang giữ; lúc chấm có nội suy vị trí tile giữa hai frame, `HitDistance`, để máy khựng ít Miss oan), `NotePool` (prewarm 24, nốt sống dưới `GameplayWorld/Notes`), `NoteView` (SpriteRenderer, sorting order 1000–1002 nên vẽ đè lên tile; ảnh lấy từ skin nốt đang dùng: Small, Strong cho nốt sao, Hold là một dải liền, mỗi bên một ảnh cho mọi độ dài, `holdFill` Tile = lặp phần giữa / Stretch = kéo giãn). Prefab `Prefabs/Gameplay/Note.prefab`.
- `Scripts/Gameplay/Judge/`: nốt được **hứng**, không phải chạm: khi nốt tới hit line, `HitJudge` chấm theo làn của tâm tile (≤ 0.2 bề rộng làn Perfect, còn trong làn Good, ngoài làn Miss). Hold đã hứng phải giữ tâm tile trong làn tới hết, rời ra = gãy combo. `ScoreKeeper` (C# thuần): Perfect 100, Good 50, combo, sao theo độ chính xác (tạm: ≥95% 3★, ≥80% 2★, ≥50% 1★).
- `Scripts/Gameplay/Flow/GameSession` (trên `Gameplay_Screen`, cùng SongClock/NotePool/HitJudge/NoteSpawner): mở màn → dừng preview → mượn bài `SongPrefs.Selected` từ `SongLibrary` → build chart → chạy; hứng nốt gọi `Tap/BeginHold/EndHold` của tile; hết nhạc + 1 s → `SongPrefs.SubmitResult` → Result. Tải lỗi → chơi bài dự phòng `fallbackSongId` (Believer tutorial). Đóng màn → dừng nhạc, trả nốt, trả bài cho `SongLibrary`. `GameplayScreen.autoFinishAfter` (placeholder 6 s) đã bỏ; mock `SampleNotes`, `Beam_Blue`, `Judgement` trong prefab đã tắt.
- Quy ước tên: không đặt namespace trùng tên class phổ biến (`Editor`, `Config` trong `UI.*`), class chart là `SongChart` (không phải `Chart`), giờ bài là `Now` (không phải `Time`).

## Skin nốt (từ 2026-12-24)
- Ảnh từ 2 gói của designer (`Downloads/Melody-Duo-Gameplay`, `Melody-Duo-UI-Preview`), chép vào `Assets/Art/Notes/` (ngoài `Art/UI/` để `UISpriteImporter` không ghi đè `.meta` gốc: Full Rect, 100 PPU, hold có viền 9-slice 44 px):
  - `Gameplay/<Skin>/{L,R}/`: Small, Strong, HoldTile (BerryPop, CoralTide, Galaxy, SnowBell; tạo từ Hold750 bằng `scripts/make_hold_tile.py`) hoặc Hold450 (4 skin màu trơn). Ảnh Hold gốc 450/600/750 không dùng đã xóa 2026-12-28 (lấy lại từ Git, commit `7df2b48`, khi cần chạy lại script). **Chưa nhập** 2.858 khung hình vỡ khi miss (~150 MB): người dùng chọn làm sau, khi đã tính dung lượng build.
  - `UI/<Skin>/`: `_Shelf` (cặp trên kệ, 204×116) và `_Stage` (cặp trên sân khấu, 368×272) chỉ có bản Small (Strong/Hold đã xóa 2026-12-28); `UI/Parts/`: `Shelf_Focus`.
- `Gameplay/NoteSkinConfig` (asset `Config/NoteSkin/NoteSkinConfig.asset`, mặc định CoralTide) + `NoteSkinProgress` (PlayerPrefs `NoteSkin`, `NoteSkinUnlocked_<id>`, `NoteSkinAds_<id>`). Mở khóa dùng lại enum `TileSkinUnlock`; Ad = xem đủ N quảng cáo (`unlockValue`, nút hiện `x/N`; hiện mỗi lần bấm tính 1 lượt, chờ SDK). Giá tạm theo ảnh mẫu: CoralTide, Candy miễn phí; BerryPop, SnowBell, VioletSun 3 quảng cáo; Galaxy 300, MintPeach, LimePop 100 xu.
- Nốt mạnh (Strong) = nốt sao của chart (3 nốt velocity 127 / marker STAR) — người dùng chốt 2026-12-24.
- Cỡ hạt bắn ra khi ăn/giữ nốt: `Fragment Size` trên `TrioTilePlayer` (prefab trong `Resources/Tiles/`), mặc định 1.5, 1 = bản gốc; đường bay nằm trong `Motion.json`.
- Thanh tiến trình khi chơi: `UI/Widgets/SongProgressView` trên `GameplayHUD.prefab` đọc `GameSession.Progress`, tính theo note ăn được (`Gameplay/Judge/NoteProgress`): mỗi note 1 bước, note dài tăng dần khi giữ; note hụt/ăn dở được bù khi ăn được note kế tiếp. Điểm và 3 sao trên HUD chưa nối.
- Customize ▸ Note: `UI/Widgets/NoteSkinPage` trên `Page_Note` (EnhancedScroller, hàng `Prefabs/ListItems/NoteSkinRow.prefab` dựng từ `TileSkinRow`, ô `NoteSkinCell`). Ở trang Note, `LanePreview` ẩn và `NotePreview` hiện cặp nốt `_Stage`, luôn là Small (đã bỏ nút Small/Strong/Hold 2026-12-27; ảnh Strong/Hold vẫn dùng trong gameplay). Chạm cặp nốt = xem trước trên sân khấu; nút dưới = mở khóa / chọn.

## Âm thanh (từ 2026-12-23)
- `Scripts/Audio/AudioManager` sống suốt game: prefab `Resources/Audio/AudioManager` được tạo trước scene đầu tiên (`RuntimeInitializeOnLoadMethod`) và để DontDestroyOnLoad, nên không cần sửa scene. Các kênh tách riêng để không giẫm lên nhau:
  - `GameplayMusic`: chỉ `SongClock` được Play/Stop (nốt bám lịch phát của nó). Nếu `SongClock.source` để trống thì tự lấy source này.
  - `Preview`: `PlayPreview(song)` / `StopPreview()`, có fade 0.5 s, phát từ 30% bài (`filePreview` trong sheet chỉ là tên file, chưa có link riêng nên dùng file nhạc đầy đủ). `GameSession` tự dừng preview khi vào chơi. **Chưa gắn vào UI Home/Songs.**
  - SFX: 6 voice xoay vòng, `PlaySfx(clip, volume)`. Chưa có clip nào.
  - `MusicVolume` / `SfxVolume` (0..1, lưu PlayerPrefs, key chỉ tạo khi được set). Chưa dùng AudioMixer (Unity không có API tạo mixer bằng code); khi cần ducking/hiệu ứng thì tạo mixer bằng tay rồi gán `outputAudioMixerGroup`.
- `Scripts/Song/Loading/SongLibrary` (cùng prefab với `SongFileLoader`): chủ duy nhất của bài đã tải, dùng chung cho preview và gameplay. `Acquire(song, ready, failed)` → `SongLease`, xong thì `Release(lease)` (nhả khi đang tải thì callback bị bỏ). Một bài chỉ tải một lần dù nhiều bên dùng. Giữ tối đa 2 bài không ai dùng (`keepIdle`), bỏ bài cũ nhất trước; clip không nhúng sẵn chỉ bị `Destroy` lúc đó. Preview rồi vào chơi cùng bài thì không phải tải lại.

## Lưu ý
- Keystore Android (`*.keystore`, `*.jks`) và mật khẩu **không** commit — giữ ngoài repo.

## Dự án phụ
- `Collision-Demo/`: project Unity riêng so sánh cách bắt nốt theo thời gian với Physics2D (có build Windows, tài liệu). Không dùng chung code với game.
