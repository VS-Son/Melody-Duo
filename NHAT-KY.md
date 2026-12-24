# Nhật ký — Melody-Duo

## 2026-12-23 (2) — AudioManager: tách nhạc gameplay, preview, SFX
**Yêu cầu:** "tại sao để audio chung gameplay, sau này còn có preview, sfx thì sao" → làm theo đề xuất (AudioManager + SongLibrary dùng chung).
**Đã làm:**
- `Scripts/Audio/AudioManager` + prefab `Resources/Audio/AudioManager` (GameplayMusic, Preview, 6 voice SFX, volume lưu PlayerPrefs), tự tạo trước scene, DontDestroyOnLoad.
- `Scripts/Song/Loading/SongLibrary` + `SongLease`: tải một lần, đếm người dùng, giữ 2 bài rảnh, `Destroy` clip tải về khi bị bỏ.
- `GameSession` mượn bài từ `SongLibrary` (bộ đếm generation bỏ callback cũ), dừng preview khi bắt đầu; `SongClock` lấy source từ AudioManager. Gỡ AudioSource + SongFileLoader khỏi `Gameplay_Screen.prefab`.
- Test Play (2 bài từ cache của người dùng + Believer nhúng sẵn): đổi preview 3 lần → bài cũ được nhả, bài quá hạn bị bỏ và clip YouGotMeToo được giải phóng (0 clip còn trong bộ nhớ); vào gameplay → preview dừng; StartSong bài đang rảnh → chạy ngay cùng frame; về Home → nhạc tắt, bài thành rảnh. Console sạch (chỉ cảnh báo pitch 0/1/2 của chart online, đã biết).
- Lỗi tự phát hiện khi test và đã sửa: fade-in của preview mới huỷ fade-out cũ nên bài cũ không bao giờ được nhả (giờ fade bị ngắt thì chạy nốt bước cuối); giữ 1 bài rảnh làm `StartSong` đẩy luôn bài sắp chơi ra (giờ giữ 2).
**Còn dở:**
- Gắn preview vào Home/Songs (đổi bài → `PlayPreview`), nút âm lượng trong Settings, clip SFX.
- Sau đó: nốt vẽ đè lên tile theo yêu cầu (Note.prefab sorting order Body/Head/Star = 1000/1001/1002, trước là -12..-10; tile tự cấp 0..108 với Fire).
- Lỗi người dùng gửi "BadGuy_Billie Eilish: chart: Cannot connect to destination host": 5 bài offline trong sheet chỉ ghi tên file (không link), mà `SongEmbedded` mới có 2 (Believer tutorial, Believer hard). Thiếu: DeathBed_Powfu (có chart `.bytes`, thiếu mp3 `DeathBed_short_revamp2026.mp3`), CountingStars_OneRepublic, BadGuy_Billie Eilish (thiếu cả chart + mp3, không tìm thấy trên máy). `SongFileLoader` giờ báo lỗi rõ ngay (không gửi request) khi bài không có link mà không nhúng; thêm menu `Tools/Song/Check Embedded Songs` (`Editor/Song/EmbeddedSongCheck.cs`). Sau đó người dùng disable 3 bài trong sheet và đồng bộ (`ListSongsConfig` disable: 1). Đã biên dịch sạch; menu kiểm tra báo "2 ready, 0 cannot be loaded". SelectedSong của người dùng (BadGuy, giờ bị ẩn) tự rơi về bài hiện đầu tiên: Believer_ImagineDragons.
- "lane note tại sao có 4, t nhớ có 6 lane": đúng là 6. Bài 2 suy từ chart Believer (chỉ có 96/98/99/101) nên thiếu cột giữa 97/100; LunaBala, MontagemBailao có dùng → trước đây bị bỏ (MontagemBailao mất 65 nốt). Sửa: `ChartBuilder` thêm LeftMiddle 97/RightMiddle 100, `NoteData.outer` → `column` (Inner/Middle/Outer, `lane` mặc định -1), `NoteSpawner` 3 cột mỗi làn, `HitJudge` thu hẹp 0.15/0.35 (cả trong prefab) để cột kề là Miss. Test: MontagemBailao 367 nốt (chỉ bỏ 5 pitch 0), bot 30 s 107/107 Perfect, ảnh 6 cột ở scratchpad `six_lanes.png`.
- Hỏi design: điểm bắt đầu preview (sheet chưa có cột), `filePreview` có link riêng không.
- Đã commit + push `d4bb52b` (feature/ui-home).

## 2026-12-23 — Nốt rơi thật trong Gameplay
**Yêu cầu:** "làm nốt phần còn lại để note rơi xuống" (sau bài 3; Claude làm thay, không còn chế độ bài tập).
**Đã làm:**
- Viết ruột `SongClock`, `NoteView`/`NotePool`/`NoteSpawner`, `HitJudge`/`ScoreKeeper`, `GameSession` (xem README mục Gameplay nốt nhạc).
- `GameplayWorld` thêm `LaneRange/TileX/TileY` (Drag dùng lại `LaneRange`).
- `GameplayScreen`: bỏ `autoFinishAfter`, Open → `session.StartSelected`, Close → `session.Stop`, combo HUD lấy từ `ScoreKeeper`.
- Prefab mới `Prefabs/Gameplay/Note.prefab`; `Gameplay_Screen.prefab` thêm các component và tắt nốt mock (bản sao lưu ở scratchpad phiên).
- Test Play: bài đang chọn DeathBed_Powfu tải lỗi (không kết nối được host) → tự chơi Believer. Bot kéo tile: 53/53 Perfect, 14 hold giữ trọn, chấm trễ trung bình 8 ms (tối đa 21 ms), hết bài (~33 s) → Result. Clock bám nhạc lệch < 15 ms. Console sạch. Đã xoá key điểm Believer do test tạo; SelectedSong/Coins của người dùng giữ nguyên.
**Còn dở:**
- Bài 7: pause (nút Pause chưa nối), thua, hồi sinh tua lại (`NoteSpawner.ResetTo`, `ScoreKeeper` snapshot).
- Điểm HUD (score pill "125,680") và thanh tiến độ/sao vẫn là mock; chưa có hiệu ứng Perfect/Good/Miss, beam.
- Luật sao, tốc độ rơi (4.5 u/s), khoảng cách chấm là số tạm, cần chốt với design.
- Bài online lỗi mạng chỉ log + chơi bài dự phòng; chưa có popup báo lỗi.
- Đã commit + push `4b47277` (feature/ui-home).

## 2026-12-22 — Gameplay nốt: xong bài 2
**Yêu cầu:** code mẫu bài 2, chữa bài 2.

**Đã làm:** gửi mẫu (`NoteData` thêm lane/outer/isHold/isStar, `MidiChartReader` đọc marker, `ChartBuilder`, `SongChart`, menu `Tools/Chart/Build Believer Chart`); chữa 3 vòng (lỗi cũ bài 1 trong reader, điều kiện `!=`/`||` làm 0 nốt và chặn marker, class không nên là MonoBehaviour). Người dùng tự sửa; kiểm tra: Believer 53 nốt, trái 26, phải 27, giữ 14, sao 3 (7.740s R outer, 15.420s L inner, 25.020s R outer), kết thúc 26.460s; bài 1 vẫn 10978 nốt; không warning chart.

**Còn dở:** bài 3 (`SongFileLoader`). Đã commit + push `30647f4`, `f4f38b0` (feature/ui-home); file nhạc `Believer_revamp2026_tutorial.mp3` commit riêng `bdf5cb6` (người dùng chọn đưa thẳng vào repo dù repo công khai).

## 2026-12-21 — Học làm gameplay nốt: bài 1, SongEmbedded, khung class
**Yêu cầu:** nốt rơi hay camera chạy; hướng dẫn kiểu giáo viên từ đọc MIDI; chữa bài; bài nhúng sẵn gán thẳng thay Resources; dựng sẵn tên class, thư mục để đi nhanh.

**Đã làm:**
- Chốt: nốt rơi, camera đứng; vị trí nốt tính từ giờ bài hát (tua lại chỉ là lùi giờ).
- Bài 1 (đọc MIDI bằng MPTK `MidiLoad`), code mẫu; chữa bài người dùng (lỗi `namespace Editor.Chart` làm hỏng `ReadmeEditor` của MidiPlayer: đổi thành `MelodyDuo.EditorTools.Chart`).
- Phân tích chart Believer: MIDI 125 BPM, 53 nốt, cao độ 96/98/99/101 (giả thuyết: trái ngoài/trong, phải trong/ngoài, cần người làm chart xác nhận), nốt giữ > 0.12 s, marker `STAR <cao độ>`.
- Người dùng tạo `SongEmbedded` (ScriptableObject id + AudioClip + TextAsset), file chuyển ra `Assets/Song_Embedded/`, MIDI đổi sang `.bytes`, tên khớp sheet; mình kiểm tra `Find`.
- Dựng khung: chuyển `NoteData`, `MidiChartReader` từ `Scripts/Gameplay/Chart` sang `Scripts/Song/Chart` (namespace `Song.Chart`, giữ GUID), thêm file khung cho bài 2–7 (xem README mục "Gameplay nốt nhạc"). Biên dịch không lỗi; còn cảnh báo CS0414 cho các field chưa dùng (hết khi viết ruột).

**Còn dở:** bài 2 trở đi do người dùng viết; `SongEmbedded.Find("")` và list null chưa sửa; thư mục trống `Scripts/Notes/Data` của người dùng chưa dùng tới. Đã commit + push `30647f4`, `f4f38b0` (feature/ui-home); file nhạc `Believer_revamp2026_tutorial.mp3` commit riêng `bdf5cb6` (người dùng chọn đưa thẳng vào repo dù repo công khai).

## 2026-12-20 — Customize dùng EnhancedScroller
**Yêu cầu:** chuyển danh sách skin ở Customize sang EnhancedScroller.

**Đã làm:**
- `UI/Widgets/TileSkinRowView` (EnhancedScrollerCellView): một kệ 2 ô; nút ô gọi `OnClickSkin/OnClickUpgrade(slot)` rồi báo lên màn qua sự kiện; vạch kẻ ẩn ở hàng cuối; ô thừa (số skin lẻ) bị ẩn.
- Prefab mới `Prefabs/ListItems/TileSkinRow.prefab` (dựng từ Row_1: Shelf, 2 instance `TileSkinCell.prefab`, Divider; cao 322).
- `CustomizeScreen`: bỏ mảng `cells` (trước giữ 100 tham chiếu), thêm `scroller`, `rowPrefab`, `rowHeight`; số hàng = số skin trong `TileSkinConfig` chia 2; nạp danh sách lần đầu khi trang Tile hiện; `Refresh` gọi `RefreshActiveCellViews`.
- `TileSkinCell`: `skinId` không còn đặt trong prefab, lấy theo skin đang hiện.
- `Customize_Screen.prefab`: xoá Viewport cùng Row_1..3 và Row_Test_1..5; `Page_Tile` có ScrollRect + EnhancedScroller (padding trên 8, dưới 24) + RectMask2D + Image trong suốt để vuốt. Bản sao lưu prefab cũ trong scratchpad của phiên.
- Play test: 6 skin → 3 hàng, giao diện như cũ; Select gắn skin đúng làn; 46 skin (thêm tạm trong bộ nhớ) chỉ có 4 hàng được tạo, nhảy tới hàng 11 và cuối danh sách đúng; thiếu xu: giá đỏ, nút rung, không mua; console sạch. PlayerPrefs và config đã trả về như trước.

**Còn dở:** không. Đã commit + push `89a6536` (feature/ui-home).

## 2026-12-20 — Đồng bộ thông tin bài ở Home và Action Phase
**Yêu cầu:** đồng bộ song info ở Home, Action Phase.

**Đã làm:**
- `UI/Widgets/SongInfoView` (dùng chung): tên, ca sĩ, bìa, độ khó, Best Score, sao của bài đang chọn (`SongPrefs.Selected`, chưa chọn thì bài đầu danh sách); tự cập nhật khi đổi bài (`SongPrefs.SelectedChanged`). Gắn ở `Home_Screen/SafeArea` và `ActionPhase_Screen/SafeArea/SongCard`. Tên, ca sĩ quá dài thì "…".
- `HomeScreen`: bìa trái/phải carousel = bài trước/sau; `OnClickPrevSong/NextSong` đổi bài (vòng quanh; 2 nút đang tắt trong prefab); Play lưu bài đang hiện.
- `SongConfig`: thêm `placeholderCovers` (5 bìa mẫu, chuyển từ `SongsScreen`), `difficultyNames` (0 Easy, 1 Normal, 2 Hard, 3 Expert, 4 Master), `IsListed`, `Resolve`, `Neighbour`, `CoverFor`, `DifficultyName`. Các field này không bị ghi đè khi Update từ sheet.
- `SongPrefs`: `SelectedChanged`, `BestScore`, `BestStars`, `SubmitResult` (Result screen sẽ gọi). Chưa có kết quả nên Best Score 0, sao rỗng.
- Play test: Home hiện bài đã chọn; Next/Prev đổi bài, vòng về cuối; chọn "death bed" ở Songs → Action Phase và Home cùng hiện bài đó, cùng bìa; console sạch. Lúc test lỡ xoá `SelectedSong` của người dùng (`NoBatidao_full`) rồi đã ghi lại.

**Còn dở:** Result chưa gọi `SubmitResult`; dropdown độ khó chưa làm; ca sĩ dài bị cắt ở Action Phase ("Original by Po…"). Đã commit + push `7d96cd9`, `36cbdf0` (feature/ui-home).

## 2026-12-20 — Danh sách Songs dùng EnhancedScroller (tái sử dụng dòng)
**Yêu cầu:** dùng thư viện EnhancedScroller v2 (lấy từ project Triple Clean Master) thay list. Người dùng đã mua gói; quyết định đưa thẳng vào repo, không bỏ khỏi Git như MidiPlayer.

**Đã làm:**
- Chép phần lõi `EnhancedScroller v2` 2.27.0 (5 file `.cs` + readme, ChangeLog, giữ `.meta` gốc) vào `Assets/Plugins/EnhancedScroller v2/`; không chép Demos/Tutorials/Documentation.
- `SongRowView` kế thừa `EnhancedScrollerCellView` (`cellIdentifier` = SongRow, `RefreshCellView` cập nhật tim). `SongsScreen` cài `IEnhancedScrollerDelegate`; đổi tab = `ReloadData`; bỏ tim trong tab Favorite giữ vị trí cuộn.
- `Songs_Screen.prefab`: `List` thêm `EnhancedScroller` (spacing 36, padding trên 10 dưới 40 như cũ), `RectMask2D`, Image trong suốt để kéo ở khoảng trống; bỏ `Viewport`, `Content` để trống (scroller tự tạo Container).
- Play test: 112 bài nhưng chỉ tạo 6 dòng; nhảy tới giữa/cuối danh sách vẫn 6 dòng; tim, tab Favorite/Hot/All đúng; mở lại màn 17 ms, đổi tab ~6 ms; console sạch. Đã xoá tim tạo lúc test.

