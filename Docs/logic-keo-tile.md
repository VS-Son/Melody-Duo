# Logic kéo 2 tile sang trái, phải (Melody-Duo)

Tài liệu giải thích từng bước: code làm gì, tại sao làm vậy, và so sánh với cách của Duet Beat.
Số liệu ví dụ lấy từ màn 1080×1920 (9:16), camera orthographic size 5, cỡ tile 0.35.

File liên quan (trong `Melody Duo/Assets/Scripts/`):

| File | Vai trò |
|---|---|
| `Gameplay/GameplayWorld.cs` | Đặt tile, tính vị trí khi kéo, giới hạn làn (`BeginDrag`, `Drag`, `PlaceTile`) |
| `UI/Screen Root/GameplayScreen.cs` | Đọc ngón tay ở màn Gameplay, gán ngón cho làn (`DragTiles`, `Track`) |
| `UI/Widgets/HoldPad.cs` | Pad ở Action Phase: nhớ ngón đang giữ và vị trí của nó |
| `UI/Screen Root/ActionPhaseScreen.cs` | Nối pad với tile (`Press`), chuyển sang Gameplay |

---

## 1. Tổng quan một lần kéo

```
Ngón chạm  ──►  Chọn làn (trái/phải)  ──►  BeginDrag: ghi khoảng lệch
                                               │
Mỗi khung khi ngón còn chạm  ──────────────►  Drag: vị trí = ngón + lệch, rồi kẹp trong làn
                                               │
Ngón nhấc  ──►  Bỏ gán ngón khỏi làn (tile đứng yên tại chỗ)
```

Chỉ trục X (ngang) thay đổi. Trục Y (độ cao) do điểm neo quyết định và không bao giờ đổi khi kéo.

---

## 2. Bước 1: đổi toạ độ màn hình sang toạ độ thế giới

```csharp
cam.ScreenToWorldPoint(new Vector3(screenX, 0f, -cam.transform.position.z)).x
```

**Làm gì:** ngón tay báo vị trí bằng pixel (0…1080). Tile sống trong thế giới game, đơn vị là "world unit".
Camera orthographic size 5 nghĩa là màn cao 10 unit; màn 9:16 thì rộng 10 × 0.5625 = 5.625 unit,
chạy từ −2.8125 (mép trái) đến +2.8125 (mép phải).

```
pixel:   0 ─────────── 540 ─────────── 1080
world: −2.81 ────────── 0 ──────────── +2.81      (1 unit ≈ 192 px trên máy 1080)
```

**Tại sao:** nếu đổi qua camera thì ngón đi bao xa trên kính, tile đi đúng bấy nhiêu, trên mọi độ phân giải
(720p, 1080p, 1440p) và mọi tỉ lệ màn. Không cần hệ số tốc độ để chỉnh tay.

---

## 3. Bước 2: chọn làn cho ngón tay

### Màn Gameplay (`GameplayScreen.Track`)

```csharp
var lane = x < Screen.width * 0.5f ? 0 : 1;          // nửa trái = làn 0, nửa phải = làn 1
var overUI = EventSystem.current.IsPointerOverGameObject(id);
if (overUI || _dragLanes.ContainsValue(lane)) return; // bỏ qua
_dragLanes[id] = lane;                                 // nhớ: ngón id → làn
```

Các quy tắc và lý do:

| Quy tắc | Tại sao |
|---|---|
| Làn được chọn **một lần**, lúc ngón xuất hiện lần đầu | Ngón trái lỡ trượt qua vạch giữa vẫn điều khiển tile trái. Nếu chọn lại mỗi khung, tile sẽ bị "chuyền" sang tay kia giữa chừng |
| Ngón chạm vào nút UI (Pause) thì bỏ qua | Bấm Pause không được làm tile nhảy |
| Mỗi làn chỉ nhận **một** ngón; ngón thứ hai cùng bên bị bỏ qua | Hai ngón cùng giành một tile sẽ làm tile giật qua lại giữa hai vị trí |
| Ngón được nhận **lần đầu nhìn thấy**, không đòi phải là `TouchPhase.Began` | Người chơi giữ pad ở Action Phase rồi vào Gameplay mà không nhấc tay. Nếu chỉ nhận ngón mới chạm, tile sẽ đứng khựng (đây là một nguyên nhân giật đã sửa) |
| Dùng `fingerId` làm khoá, không dùng thứ tự trong `Input.touches` | Thứ tự trong mảng touches đổi khi có ngón nhấc ra; `fingerId` thì giữ nguyên suốt một lần chạm |

`Dictionary<int,int> _dragLanes` lưu ngón → làn. Có tối đa 2 phần tử nên tra cứu gần như miễn phí.

Trong Editor không có cảm ứng: chuột được coi là một ngón có id −1 (`MouseId`). Vì vậy trên máy tính chỉ kéo được một tile mỗi lần.

### Màn Action Phase (`HoldPad` + `ActionPhaseScreen.Press`)

Ở đây làn đã cố định theo pad: pad xanh = làn 0, pad hồng = làn 1.
`HoldPad` nhận sự kiện từ EventSystem:

