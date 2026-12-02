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