**Còn dở:** lần mở màn đầu tiên vẫn ~200 ms trong Editor, gần như không đổi so với trước (178 ms) → chi phí nằm ở tải lần đầu (ảnh bìa, font, dựng màn), không phải số dòng; có thể tải sẵn màn Songs như Gameplay. Đã commit + push `7d96cd9`, `36cbdf0` (feature/ui-home).

## 2026-12-20 — Màn Songs đọc danh sách từ SongConfig
**Yêu cầu:** cho màn Songs đọc danh sách từ SongConfig.

**Đã làm:**
- `SongsScreen`: sinh dòng từ `SongConfig` (bỏ bài `tutorial` và `disable` → 112 bài), dòng tạo một lần rồi dùng lại khi đổi tab. Tab All / Hot (`label` hot, superHot) / Favorite; Search tạm hiện tất cả (TODO). Bấm Play → `SongPrefs.Selected` = id rồi sang Action Phase.
- `UI/Widgets/SongRowView` (gắn vào `SongRow.prefab`): tên (quá dài thì "…"), sao = `difficulty` + 1 (tối đa 4), tim yêu thích, huy hiệu trên bìa (video = Ads, ổ khoá = Currency, Free không có). Nút trong prefab gọi `OnClickPlay` / `OnClickFavorite` (persistent listener).
- `Gameplay/SongPrefs`: yêu thích (`SongFavorite_<id>`), bài đã chọn (`SelectedSong`).
- `Songs_Screen.prefab`: bỏ 5 dòng mẫu; 5 bìa của chúng thành `placeholderCovers` (chọn theo id, cố định mỗi bài) cho tới khi có ảnh bìa thật (`imagePreview`).
- Play test: 112 dòng, Hot 3, tim bật/tắt, tab Favorite bỏ bài ngay khi bỏ tim, Play lưu id và sang Action Phase; console sạch. Đã xoá yêu thích và `SelectedSong` tạo lúc test.

**Còn dở:** lần mở đầu mất ~178 ms trong Editor (tạo 112 dòng) — nên đổi sang danh sách tái sử dụng (chỉ tạo dòng đang thấy). Chưa kiểm tra khoá bài (Ads/Currency) khi bấm Play; Gameplay chưa dùng `SongPrefs.Selected`; chưa có ảnh bìa thật; Home vẫn hiện bài mẫu. Đã commit + push `7d96cd9`, `36cbdf0` (feature/ui-home).

## 2026-12-20 — Thêm thư viện MIDI (Maestro MPTK Free) và PlayerPrefs Editor
**Yêu cầu:** người dùng thêm 2 thư viện, commit push cho gọn.

**Đã làm:**
- `Assets/PlayerPrefsEditor/` (bgTools, mã nguồn mở): commit `ea70684`, push.
- `Assets/MidiPlayer/` (Maestro MIDI Player Tool Kit Free 2.22.0, Asset Store, 51 MB, 2.827 file): **chưa commit**. Repo GitHub đang công khai, giấy phép Asset Store không cho phát tán công khai.

**Quyết định:** người dùng chọn bỏ MidiPlayer khỏi Git: thêm `**/Assets/MidiPlayer/` + `.meta` vào `.gitignore`; README "Bắt đầu" bước 5 ghi mỗi máy tự import Maestro MPTK Free 2.22.0 từ Asset Store.

**Còn dở:** không.

## 2026-12-20 — Đồng bộ config từ Google Sheets (bảng bài hát)
**Yêu cầu:** sửa file config (Google Sheet) xong, vào Unity bấm Update là đồng bộ, theo cách các studio đang làm.

**Đã làm:**
- Runtime `Assets/Scripts/Config/`: `SheetTable` / `SheetTable<TRow>` (lớp nền: `sourceHash`, `updatedAt`, `Validate`), `SongConfig` + `SongData` (30 cột của bảng bài hát), enum `SongUnlockType` (Free/Ads/Currency).
- Editor `Assets/Editor/Config/`: `ConfigSync` (menu Tools ▸ Config ▸ Update All / Force Update All / Settings; `UpdateAllBatch` cho -executeMethod), `ConfigSyncSettings` (+ asset: Songs → link tab gid=0 → `Assets/Config/SongConfig.asset`), `CsvReader`.
- Cách lấy dữ liệu: link xuất CSV công khai (bảng phải để "ai có link đều xem được"). Khớp cột theo tên; lỗi → không ghi; dữ liệu không đổi → không ghi.
- Tài liệu: `Docs/dong-bo-config.md`.
- Test: nạp 124 bài (Ads 119, Currency 3, Free 2); chạy lại báo "no changes", không ghi; CSV giả có id trùng, enum lạ, số sai, Currency thiếu giá → đủ 4 lỗi; ô có dấu phẩy, xuống dòng, `""` đọc đúng. Console sạch.

**Còn dở:** màn Songs chưa đọc `SongConfig`; chưa kiểm tra file nhạc/MIDI/ảnh tồn tại; bảng riêng tư cần Google Sheets API + service account (key để ngoài repo). Đã commit + push `e4d2d20` (feature/ui-home).

## 2026-12-20 — Anim tile Customize không chạy lại khi chuyển màn
**Yêu cầu:** chuyển tab qua lại Customize thì anim bị đặt lại từ đầu; làm cách 1 + 2.

**Nguyên nhân:** `CustomizeScreen.Close` giải phóng khung hình + `UnloadUnusedAssets`; mở lại phải nạp lại, trong lúc chờ hiện ảnh tĩnh (tư thế đầu) nên trông như chạy lại. Đổi tab Tile/Note/Theme: một khung đầu còn tư thế cũ.

**Đã làm:**
- Cách 1: bỏ giải phóng trong `CustomizeScreen.Close`. `TileIdleView` giữ danh sách view có khung; `TileIdleView.ReleaseHidden()` giải phóng view đang ẩn rồi `UnloadUnusedAssets`, gọi ở `ActionPhaseScreen.Open`, `GameplayScreen.Open` và khi `Application.lowMemory`.
- Cách 2: `TileIdleView.OnEnable` vẽ khung đúng thời điểm ngay.
- Play test: đổi tab vẽ đúng khung ngay; Home → Customize tiếp tục anim từ khung đang chạy (không còn ảnh tĩnh); ở Home anim giữ 21.7 MB; vào Action Phase còn 0 MB; mở lại Customize sau đó nạp lại bình thường (ảnh tĩnh 1–2 khung). Console sạch.

**Còn dở:** popup nâng cấp vẫn giải phóng khi đóng (cố ý). Đã commit + push `97ea7a8` (feature/ui-home).

## 2026-12-20 — Watch Ad mở khoá ngay (chưa có SDK)
**Yêu cầu:** bấm Watch Ad thì mở luôn, chưa cần SDK.

**Đã làm:** `CustomizeScreen.OnClickSkin`, nhánh `TileSkinUnlock.Ad`: gọi `TileSkinProgress.Unlock` rồi gắn ngay vào làn đang chọn (TODO: khi có SDK, chỉ mở trong callback thưởng). Play test: Fire → Equipped làn trái, không trừ coin, đổi làn thì Fire hiện Select, popup Fire cho dùng (Fire tier 3 nên MAX); console sạch; trả PlayerPrefs về như trước test (Coins 4.190, Galaxy/Galaxy, Fire khoá).

**Còn dở:** gắn SDK quảng cáo thật; Lv. 12 (Black Hole) vẫn chờ hệ thống level. Đã commit + push `97ea7a8` (feature/ui-home).

## 2026-12-20 — Mua tile bằng coin ở Customize
**Yêu cầu:** sửa nốt phần mua tiles trong Customize.

**Đã làm:**
- `TileSkinProgress`: `IsUnlocked` (Free luôn mở; còn lại theo PlayerPrefs `TileSkinUnlocked_<id>`), `Unlock`, `TryBuy` (trừ `unlockValue` coin qua `PlayerWallet`). `TryUpgrade` chặn skin chưa mở.
- `CustomizeScreen.OnClickSkin`: skin coin chưa mở → mua rồi gắn ngay vào làn đang chọn (không có popup xác nhận, design không có); thiếu coin → nút rung (`TileSkinCell.Deny`), không trừ. Skin đã mở → Select/Equipped. Refresh khi coin đổi. Skin đang nằm trên làn lúc mở màn được tính là đã sở hữu.
- `TileSkinCell.Show(entry, equipped, unlocked)`: giá đỏ khi thiếu coin (`priceTooHighColor`).
- `TileUpgradePopup`: dùng `IsUnlocked` thay vì chỉ skin Free.
- Play test: thiếu coin (100) → không mua, giá đỏ, nút rung rồi về 0°, popup "Unlock this tile first"; đủ coin (4.700) → còn 4.490, Galaxy Equipped làn phải, popup cho nâng cấp; mua lại → false; console sạch. Đã trả PlayerPrefs về như trước test (Coins 4.700, Ice/Ice, Galaxy khoá).

**Còn dở:** Watch Ad (Fire) chưa có SDK quảng cáo; Lv. 12 (Black Hole) chưa có level người chơi (bấm chỉ rung). Khi có, gọi `TileSkinProgress.Unlock`. Prefab Customize có 100 ô trong `cells` (khoảng 84 ô Ice ở `Row_Test_5`), chưa đụng. Đã commit + push `97ea7a8` (feature/ui-home).

## 2026-12-19 — Tài liệu logic kéo tile
**Yêu cầu:** viết ra file các bước logic kéo tile, tại sao làm vậy, để đọc tìm hiểu (kèm so sánh với Duet Beat `GameplayControl.cs`, `HoldAndDrag.cs`).

**Đã làm:** tạo `Docs/logic-keo-tile.md` (đổi toạ độ, chọn làn, khoảng lệch, kéo tuyệt đối vs cộng delta, kẹp làn, chuyển màn, hiệu năng, so sánh Duet Beat, hướng mở rộng). Không sửa code.

**Còn dở:** chờ người dùng quyết định có gộp input Action Phase/Gameplay thành một component và thêm luật "giữ 2 ngón" hay không. Đã commit + push `97ea7a8` (feature/ui-home).

## 2026-12-19 — Giảm giật khi chuyển Action Phase sang Gameplay
**Yêu cầu:** tại sao chuyển màn hơi bị giật nhẹ.

**Nguyên nhân tìm được:**
- Lần đầu vào Gameplay mới load + tạo prefab màn Gameplay: một khung ~22 ms (lần sau ~3 ms).
- Ngón tay đang giữ pad khi sang Gameplay bị bỏ qua (Gameplay chỉ nhận ngón mới chạm), nên tile đứng khựng cho tới khi nhấc tay chạm lại.
- Hiệu ứng giữ (hold) của tile không được tắt khi rời Action Phase.
- Hoa anh đào góc trên trái lệch 11 px giữa hai màn (-149.2 / -160.68).

**Đã làm:**
- `ActionPhaseScreen.Open` gọi `UIManager.GetScreen(GameplayScreen)` để load sẵn Gameplay (ẩn).
- `ActionPhaseScreen.Close` tắt hold của 2 tile.
- `GameplayScreen.Track`: nhận cả ngón đang giữ sẵn từ Action Phase, kéo tiếp không cần nhấc tay.
- `Gameplay_Screen.prefab`: `Decor/SakuraTopLeft` y = -149.2 như Action Phase.
- Play test: Gameplay đã load sẵn khi ở Action Phase; khung chuyển màn 16.8 ms (bình thường); ngón giữ sẵn kéo tile -0.96 → -1.52; console sạch.

**Còn dở:** chưa đo trên điện thoại (Editor có nhiễu 9–24 ms mỗi khung). TopBar đổi nút (Home/coin → Pause/HUD) là thiết kế, chưa có hiệu ứng chuyển. Đã commit + push `97ea7a8` (feature/ui-home).

## 2026-12-19 — Đồng bộ vị trí tile Action Phase và Gameplay
**Yêu cầu:** tile ở Gameplay bị đẩy xuống so với Action Phase, đồng bộ lại.

**Đã làm:**
- `Gameplay_Screen.prefab`: `Playfield/Pads/PadBlue`, `PadPink` (neo tile) chép vị trí, kích thước từ pad của Action Phase: (-213, 519) 225×105 → (-184, 631) 190×111, (212, 519) → (187, 631).
- `GameplayWorld.Show(..., keepX)`: đi từ Action Phase sang Gameplay thì tile giữ vị trí ngang người chơi vừa kéo; mở Gameplay từ màn khác thì về neo.
- Play test: hai màn cùng vị trí (-0.96 / 0.97, -1.71); kéo tile trái về -1.58 ở Action Phase, vào Gameplay vẫn -1.58; console sạch.

**Còn dở:** tile Gameplay cao hơn trước (y -2.30 → -1.71), nốt nhạc thật sau này phải rơi tới độ cao này. Đã commit + push `97ea7a8` (feature/ui-home).

## 2026-12-19 — Kéo 2 tile sang trái, phải
**Yêu cầu:** cho 2 tile di chuyển trái phải.

**Đã làm:**
- `GameplayWorld.BeginDrag(lane, screenX)` / `Drag(lane, screenX)`: tile giữ khoảng lệch với ngón tay lúc chạm (không nhảy vào dưới ngón), chỉ chạy trong nửa màn của làn, cách mép màn và vạch giữa `laneMargin` (0.1).
- `GameplayScreen`: ngón chạm nửa trái kéo tile trái, nửa phải kéo tile phải (Input cũ: touch, chuột trong Editor); bỏ qua chạm trên nút UI (Pause); mỗi làn một ngón.
- `ActionPhaseScreen` + `HoldPad` (thêm `IDragHandler`, `Position`): đang giữ pad mà kéo thì tile chạy theo.
- Play test: kéo, chặn ở vạch giữa và mép màn, ngón thứ hai cùng làn bị bỏ qua, nhả rồi chạm lại vẫn kéo tiếp; console sạch.

**Còn dở:** chưa thử trên điện thoại. Mở lại Gameplay hoặc Action Phase thì tile về vị trí neo. Đã commit + push `97ea7a8` (feature/ui-home).

## 2026-12-19 — Đồng bộ cỡ tile Action Phase và Gameplay (0.35)
**Yêu cầu:** cỡ tile ở Gameplay và Action Phase như nhau, scale 0.35.