- `OnPointerDown`: nhớ `pointerId` và vị trí ngón.
- `OnDrag`: cập nhật vị trí, **chỉ** với đúng ngón đã nhấn pad.
- `OnPointerUp`: thả.

`ActionPhaseScreen.Update` mỗi khung đọc `pad.Held` và `pad.Position`, rồi gọi `Press`:

```csharp
if (held && _pressed[lane]) World.Drag(lane, pad.Position.x);   // đang giữ: kéo
if (_pressed[lane] == held) return;                              // không đổi trạng thái
_pressed[lane] = held;
if (held) World.BeginDrag(lane, pad.Position.x);                 // vừa nhấn: ghi khoảng lệch
// vừa nhấn → tile.BeginHold() (hiệu ứng giữ); vừa thả → tile.EndHold()
```

**Tại sao Action Phase dùng pad mà Gameplay dùng nửa màn:** ở Action Phase người chơi phải đặt ngón đúng lên pad (đó là bước hướng dẫn "Hold & Drag to Play"); ở Gameplay chạm đâu trong nửa màn cũng được, vì lúc chơi không thể bắt người chơi nhắm chính xác.

---

## 4. Bước 3: ghi khoảng lệch lúc bắt đầu (`BeginDrag`)

```csharp
_grab[lane] = tile.position.x - ScreenToWorldX(screenX);
```

**Ví dụ:** tile trái đang ở x = −0.96. Ngón chạm ở pixel 280 → world −1.354.
Khoảng lệch = −0.96 − (−1.354) = **+0.394** (tile nằm bên phải ngón 0.394 unit).

**Tại sao:** nếu không có khoảng lệch, khung đầu tiên tile sẽ nhảy ngay vào dưới ngón (từ −0.96 sang −1.354), nhìn như giật.
Có khoảng lệch thì tile chỉ đi song song theo ngón, đúng cảm giác "cầm" lấy nó.

---

## 5. Bước 4: di chuyển mỗi khung (`Drag`)

```csharp
p.x = Mathf.Clamp(ScreenToWorldX(screenX) + _grab[lane], min, max);
```

**Ví dụ (tiếp):** ngón kéo sang pixel 100 → world −2.292. Vị trí mới = −2.292 + 0.394 = **−1.898**, nằm trong giới hạn, giữ nguyên.

**Tại sao tính vị trí tuyệt đối (ngón + lệch) chứ không cộng dồn delta:**

| | Tuyệt đối (Melody-Duo) | Cộng dồn delta (Duet Beat) |
|---|---|---|
| Công thức | `x = ngón_hiện_tại + lệch` | `x = x + delta` mỗi lần |
| Sai số | Không tích luỹ: mỗi khung tính lại từ đầu | Mỗi phép cộng có sai số nhỏ, cộng dồn lâu sẽ lệch |
| Đẩy vào giới hạn rồi kéo ngược | Ngón quay về đúng chỗ cũ thì tile ở đúng chỗ cũ. Quan hệ ngón–tile không đổi | Tile rời biên ngay khi ngón quay lại, nên từ đó tile luôn lệch khỏi ngón một đoạn |
| Ngưỡng kéo của EventSystem (~10 px đầu không báo drag) | Không mất gì, vì vị trí luôn là vị trí thật của ngón | Mất 10 px đầu mỗi lần chạm |

Không có làm mượt (lerp) hay quán tính: tile bám ngón ngay trong khung đó. Trò chơi nhịp điệu cần phản hồi tức thì; làm mượt sẽ làm tile trễ sau ngón vài khung và người chơi trượt nốt.

---

## 6. Bước 5: kẹp trong làn

```csharp
var halfView = cam.orthographicSize * cam.aspect;        // nửa bề ngang màn (world)
var halfTile = TileBodyWidth * tile.localScale.x * 0.5f; // nửa bề ngang tile
// làn trái:  min = −halfView + laneMargin + halfTile,  max = −laneMargin − halfTile
// làn phải:  min =  laneMargin + halfTile,             max =  halfView − laneMargin − halfTile
```

**Ví dụ màn 9:16:**

- halfView = 5 × 0.5625 = 2.8125
- halfTile = 2.88 × 0.35 / 2 = 0.504 (`TileBodyWidth` 2.88 = thân tile 288 px ở 100 pixel/unit)
- laneMargin = 0.1

```
mép trái                       vạch giữa                       mép phải
 −2.81  [−2.21 ── tile trái ── −0.60] 0 [0.60 ── tile phải ── 2.21]  2.81
```

**Tại sao tính theo tâm tile cộng nửa bề ngang:** `tile.position` là tâm. Nếu chỉ kẹp tâm vào [−2.81, 0] thì nửa thân tile tràn ra ngoài màn hoặc đè sang làn kia.

**Tại sao không ghi cứng số như −2 / −0.5:** máy 20:9 (dài hơn) có bề ngang world hẹp hơn, máy tính bảng 3:4 rộng hơn. Tính từ camera thì làn luôn vừa màn; đổi `tileScale` thì giới hạn cũng tự đổi theo.

