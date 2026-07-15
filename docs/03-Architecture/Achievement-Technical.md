
# Tài Liệu Tham Khảo Kĩ Thuật: Hệ Thống Thành Tựu (Achievement & Stats System)

## 1. Tổng Quan Kiến Trúc (Architectural Context)
Hệ thống Thành tựu hoạt động theo mô hình **Platform-as-a-Service (PaaS)** tương tự như Steamworks API. Nhằm mục đích phục vụ mô hình Nền tảng mở (Open Platform) cho các Custom Game, toàn bộ logic tính toán gameplay được phân tách hoàn toàn khỏi Server Core (Separation of Concerns).

### Nguyên Tắc Thiết Kế Cốt Lõi:
1. **Schema-Driven UI:** Thuộc tính mô tả văn bản (`criteria`) chỉ phục vụ mục đích hiển thị trên giao diện (Next.js UX). Backend Core không tự động parse hoặc biên dịch chuỗi tự do này.
2. **Event-Driven & Async Processing:** Mọi yêu cầu ghi nhận dữ liệu từ Custom Game gửi về được xử lý thông qua hàng đợi phi tuần tự (In-Memory Channel/Background Queue) nhằm giải phóng tài nguyên lập tức cho Game Client, duy trì FPS ổn định cho người chơi.
3. **Client-Reported & Server-Validated:** Trò chơi chủ động tính toán mốc và phát lệnh kích hoạt, tuy nhiên Server Core sẽ chịu trách nhiệm xác thực tính toàn vẹn của dữ liệu thông qua cơ chế mật mã học (Cryptographic Signature) trước khi lưu trữ vào Database.

---

## 2. Mô Hình Dữ Liệu (Domain Models Configuration)
Để chuẩn hóa quy trình, cấu trúc thực thể trong cơ sở dữ liệu phân rã thành các trường mang tính định danh bằng Mã (Code-based key) thay cho văn bản tự do:

``` text
[Game] 1 ------ * [Achievement] 1 ------ * [UserAchievement]
                        | (Sở hữu)                 | (Liên kết tự động)
                        v                          v
                [UserStat] * ----------------- + (StatKey)
```

* **Game (Danh mục Trò chơi):** Quản lý định danh `GameId` (bigint) và chuỗi mã bí mật `SecretApiKey` cấp riêng cho nhà phát triển để ký số (Sign Request).
* **Achievement (Danh mục Thành tựu):** Định nghĩa sẵn danh sách phần thưởng do Dev tạo trên Game Hub. Sử dụng `AchievementKey` (Chuỗi Unique) để ánh xạ với lệnh từ API.
  * *Mở khóa tích lũy (Progressive):* Liên kết qua cặp trường (`TargetStatKey`, `ThresholdValue`) để tự động mở khóa khi số liệu tích lũy đạt ngưỡng.
* **UserStat (Số liệu Tích lũy):** Lưu trữ giá trị số nguyên (`CurrentValue`) của từng người chơi theo từng loại chỉ số của trò chơi đó (Ví dụ: Số quái đã giết, số trận đã thắng).
* **UserAchievement (Trạng thái Sở hữu):** Bản ghi đánh dấu mối quan hệ Nhiều-Nhiều giữa Người chơi và Thành tựu, lưu vết thời gian mở khóa (`UnlockedAt`).

---

## 3. Luồng Xử Lý Hệ Thống (System Sequence Diagrams)

Hệ thống hỗ trợ 2 quy trình kích hoạt thành tựu độc lập: **Kích hoạt Trực tiếp (Direct Unlock)** và **Tích lũy Số liệu (Progressive Stat)**.

### Luồng 1: Kích Hoạt Trực Tiếp (Direct Unlock)
Áp dụng cho các thành tựu mang tính hành động tức thời xảy ra trong Game (Ví dụ: Khám phá phòng bí mật, hạ Boss không mất máu). Game tự tính toán và ra lệnh ép mở khóa trực tiếp sang Server Hub.

