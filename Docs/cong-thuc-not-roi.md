# Công thức nốt rơi

Tài liệu giải thích cách nốt nhạc rơi trong Gameplay: vị trí, lúc sinh, cột, hold, chấm điểm, đồng hồ bài hát.
Code chính: `Assets/Scripts/Gameplay/Notes/NoteSpawner.cs`, `Assets/Scripts/Gameplay/Clock/SongClock.cs`.
Số liệu bên dưới đúng với cấu hình ngày 2026-12-24 (camera ortho 5, màn 1080×1920, tile scale 0.35, bố cục 6 làn theo gói skin nốt).

Ý chính: vị trí nốt **không cộng dồn qua từng frame** mà **tính lại mỗi frame từ giờ bài hát**.

---

## 1. Vị trí dọc (y)

```
y = hitY + (note.time − Now) × speed
```

| Ký hiệu | Ý nghĩa | Giá trị hiện tại |
|---|---|---|
| `note.time` | giây nốt phải chạm vạch (lấy từ MIDI) | ví dụ 7.74 |
| `Now` | bài hát đang ở giây thứ mấy (`SongClock.Now`) | tăng dần |
| `speed` | tốc độ rơi, đơn vị world mỗi giây (`NoteSpawner.speed`) | 4.5 |
| `hitY` | vạch chạm = tâm tile + `hitLineOffset` | −1.71 + 0.2 = **−1.51** |

`(note.time − Now)` là **số giây còn lại** trước khi nốt chạm vạch:
- còn 1 s → nốt ở cao hơn vạch 4.5 đơn vị;
- còn 0 s → nốt nằm đúng vạch, lúc đó được chấm;
- âm → nốt đã qua vạch và rơi tiếp xuống dưới.

Ví dụ nốt `time = 7.74`:

| Now | Còn lại | y |
|---|---|---|
| 6.24 | 1.5 s | −1.51 + 6.75 = 5.24 (vừa ló khỏi mép trên) |
| 7.24 | 0.5 s | −1.51 + 2.25 = 0.74 |
| 7.74 | 0 | −1.51 → chấm điểm |

---

## 2. Khi nào sinh nốt

Thời gian để nốt rơi từ mép trên màn hình xuống vạch:

```
topY       = camera.y + orthographicSize + spawnMargin = 0 + 5 + 1.5 = 6.5
TravelTime = (topY − hitY) / speed = (6.5 − (−1.51)) / 4.5 ≈ 1.78 s
```

Mỗi frame, game sinh mọi nốt thỏa:

```
note.time ≤ Now + TravelTime
```

Chart đã sắp theo thời gian, nên chỉ cần một chỉ số `_next` chạy dần về phía trước, không phải duyệt lại cả chart.

**Lead-in** (đoạn lặng trước khi nhạc chạy, tính trong `GameSession`):

```
leadIn = max(0.5, TravelTime − nốt_đầu.time + 0.2)
```

Nhờ vậy nốt đầu tiên, dù ở giây 0.3, vẫn kịp rơi từ trên xuống. Trong lead-in, `Now` mang giá trị âm.

---

## 3. Vị trí ngang (x): 6 làn đều nhau

Cao độ trong MIDI → làn (`ChartBuilder` cho `lane` + `column`, `NoteSpawner.ScreenLane` đổi ra làn 0..5 từ trái sang):

| Cao độ | 96 | 97 | 98 | 99 | 100 | 101 |
|---|---|---|---|---|---|---|
| Cột | trái ngoài | trái giữa | trái trong | phải trong | phải giữa | phải ngoài |
| Làn màn hình | 0 | 1 | 2 | 3 | 4 | 5 |

Chiều ngang màn hình chia **6 làn bằng nhau** (theo gói skin nốt: khung 1080 px, mỗi làn 180 px). Nốt nằm giữa làn:

```
halfWidth = orthographicSize × aspect               // 5 × 0.5625 = 2.8125
laneWidth = 2 × halfWidth / 6                       // 0.9375 (= 180 px)
x         = −halfWidth + (giữa + 0.5) × laneWidth + (làn − giữa) × spacing
            // giữa = làn 1 (bên trái) hoặc 4 (bên phải), đứng yên
spacing   = laneWidth × (2 − laneOffset)             // laneOffset mặc định 1 = 6 làn đều; tăng = co vào
```

| Làn | 0 | 1 | 2 | 3 | 4 | 5 |
|---|---|---|---|---|---|---|
| x (world) | −2.34 | −1.41 | −0.47 | 0.47 | 1.41 | 2.34 |
| x (px, từ trái) | 90 | 270 | 450 | 630 | 810 | 990 |