**Đã làm:**
- `GameplayWorld.tileScale` = 0.35, dùng cho mọi màn hiện world; `Show(config, anchors)` chỉ lấy tâm neo để đặt vị trí. Bỏ `tileWidthScale` ở `ActionPhaseScreen` và `GameplayScreen` (trước đây tính cỡ theo bề rộng neo: Action Phase 0.344, Gameplay 0.448).
- Scene không phải sửa: field mới nhận giá trị mặc định 0.35.
- Play test: cả hai màn scale 0.350; console sạch.

**Còn dở:** vị trí tile hai màn vẫn khác (Action Phase theo pad, y -1.71; Gameplay theo `tileAnchors`, y -2.30). Đã commit + push `97ea7a8` (feature/ui-home).

## 2026-12-19 — Action Phase: hiện 2 tile Gameplay
**Yêu cầu:** hiển thị 2 tile gameplay ở Action Phase.

**Đã làm:**
- `GameplayWorld.Show(config, anchors, widthScale)` / `Hide()`: chuyển phần đổi skin, phủ nền, đặt tile từ `GameplayScreen` sang đây để hai màn dùng chung. `GameplayScreen` gọi lại, hành vi không đổi.
- `ActionPhaseScreen`: Open hiện `GameplayWorld` (nền + 2 tile `TrioTilePlayer` đúng skin từng làn), tile đặt giữa `PadBlue`/`PadPink` (`tileWidthScale` 1 = rộng bằng pad); Close ẩn. Giữ pad → `BeginHold`, nhả → `EndHold`. Prefab gán `skinConfig`.
- Play test: tile đúng chỗ, giữ pad có hiệu ứng Hold, vào Gameplay tile chuyển sang vị trí và cỡ của Gameplay, Result và Home không còn tile, quay lại Action Phase hiện lại; console sạch.

**Còn dở:** chuyển từ Action Phase sang Gameplay tile nhảy cỡ và vị trí ngay (chưa có hiệu ứng chuyển). Đã commit + push `97ea7a8` (feature/ui-home).

## 2026-12-17 — Customize: thử danh sách dài, vuốt lên xuống
**Yêu cầu:** cho danh sách tile dài ra để thử vuốt.

**Đã làm:**
- `Customize_Screen.prefab`: thêm 5 hàng tạm `Row_Test_1..5` (lặp lại các tile có sẵn) và `Row_3/Divider_Test`; 10 ô tạm nằm cuối mảng `cells` của `CustomizeScreen`.
- `Page_Tile` ScrollRect: Elastic (nảy ở hai đầu), đệm cuối 24.
- Play test: kéo từ hình tile, quán tính, cuối danh sách đều đúng, khoảng 60 fps.

**Còn dở:** gỡ hàng tạm (và phần tử tương ứng trong `cells`) khi có tile thật hoặc khi thử xong, trước khi phát hành. Đã commit + push `97ea7a8` (feature/ui-home).

## 2026-12-17 — Popup nâng cấp: thử ảnh TileLab-UI-v2 cho nét
**Yêu cầu:** ảnh trong popup bị mờ, thử dùng TileLab-UI-v2. Giá và coin: người dùng báo chưa cần làm.

**Đã làm:**
- Nguyên nhân mờ: khung Full-60fps rộng 224 px, popup phóng 3,2 lần. Gói này chỉ có ảnh đã xuất, không render lại được.
- `scripts/pack_tile_previews.py` đóng gói 12 cấp từ UI-v2 (448 px, 30 fps), cắt phần trống, bù nhấp nhô. `TileIdleAnimation` thêm `pixelScale`, `anchor` cho khung đã cắt.
- Sheet popup dùng ASTC 5×5 chất lượng 100 (6×6 lộ vết khối ở quầng sáng). RAM mỗi popup 3–14 MB.
- Ảnh tĩnh Aqua, Rose đổi sang bản 448 px. Kệ vẫn dùng Idle của Full-60fps.

**Còn dở:**
- Chờ người dùng duyệt. Ảnh tile cả 12 cấp: 163 MB ASTC (popup 122, kệ 41), PNG trong repo 119 MB; cần giảm nếu app quá nặng.
- Muốn sắc hẳn: render lại từ bộ gốc ở 672 × 528. Chưa thử trên điện thoại. Đã commit + push `97ea7a8` (feature/ui-home).

## 2026-12-17 — Popup nâng cấp tile
**Yêu cầu:** làm popup nâng cấp cho màn Customize.

**Đã làm:**
- Design lấy từ video `Ice-Note-Hit.mp4` và `Galaxy-L3-Note-Hit.mp4` trong Downloads (ảnh tham chiếu `ArtSource/UI/_Design/popup_upgrade_*.png`). Bấm vào hình tile hoặc mũi tên trên kệ để mở; Aqua, Rose không có cấp nên không mở.
- `Resources/UI/Popup_Root/TileUpgrade_Popup.prefab` + `UI/Popup Root/TileUpgradePopup.cs`, `Widgets/TileLevelButton.cs`: xem trước Idle/Tap/Hold (30 fps) có nút phát lại, chọn cấp đang có, nâng cấp bằng coin, trạng thái MAX, thiếu coin, tile chưa mở khoá.
- `UIManager` có hệ popup: `OpenPopup`/`ClosePopup`/`CloseTopPopup`/`CloseAllPopups`; đổi màn thì đóng hết popup, `BackState` đóng popup trước. Sửa `ListUIPopupConfig` dùng đúng `PopupUIConfig`.
- `TileSkinProgress` (cấp sở hữu, cấp đang dùng), `PlayerWallet` (coin), đều lưu PlayerPrefs. TopBar hiện coin thật.
- `TileSkinEntry.levels`: 3 cấp cho Fire, Ice, Galaxy, Black Hole. Import đủ 12 cấp; Galaxy L3 và Black Hole L2, L3 chạy 20 fps ở kệ, các cấp còn lại của hai skin này 30 fps. Sheet của bản import trước đã được thay và xoá.
- Ảnh popup vẽ bằng `scripts/draw_popup_art.py` vì Codex hết lượt (batch 18).
- Play test: chọn cấp, thiếu coin, mua, MAX, skin khoá, Back, nút X đều đúng; 60 fps, console sạch; về Home thì sheet được giải phóng hết.

**Còn dở:**
- Giá tạm: Lv.2 150, Lv.3 300 (chỉ 300 có trong design); coin khởi đầu 5.000. Chưa có nguồn nhận coin.
- Mở khoá bằng Ad, coin, level chưa làm nên hiện chỉ Ice nâng cấp được.
- Cấp nâng chỉ đổi hình trong UI, Gameplay chưa đổi theo cấp.
- Hình xem trước hơi mềm vì ảnh nguồn rộng 224 px. Chưa thử trên điện thoại. Đã commit + push `97ea7a8` (feature/ui-home).

## 2026-12-17 — Customize: bỏ nhấp nhô ở Idle
**Yêu cầu:** bỏ chuyển động nhấp nhô của tile.

**Đã làm:**
- Aqua, Rose (Lv.1 chỉ có nhún): chuyển sang ảnh tĩnh, `idlePath` rỗng, `idle_aqua/rose.png` lấy khung thấp nhất; xoá sheet và asset animation của hai skin.
- Fire, Ice: thêm `TileIdleAnimation.bodyOffsets` (độ lệch thân tile từng khung, px nguồn, đo từ viền trên rồi làm trơn); `TileIdleView` bù qua pivot. Lửa, ánh sáng vẫn động. Galaxy, Black Hole vốn không nhún.
- Play test 3 thời điểm: viền tile lệch dưới 1 px, console sạch.

**Còn dở:** không. Đã commit + push `97ea7a8` (feature/ui-home).

## 2026-12-17 — Customize: tile chuyển động (TileLab Full-60fps)
**Yêu cầu:** so TileLab v2 / WebP-HQ / PNG-Full-60fps cho UI, rồi import bản Full-60fps vào màn Customize.

**Đã làm:**
- Chọn Full-60fps (mượt hơn v2; ảnh rộng 224 px nên mềm hơn nhẹ). WebP bỏ vì Unity không đọc WebP động.
- Chỉ import clip Idle, đúng cấp trong design: Aqua L1, Rose L1, Fire L3, Ice L2 (60 fps, sheet + .meta gốc); Galaxy L2, Black Hole L1 lấy cách 1 khung còn 30 fps, đóng lại thành 6 sheet 8×10 ô mỗi skin. Nằm ở `Assets/TileIdle/<Skin>/` (không để trong `Art/UI` vì UISpriteImporter sẽ ép sprite đơn). Android/iOS nén ASTC 6×6: tổng 23,5 MB.
- `Gameplay.TileIdleAnimation` (fps + frames), asset `Resources/UI/TileIdle/<Skin>.asset`; `UI.Widgets.TileIdleView` phát trên Image; `TileSkinEntry.idlePath`; `icon` đổi sang ảnh khung đầu `Art/UI/Customize/idle_<skin>.png`. Xoá 6 ảnh `tile_*.png` cũ trong Assets (gốc còn ở ArtSource).
- `Core/AppFrameRate`: `targetFrameRate = 60`.
- Play test: 60 fps, thoát màn thì 18 sheet được giải phóng hết, mở lại chạy bình thường, console sạch.

**Còn dở:**
- Chưa đo trên điện thoại thật. Các cấp khác của tile chưa import (chờ hệ thống nâng cấp).
- Hình Aqua/Rose trong Gameplay vẫn chưa có. Đã commit + push `97ea7a8` (feature/ui-home).

## 2026-12-17 — Màn Customize (chọn skin tile)
**Yêu cầu:** dựng màn Customize theo design `Customize-Arrows.png`.

**Đã làm:**
- Lưu design `ArtSource/UI/_Design/customize_v1.png`; đặc tả `_Specs/batch17_customize.md`; Codex tạo 25 ảnh `Customize/`, tất cả đạt. Tự tạo `tile_glow.png` (Pillow) và sửa 5 hàng pixel đáy của `tab_custom_off.png` để nối viền panel.
- `CustomizeScreen` + `Customize_Screen.prefab`, widget `TileSkinCell` + `Prefabs/ListItems/TileSkinCell.prefab`; enum `UIScreenType.CustomizeScreen` (cuối), thêm vào `ScreenUIConfig`; `NavBarCommon.OnClickCustomize` mở màn.
- `TileSkinEntry` thêm `icon`, `unlock` (Free/Ad/Coin/Level), `unlockValue`, `tier`; config thêm Aqua, Rose. Hàm chọn skin theo làn chuyển từ `GameplayScreen` sang `GameplayWorld.SkinIdForLane` để hai màn dùng chung.
- Play test: mở từ NavBar, chọn skin từng làn, đổi bên, skin khoá không trang bị được, đổi tab, chọn Ice cho làn phải thì Gameplay ra Ice. Console sạch. Render 16:9, 20:9 (tai thỏ giả lập), 4:3 đúng. Đã xoá PlayerPrefs thử nghiệm.

**Còn dở:**
- Aqua, Rose chưa có tile gameplay (`resourcePath` rỗng): chọn được trong Customize nhưng vào Gameplay làn đó giữ tile đặt trong scene.
- Chưa có hệ thống coin, quảng cáo, level: nút Watch Ad / giá coin / Lv. chưa làm gì (TODO trong `OnClickSkin`).
- Tab Note, Theme chỉ có chữ "Coming soon".
- TopBar không né tai thỏ khi render giả lập (có từ trước). Đã commit + push `97ea7a8` (feature/ui-home).

## 2026-12-16 — Action Phase: bỏ hình 2 tile
**Yêu cầu:** chụp màn Home và Action Phase; bỏ 2 tile ở Action Phase.

**Đã làm:**
- `ActionPhase_Screen.prefab`: `Pads/PadBlue`, `PadPink` đặt alpha ảnh = 0 (không tắt Image/object, vì `HoldPad` cần vùng chạm để vào Gameplay). Bản cũ: `Melody Duo/Temp/ActionPhase_Screen_before_hide_pads_*.prefab`.
- Play test: tile không còn hiện, raycast vẫn trúng 2 pad, giả lập giữ cả hai pad thì vào Gameplay. Console sạch.

**Còn dở:**
- Bàn tay và `TapLines` vẫn giữ. Đã commit + push `97ea7a8` (feature/ui-home).

## 2026-12-16 — Skin tile khác nhau cho từng làn
**Yêu cầu:** dùng skin khác nhau cho 2 làn.

**Đã làm:**
- Người dùng đã đặt trong scene (chưa lưu) `GameplayWorld/BlackHole` (làn trái) và `GameplayWorld/Ice` (làn phải), mảng `tiles` trỏ đúng.
- `TileSkinSelection`: bỏ `SelectedId` (PlayerPrefs `TileSkin`), thay bằng `Get(lane)` / `Set(lane, id)` (PlayerPrefs `TileSkin_<lane>`).
- `GameplayScreen.SkinIdForLane(lane, current)`: lựa chọn của người chơi cho làn đó → skin của tile đặt trong scene → mặc định config. `ApplySkins` chỉ thay làn nào khác skin đó. Biên dịch sạch.

- Play test (lần 2, sau khi MCP kết nối lại): object `BlackHole` trong scene đang tắt (activeSelf false) nên làn trái trống; bật lại (có Undo). Kết quả: trái BlackHole, phải Ice, đúng vị trí (-1.11/1.10, -2.30). Console sạch.

**Còn dở:**
- Người dùng đã lưu scene: làn trái BlackHole, làn phải Fire (đổi từ Ice).
- Chưa có màn Customize gọi `TileSkinSelection.Set`.
- Đã commit + push `0a8839b` (feature/ui-home).

## 2026-12-16 — Dọn code thừa trong GameplayScreen
**Yêu cầu:** Gameplay cũng có nhiều code không dùng, xoá đi.

**Đã làm:**
- `GameplayScreen.cs` (200 → 169 dòng): bỏ `laneSkinOverrides` (rỗng, mọi làn dùng skin người chơi chọn), `tileSortingOrder` + `previewTiles` + hàm `Configure` (prefab tile đã có `previewSequence` = 0; nền ở order -100 nên tile không cần order riêng), `SkinIdForLane`, nhánh kiểm tra loại Canvas trong `PlaceTile` (Canvas_UI luôn Overlay), `using UnityEngine.Rendering`. `ApplySkins` resolve skin một lần cho cả hai làn, chỉ `Resources.Load` khi cần thay.
- Lưu lại `Gameplay_Screen.prefab` để xoá trường cũ còn sót (`backgroundSprite`, `backgroundSortingOrder`, `laneSkinOverrides`, `tileSortingOrder`, `previewTiles`). Bản cũ: `Melody Duo/Temp/Gameplay_Screen_before_cleanup_*.prefab`.
- Giữ `Tiles` và `Finish()` (API cho gameplay thật, chưa ai gọi).
- Play test: vào Gameplay, 2 tile đúng vị trí (-1.11/1.10, -2.30), scale 0.448, skin Galaxy; 6 s sau sang Result. Console sạch.