```mermaid
sequenceDiagram
    autonumber
    participant CG as Custom Game (Client/Server)
    participant GW as API Gateway (Steam Clone)
    participant BQ as Background Queue (Channel)
    participant BS as Achievement Worker
    participant DB as Database (EF Core)
    participant UI as Next.js Web Hub (SignalR)

    CG->>GW: POST /api/v1/achievements/unlock (Payload + X-Game-Sign)
    Note over GW: Xác thực ApiKey & Chữ ký HMAC-SHA256
    alt Chữ ký không hợp lệ / Sai Token
        GW-->>CG: Trả về 403 Forbid / 401 Unauthorized
    else Hợp lệ
        GW->>BQ: Đẩy Event (UserId, GameId, AchievementKey, Timestamp)
        GW-->>CG: Trả về 202 Accepted (Giải phóng kết nối mạng cho Game)
    end

    critical Xử lý bất đồng bộ ngầm (Background Worker)
        BQ->>BS: Tiêu thụ (Consume) Event từ Queue
        BS->>DB: Kiểm tra trạng thái sở hữu (UserAchievements)
        alt Đã sở hữu từ trước
            Note over BS: Hủy bỏ Event (Idempotent)
        else Chưa sở hữu
            BS->>DB: Insert bản ghi mới vào UserAchievements
            BS->>UI: Phát tín hiệu WebSocket (OnAchievementUnlocked) qua SignalR
        end
    end
```

### Luồng 2: Tích Lũy Số Liệu (Progressive Stat & Auto-Unlock)
Áp dụng cho các thành tựu dạng lũy tiến (Ví dụ: Thắng 100 trận, Giết 500 quái). Game không cần quan tâm điều kiện của thành tựu, chỉ cần liên tục báo cáo số liệu tăng thêm lên Hub.

```mermaid
sequenceDiagram
    autonumber
    participant CG as Custom Game (Client/Server)
    participant GW as API Gateway (Steam Clone)
    participant BQ as Background Queue (Channel)
    participant BS as Stat Processor Worker
    participant DB as Database (EF Core)
    participant UI as Next.js Web Hub (SignalR)

    CG->>GW: POST /api/v1/stats/increment (StatKey, IncrementValue)
    Note over GW: Xác thực ApiKey & Chữ ký HMAC-SHA256
    GW->>BQ: Đẩy StatIncrementEvent vào Queue
    GW-->>CG: Trả về 202 Accepted

    critical Xử lý cộng dồn và Quét ngưỡng (Threshold Checking)
        BQ->>BS: Tiêu thụ StatIncrementEvent từ Queue
        BS->>DB: Cập nhật cộng dồn CurrentValue trong bảng UserStats
        BS->>DB: Truy vấn các Achievement liên kết với StatKey này
        loop Từng Achievement tìm thấy
            BS->>DB: Kiểm tra (UserAchievements.Any && CurrentValue >= ThresholdValue)
            alt Thỏa mãn ngưỡng và chưa sở hữu
                BS->>DB: Ghi nhận mở khóa (Insert UserAchievements)
                BS->>UI: Phát tín hiệu Real-time báo hiệu lên giao diện Next.js
            end
        end
    end
```

---

## 4. Hợp Đồng Tích Hợp Hệ Thống (Integration Contracts)

Mọi Custom Game muốn giao tiếp trực tiếp ngược lại Server Hub phải tuân thủ nghiêm ngặt giao thức bảo mật sau để ngăn chặn tình trạng giả mạo gói tin (Request Spoofing) hoặc tấn công lặp lại (Replay Attacks).

### 4.1. Quy Tắc Tạo Chữ Ký Số (Request Signing Protocol)
1. **Chuỗi dữ liệu thô (Raw String Concatenation):** Gộp toàn bộ các trường dữ liệu thiết yếu thành một chuỗi viết liền, không sử dụng ký tự phân tách:
   RawString = UserId + AchievementKey/StatKey + Timestamp