`laneMargin` (chỉnh trên object `GameplayWorld`) là khoảng hở để tile không dính sát mép hay vạch.

---

## 7. Bước 6: nhấc ngón

- **Gameplay:** khi `TouchPhase.Ended/Canceled` (hoặc nhả chuột), tính vị trí lần cuối rồi `_dragLanes.Remove(id)`. Làn được giải phóng; ngón tiếp theo chạm bên đó sẽ điều khiển tile.
- **Action Phase:** `OnPointerUp` → `HoldPad.Release()`; khung sau `Press(..., false)` gọi `tile.EndHold()`.

Tile **đứng yên** ở chỗ ngón thả, không tự về giữa làn.

---

## 8. Chuyển màn

| Trường hợp | Kết quả | Code |
|---|---|---|
| Action Phase → Gameplay | Tile giữ vị trí ngang đã kéo; ngón đang giữ kéo tiếp luôn | `GameplayScreen.ShowWorld` gọi `Show(..., keepX: true)` khi màn hiện tại còn là Action Phase |
| Vào Gameplay từ màn khác (Replay) | Tile về tâm điểm neo | `keepX: false` |
| Mở Action Phase | Tile về tâm 2 pad | `Show(skinConfig, pads)` |
| Rời Action Phase | Tắt hiệu ứng giữ của 2 tile | `ActionPhaseScreen.Close` gọi `Press(lane, pad, false)` |

Điểm neo Gameplay (`Playfield/Pads/PadBlue`, `PadPink` trong `Gameplay_Screen.prefab`) đặt **trùng** pad của Action Phase, nên hai màn có cùng độ cao và vị trí mặc định.

**Tại sao lấy điểm neo từ UI:** người làm UI kéo thả vị trí trong prefab là xong, không phải sửa số trong code. `PlaceTile` lấy 4 góc rect UI (pixel, vì Canvas là Screen Space Overlay), đổi sang world rồi đặt tile vào tâm.

---

## 9. Hiệu năng

- Mỗi khung chỉ có vài phép tính số thực cho tối đa 2 ngón. Không có `Debug.Log`, không tạo object hay chuỗi mới (không sinh rác cho GC).
- `Camera.main` được Unity cache từ bản 2020.2, gọi mỗi khung không tốn.
- `_grab` là mảng 2 phần tử cấp phát một lần.
- Màn Gameplay được tải sẵn khi mở Action Phase, nên lúc chuyển màn không phải tạo prefab.

---

## 10. So sánh với Duet Beat (`GameplayControl.cs`, `HoldAndDrag.cs`)

| Điểm | Duet Beat | Melody-Duo |
|---|---|---|
| Tile đi bao xa | `delta_px / 2 × Time.fixedDeltaTime`. Vuốt 100 px: máy 1080 tile đi 1.0 unit trong khi ngón đi 0.52 unit (gần gấp đôi); máy 720 vẫn 1.0 unit trong khi ngón đi 0.78. Đổi Fixed Timestep thì tốc độ kéo đổi theo | Đúng bằng quãng ngón đi, mọi máy |
| Giới hạn | Ghi cứng −2…−0.5, 0.5…2 | Tính từ camera, cỡ tile, `laneMargin` |
| Cờ "đã giữ 2 ngón" | `static`, không bao giờ đặt lại `false` → sau lần đầu, luật 2 ngón mất tác dụng vĩnh viễn (lỗi) | Không có luật này; mỗi ngón tự điều khiển làn của nó |
| Log | `Debug.Log` trong mỗi `OnDrag` (tốn trên điện thoại) | Không log |
| Code thừa | `using Unity.VisualScripting`, điều kiện `type == Left && type != Right` | — |
| Tách input và di chuyển | Có: `HoldAndDrag` phát event, `GameplayControl` di chuyển. **Điểm tốt** | Action Phase đi qua `HoldPad`, Gameplay tự đọc `Input.touches`: hai đường khác nhau |

---

## 11. Giới hạn hiện tại và hướng mở rộng

- **Hai đường nhận input** (pad ở Action Phase, đọc touches ở Gameplay) có thể gộp thành một component chung, giống ý tưởng tách input của Duet Beat.
- **Luật "phải giữ 2 ngón mới kéo"** chưa có. Nếu cần: đếm số làn đang có ngón, chỉ gọi `Drag` khi đủ 2, và đặt lại khi nhấc tay.
- **Không có làm mượt, quán tính, kéo dọc:** cố ý, xem bước 4. Nếu muốn mềm hơn có thể thêm `Mathf.SmoothDamp` với thời gian rất ngắn (~0.03 s).
- **Dùng Input Manager cũ** (`Input.touches`), đúng cấu hình project (`activeInputHandler: 0`). Nếu sau này chuyển sang Input System mới, chỉ phải sửa `GameplayScreen.DragTiles`; phần tính toán trong `GameplayWorld` giữ nguyên.
- **Nốt nhạc thật** sau này phải rơi tới độ cao của điểm neo (y ≈ −1.71 trên màn 9:16).