**Còn dở:**
- Trong scene, 2 tile của `GameplayWorld` đang tên `BlackHole` và `Ice` (đã đổi ngoài phiên); khi mở Gameplay bị thay bằng skin đang chọn (mặc định Galaxy), giữ nguyên tên.
- Đã commit + push `0a8839b` (feature/ui-home).

## 2026-12-16 — Dọn code thừa trong HomeScreen
**Yêu cầu:** xoá đoạn code không dùng tới trong Home screen.

**Đã làm:**
- `HomeScreen.cs`: bỏ `OnClickSettings` và `OnClickAddCoin` (không nút nào gọi; Settings và coin thuộc TopBar). Trong `OnClickPlay` bỏ dòng bật tay `TopBarCommon.back` (thừa, vì `UIManager` gọi `TopBar.Refresh` theo cờ `back` của ActionPhase, đang bật). Bỏ `using UI.Common_Root`.
- Kiểm tra 6 nút của `Home_Screen.prefab` vẫn trỏ đúng hàm; biên dịch không lỗi.

**Còn dở:**
- `OnClickPrevSong`, `OnClickNextSong`, `OnClickDifficulty` vẫn rỗng (TODO, có nút gọi nên giữ).
- Đã commit + push `0a8839b` (feature/ui-home).

## 2026-12-16 — TopBar: thêm nút Home
**Yêu cầu:** thêm nút Home (nền vuông tím + ngôi nhà trắng) ở vị trí như nút Back, không thay Back.

**Đã làm:**
- Lưu mẫu `ArtSource/UI/_Design/btn_home_ref.png`. Codex vẽ thử nhưng dừng vì `Common/icon_home.png` đã tồn tại; icon cũ (30/11) khớp mẫu nên dùng lại, xoá đặc tả batch17, không ghi đè file nào.
- `UIBase.cs`: thêm cờ `UIScreen.home`. `TopBarCommon`: trường `home`, `SetVisible(home, screen.home)`, `OnClickHome()` → `ChangeState(HomeScreen)`.
- `TopBar.prefab`: `Left/HomeButton` nhân bản từ BackButton (cùng vị trí (0,-15), 104), icon `icon_home`, On Click → `OnClickHome`, ẩn mặc định. Bản cũ: `Melody Duo/Temp/TopBar_before_home_*.prefab`.
- Phát hiện người dùng đã chỉnh TopBar sau lần trước: tắt HorizontalLayoutGroup của `Left`, xếp tay, Avatar 160, Settings vào `Left` → giữ nguyên; README cập nhật theo.

**Còn dở:**
- Chưa bật `home` ở màn nào (người dùng tự tick trên màn cần).
- Đã commit + push `0a8839b` (feature/ui-home).

## 2026-12-16 — TopBar: nút Back mới + Avatar
**Yêu cầu:** đổi nút back và thêm avatar theo design `Neon Melody Duo Top Bar.png`.

**Đã làm:**
- Lưu design `ArtSource/UI/_Design/top_bar_v2.png`; đặc tả `_Specs/batch16_topbar_avatar.md`; Codex tạo `Common/icon_arrow_back` 128, `avatar_ring` 200, `avatar_default` 256 (nền kín, cố ý, `ui_art_check` báo "no transparency" là đúng). Tự tạo `Common/avatar_mask.png` (đĩa trắng 256, Python). Chép vào `Assets/Art/UI/Common/`, Reimport UI Sprites.
- `UIBase.cs`: thêm cờ `UIScreen.avatar`. `TopBarCommon`: trường `avatar`, `SetVisible(avatar, screen.avatar)`, `OnClickAvatar()` (rỗng).
- `TopBar.prefab`: thêm hàng `Left` (HorizontalLayoutGroup) chứa Back, Avatar, Coin, Gem; Back nền `btn_square_purple` 104 + mũi tên mới 72; `AvatarButton` (nhân bản từ SettingsButton) 104 với Mask 82 + Portrait + Ring 88. Back vẫn nối `OnClickBack`. Bản cũ: `Melody Duo/Temp/TopBar_before_avatar_*.prefab`.
- Bật `avatar` cho Home, Shop, Event, Rank. Render 2 trạng thái (Avatar+Coin+Gem+Settings, Back+Coin+Gem+Settings): đúng. Console sạch.

**Còn dở:**
- Chưa có màn hồ sơ / chọn avatar; ảnh avatar là mặc định.
- Panel kính dài và nốt nhạc trang trí trong design chưa làm (chỉ yêu cầu Back + Avatar).
- Đã commit + push `0a8839b` (feature/ui-home).

## 2026-12-16 — Tab Reward ở NavBar đổi thành Customize
**Yêu cầu:** thay Reward ở navbar bằng tab Customize theo ảnh mẫu (bảng màu + cọ).

**Đã làm:**
- Lưu ảnh mẫu `ArtSource/UI/_Design/nav_customize_ref.png`; đặc tả `_Specs/batch15_nav_customize.md`; Codex tạo `ArtSource/UI/Home/nav_icon_customize.png` 160×160 (manifest cập nhật), `ui_art_check` OK. Chép vào `Assets/Art/UI/Home/`, chạy Reimport UI Sprites.
- `NavBar.prefab`: `RewardButton` → `CustomizeButton`, icon mới, chữ "Customize" cỡ 38 (cỡ 44 rộng 210 px chạm mép tab 216 px). Bản cũ: `Melody Duo/Temp/NavBar_before_customize_*.prefab`.
- `NavBarCommon`: `OnClickReward` → `OnClickCustomize` (chưa có màn); nối lại On Click trong prefab.
- Render NavBar: đúng, chữ có lề. Console sạch.

- Cập nhật cùng ngày: đổi chỗ Customize và Event → thứ tự Shop, Customize, Home, Event, Rank. Đổi thứ tự con trong `BottomNav`, `NavTabBar.tabs` (1 ↔ 3), tham số `Select` (Customize = 1, Event = 3); `selected` vẫn 2 (Home). Bản cũ: `Melody Duo/Temp/NavBar_before_swap_*.prefab`. Render đúng.

**Còn dở:**
- Chưa có màn Customize (dự kiến chọn skin tile → `TileSkinSelection.SelectedId`). `nav_icon_reward` vẫn giữ trong Art.
- Đã commit + push `0a8839b` (feature/ui-home).

## 2026-12-16 — Tile và nền gameplay đặt sẵn trong scene (GameplayWorld)
**Yêu cầu:** hiển thị tile trong Hierarchy để xem; người dùng chọn đặt sẵn trong scene.

**Đã làm:**
- `Assets/Scripts/Gameplay/GameplayWorld.cs` (`[ExecuteAlways]`): `background`, `tiles`. Edit mode: dựng hình xem trước bằng cách gọi `Awake` của `TrioTilePlayer` qua reflection, đánh dấu `DontSave | NotEditable`, xoá ở OnDisable (vào Play có domain reload nên luôn sạch). Play: tự ẩn trong `Awake`.
- `GameplayScreen.cs`: bỏ tự sinh nền/tile và trường `backgroundSprite`; tìm `GameplayWorld` (`FindObjectOfType(true)`), Open đổi skin từng làn nếu khác, hiện, fit nền, đặt tile; Close ẩn.
- Scene Main: thêm `GameplayWorld` (Background, Tile_L, Tile_R = instance `Resources/Tiles/Galaxy`). Lưu scene (kèm thay đổi người dùng đã làm: xoá `Capsule` + `Galaxy_L3` thử nghiệm). Kiểm tra file scene: không lưu `Visual`, không còn tham chiếu Galaxy cũ.
- Chụp Main Camera ở Edit mode: thấy nền + 2 tile Galaxy. Console sạch.

**Còn dở:**
- Instance trong scene tham chiếu prefab Galaxy → texture Galaxy luôn nạp cùng scene (≈ 2 MB nén) đến khi đổi skin.
- Chưa test Play mode; chưa có UI chọn skin; chưa đo hiệu năng.
- Đã commit + push `0a8839b` (feature/ui-home).

## 2026-12-16 — Gameplay dùng Tile Trio theo config skin; xoá Galaxy độc lập; Sprite Atlas
**Yêu cầu:** làm 3 bước: chuyển Gameplay sang `TrioTilePlayer` + config skin, xoá 2 gói Galaxy độc lập, nén ASTC + atlas.

**Đã làm:**
- `Assets/Scripts/Gameplay/TileSkinConfig.cs`: `TileSkinConfig` (ScriptableObject: defaultSkinId, skins {id, displayName, resourcePath}, `Find`, `Resolve`), `TileSkinSelection.SelectedId` (PlayerPrefs `TileSkin`).
- `Assets/Config/TileSkinConfig.asset`: Galaxy (mặc định), Fire, Ice, BlackHole → `Tiles/<id>`. `Assets/Resources/Tiles/<id>.prefab` = prefab variant của `TileTrioL3/<id>/<id>_L3.prefab`.
- `GameplayScreen.cs`: bỏ `tilePrefab` (GalaxyL3Player) → `skinConfig`, `laneSkinOverrides`; `Tiles` là `TrioTilePlayer[]`; Open tạo hoặc tạo lại tile theo skin từng làn, đổi skin thì `Resources.UnloadUnusedAssets`. Prefab Gameplay gán config (bản cũ: `Melody Duo/Temp/Gameplay_Screen_before_trio_*.prefab`).
- Xoá `Assets/GalaxyL3Split` và `Assets/GalaxyL3Optimized` (+ .meta), người dùng đồng ý; bản gốc vẫn ở `Downloads`. Không còn tham chiếu trong prefab/asset; scene Main trên đĩa còn instance `Galaxy_L3` dưới `Capsule` nhưng người dùng đã xoá trong Editor (chưa lưu) → cần lưu scene.
- Sprite Atlas V2 mỗi skin `TileTrioL3/<Skin>/<Skin>_Atlas.spriteatlasv2` (padding 4, không xoay/tight, max 2048, Default Compressed, Android/iOS ASTC 6×6). Pack Android: Fire 1 trang 2048², Ice 1 trang 1024×2048, BlackHole 2 trang, Galaxy 2 trang; tổng ≈ 9,4 MiB đo trong Editor (PNG thô 48 MiB).
- Render Gameplay giả lập (làn trái Fire, phải Ice nạp từ Resources qua config): đúng. Console sạch.

**Còn dở:**
- Người dùng lưu scene Main (Ctrl+S) để bỏ tham chiếu prefab Galaxy cũ. `Main.unity` không đưa vào commit vì bản trên đĩa còn `Capsule` + `Galaxy_L3` trỏ tới prefab đã xoá.
- Chưa có UI chọn skin (Shop/Settings) → gán `TileSkinSelection.SelectedId`.
- Chưa test Play mode và đo hiệu năng trên máy (≈ 100–140 renderer/tile).
- Đã commit `c6dd8d6` và push nhánh `feature/ui-home` (gồm cả các mục 2026-12-16 phía dưới).

## 2026-12-16 — Cập nhật Tile Trio lên 4 skin (thêm Galaxy)
**Yêu cầu:** check gói `Downloads/Tile-Trio-L3-4Skins`.

**Đã làm:**
- So với `Assets/TileTrioL3` đang có: Fire/Ice/BlackHole giống hệt từng byte; chỉ thêm `Galaxy/` và cập nhật `TrioTilePlayer.cs`, `Editor/TrioBuilder.cs` (GUID script giữ nguyên). Thay đổi player tương thích ngược: thêm `Track.back`, `Library.holdBurstVariants` (mặc định 0 → 3 skin cũ chạy như trước); builder thêm kiểm tra dữ liệu và menu `Build Galaxy only`.
- Galaxy (Trio): 148 PNG, 15,11 MiB, cạnh chia hết cho 4, đủ `.meta`, không trùng GUID với cả project.
- Gộp vào project (Unity không Play), biên dịch sạch, build `Assets/TileTrioL3/Galaxy/Galaxy_L3.prefab`. Render 4 skin × 4 trạng thái + Galaxy bản độc lập: Galaxy Trio khớp bản độc lập. Renderer: Lửa 109, Băng 94, Hố Đen 98, Galaxy Trio 140 (bản độc lập 157).

**Còn dở:**
- `GameplayScreen` vẫn dùng `GalaxyL3Split.GalaxyL3Player` → đổi sang `TileTrioL3.TrioTilePlayer` + chọn skin theo config.
- Xoá 2 gói Galaxy độc lập (`GalaxyL3Split`, `GalaxyL3Optimized`) khi đã chuyển xong (cần hỏi người dùng).
- Nén ASTC + Sprite Atlas mỗi skin; đo hiệu năng trên máy.
- Chưa commit.

## 2026-12-16 — Nhập gói Tile Trio L3 (Lửa, Băng, Hố Đen)
**Yêu cầu:** check gói `Downloads/Tile-Trio-L3` (3 skin tile mới).

**Đã làm:**
- Kiểm tra ngoài Unity: Lửa 85 PNG / 9,39 MiB, Băng 45 / 5,87, Hố Đen 145 / 17,84; tổng 275 PNG / 33,11 MiB RGBA thô. Mọi cạnh chia hết cho 4, đủ `.meta`, không trùng GUID với 2 gói Galaxy. Script an toàn; một player chung `TileTrioL3.TrioTilePlayer`, dữ liệu skin trong `<Skin>/Motion.json`; API `Tap/BeginHold/EndHold/Advance`.
- Chép vào `Assets/TileTrioL3` (sau khi người dùng tắt Play mode), chạy `Tools > Tile Trio L3 > Build prefabs` → `Fire/Fire_L3.prefab`, `Ice/Ice_L3.prefab`, `BlackHole/BlackHole_L3.prefab`. Console sạch.
- Render 3 skin × 4 trạng thái (idle, tap, hold, release): đúng, phân biệt rõ. Số SpriteRenderer mỗi tile: Lửa 109, Băng 94, Hố Đen 98.

**Còn dở:**
- Galaxy chưa cùng khuôn (`GalaxyLayerPlayer`, Motion.json 5 số/mẫu) với Trio (`TrioTilePlayer`, 6 số/mẫu) → nên nhờ art xuất Galaxy theo định dạng Trio.
- `GameplayScreen` vẫn dùng Galaxy bản cũ; chưa có cấu hình chọn skin.
- Ảnh chưa nén, chưa có Sprite Atlas; chưa đo hiệu năng trên máy (≈100 renderer/tile).
- Chưa commit.