2. **Thuật toán băm (Hashing Algorithm):** Sử dụng thuật toán mã hóa `HMAC-SHA256`. Khóa dùng để băm (Secret Key) chính là chuỗi `SecretApiKey` được cấp riêng cho từng trò chơi trên hệ thống quản trị Game Hub.
3. **Định dạng kết quả (Output Format):** Chuỗi đầu ra của mã băm phải được chuyển đổi sang định dạng Hex chuỗi viết thường (Lowercase Hexadecimal String), truyền qua Header `X-Game-Sign`.

### 4.2. Cấu Trúc Đầu Chặn API (API Specifications)

#### Endpoint 1: Kích hoạt trực tiếp Thành tựu
* **Phương thức:** `POST`
* **Đường dẫn:** `/api/v1/achievements/unlock`
* **Headers Bắt Buộc:**
  * `X-Game-Id`: Định danh GUID của trò chơi.
  * `X-Game-Sign`: Chuỗi mã băm bảo mật (Signature).
* **Cấu trúc Thân bài (JSON Body):**
```json
{
  "user_id": "long (bigint ID của người chơi)",
  "achievement_key": "string (Ví dụ: ACH_WIN_FIRST_MATCH)",
  "timestamp": "long (Unix Epoch time tính bằng giây)"
}
```

#### Endpoint 2: Cộng dồn Số liệu thống kê
* **Phương thức:** `POST`
* **Đường dẫn:** `/api/v1/stats/increment`
* **Headers Bắt Buộc:** Tương tự như Endpoint 1.
* **Cấu trúc Thân bài (JSON Body):**
```json
{
  "user_id": "long (bigint ID của người chơi)",
  "stat_key": "string (Ví dụ: stat_total_kills)",
  "increment_value": "int (Giá trị số nguyên tăng thêm, ví dụ: 1)",
  "timestamp": "long (Unix Epoch time tính bằng giây)"
}
```

---

## 5. Chính Sách Xử Lý Lỗi & Phòng Vệ (Exception & Security Defense)

### 5.1. Chống Tấn Công Lặp Lại (Replay Attack Mitigation)
Để ngăn chặn hacker đánh cắp một gói tin hợp lệ (đã có chữ ký đúng) và gửi lại nhiều lần lên Server trong tương lai:
* Server tiến hành giải mã trường `timestamp` bên trong JSON Payload.
* So sánh thời gian của Request với thời gian thực tế của hệ thống (UTC).
* **Quy chuẩn phòng vệ:** Nếu khoảng chênh lệch thời gian vượt quá 5 phút (chênh lệch lớn hơn 300 giây), Server lập tức hủy bỏ yêu cầu và trả về lỗi `400 Bad Request`.

### 5.2. Chính Sách Khôi Phục (Retry Policy & Idempotency)
* **Tính bất biến (Idempotency):** Với luồng xử lý nền, nếu một Event trùng lặp bị gửi lên nhiều lần, hàm kiểm tra sở hữu tại tầng Worker sẽ phát hiện trạng thái đã mở khóa trong Database để ngắt luồng xử lý sớm, tránh trùng lặp bản ghi và tránh spam thông báo trùng lên UI Next.js.
* **Lỗi Hạ Tầng Tạm Thời (Transient Faults):** Trong trường hợp Database hoặc Server SignalR gặp sự cố gián đoạn kết nối, hệ thống Hàng đợi nền (Background Queue) áp dụng chính sách thử lại tối đa 3 lần theo thuật toán lũy tiến thời gian (Exponential Backoff). 
* **Dead Letter Queue (DLQ):** Nếu vượt quá 3 lần thử lại thất bại, Event tự động được chuyển dịch sang phân vùng lỗi (DLQ) phục vụ mục đích kiểm tra và khôi phục thủ công từ Quản trị viên hệ thống, đảm bảo không làm mất dữ liệu thành tựu của người chơi.