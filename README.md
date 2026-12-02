# VTC Weighted Randomizer

Random có trọng số: `WeightedRandomizer<T>` chọn ngẫu nhiên một giá trị theo trọng số của nó.

## Cài đặt

Unity > **Window > Package Manager > + > Add package from git URL**:

```
https://github.com/vtcong2299/VTC_WeightedRandomizer.git
```

Không phụ thuộc package nào khác. Assembly runtime: `vtcong.weightedrandomizer.runtime`.

## Cập nhật

Mỗi lần mở Unity Editor, package kiểm tra tất cả các package `com.vtcong.*` đang cài qua git URL.
Có bản mới hơn trên GitHub thì hiện hộp thoại: **Cập nhật**, **Để sau** hoặc **Bỏ qua bản này**.
Cài bằng git URL **không gắn tag** để nút Update của Package Manager lấy được bản mới.

## Dùng

```csharp
using Vtcong.WeightedRandomization;

var randomizer = new WeightedRandomizer<string>();
randomizer.AddOrUpdateValue("common", 70);
randomizer.AddOrUpdateValue("rare", 25);
randomizer.AddOrUpdateValue("epic", 5);
var reward = randomizer.GetRandom();
```

### Xem tỉ lệ phần trăm

```csharp
randomizer.GetPercent("rare");        // 25 (0..100)
randomizer.GetChance("rare");         // 0.25 (0..1)
randomizer.GetPercentText("epic");    // "5.0%" (luôn dấu chấm thập phân)

// cả bảng, làm tròn 1 chữ số, tổng luôn đúng 100: dùng để hiện bảng tỉ lệ rơi đồ
foreach (var (value, percent) in randomizer.GetPercents(1))
    Debug.Log($"{value}: {percent}%");
```

`GetPercents()` không tham số trả về phần trăm chưa làm tròn. Với 3 phần tử bằng nhau,
`GetPercents(1)` ra 33.4 / 33.3 / 33.3 thay vì 33.3 × 3 = 99.9.

### Lưu ý

- Trọng số âm được coi là 0 (kèm cảnh báo): phần tử đó không bao giờ ra.
- Tổng trọng số bằng 0 thì `GetRandom` báo lỗi và trả về `default`; `TryGetRandom(out value)` trả
  về false mà không báo lỗi.
- Seed (`new WeightedRandomizer<T>(10, seed)` hoặc `SetSeed`) dùng bộ random riêng: cùng seed và
  cùng dữ liệu thì cùng chuỗi kết quả, không ảnh hưởng `UnityEngine.Random` của game.
  `ClearSeed()` để quay lại `UnityEngine.Random`.
- Tổng trọng số tính bằng `long` nên không tràn khi trọng số lớn. Sửa `Weight` trực tiếp qua
  `ElementList` vẫn được tính đúng.
- Thêm/bỏ phần tử: `AddOrUpdateValue`, `RemoveValue`, `Contains`, `ClearElementList`.