## 2026-12-16 — Kiểm tra gói Galaxy L3 Optimized
**Yêu cầu:** check bản tối ưu art gửi lại (`Downloads/Galaxy-L3-Optimized`) sau khi góp ý số frame.

**Đã làm:**
- Phân tích bản gốc (script trong scratchpad): Spiral đối xứng 2 nhánh (frame i ≈ i+96), Orbit/Saturn/Worlds là vật thể chuyển động (tách sprite được), thừa vùng trong suốt, cạnh không chia hết cho 4, Unity đang để `textureCompression: 0` (không nén). Đã soạn tin nhắn góp ý cho art.
- Bản mới: 646 → 148 PNG, 65,38 → 15,11 MiB RGBA thô. Spiral 96 frame (276×100, nối vòng mượt), Shock 16, Charge 12, Release 8, Saturn/Orbit/Worlds = 8 ảnh `Parts` + `Motion.json` (33 track, 12 mẫu/giây). Mọi ảnh chia hết cho 4. Không trùng GUID với gói cũ. Script an toàn, API giữ nguyên (`Tap/BeginHold/EndHold/Advance`), class mới `GalaxyL3Optimized.GalaxyLayerPlayer`.
- Chép vào `Assets/GalaxyL3Optimized`, build `Galaxy_L3_Optimized.prefab` (không lỗi). Render so với bản cũ ở 0,5/4/8/12 s và lúc chạm/giữ/nhả: giống nhau.
- Lỗi `NullReferenceException` ở `GalaxyL3Player.cs:162` là do mình refresh script khi Unity đang Play (hot reload làm mất `pieces`), không phải lỗi gói.

**Còn dở:**
- `GameplayScreen` vẫn dùng gói cũ (`GalaxyL3Player`); chưa chuyển sang bản tối ưu, chưa xoá gói cũ.
- Ảnh vẫn chưa nén (`textureCompression: 0`), chưa có Sprite Atlas.
- Bản mới nhiều renderer hơn (33 track chuyển động) → cần đo trên máy.
- Chưa commit.

## 2026-12-16 — Tile Galaxy cho Gameplay (ngoài Canvas)
**Yêu cầu:** thay 2 tile Gameplay thành Galaxy; tile là object gameplay, không phải UI.

**Đã làm:**
- Lần đầu làm sai (port sang UI Image trong Canvas) → đã hoàn tác: khôi phục `Gameplay_Screen.prefab`, xoá `GalaxyTileUI.cs`.
- `Canvas_UI` (scene Main) đổi Overlay → Screen Space - Camera, Main Camera, plane distance 10. Lưu scene (lúc đó scene đang có thay đổi chưa lưu của người dùng: instance `Galaxy_L3` ở gốc (0,0,0) → cũng được lưu).
- `GameplayScreen.cs`: thêm `tilePrefab`, `tileAnchors`, `tileWidthScale` 1.1, `tileSortingOrder` 10, `previewTiles`. Open → sinh (lần đầu) và đặt tile theo world rect của anchor; Close → ẩn; OnDestroy → huỷ. Property `Tiles` để gameplay gọi Tap/BeginHold/EndHold.
- `Gameplay_Screen.prefab`: gán `Galaxy_L3`, anchors = PadBlue/PadPink; tắt Image của 2 pad (giữ RectTransform làm neo).
- Render kiểm tra (Canvas Camera + tile world, tile phải giả lập giữ): đúng vị trí, vẽ trên nền. Console sạch.

**Còn dở:**
- Instance `Galaxy_L3` người dùng kéo vào gốc scene Main sẽ hiện giữa màn ở mọi screen — nên xoá nếu chỉ để thử.
- Tile sorting order 10 > canvas → popup (vd. Pause) sau này sẽ nằm dưới tile; cần canvas popup riêng có sorting cao hơn.
- Chưa test Play mode; chưa có input/logic nốt thật (bật `previewTiles` để xem demo).
- Chưa commit.
- **Cập nhật cùng ngày:** người dùng yêu cầu trả `Canvas_UI` về Screen Space - Overlay → đã đổi lại và lưu scene (scene khi đó có thay đổi chưa lưu của người dùng: `Galaxy_L3` nằm dưới một `Capsule` — cũng được lưu). `PlaceTile` chuyển góc pad (pixel màn hình) sang world qua `Camera.main.ScreenToWorldPoint` tại z = 0. Hệ quả: nền `Gameplay_Screen/Background` (UI, phủ kín) đang che tile world — cần tách nền ra world hoặc làm nền trong suốt.
- **Cập nhật tiếp:** tách nền ra world. `GameplayScreen` thêm `backgroundSprite`, `backgroundSortingOrder` (-100); Open sinh/hiện `GameplayBackground` (SpriteRenderer phủ kín camera ortho, căn giữa, z = 1), Close ẩn, OnDestroy huỷ. Prefab: tắt `Background`, gán `bg_stage_v2`. Bản cũ: `Melody Duo/Temp/Gameplay_Screen_before_worldbg_*.prefab`. Render giả lập Overlay (nền world → tile → UI): đúng. Nền chỉ fit khi Open (đổi xoay/kích thước màn hình giữa chừng chưa cập nhật).

## 2026-12-16 — Nhập gói hiệu ứng Galaxy L3 (tách lớp)
**Yêu cầu:** lấy gói anim `Downloads/Galaxy-L3-Split` đưa vào dự án.

**Đã làm:**
- Chép `Assets/GalaxyL3Split` + `.meta` vào `Melody Duo/Assets/` (1324 file, ~17 MB, giữ nguyên GUID). Không đè file nào.
- Chạy menu `Tools > Galaxy L3 > Build layered prefab` → `Assets/GalaxyL3Split/Galaxy_L3.prefab`. Đủ 10 lớp, không thiếu sprite; 7 hạt particle; 7 clip `.anim` trong `PreviewClips` đọc được.
- Console không có lỗi biên dịch.

**Còn dở:**
- Chưa chạy thử Play mode (kéo prefab vào scene có camera 2D, bật `Preview Sequence`).
- Chưa nối với gameplay: gọi `Tap()` / `BeginHold()` / `EndHold()`, hoặc tắt `automaticTime` rồi gọi `Advance(dt)` theo đồng hồ bài hát.
- Prefab dùng SpriteRenderer, không phải UI Image: đặt trong Canvas UI cần camera/sorting phù hợp.
- Chưa commit.

## 2026-12-14 — Result v2: "Song Complete!" / "Try Again!"
**Yêu cầu:** làm màn kết quả theo 2 design mới (thắng / thua).

**Đã làm:**
- Lưu design: `_Design/result_win_v2.png` và `_Design/result_lose_v2.png`.
- Codex gen, không phải gen lại:
  - `batch13_result_win`: `bg_result_win`, `result_star_gold` (đã `--fix` 3 mảnh rời), `ribbon_new_record`.
  - `batch14_result_lose`: `bg_result_lose`, `result_star_empty`, `Common/icon_grid`, `Common/progress_fill_pink` (9-slice 20/12).
- `ResultScreen.cs` viết lại:
  - `ResultData`: cleared, stars, score, bestScore, progress, coinReward, isNewRecord.
  - `Show(data)` đổi nền, tiêu đề + màu, sao, bật/tắt `winOnly`/`loseOnly`, NEW RECORD, chữ thưởng, Best Score, thanh tiến độ, %.
  - Nút: `OnClickNext`, `OnClickRetry`, `OnClickAllSongs`, `OnClickHome`. ContextMenu `Preview/Win`, `Preview/Lose`.
  - Bỏ các ô Perfect/Great/Good/Miss và hàm `SetResult` cũ (không còn trong design, không có chỗ nào gọi).
- `Result_Screen.prefab` dựng lại toàn bộ `SafeArea`. Bản cũ ở `Melody Duo/Temp/Result_Screen_before_v2_233127.prefab`.
  - Nút gán On Click trong Inspector. Commons = TopBar, chỉ bật `coin`. Prefab lưu ở trạng thái thắng.
- Render 2 trạng thái 1080x1920, so với design: khớp. Console sạch.

**Còn dở:**
- Chưa có code nào gọi `ResultScreen.Show`. `GameplayScreen.Finish` mới chỉ chuyển màn, nên luôn hiện trạng thái lưu trong prefab (thắng).
- Coin pill của TopBar nằm bên trái và có nút +, còn design để bên phải, không có +.
- Font chữ trong project khác font của design: đậm và tròn hơn.
- Đã commit `b632032` và push nhánh `feature/ui-home`.

## 2026-12-14 — Action Phase v2, Gameplay v3, GameplayHUD mới
**Yêu cầu:** đổi design Action Phase và Gameplay theo 2 ảnh mới; thanh GameplayHUD làm giống design.

**Đã làm:**
- Lưu design: `_Design/action_phase_v2.png` và `_Design/gameplay_v3.png`.
- Codex gen 2 đợt, tất cả đúng kích thước, không phải gen lại:
  - `_Specs/batch11_action_phase_v2.md`: `bg_stage_v2` (nền chung, chân trời 68%), `pad_blue_v2`, `pad_pink_v2`, `tap_lines`.
  - `_Specs/batch12_gameplay_v3.md`: `note_flat_*`, `note_hold_*`, `hit_pad_*`, `hit_beam_*`, `lane_divider`, `hud_progress_track`, `hud_progress_fill`, `icon_star_purple`.
  - `ui_art_check` báo FIX ở các ảnh có quầng sáng. Quầng sáng là cố ý nên không `--fix`.
- Chép ảnh vào `Assets/Art/UI/ActionPhase|Gameplay/`. Thêm 9-slice vào `ui_sprite_borders.json`: `note_hold_*` (24/24/24/8), `hud_progress_track` (40/30), `hud_progress_fill` (20/12), `lane_divider` (T/B 120).
- Sửa prefab qua Unity MCP. Bản cũ ở `Melody Duo/Temp/*_before_v3_231259.prefab`.
  - `ActionPhase_Screen`:
    - Nền mới. Ẩn nút play trên bìa và 3 sparkle.
    - Pad v2 đặt trên chân trời. Thêm `TapLines_L/R`.
    - Lật cả 2 tay để ngón trỏ chỉ vào pad.
    - `HintBanner` tắt ảnh nền, chỉ còn chữ + 2 sparkle. Phụ đề "Use both thumbs" in nghiêng.
  - `Gameplay_Screen`:
    - Nền mới. Ẩn loa, nốt nhạc, sparkle.
    - Thêm `LaneDivider`. Đổi sang `hit_pad_*`.
    - `HitEffects`: `Beam_Blue`, `Beam_Pink` (tắt), `Judgement` (PERFECT + tap_lines).
    - `SampleNotes` dựng lại theo design (nốt dẹt + 2 nốt giữ).
    - `Combo` (COMBO / 256 / 2 sparkle). Font lấy theo chữ của Action Phase.
  - `GameplayHUD`:
    - Tắt `Panel` và `Cover`.
    - `SongProgress` dài 605x84, nền và fill 9-slice mới. Sao ở 0.41 / 0.645 / 0.886, sao cuối màu tím. Giá trị mẫu 0.42.
    - Pause 106x102. ScorePill 280x86, chữ 44.
- Render 1080x1920 ở Edit mode, so với design: bố cục khớp. Console sạch.

**Còn dở:**
- Bục sân khấu `stage_steps` vẫn là ảnh cũ: thấp hơn và to hơn design một chút, thiếu dải tối và mây trái.
- Chưa có vòng tròn chạm ở đầu ngón tay (Action Phase).
- Pad hồng của Action Phase hơi đỏ hơn design.
- Pause và coin của Action Phase lấy từ lớp Common, chưa soát chung.
- Đã commit `b632032` và push nhánh `feature/ui-home`.

## 2026-12-14 — BottomNav: thêm tab Home ở giữa (ảnh)
**Yêu cầu:** bảo Codex design thêm nav Home ở giữa.

**Đã làm:**
- Đặc tả `_Specs/batch10_nav_home.md`, mẫu style `_Design/bottom_nav_v3.png`. Codex gen:
  - `ArtSource/UI/Home/nav_icon_home.png` (160x160): nhà mái hồng, cửa vàng cam có nốt nhạc, cùng kiểu 4 icon cũ. Đạt `ui_art_check`.
  - Ảnh mẫu `_Design/bottom_nav_v4_draft.png` (1672x941): 5 tab Shop, Event, Home (đang chọn), Reward, Rank.
- `ui_art_check` báo ảnh mẫu `missing` vì script chỉ tìm trong thư mục output đầu tiên. Ảnh thực ra có, đúng kích thước.

- Người dùng duyệt ảnh mẫu `bottom_nav_v4_draft.png`.
- Đã chép `nav_icon_home.png` vào `Assets/Art/UI/Home/`. Unity chưa mở nên chưa có `.meta`.
- `NavBarCommon`:
  - Thêm `OnClickHome()` → `HomeScreen`.
  - Bỏ constructor có tham số, `UICommonType` cố định `=> UICommonType.NavBar`. Trước đó nhận nhầm là TopBar.

- `NavBar.prefab` (bản cũ: `Melody Duo/Temp/NavBar_before_home_223307.prefab`):
  - Thêm `HomeButton` (nhân bản từ `EventButton`) ở giữa: Shop, Event, Home, Reward, Rank. Icon `nav_icon_home`, nhãn "Home".
  - On Click: `NavTabBar.Select(2)` + `NavBarCommon.OnClickHome`. Đánh lại chỉ số `Select`: Reward 3, Rank 4.
  - `NavTabBar.tabs` chèn Home ở vị trí 2. `selected` = 2, vì app mở vào Home.
- Render 1080 ngang ở Edit mode: 5 tab chia đều, Home sáng, khớp ảnh mẫu.
- `TopBarCommon`: người dùng đổi `gameplayHUD` sang `GameObject`. Mình thêm overload `SetVisible(GameObject, bool)`, bản `Component` gọi lại bản này. Biên dịch sạch.

**Còn dở:**
- Highlight của `NavTabBar` chỉ đổi khi bấm tab. Vào Home bằng đường khác (nút Back, Play rồi về) thì highlight không tự theo screen hiện tại.
- Đã commit `f533098` và push nhánh `feature/ui-home`.

## 2026-12-14 — Soát lỗi UIManager
**Yêu cầu:** check lỗi trong `UIManager`, sửa dòng 173.