Tile trái chỉ kéo được trong x ∈ [−2.21, −0.60], tile phải trong [0.60, 2.21], nhưng vẫn vào được cả 3 làn của mình (làn rộng 0.94).

**Cỡ ảnh nốt:** ảnh skin vẽ cho làn 180 px, 100 px mỗi đơn vị sprite, nên

```
scale = 100 × laneWidth / 180                        // 0.52
```

Nốt 90 × 104 px chiếm nửa bề rộng làn, ở mọi tỉ lệ màn hình.

---

## 4. Nốt hold

Nốt dài là **một dải liền, đầu bo sẵn** (một ảnh mỗi bên, viền 44 px trên dưới giữ nguyên; phần giữa **lặp** với skin hoa văn, **kéo giãn** với skin màu trơn, chọn ở `NoteSkinConfig ▸ Hold Fill`); không có nốt nhỏ ở đáy.

```
length = max(duration × speed, chiều cao một nốt tap)
đáy dải = y − nửa nốt tap          // đáy dải trùng đáy một nốt tap cùng thời điểm
đỉnh dải = đáy dải + length
```

Trong 3 ảnh, game chọn ảnh có chiều cao gần `length` nhất rồi kéo giãn phần giữa, để hoa văn ít bị méo nhất. Nốt dài là nốt khi `duration > 0.2 s`; nốt tap trong chart dài khoảng 0.12 s.

Khi đang giữ, dải **vẫn rơi bình thường**. Một `SpriteMask` phủ mọi thứ dưới vạch chạm sẽ ẩn phần đã trôi qua vạch (`maskInteraction = VisibleOutsideMask`), nên hoa văn trôi vào tile chứ không bị dồn. Tới `Now ≥ EndTime` thì nốt hoàn thành.

---

## 5. Chấm điểm và thu hồi nốt (`HitJudge`, `NoteSpawner.Step`)

Nốt được **hứng**, không phải chạm. Khi `Now ≥ note.time`, game chấm theo **khoảng cách từ tâm tile tới tâm nốt**:

```
khoảngCách = | x tâm tile của làn − x nốt |
≤ perfectFraction 0.2 × bề rộng tile (0.20)  → Perfect (100 điểm)
≤ catchWidth 1 × bề rộng tile / 2 (0.50)  → Good    (50 điểm)   // tâm nốt trong vùng bắt của tile
còn lại                    → Miss    (mất combo)
```

**Nội suy vị trí tile** (`NoteSpawner.HitDistance`): nốt chạm vạch ở giữa hai frame, nên ngoài vị trí tile hiện tại, game còn tính vị trí tile đúng lúc `note.time` (đi đều từ frame trước tới frame này) và lấy khoảng cách **nhỏ hơn**. Nhờ vậy máy khựng ít bị Miss oan. Chỉ áp dụng lúc nốt chạm vạch, không áp dụng khi đang giữ hold.

Vùng bắt chỉnh bằng `HitJudge.catchWidth`, không phụ thuộc `laneOffset`; giá trị 0.93 ≈ đúng một làn như bản demo của designer. Khi Play và bật Gizmos: khung xanh = vùng bắt, khung vàng = Perfect, vạch trắng = tâm 6 làn.

- Tap hứng được → nốt về pool ngay.
- Hold hứng được → chuyển sang đang giữ; tâm tile ra khỏi vùng bắt trước khi hết nốt → mất combo, phần còn lại **biến mất ngay tại chỗ** trong `NoteView.dropFade` 0.12 s (phần đã ăn vẫn bị che), không hứng lại được.
- Miss (không hứng được từ đầu) → bài dừng và hỏi hồi sinh; hồi sinh thì nốt trượt ngược lên 0.8 s (`NoteSpawner.ShowAt` với giờ bài chạy lùi từ lúc hụt về `note.time − 3`), sau đó đồng hồ `Seek(note.time − 3)` và nốt đơn bị hụt rơi lại; nốt dài bị hụt thì mất luôn; nốt dài tay kia đang giữ thì rơi lại từ đầu (mốc tua = đầu nốt sớm nhất trong số đó − 3 s). Khi tắt `GameSession.missEndsSong`: nốt mờ đi, rơi tiếp; khi đỉnh nốt xuống dưới `bottomY = −5.5` thì về pool. (Chuỗi vỡ khi miss chưa nhập vào project.)

