# Kiến trúc: Hệ thống theo dõi trạng thái hoạt động (Realtime Presence Tracking)

Tài liệu này phân tích các giải pháp kiến trúc để theo dõi trạng thái hoạt động của người chơi theo thời gian thực.

---

## 1. Logic điều phối trạng thái

Hệ thống có **3 trạng thái** phân biệt rõ ràng về nguồn kích hoạt:

| Trạng thái | Trigger | `CurrentGameId` | Ghi chú |
|---|---|---|---|
| `Online` | User kết nối WebSocket/SignalR | `null` | Đang ở sảnh chính, chưa vào game |
| `InMatch` | Match bắt đầu (sự kiện từ Match domain) | `= matchId` | Tương tự Riot: client join match → set InMatch |
| `Away` | Heartbeat vẫn có nhưng không tương tác | `null` | Tùy chọn, có thể bỏ qua phase đầu |
| `Offline` | Mất kết nối / Timeout heartbeat / Logout | `null` | Ghi `LastSeenAt` |

> **Lưu ý thiết kế quan trọng:**
> - `GoOnline()` → **chỉ** set `Online`. KHÔNG xử lý InMatch ở đây.
> - `JoinMatch(matchId)` → kích hoạt riêng khi Match domain xác nhận match bắt đầu.
> - `GoOffline()` → kích hoạt khi disconnect hoặc heartbeat timeout.
> - **Không có luồng**: `GoOnline(gameId)` — thiết kế này sai, trộn lẫn 2 sự kiện khác nhau.

**Sơ đồ chuyển trạng thái:**

```
[Offline] ──connect──> [Online] ──match start──> [InMatch]
                          ↑                           │
                          └──────match end────────────┘
    ↑                     │
    └──timeout/logout──────┘
```

---

## 2. Phân tích 3 giải pháp kiến trúc

### Giải pháp 1: Database thuần túy (RDBMS Only)

Mỗi heartbeat → UPDATE thẳng xuống bảng `presences`. Background Worker quét định kỳ để set Offline khi timeout.

```
[ Client ] ──Ping 15s──> [ API/Hub ] ──UPDATE──> [ PostgreSQL: presences ]
                                                          ↑
                              [ Background Worker: quét timeout mỗi 30s ]
```

| | |
|---|---|
| ✅ Ưu điểm | Đơn giản, không cần hạ tầng thêm, dữ liệu nhất quán (ACID) |
| ❌ Nhược điểm | I/O DB cao khi nhiều CCU, Worker quét tốn CPU |
| 📌 Phù hợp | Dự án nhỏ, CCU < 1,000 — **lựa chọn cho Spielhub giai đoạn đầu** |

---

### Giải pháp 2: Redis Only (In-Memory với TTL)

Mỗi heartbeat → SET Key Redis kèm TTL 45s. Key tự xóa khi hết TTL = Offline tự động.

```
[ Client ] ──Ping 15s──> [ API/Hub ] ──SET + TTL──> [ Redis ]
                                                    Key: "presence:user_123"
                                                    Value: { status, gameId }
                                                    TTL: 45s (tự reset mỗi ping)
```

| | |
|---|---|
| ✅ Ưu điểm | Cực nhanh, TTL tự dọn Offline, không đánh DB |
| ❌ Nhược điểm | Mất `LastSeenAt` lịch sử, Redis restart thì mất toàn bộ state |
| 📌 Phù hợp | Khi CCU > 5,000 và không cần lịch sử lâu dài |

---

### Giải pháp 3: Hybrid (Redis + RDBMS qua Message Queue)

Redis xử lý realtime. Queue gom sự kiện rồi Worker ghi DB theo batch.

```
[ Client ] ──Ping──> [ API/Hub ]
                          │
                 ┌────────┴────────┐
                 ↓                 ↓
            [ Redis ]         [ Message Queue ]
          (Realtime TTL)      (RabbitMQ/Kafka)
                                   │
                          [ Background Worker ]
                                   │ (batch UPDATE)
                                   ↓
                          [ PostgreSQL ] ─ chỉ cập nhật LastSeenAt
```

| | |
|---|---|
| ✅ Ưu điểm | Tối ưu nhất: realtime nhanh + lịch sử bền vững |
| ❌ Nhược điểm | Phức tạp nhất, cần maintain Redis + Queue + Worker |
| 📌 Phù hợp | Scale lớn, CCU > 10,000 |

---

## 3. Lựa chọn cho Spielhub (giai đoạn hiện tại)

> **→ Dùng Giải pháp 1 (RDBMS Only)**

**Lý do:**
- Spielhub đang ở giai đoạn xây dựng và học tập. Chưa cần optimize cho scale lớn.
- Không phải cài thêm Redis hay Message Queue vào hạ tầng.
- Bảng `presences` đã được thiết kế sẵn với Upsert pattern — đúng cho cách tiếp cận này.
- Khi cần nâng cấp lên Hybrid, chỉ cần thêm tầng Redis phía trước mà không cần đổi DB schema.

**Cách triển khai thực tế:**
1. Client gửi Ping qua SignalR Hub mỗi **15 giây**.
2. Hub gọi `PresenceService.Heartbeat(userId)` → Upsert bảng `presences` (set `Status = Online`, cập nhật `UpdatedAt`).
3. Background `PresenceCleanupWorker` chạy mỗi **30 giây**, query: `WHERE UpdatedAt < UtcNow - 45s AND Status != Offline` → set `Status = Offline` và ghi `LastSeenAt`.
4. Khi Match bắt đầu (từ Match domain) → `PresenceService.SetInMatch(userId, matchId)`.
5. Khi Match kết thúc → `PresenceService.SetOnline(userId)`.

---

## 4. Ghi chú về thiết kế Entity `Presence`

Không nên để method `GoOnline(long? currentGameId)` nhận `currentGameId` như tham số, vì:
- `GoOnline` và `JoinMatch` là **2 sự kiện nghiệp vụ hoàn toàn khác nhau**.
- Trộn lẫn chúng vào 1 method → logic không rõ ràng, khó test, khó maintain.

**Cách đúng — tách riêng method:**
```csharp
public void GoOnline()              // Chỉ khi connect → set Online
public void JoinMatch(long matchId) // Khi match start → set InMatch + ghi CurrentGameId
public void LeaveMatch()            // Khi match end → trở về Online, clear CurrentGameId
public void GoOffline()             // Khi disconnect/timeout → set Offline + ghi LastSeenAt
```