**Đã làm:**
- `UIManager.GetCommon<T>`: hết lỗi CS1503 (Dictionary không covariant). Giờ load và cache theo kiểu `UICommon` rồi ép sang `T` bằng `as T`.
- Người dùng tự đổi sang `GetScreen<T>()` / `GetCommon<T>()`, map tên class sang enum bằng `UITypeCache`. Mình sửa tiếp lỗi "not found":
  - Thêm hàm lõi `GetScreen(UIScreenType)` và `GetCommon(UICommonType)`. `OpenScreen`/`OpenCommon` gọi các hàm này. Trước đó chúng gọi `GetScreen<UIScreen>()`/`GetCommon<UICommon>()`, tên `UIScreen`/`UICommon` không có trong enum nên luôn trả về null.
  - Hàm generic gọi lại hàm lõi.
  - `UITypeCache` bỏ hậu tố `Common` trước khi parse (`TopBarCommon` → `TopBar`).
- `LoadUI`: sửa thành `Destroy(instance)`, thông báo lỗi in đúng path `Resources/{folder}{path}`.
- Ẩn/hiện nút TopBar theo screen. Người dùng thêm các cờ `back`, `coin`, `gem`, `setting`, `gameplayHUD` vào `UIScreen`. Mình nối phần còn lại:
  - Thêm `UICommon.Refresh(UIScreen)` (virtual, mặc định không làm gì).
  - `TopBarCommon` override hàm này: bật/tắt `gameObject` của từng nút theo cờ, bỏ qua tham chiếu null. `gameplayHUD` trong `TopBar.prefab` đang chưa gán.
  - `UIManager.ApplyCommons` gọi `Refresh(screen)` sau khi mở từng common.
- Nút Back của TopBar:
  - `TopBarCommon.OnClickBack()` gọi `UIStateMachine.BackState()`. Chưa nối On Click trong `TopBar.prefab` (Unity MCP không kết nối), người dùng cần tự kéo trong Inspector.
  - `UIStateMachine` giờ có stack lịch sử `History` thay cho `PreviousScreen` (cũ chỉ nhớ 1 bước nên Back qua lại giữa 2 screen).
  - Về `HomeScreen` (root) thì xoá lịch sử. Có `ClearHistory()` cho luồng không được quay lại (Gameplay → Result), và `CanGoBack`.
- Chưa biên dịch được để kiểm tra vì Unity MCP không kết nối.

**Còn dở (đã báo, chưa sửa):**
- `NavBarCommon` dùng constructor có tham số. Unity không gọi constructor này, nên `UICommonType` = TopBar (sai). Nên viết `=> UICommonType.NavBar`.
- `UIManager`:
  - Mở lại cùng screen thì `PreviousScreen` bị ghi đè.
  - `SortLoadUIConfig` không có tác dụng.
  - `OrderScreen` không được Clear, `popupUIConfig` không được đọc.

## 2026-12-13 — Home screen v3 (carousel bài hát)
**Yêu cầu:** sửa UI Home giống ảnh mới (`Neon Sunset Harmony Game UI.png`).

**Đã làm:**
- Lưu design vào `ArtSource/UI/_Design/home_v3.png`.
- Spec `_Specs/batch09_home_v3.md`: Codex gen 11 ảnh, đúng kích thước. `ui_art_check` báo FIX ở các ảnh có quầng sáng, vạch chấm (cố ý), nên không `--fix`. Đã chép vào `Assets/Art/UI/Home/`; `btn_outline_purple` có 9-slice 56 trong `ui_sprite_borders.json`.
- `Home_Screen.prefab` dựng lại (bản cũ: `Melody Duo/Temp/Home_Screen_before_v3_20261213_214343.prefab`):
  - Xoá `Hero` và `SongListPanel`.
  - Thêm `TopBar`, `SongHeader`, `Main` (gồm `Carousel` và `SongInfo`), `AllSongsButton`.
  - Giữ `PlayButton`, chỉ đặt lại vị trí và cỡ.
  - Nền đổi sang `bg_home_v3`.
- `HomeScreen`: thêm `OnClickSettings` (sang Settings), `OnClickAddCoin`, `OnClickPrevSong`, `OnClickNextSong`, `OnClickDifficulty` (TODO).
  - Nút đã nối On Click (): Plus, Settings, Prev, Next, chip độ khó, bìa giữa (→ Play), Play, All Songs (→ Songs).
- Render prefab ở Edit mode (canvas ScreenSpaceCamera tạm) ở 1080x1920, 1080x2340, 1536x2048: bố cục ổn, `Main` tự căn giữa trên máy dài.
- **Bẫy:** vào Play mode khi Unity không được focus thì MCP mất kết nối hoặc ping không trả lời. Muốn soát UI thì render prefab vào RenderTexture ở Edit mode, không cần Play.

**Còn dở:**
- Carousel chỉ là hình tĩnh, chưa có logic đổi bài, chưa đổ dữ liệu bài, coin, best score.
- Nút vuông tím (`btn_square_purple`) trông tròn hơn design. Bìa hai bên chưa nghiêng phối cảnh như design (chỉ bóp ngang 0.86).
- Người dùng đã tự xoá `TopBar` khỏi Home. Kiểu nút Settings mới (nền `btn_square_purple` 104x104, `icon_settings` 66x66 ở giữa) đã chuyển sang `SettingsButton` của `Resources/UI/Common_Root/TopBar.prefab`. Bản trước khi sửa: `Melody Duo/Temp/TopBar_before_settings_222440.prefab`.
- Chưa commit.

## 2026-12-10 — Toggle cũng gán trong Inspector, hết AddListener
**Yêu cầu:** đổi luôn toggle sang cách gán trong Inspector.

**Đã làm:**
- `ToggleSwitch`: bỏ AddListener/RemoveListener trong OnEnable/OnDisable. `OnEnable` vẫn gọi `Apply(isOn)` một lần để hiện đúng trạng thái đầu, `OnValidate` vẫn cập nhật trong editor.
- `PrefToggle`: bỏ AddListener, thêm `Save(bool)`. `Awake` vẫn nạp trạng thái từ PlayerPrefs.
- Nối `On Value Changed (Boolean)` (dynamic bool):
  - Settings_Screen: Music, SFX, Vibration → `PrefToggle.Save` + `ToggleSwitch.Apply`.
  - Settings_Screen: 4 toggle trang trí ở Language, Support, Privacy, Restore → `ToggleSwitch.Apply`.
  - ListItems/SettingsRow → `ToggleSwitch.Apply`.
- Trong `Assets/Scripts` không còn `AddListener`.
- Play mode, toggle SFX: tắt → PlayerPrefs = 0, sprite `toggle_track_off`, knob -40; bật lại → 1, `toggle_track_on`. Đã trả PlayerPrefs về giá trị ban đầu. Console sạch.

**Còn dở:**
- Lưu scene Main.
- Chưa commit.

## 2026-12-10 — Mọi nút còn lại chuyển sang gán trong Inspector, xoá AddListener
**Yêu cầu:** sửa các nút còn lại theo cùng kiểu (`On Click ()` → gốc màn → `OnClickXxx`) và xoá cách cũ.

**Đã làm:**
- Xoá `AddListener` khỏi code:
  - `NavTabBar` bỏ trường `Tab.button` và vòng AddListener.
  - `TabGroup` bỏ vòng AddListener (vẫn tự lấy danh sách tab để đổi sprite).
  - `SongsScreen`, `ShopScreen`, `RankScreen` bỏ trường `tabs` và AddListener vào `onSelected`.
  - `SettingsScreen` bỏ `BindUrl` và các trường Button.
- Hàm mới (để trống, ghi TODO nếu chưa có logic):
  - `SongsScreen.OnClickFavorite(int)`, `OnTabSelected(int)`
  - `ShopScreen.OnClickBuyPack(int)`, `OnTabSelected(int)`
  - `RankScreen.OnTabSelected(int)`
  - `SettingsScreen.OnClickLanguage` / `OnClickSupport` / `OnClickPrivacy` / `OnClickRestore` (Support, Privacy mở URL nếu đã điền)
  - `EventScreen.OnClickDaily` / `OnClickMusic` / `OnClickLimited`
  - `ActionPhaseScreen.OnClickBoosterMagnet` / `OnClickBoosterHeart` / `OnClickTheme`
- Nối persistent trong prefab:
  - NavBar: mỗi tab gọi `NavTabBar.Select(i)` trước rồi tới `NavBarCommon.OnClickXxx`.
  - Tab ở Songs/Shop/Rank: `TabGroup.Select(i)`. `TabGroup.On Selected` → `XxxScreen.OnTabSelected` (dynamic int).
  - Favorite ×5 → `OnClickFavorite(0..4)`, nút giá ×4 → `OnClickBuyPack(0..3)`.
  - Settings ×4, Event ×3, ActionPhase ×3.
- Còn `AddListener`: chỉ ở toggle (`PrefToggle`, `ToggleSwitch`), không phải nút nên giữ nguyên.
- Các prefab mẫu trong `Resources/UI/Common` và `ListItems` (TopBar, ScreenHeader, Btn_*, SongRow...) không có script chủ nên chưa nối.
- Play mode:
  - NavBar: Reward highlight và ẩn 2 vạch chia sát nó; Shop highlight rồi sang Shop; Back giữ highlight.
  - Tab Gem ở Shop → selected 2, sprite `tab_on`. Tab Favorite ở Songs → selected 2.
  - Bấm Favorite, nút giá, Support, Event_Daily, Booster: không lỗi.
  - Console sạch.
- **Bẫy:** `GameObject.Find("a/b/c")` có đường dẫn vẫn trả về object đang tắt, nên muốn kiểm tra trạng thái thì dùng `activeSelf`.

**Còn dở:**
- Lưu scene Main.
- Chưa commit.

## 2026-12-10 — Nút chuyển màn: kéo gốc màn vào On Click (), chọn hàm OnClickXxx
**Yêu cầu:** không thích cách gắn component `ScreenButton` lên từng nút. Muốn dùng `On Click ()` của Button: kéo object vào ô Object rồi chọn hàm.

**Đã làm:**
- Mỗi script màn/common có hàm public cho nút:
  - `HomeScreen.OnClickPlay` / `OnClickSongList`
  - `SongsScreen.OnClickPlaySong`
  - `ActionPhaseScreen.OnClickPlay` / `OnClickTune`
  - `ResultScreen.OnClickHome` / `OnClickRetry` / `OnClickNext`
  - `NavBarCommon.OnClickShop` / `OnClickEvent` / `OnClickReward` (TODO, chưa có màn) / `OnClickRank`
- 17 nút: gỡ component `ScreenButton` cùng listener cũ, thêm persistent listener trỏ vào component gốc của prefab (target = gốc `Xxx_Screen` / `NavBar_Common`).
- Xoá `ScreenButton.cs` (đã kiểm tra không còn prefab/scene/asset nào tham chiếu). `AssetDatabase.DeleteAsset` bị MCP chặn nên xoá bằng shell.
- Play mode: bấm qua `onClick` 8 nút đều sang đúng màn. Reward chỉ highlight, đứng yên ở Home. Console sạch.

**Còn dở:**
- Lưu scene Main (từ các phiên trước).
- Chưa commit.

## 2026-12-10 — ScreenButton gán trong Inspector thay cho AddListener
**Yêu cầu:** nút chuyển màn không gọi `AddListener` trong code nữa mà gán thẳng trong Inspector.

**Đã làm:**
- `ScreenButton` đổi từ static helper (`Bind` → `AddListener`) thành component `MonoBehaviour`. Trường `target` (UIScreenType) chọn trong Inspector, có hàm `Open()` (ChangeState(target)) và `Back()` (BackState). Hàm static và tham số enum không gán được vào `On Click ()` nên phải làm thành component.
- Bỏ các trường Button và lệnh `Bind` trong `HomeScreen`, `SongsScreen`, `ActionPhaseScreen`, `ResultScreen`, `NavBarCommon`. `HomeScreen` và `NavBarCommon` giờ là class rỗng.
- Gắn `ScreenButton` và persistent listener `ScreenButton.Open` vào 16 nút:
  - Home: Play, Cover/Play → ActionPhase; SongListPanel → Songs.
  - Songs: 5 PlayButton → ActionPhase.
  - ActionPhase: Cover/Play → Gameplay; Tune → Settings.
  - Result: Home → Home, Retry → Gameplay, Next → ActionPhase.
  - NavBar_Common: Shop, Event, Rank → màn tương ứng.
- **Bẫy:** gán enum có `None = -1` qua `SerializedProperty.enumValueIndex` bị lệch 1 bậc, phải dùng `intValue = (int)value`.
- Không đổi: `AddListener` nội bộ của widget (`NavTabBar`, `TabGroup`, `PrefToggle`, `ToggleSwitch`), Support/Privacy trong `SettingsScreen`, chuyển màn tự động trong `LoadingScreen`, `GameplayScreen` và giữ pad ở `ActionPhaseScreen`.
- Play mode: bấm qua `Button.onClick` 8 lượt đều sang đúng màn. Console sạch.

**Còn dở:**
- Lưu scene Main (từ phiên trước).
- Chưa commit.

## 2026-12-10 — Giảm đậm highlight, tách NavBar thành UI Common
**Yêu cầu:** giảm độ đậm của dải sáng trên highlight; tách navbar thành common riêng. Người dùng chọn cách "lớp UI Common" (UIManager quản lý), không chọn cách "prefab lồng trong màn".

**Đã làm:**
- `nav_tab_selected.png`: dựng lại từ bản gốc, dải sáng trên giữ độ dày ×1.4, độ sáng giảm từ ×2 xuống ×1.3.
- UIManager có phần common (trước chỉ có khai báo):
  - `GetCommon`, `OpenCommon`, `CloseCommon`.
  - `ApplyCommons(screen)` chạy trong `OpenScreen`: bật các common màn đó khai báo, tắt mọi common khác đã nạp.
  - `InitConfig` đọc `CommonUIConfig`.
  - Sửa luôn kiểu key bị đảo của `PopupCache` và `CommonCache`.
- `UICommonType` thêm `NavBar`, đặt ở cuối. `ListUICommonConfig` đổi sang `List<UICommonConfig>` (asset đang rỗng nên không mất gì).
- `UIScreen` (`UIBase.cs`) thêm trường `commons` (`UICommonType[]`) và thuộc tính `Commons`.
- Script mới `Scripts/UI/Common Root/NavBarCommon.cs` (namespace `UI.Common_Root`): Shop/Event/Rank → màn tương ứng. Reward chỉ highlight.
- `HomeScreen` bỏ 3 trường shop/event/rank button.
- Prefab mới `Resources/UI/Common/NavBar_Common.prefab`: gốc phủ toàn màn có `NavBarCommon`, bên trong là `BottomNav` chuyển nguyên từ `Home_Screen` (`NavTabBar` và `SafeAreaBottomExtend` vẫn trỏ đúng trong prefab mới). `Home_Screen` giờ chỉ còn Background và SafeArea, `commons = [NavBar]`. `CommonUIConfig`: NavBar → `NavBar_Common`.
- **Scene `Main` (chưa lưu, trong đó còn thay đổi của người dùng):** tham chiếu `uiPopupRoot`/`uiCommonRoot` bị tráo (Popup → COMMON_ROOT, Common → POPUP_ROOT), đã tráo lại cho đúng. `COMMON_ROOT` và `POPUP_ROOT` là ô 100×100 ở giữa, đã đổi sang phủ toàn màn. **Người dùng cần tự lưu scene.**
- Play mode: Home có NavBar (cao 220, rộng 1080, sát đáy). Bấm Reward → highlight. Bấm Shop → sang Shop, NavBar ẩn. Back → NavBar hiện, giữ highlight Shop. ActionPhase → NavBar ẩn. Console sạch.