**Ảnh nốt** lấy từ skin đang dùng (`NoteSkinConfig`, chọn ở Customize ▸ Note): bên trái dùng ảnh L, bên phải ảnh R; nốt sao dùng ảnh **Strong** (viền đôi), nốt thường dùng **Small**. Nốt dài là nốt sao thì hiện thêm icon sao ở đáy.

---

## 6. `Now` lấy từ đâu (`SongClock`)

`Now` theo `AudioSettings.dspTime`, đồng hồ của card âm thanh, chứ không cộng `Time.deltaTime`:

```
startDsp = dspTime lúc hẹn nhạc + leadIn          // nhạc phát bằng PlayScheduled(startDsp)
Now      = (dspTime − startDsp) − outputLatency
```

- `dspTime` nhảy theo từng khối dữ liệu âm thanh (buffer), dùng trực tiếp thì nốt bị giật. Vì vậy mỗi frame game cộng `unscaledDeltaTime` rồi kéo nhẹ về đúng `dspTime` (sửa 10% độ lệch mỗi frame). Lệch quá 50 ms thì nhảy thẳng về `dspTime`.
- `outputLatency`: bù độ trễ cho người chơi dùng tai nghe Bluetooth (sau này cho người chơi tự hiệu chỉnh).
- Đo thử bài Believer: đồng hồ bám nhạc lệch dưới 15 ms; thời điểm chấm trễ so với nốt trung bình 8 ms.

---

## 7. Vì sao tính theo thời gian, không cộng `y -= speed × deltaTime`

| Tình huống | Tính theo thời gian | Cộng dồn mỗi frame |
|---|---|---|
| FPS tụt, giật | nốt vẫn đúng chỗ so với nhạc | lệch dần khỏi nhạc |
| Pause | `Now` đứng yên → nốt đứng yên, không cần code thêm | phải dừng từng nốt |
| Hồi sinh, tua lại 3 s | `Seek(Now − 3)` → mọi nốt tự về đúng chỗ | phải đẩy ngược từng nốt |
| Đổi tốc độ | khoảng cách nốt = `Δt × speed`, vẫn chạm vạch đúng nhịp | phải tính lại thời điểm sinh |

---

## 8. Chỉnh ở đâu

Mọi số trên chỉnh được trong Inspector của prefab `Assets/Resources/UI/Screen_Root/Gameplay_Screen.prefab`:

| Component | Field | Mặc định | Tác dụng |
|---|---|---|---|
| `NoteSpawner` | `speed` | 4.5 | tốc độ rơi (nhanh hơn → nốt thưa hơn) |
| `NoteSpawner` | `hitLineOffset` | 0.2 | vạch chạm cao hơn tâm tile bao nhiêu (áp dụng ngay khi đang Play) |
| `NoteSpawner` | `laneOffset` | 1 (0.5–1.5) | co/giãn 2 nốt cạnh quanh nốt giữa mỗi bên: tăng (> 1) = co vào, giảm (< 1) = giãn ra |
| `NoteSpawner` | `artLaneWidth` | 180 | bề rộng làn trong ảnh skin (px), quyết định cỡ ảnh nốt |
| `NoteSpawner` | `spawnMargin` | 1.5 | sinh nốt cao hơn mép trên màn hình bao xa (không đổi lúc nốt chạm vạch) |
| `NoteSpawner` | `screenMargin` | 0.5 | thu hồi nốt miss dưới mép dưới màn hình bao xa |
| `HitJudge` | `perfectFraction` | 0.2 | Perfect khi lệch tâm ≤ tỉ lệ này × bề rộng tile; còn lại trong vùng bắt là Good |
| `HitJudge` | `catchWidth` | 1 (0.2–3) | bề rộng vùng bắt so với bề rộng tile |
| `NoteView` (prefab `Note`) | `alpha` / `missedAlpha` | 0.96 / 0.35 | độ trong của nốt / nốt bị miss |
| `NoteView` (prefab `Note`) | `dropFade` | 0.12 (0–1) | nốt dài bị bỏ dở biến mất trong bao lâu (giây); 0 = mất ngay |
| `SongClock` | `outputLatency` | 0 | bù độ trễ âm thanh |
| `SongClock` | `snapDrift` | 0.05 | lệch bao nhiêu thì nhảy thẳng về đồng hồ âm thanh |
| `GameSession` | `minLeadIn` / `endDelay` | 0.5 / 1 | lặng đầu bài / chờ sau bài trước khi sang Result |
