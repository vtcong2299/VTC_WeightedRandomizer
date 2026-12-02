# Changelog

Tất cả thay đổi đáng chú ý của VTC Weighted Randomizer được ghi ở đây.
Định dạng theo [Keep a Changelog](https://keepachangelog.com/vi/1.1.0/),
đánh số theo [Semantic Versioning](https://semver.org/lang/vi/).

## [2.0.0] - 2026-12-02

### Removed
- `GetPerson`. Dùng `GetPercent`, cho cùng kết quả (0..100).

## [1.1.0] - 2026-12-02

### Added
- `GetPercent` (0..100), `GetChance` (0..1), `GetPercentText` ("5.0%"), `GetPercents()` cho cả bảng và
  `GetPercents(decimals)` làm tròn sao cho tổng đúng 100.
- `TryGetRandom`, `RemoveValue`, `Contains`, `Count`, `TotalWeight`, `ClearSeed`.

### Changed
- Seed dùng bộ random riêng (`System.Random`), không còn gọi `Random.InitState` làm đổi random của cả
  game. `SetSeed` giờ có tác dụng.
- Trọng số âm được coi là 0 kèm cảnh báo. Tổng trọng số bằng 0 thì `GetRandom` báo lỗi.
- `GetPerson` chuyển thành `[Obsolete]`, dùng `GetPercent`.

### Fixed
- Trọng số âm làm phần tử khác không bao giờ được chọn và `GetPerson` ra số âm.
- Tổng trọng số cộng bằng `int` và lưu bằng `float`, sai hoặc tràn khi trọng số lớn.
- Sửa `Weight` qua `ElementList` không cập nhật tổng, kết quả random sai.

## [1.0.1] - 2026-12-02

### Fixed
- Bộ tự cập nhật lấy git URL từ chính package đã cài thay cho danh sách ghi cứng, nên nhận ra mọi
  package `com.vtcong.*` cài qua GitHub, kể cả package mới như VTC UI.

## [1.0.0] - 2026-12-02

### Added
- Tách từ VTC Core 1.1.1 thành package riêng. Namespace, tên class và GUID của script giữ nguyên.