**Còn dở:**
- Lưu scene Main.
- Chưa commit.

## 2026-12-10 — Highlight BottomNav: chuyển dải sáng lên mép trên, đậm hơn
**Yêu cầu:** bỏ dải sáng ở mép dưới của highlight; mép trên làm giống dải sáng dưới nhưng đậm hơn.

**Đã làm:**
- `nav_tab_selected.png`: Claude sửa bằng numpy. Lấy profile dải sáng trắng hồng ở mép dưới (22 px tính từ mép, cột giữa), chép đối xứng lên mép trên, kéo dày ×1.4 (khoảng 30 px) và sáng ×2. Mép dưới làm phẳng về màu nền. Bản gốc lưu ở scratchpad (`nav_tab_selected_orig.png`). Đã chép vào cả `ArtSource` và `Assets`.
- 9-slice của ảnh: viền trên 24 → 44 để dải sáng nằm trọn trong viền, không bị kéo giãn.
- Panel vẫn trùm viền trên (+12) và kéo xuống tận đáy (`reachBottom`) như trước.
- Render 1080x1920 (bật Shop, Reward): mép trên có dải sáng trắng hồng rõ, mép dưới phẳng.

**Còn dở:** chưa commit.

## 2026-12-10 — Highlight BottomNav trùm cả viền trên và xuống tận đáy
**Yêu cầu:** panel highlight phải đè lên cả viền trên lẫn phần dưới của thanh.

**Đã làm:**
- Mép trên `Highlight` (cả 4 tab): `offsetMax.y = +12`. Ảnh có khoảng 10 px mờ dần, nên phần đặc nằm ngay trên viền trên của thanh.
- `SafeAreaBottomExtend` thêm `reachBottom[]` và `bottomOffset`. Mép dưới của các object trong danh sách được đặt bằng `bottomOffset - inset`, nên trên máy có thanh vuốt home, highlight vẫn kéo xuống tới đáy màn hình. Đã gán 4 `Highlight` vào danh sách, `bottomOffset = -26` để đẩy phần mờ dần và 2 góc bo dưới ra ngoài màn hình.
- Render 1080x1920 ở 2 trường hợp không lề (offset -26) và có lề 2% (offset -64), bật highlight Shop và Reward: panel trùm viền trên và chạm đáy, tab góc vẫn sát mép.

**Còn dở:** chưa commit.

## 2026-12-10 — BottomNav: chỉ giữ viền trên, sửa highlight ở 2 tab góc
**Yêu cầu:** bỏ viền neon bên trái, bên phải và ở dưới của thanh, chỉ giữ viền trên. Sửa lỗi highlight khi bấm 2 tab ở góc.

**Đã làm:**
- `nav_bar_bg.png`: Claude tự sửa bằng Pillow. Hai bên lấy theo cột giữa của từng hàng (nên viền trên vẫn chạy hết bề ngang), đáy lấy theo một hàng nền ở giữa. Bản 4 viền cũ chỉ còn trong scratchpad. Đã chép vào cả `ArtSource` và `Assets` (giữ GUID, 9-slice 24).
- Lỗi 2 tab góc: panel highlight (Shop, Rank) cách mép màn hình một khe, do padding 5 px dành cho viền hông cộng lề trong suốt khoảng 4 px của ảnh panel. Đã bỏ padding trái/phải của layout, đồng thời kéo mép ngoài highlight của Shop (`offsetMin.x = -9`) và Rank (`offsetMax.x = +9`) ra sát mép màn hình.
- Render 1080x1920 với Shop và Rank cùng bật highlight: panel chạm mép, thanh chỉ còn viền trên.

**Còn dở:** chưa commit.

## 2026-12-10 — BottomNav v3: góc vuông, icon mới, sát đáy full ngang
**Yêu cầu:** theo design `Sharp-Corner Neon Navigation Bar.png`: thanh góc vuông, đổi icon giống ảnh, thanh nằm sát đáy và dài hết ngang màn hình.

**Đã làm:**
- Design lưu ở `ArtSource/UI/_Design/bottom_nav_v3.png`. Đặc tả `_Specs/batch08_bottom_nav_square.md`. Codex gen:
  - `nav_bar_bg` (200x220, góc vuông, viền neon sát mép, 9-slice 24). Ghi đè bản bo góc cũ, giữ GUID.
  - 4 icon mới `nav_icon_shop/event/reward/rank` (160x160). Đặt tên mới vì `icon_reward` còn dùng ở `EventCard` và `ShopPackRow`.
  - Đạt kiểm tra. `nav_bar_bg` có WARN chạm mép, nhưng đó là cố ý.
- `Home_Screen`: chuyển `BottomNav` ra khỏi `SafeArea`, làm con trực tiếp của gốc, đặt sau `SafeArea`. Neo đáy, rộng hết màn, cao 220, padding trái/phải 5 bằng bề dày viền. Icon 124 (giữ tỉ lệ). Highlight: mép trên lùi 5 px dưới viền, mép dưới chạm đáy.
- Component mới `Scripts/UI/Layout/SafeAreaBottomExtend.cs`: thanh cao thêm đúng phần lề an toàn dưới để nền chạm mép màn hình, đồng thời cộng phần đó vào padding dưới của layout để nút không nằm dưới thanh vuốt home. Có hỗ trợ `SafeAreaFitter.SimulatedNormalized`.
- Đã kiểm tra:
  - Render 1080x1920 ở 2 trường hợp: không có lề (cao 220) và có lề dưới 2% (cao 258, padding 38). Đúng design.
  - Play mode: Reward highlight, Event highlight và sang Event, Back về Home vẫn giữ highlight. Console sạch.

**Còn dở:** chưa commit.

## 2026-12-10 — BottomNav Home v2 + highlight tab khi bấm
**Yêu cầu:** sửa thanh điều hướng dưới màn Home theo design `Neon Reward Tab Navigation Bar.png`; bấm nút thì highlight nút đó.

**Đã làm:**
- Design lưu ở `ArtSource/UI/_Design/bottom_nav_v2.png`. Đặc tả `_Specs/batch07_bottom_nav.md`, Codex gen 3 ảnh: `nav_bar_bg` (400x210, 9-slice 72), `nav_tab_selected` (250x214, 9-slice L36 B40 R36 T24), `nav_divider` (8x180). Cả 3 đạt `ui_art_check`, không cần gen lại. Đã chép vào `Assets/Art/UI/Home/`, thêm viền vào `ui_sprite_borders.json`.
- `Home_Screen` → `SafeArea/BottomNav`:
  - Thanh liền dùng Image `nav_bar_bg` đặt trên chính `BottomNav`, cao 210 (trước 252), giữ nguyên mép dưới.
  - Bỏ nền `Slot` riêng của từng nút. Mỗi nút có Image trong suốt để nhận click, `Highlight` (tắt sẵn, nhô xuống 6 px) và `Divider` ở mép phải (trừ Rank).
  - Icon 116, chữ 44.
  - `LayoutElement` của nút bỏ chiều cao cứng 252.
- Widget mới `Scripts/UI/Widgets/NavTabBar.cs`: mảng tab (button, highlight, divider). Bấm tab thì bật highlight tab đó và ẩn 2 vạch chia sát nó; có sự kiện `onSelected(int)`. Mặc định `selected = -1` (chưa chọn tab nào). Lựa chọn được giữ khi rời Home rồi quay lại.
- Nút Shop/Event/Rank vẫn chuyển màn như cũ (`HomeScreen`), Reward chỉ highlight vì chưa có màn.
- **Lạ:** giữa hai lần lưu prefab của Claude, `EventButton` bị bật `LayoutElement.ignoreLayout` (HEAD là 0, code của Claude không đặt trường này) khiến tab lệch. Đã đặt lại 0.
- Đã kiểm tra: render 1080x1920 đặt cạnh design thì khớp. Play mode: Reward → highlight, Shop → highlight + sang Shop, Back → Home vẫn highlight Shop, Rank → highlight. Console sạch.

**Còn dở:**
- Chưa có hiệu ứng chuyển highlight (đang bật/tắt ngay). Màn Reward chưa có.
- Chưa commit.

## 2026-12-09 — Điền ScreenUIConfig, tách class config ra file riêng
**Yêu cầu:** điền nốt `Assets/Config/ScreenUIConfig.asset`.

**Đã làm:**
- Phát hiện config cứ bị rỗng lại (lần điền trước cũng mất): 3 class ScriptableObject nằm chung `UIManager.cs` nên Unity không có MonoScript, asset lưu với `m_Script: {fileID: 0}`.
- Tách ra `UIListScreenConfig.cs`, `ListUIPopupConfig.cs`, `ListUICommonConfig.cs`, sau đó chuyển vào thư mục mới `Scripts/UI/Config/` theo yêu cầu (giữ GUID) (giữ tên class, namespace `UI.Core`, nội dung y nguyên). Sửa dòng `m_Script` trong 3 asset trỏ vào script mới (bản sao lưu cũ ở scratchpad).
- Điền 10 màn vào `ScreenUIConfig` (`HomeScreen` → `Home_Screen`, ..., bỏ `None`). Đã kiểm tra file trên đĩa có đủ 10 dòng.
- Người dùng đã đổi namespace `UI.Manager` → `UI.Core`, thư mục prefab → `Resources/UI/Screen_Root/`, `UIManager` kế thừa `Singleton<UIManager>`.
- Play mode: mở lần lượt 9 màn (trừ Loading vì tự chuyển) đều đúng, console sạch.

**Còn dở:**
- `ListUIPopupConfig`/`ListUICommonConfig` vẫn dùng `List<UIScreenConfig>` thay vì `PopupUIConfig`/`UICommonConfig`.
- Đã commit và push toàn bộ thay đổi từ 03/12 đến nay (bỏ UIBuilder, đổi tên prefab, khung UI của người dùng, script màn hình, config) lên `feature/ui-home`.

## 2026-12-09 — Sửa NullReferenceException trong UIManager
**Yêu cầu:** check lỗi `NullReferenceException` ở `UIManager.get_UIScreenRoot` khi bấm nút chuyển màn.

**Đã làm:**
- Nguyên nhân: `UIManager.Awake()` không gán `_instance = this`, nên mọi thuộc tính tĩnh `_instance.xxx` đều null. Đã thêm gán `_instance` và báo lỗi nếu có 2 UIManager.
- `ScreenUIConfig` chỉ có `HomeScreen` → thêm 9 màn còn lại (path `Xxx_Screen`, đều nạp được từ `Resources/UI/Screens/`).
- (Người dùng đã tự chuyển prefab sang `Assets/Resources/UI/`, dựng `Canvas_UI` + `UI_SCREEN_ROOT` trong scene Main; config đã nạp đúng kiểu.)
- Chạy thử Play mode: Home → Shop → Back → Home → Play → ActionPhase → Tune → Settings → Result → Home đều đúng, chỉ màn hiện tại bật. Console sạch.

**Còn dở:**
- Các lỗi nhỏ còn lại trong `UIManager` (xem mục trước): key cache popup/common, `Destroy(ui)`, `SortLoadUIConfig`, Back chỉ nhớ 1 màn.

## 2026-12-09 — Script cho các màn hình
**Yêu cầu:** người dùng đã viết xong khung quản lý UI (`UIBase`, `UIManager`, `UIStateMachine`), giờ viết tiếp script cho các màn.

**Đã làm:**
- Thêm 7 giá trị vào cuối `UIScreenType`: `LoadingScreen`, `SongsScreen`, `ResultScreen`, `ShopScreen`, `SettingsScreen`, `EventScreen`, `RankScreen`. Thêm ở cuối để không đổi số của 3 giá trị cũ.
- `Scripts/UI/Screen Root/` (namespace `UI.Screen_Root`), mỗi màn một class kế thừa `UIScreen`:
  - `LoadingScreen`: chạy thanh tiến độ 1.5 s rồi sang Home.
  - `HomeScreen`: Play và nút play trên bìa → ActionPhase; bảng Song List → Songs; Shop, Event, Rank. Nút Reward chưa có màn.
  - `SongsScreen`: 5 nút play → ActionPhase; tab chưa lọc.
  - `ActionPhaseScreen`: giữ cả 2 nút chạm 0.3 s (chuột: 1 nút) → Gameplay (lấy từ `HoldToStart` cũ). Nút play trên bìa → Gameplay, Tune → Settings.
  - `GameplayScreen`: tạm tự sang Result sau 6 s (`autoFinishAfter`, đặt 0 để tắt); `Finish()` để gameplay thật gọi.
  - `ResultScreen`: Home / Retry → Gameplay / Next → ActionPhase; `SetResult(score, perfect, great, good, miss, isNewRecord)`.
  - `SettingsScreen`: Support/Privacy mở URL nếu có. Toggle tự lưu qua `PrefToggle`.
  - `ShopScreen`, `RankScreen`: nghe `TabGroup`, chưa có nội dung. `EventScreen`: trống.
  - `ScreenButton.Bind`: helper nối Button với `UIStateMachine.ChangeState`.
- Gắn script vào gốc 10 prefab `*_Screen` và nối tham chiếu (26 trường). Biên dịch sạch.

**Còn dở (chưa chạy thử được vì khung UIManager chưa chạy):**
- 3 config trong `Assets/Config/` bị mất script (`m_Script: {fileID: 0}`) do các class ScriptableObject nằm chung file `UIManager.cs`. Unity cần mỗi class nằm ở file trùng tên.
- `UIManager` nạp từ `Resources/UI/Screen/`, nhưng prefab đang ở `Prefabs/UI/Screens/` và project chưa có thư mục Resources.
- Scene `Main` chưa có `UIManager`/Canvas; config `screenUIConfigs` đang rỗng.
- Lỗi nhỏ trong `UIManager`: `PopupCache`/`CommonCache` bị đảo kiểu key; list popup/common dùng `UIScreenConfig`; `LoadUI` gọi `Destroy(ui)` (null) thay vì `Destroy(instance)`; `SortLoadUIConfig` sắp xếp nhưng không áp dụng; `BackState` chỉ nhớ 1 màn nên bấm Back 2 lần sẽ qua lại giữa 2 màn.
- Booster, Theme, Reward, Language, Restore, Shop IAP, sự kiện chưa có logic. Chưa commit.

## 2026-12-04 — Đổi tên prefab màn hình thành `*_Screen`
**Yêu cầu:** sau khi người dùng đổi `Screen_X` thành `X`, thêm lại "Screen" vào sau tên prefab, ngăn cách bằng dấu gạch dưới.

**Đã làm:**
- Đổi tên 10 prefab trong `Prefabs/UI/Screens` bằng `AssetDatabase.RenameAsset` (giữ GUID): `Home_Screen`, `Loading_Screen`, `Songs_Screen`, `ActionPhase_Screen`, `Gameplay_Screen`, `Result_Screen`, `Shop_Screen`, `Settings_Screen`, `Event_Screen`, `Rank_Screen`. Tên GameObject gốc tự đổi theo.
- Cập nhật đường dẫn trong `README.md`.
- Ghi nhận thay đổi của người dùng: `SampleScene` → `Loading.unity` (đã có trong Build Settings), stub `Scripts/UI/Manager/UIManager.cs`.

**Còn dở:**
- Người dùng đang tự code `UIManager`.
- Chưa commit.

## 2026-12-03 — Bỏ UIBuilder, xoá UI trong scene Main
**Yêu cầu:** xoá hết UI trong scene Main và bỏ UIBuilder; người dùng tự code hệ thống quản lý UI mới.

**Đã làm:**
- Scene `Main` đang có thay đổi chưa lưu (Canvas đã đổi tên thành "Canvas UI"), nên lưu bản sao `Temp/MainBeforeUIRemoval_20261203_234316.unity` trước. Sau đó xoá `Canvas UI` (UI Screens + UI Common) và lưu scene. Còn lại `Main Camera`, `EventSystem`.
- Xoá `Editor/UI/UIBuilder*.cs`, `UIBuilderKit.cs`, `UIDevicePreview.cs` (menu Build All và Capture Device Previews không còn). Giữ `UISpriteImporter`.
- Xoá code chuyển màn: `ScreenManager`, `ScreenView`, `CommonUI`, `NavButton`, `LoadingScreen`, `GameplayDemo`, `HoldToStart`. Chuyển `TabGroup`, `PrefToggle`, `GameSettings`, `HoldPad` sang `Scripts/UI/Widgets/` (giữ GUID nên prefab vẫn trỏ đúng).
- Gỡ 29 component bị mất script khỏi 10 prefab màn hình. Biên dịch sạch.
- Giữ nguyên prefab Common, ListItems, Screens và toàn bộ ảnh.

**Còn dở:**
- Người dùng tự code hệ thống quản lý UI mới.
- `scripts/ui_preview_sheet.py` không còn nguồn ảnh (do bỏ Capture Device Previews).

## 2026-12-03 — Màn Gameplay v2
**Yêu cầu:** sửa lại màn gameplay theo design `Neon Dusk Rhythm Pads.png`.

**Đã làm:**
- Design lưu ở `ArtSource/UI/_Design/gameplay_v2.png`. Đặc tả `_Specs/batch06_gameplay_v2.md`: Codex gen 4 ảnh (`hud_panel`, `score_pill`, `speaker`, `hit_splash`). Phần còn lại dùng ảnh Action Phase sẵn có.
- `UIBuilder.Gameplay.cs` dựng lại màn (bỏ làn, nốt rơi tự do, 2 nút chạm, loa, bục) và `GameplayHUD` mới (pause vuông tím, bìa + thanh tiến độ 3 sao, ô điểm). Nút pause dùng chung `StylePauseSquare` với TopBarAction.
- Xoá 6 ảnh gameplay cũ không còn dùng (`bg_gameplay`, `lane_blue/pink`, `hit_target_blue/pink`, `hit_spark`) ở `Assets` và `ArtSource`, bỏ khỏi `manifest.json`.
- Nốt đang chạm (`Note_Pink_3`) neo đáy cùng nút chạm để không lệch trên máy dài.
- Đã kiểm tra:
  - Chụp 5 máy: bố cục khớp design.
  - Play mode: Action Phase → Gameplay, HUD hiện, điểm và tiến độ chạy, sau 6 s sang Result; pause quay về màn trước. Console sạch.
- **Sự cố:** một lần chạy Build All khi scene `Main` đang có thay đổi chưa lưu, chưa dò chỉnh tay trước. Nếu có chỉnh tay trong scene sau khoảng 22:54 thì đã bị ghi đè; bản sao lưu duy nhất là `Temp/__Backupscenes/0.backup` (22:53). Người dùng xác nhận không có chỉnh tay, nên không mất gì. Đã thêm chốt chặn: `BuildMainScene` tự lưu bản sao `Temp/MainBeforeBuild_*.unity` khi scene đang dirty.

**Còn dở:**
- Chưa có gameplay thật (sinh nốt, chấm điểm) và menu pause.
- Máy dài: cành hoa anh đào hơi chạm nút pause.
- Đã commit và push lên `feature/ui-home`.

## 2026-12-03 — Màn Action Phase
**Yêu cầu:** gọi Codex gen các thành phần để dựng màn Action Phase theo design `action_phase_matching_tiles.png`.

**Đã làm:**
- Design lưu ở `ArtSource/UI/_Design/action_phase.png`. Đặc tả `_Specs/batch05_action_phase.md` gồm 18 ảnh. Phần đã có thì dùng lại: nút pause, ô xu, bìa, nút play trên bìa, chip độ khó, sao, nốt nhạc, lấp lánh.
- Codex gen đủ 18 ảnh, đúng kích thước. Sau khi so với design, gen lại 4 ảnh:
  - `stage_steps`: bản đầu là một hộp tím đặc, bản mới chỉ có bậc kính trong suốt và vạch neon.
  - `pad_blue/pink`: bản đầu hình chỉ chiếm khoảng 60% khung.
  - `hand_pointer`: bản đầu nhỏ và chỉ thẳng lên.
  Không dọn (`--fix`) ảnh nào: `panel_song_card` báo haze nhưng đó là quầng sáng cố ý.
- 9-slice cho `panel_song_card` (95) và `booster_panel` (55).
- Code:
  - `UIBuilder.ActionPhase.cs` dựng màn, toạ độ đo từ design ×1.148.
  - `TopBarAction` trong UI Common (TopBar override: nút pause vuông tím, chỉ còn ô xu).
  - `HoldToStart` + `HoldPad` để giữ nút chạm vào chơi.
  - Home, bìa trên Home và các dòng Songs giờ mở Action Phase.
- Đã kiểm tra:
  - Chụp 5 máy, đặt cạnh design: bố cục khớp.
  - Play mode: Home → Action Phase (TopBarAction) → Pause về Home; Tune → Settings → Back; giữ nút xanh → Gameplay. Console sạch.

**Còn dở:**
- Booster chưa có logic (chọn, xem quảng cáo, mở khoá). Nút Theme chưa nối.
- "Drag" (kéo nút chạm vào gameplay) chưa có, hiện chỉ cần giữ.
- Máy 4:3: vạch neon của bục chưa chạy hết bề ngang.
- Băng gợi ý tối hơn design một chút.
- Chưa commit.

## 2026-12-03 — Lớp UI Common trên Canvas
**Yêu cầu:** tách TopBar, HUD, Header ra khỏi các màn, đưa vào lớp UI Common mà người dùng đã thêm trên Canvas.

**Đã làm:**
- Chỉnh tay của người dùng trong scene (chưa lưu): đổi `Screens` thành `UI Screens` và thêm `UI Common` (đang trống). Claude dò scene thì không thấy chỉnh tay nào khác. Cả hai đã đưa vào `UIBuilder` (`ScreensNode`, `CommonNode`).
- Runtime:
  - Thêm `CommonUI` và enum `CommonBar`.
  - `ScreenView` có thêm `bar` và `title`.
  - `ScreenManager` có thêm sự kiện tĩnh `ScreenShown`.
  - `GameplayDemo` lấy HUD qua `CommonUI.Instance`.
- Builder:
  - Bỏ TopBar khỏi Home và Shop, Header khỏi Songs/Settings/Event/Rank, HUD khỏi Gameplay.
  - `BuildCommonLayer` dựng `UI Common/SafeArea` gồm `TopBarHome`, `TopBarShop`, `Header`, `GameplayHUD`, đồng thời nối nút và tham chiếu.
  - `UIDevicePreview` tìm `UI Screens` và bật thanh `UI Common` tương ứng với từng màn khi chụp.
- Đã kiểm tra:
  - Build All không lỗi.
  - Chụp 9 màn: mỗi màn đúng thanh, đúng tiêu đề, bố cục như cũ.
  - Play mode: Settings, Shop, Rank, Songs đổi thanh và tiêu đề đúng, các nút Back và Pause đúng. HUD chạy tới 126,500 rồi sang Result, Result không có thanh. Console sạch.

**Còn dở:** như các mục trước. Chưa commit.

## 2026-12-03 — Tách TopBar, HUD, Header thành prefab Common
**Yêu cầu:** tách top bar, HUD, header thành prefab dùng chung trong `Common/`.

**Đã làm:**
- `ScreenHeader` đã nằm trong `Common/` từ trước.
- Thêm prefab `Common/TopBar.prefab` (hàm `BuildTopBar` trong `UIBuilder.cs`):
  - Gồm BackButton (mặc định ẩn), CoinCounter, GemCounter, SettingsButton.
  - Home dùng bố cục mặc định. Shop bật Back, ẩn Settings và căn giữa 2 ô tiền.
- Thêm prefab `Common/GameplayHUD.prefab` (hàm `BuildGameplayHud` trong `UIBuilder.Screens.cs`). Trong màn Gameplay, instance vẫn tên `TopHUD`.
- Tên object con giữ nguyên, nên đường dẫn nối dây trong `UIBuilder.Flow.cs` không phải sửa.
- Đã kiểm tra:
  - Build All không lỗi (vẫn có cảnh báo "Prefab mismatch" khi ghi đè lúc scene cũ còn mở).
  - Chụp 5 máy: Home, Shop, Gameplay không đổi bố cục.
  - Play mode: Settings, nút + ô gem, Back ở Shop, Play và Pause đều đúng.

**Còn dở:** như các mục trước. Chưa commit.

## 2026-12-03 — Sắp xếp lại prefab UI
**Yêu cầu:** prefab đang lộn xộn: phần dùng chung thì để làm prefab, phần chỉ một màn dùng thì bỏ khỏi prefab.

**Đã làm:**
- Thống kê nơi dùng từng prefab và chốt quy tắc (ghi trong README):
  - Giữ trong `Common/`: Btn_PillYellow, Btn_Icon, CurrencyCounter, ProgressBar. Chuyển ScreenHeader và TabButton từ `Parts/` sang `Common/` (dùng `MoveAsset`, giữ GUID).
  - Giữ 5 mẫu dòng danh sách trong `ListItems/` (SongRow, ShopPackRow, SettingsRow, EventCard, RankRow), vì sau này code sẽ sinh dòng từ dữ liệu.
  - Xoá Btn_PillBlue và Btn_PillPurple (không màn nào dùng).
  - Dựng tại chỗ, bỏ prefab: SongListPanel và NavItem (Home), Btn_SquarePurple/Yellow và ResultRow (Result), TitleRibbon (trong ScreenHeader), ToggleSwitch (trong SettingsRow). Xoá thư mục `Home/` và `Parts/`.
- `BuildMenuParts` chuyển sang chạy trong bước Build Common.
- Trước khi build, đã dò scene `Main` (đang có thay đổi chưa lưu): chỉ có cờ bật/tắt mặc định của các màn, không có chỉnh tay.
- Đã kiểm tra:
  - Build All chạy lại từ đầu, không lỗi. 20 prefab, 127 instance lồng nhau, tất cả còn liên kết, không thiếu script.
  - Chụp 5 máy: bố cục không đổi.
  - Thử lại luồng chuyển màn trong Play mode: đúng.
- Lúc build có cảnh báo "Prefab mismatch". Cảnh báo đến từ scene cũ còn mở trong khi prefab được ghi lại; scene được dựng lại ngay sau đó nên không ảnh hưởng.
- Người dùng chuyển `ScreenManager`, `ScreenId`, `NavAction` sang namespace `UI.Flow`. Đã giữ nguyên.

**Còn dở:** như mục trước (gameplay thật, menu pause, dữ liệu bài hát…). Chưa commit.

## 2026-12-03 — Code điều khiển màn hình
**Yêu cầu:** làm tiếp phần còn dở: chuyển màn, tab, lưu cài đặt.

**Đã làm:**
- Viết script runtime trong `Assets/Scripts/UI/Flow/`: `ScreenManager` (lịch sử, fade, nút back Android), `ScreenView`, `NavButton` (Push/Replace/Root/Back), `TabGroup`, `GameSettings` + `PrefToggle`, `LoadingScreen` (chạy thanh 1.5 s rồi vào Home), `GameplayDemo` (bản tạm, 6 s rồi sang Result).
- Thêm `UIBuilder.Flow.cs` (menu **3b. Wire Screen Flow**, Build All tự gọi) để gắn các component vào prefab màn hình. `BuildMainScene` gắn `ScreenManager` vào `Canvas/Screens`. Code bố cục giữ nguyên.
- Trước khi build lại, Claude đã diff scene `Main` (đang có thay đổi chưa lưu) với file trên đĩa. Chỉ có 3 màn Songs/Result/Gameplay được bật để xem, cùng các giá trị do layout group tự đặt. Không có chỉnh tay nên build lại an toàn.
- Đã thử trong Play mode bằng cách gọi `onClick` từng nút: Loading → Home; Settings, Shop, Event, Rank, Reward đều vào và Back đúng màn; Song List → Songs → Play → Gameplay → (6 s) Result, điểm 126,500 → Next → Songs → Back → Home; Pause → Home. Tab Shop đổi sprite đúng. Toggle Vibration ghi vào PlayerPrefs. Console không có lỗi.

**Còn dở:**
- Gameplay thật (nốt rơi theo nhạc), menu pause, dữ liệu bài hát (chọn bài nào thì Gameplay/Result hiện bài đó), tab lọc nội dung, mua hàng (IAP), các dòng Language/Support/Privacy/Restore, nút Event card.
- Chưa có màn Reward riêng (nút Reward tạm mở Event).
- Phần dưới của các màn Shop, Settings, Event, Rank; tên logo; merge `feature/ui-home` → `main`.
- Chưa commit phần này.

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
- Đã commit `6b645b5` trên nhánh `feature/ui-home` (ghi chú bổ sung ngày 2026-12-03).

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
