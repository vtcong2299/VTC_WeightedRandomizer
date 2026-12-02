using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Vtcong.WeightedRandomization
{
	public class WeightedRandomizer<T>
	{
		private readonly List<WeightedChance<T>> elementList;
		private System.Random seededRandom;

		// tổng luôn tính lại từ Weight hiện tại, nên sửa Weight trực tiếp qua ElementList vẫn đúng
		public List<WeightedChance<T>> ElementList => elementList;

		public int Count => elementList.Count;

		/// <summary>Tổng trọng số (chỉ tính trọng số dương).</summary>
		public long TotalWeight
		{
			get
			{
				long total = 0;
				for (int i = 0; i < elementList.Count; i++)
				{
					if (elementList[i].Weight > 0) total += elementList[i].Weight;
				}
				return total;
			}
		}

		/// <param name="maxValue">Số phần tử dự kiến.</param>
		/// <param name="_seed">Khác 0 thì dùng bộ random riêng với seed này (kết quả lặp lại được), không đụng tới UnityEngine.Random.</param>
		public WeightedRandomizer(int maxValue = 10, int _seed = 0)
		{
			elementList = new List<WeightedChance<T>>(maxValue);
			if (_seed != 0) SetSeed(_seed);
		}

		#region Random

		/// <summary>Dùng bộ random riêng với seed này: cùng seed và cùng dữ liệu thì cùng chuỗi kết quả.</summary>
		public void SetSeed(int seed) => seededRandom = new System.Random(seed);

		/// <summary>Quay lại dùng UnityEngine.Random.</summary>
		public void ClearSeed() => seededRandom = null;

		/// <summary>Lấy ngẫu nhiên theo trọng số. Chưa có phần tử nào có trọng số dương thì báo lỗi và trả về default.</summary>
		public T GetRandom()
		{
			if (TryGetRandom(out var value)) return value;

			Debug.LogError($"[WeightedRandomizer<{typeof(T).Name}>] GetRandom khi tổng trọng số bằng 0 ({elementList.Count} phần tử), trả về default.");
			return default;
		}

		/// <summary>Như GetRandom nhưng trả về false thay vì báo lỗi khi tổng trọng số bằng 0.</summary>
		public bool TryGetRandom(out T value)
		{
			long total = TotalWeight;
			if (total <= 0)
			{
				value = default;
				return false;
			}

			long roll = NextLong(total);
			long cumulative = 0;
			for (int i = 0; i < elementList.Count; i++)
			{
				int weight = elementList[i].Weight;
				if (weight <= 0) continue;

				cumulative += weight;
				if (roll < cumulative)
				{
					value = elementList[i].Value;
					return true;
				}
			}

			// chỉ tới được đây khi sai số làm tròn của nhánh double đẩy roll lên đúng bằng tổng
			for (int i = elementList.Count - 1; i >= 0; i--)
			{
				if (elementList[i].Weight > 0)
				{
					value = elementList[i].Value;
					return true;
				}
			}

			value = default;
			return false;
		}

		private long NextLong(long maxExclusive)
		{
			if (maxExclusive <= int.MaxValue)
			{
				int max = (int) maxExclusive;
				return seededRandom != null ? seededRandom.Next(max) : UnityEngine.Random.Range(0, max);
			}

			double unit = seededRandom != null ? seededRandom.NextDouble() : UnityEngine.Random.value;
			return Math.Min((long) (unit * maxExclusive), maxExclusive - 1);
		}

		#endregion

		#region Elements

		public void ClearElementList() => elementList.Clear();

		/// <summary>Thêm phần tử, hoặc đổi trọng số nếu đã có. Trọng số âm được coi là 0 (không bao giờ ra).</summary>
		public void AddOrUpdateValue(T value, int weight)
		{
			if (weight < 0)
			{
				Debug.LogWarning($"[WeightedRandomizer<{typeof(T).Name}>] Trọng số âm ({weight}) của \"{value}\", dùng 0.");
				weight = 0;
			}

			WeightedChance<T> element = TryGetValue(value);
			if (element == null) elementList.Add(new WeightedChance<T>(value, weight));
			else element.Weight = weight;

			AdjustWeight();
		}

		/// <summary>Bỏ phần tử. Trả về false nếu không có.</summary>
		public bool RemoveValue(T value)
		{
			WeightedChance<T> element = TryGetValue(value);
			if (element == null) return false;

			elementList.Remove(element);
			AdjustWeight();
			return true;
		}

		public bool Contains(T value) => TryGetValue(value) != null;

		public int GetWeight(T value)
		{
			WeightedChance<T> element = TryGetValue(value);
			return element == null ? 0 : element.Weight;
		}

		// giữ AdjustedWeight (tổng cộng dồn) cho code cũ còn đọc nó; GetRandom không dùng giá trị này
		private void AdjustWeight()
		{
			long total = 0;
			for (int i = 0; i < elementList.Count; i++)
			{
				if (elementList[i].Weight > 0) total += elementList[i].Weight;
				elementList[i].AdjustedWeight = total;
			}
		}

		private WeightedChance<T> TryGetValue(T value)
		{
			for (int i = 0; i < elementList.Count; i++)
			{
				if (EqualityComparer<T>.Default.Equals(elementList[i].Value, value)) return elementList[i];
			}

			return null;
		}

		#endregion

		#region Percent

		/// <summary>Xác suất ra <paramref name="value"/>, từ 0 tới 1. Không có hoặc tổng trọng số bằng 0 thì trả về 0.</summary>
		public float GetChance(T value)
		{
			long total = TotalWeight;
			int weight = GetWeight(value);
			return total <= 0 || weight <= 0 ? 0f : (float) ((double) weight / total);
		}

		/// <summary>Phần trăm ra <paramref name="value"/>, từ 0 tới 100. Ví dụ trọng số 70/25/5 thì "common" là 70.</summary>
		public float GetPercent(T value) => GetChance(value) * 100f;

		/// <summary>
		/// Phần trăm làm tròn để hiển thị, ví dụ "33.3%". Dùng dấu chấm thập phân bất kể ngôn ngữ máy.
		/// Hiện cả bảng tỉ lệ thì dùng GetPercents(decimals) để tổng các dòng đúng bằng 100%.
		/// </summary>
		public string GetPercentText(T value, int decimals = 1)
		{
			decimals = Mathf.Clamp(decimals, 0, 6);
			double percent = Math.Round(GetChance(value) * 100.0, decimals, MidpointRounding.AwayFromZero);
			return percent.ToString("F" + decimals, CultureInfo.InvariantCulture) + "%";
		}

		/// <summary>Phần trăm của mọi phần tử theo thứ tự đã thêm, chưa làm tròn.</summary>
		public List<(T Value, float Percent)> GetPercents()
		{
			long total = TotalWeight;
			var result = new List<(T Value, float Percent)>(elementList.Count);
			for (int i = 0; i < elementList.Count; i++)
			{
				int weight = elementList[i].Weight;
				float percent = total <= 0 || weight <= 0 ? 0f : (float) (weight * 100.0 / total);
				result.Add((elementList[i].Value, percent));
			}
			return result;
		}

		/// <summary>
		/// Phần trăm của mọi phần tử, làm tròn tới <paramref name="decimals"/> chữ số sao cho tổng đúng bằng 100
		/// (phần dư chia cho các phần tử bị làm tròn xuống nhiều nhất). Ví dụ 3 phần tử bằng nhau, 1 chữ số:
		/// 33.4 / 33.3 / 33.3 thay vì 33.3 / 33.3 / 33.3 = 99.9.
		/// </summary>
		public List<(T Value, float Percent)> GetPercents(int decimals)
		{
			decimals = Mathf.Clamp(decimals, 0, 6);
			long total = TotalWeight;
			var result = new List<(T Value, float Percent)>(elementList.Count);
			if (total <= 0)
			{
				for (int i = 0; i < elementList.Count; i++) result.Add((elementList[i].Value, 0f));
				return result;
			}

			// làm việc theo đơn vị nhỏ nhất (ví dụ 0.1%) để chia phần dư bằng số nguyên
			long scale = 1;
			for (int i = 0; i < decimals; i++) scale *= 10;
			long units = 100 * scale;

			var floors = new long[elementList.Count];
			var remainders = new double[elementList.Count];
			long assigned = 0;
			for (int i = 0; i < elementList.Count; i++)
			{
				int weight = Math.Max(elementList[i].Weight, 0);
				double exact = (double) weight * units / total;
				floors[i] = (long) Math.Floor(exact);
				remainders[i] = exact - floors[i];
				assigned += floors[i];
			}

			var order = new List<int>(elementList.Count);
			for (int i = 0; i < elementList.Count; i++)
			{
				if (elementList[i].Weight > 0) order.Add(i);
			}
			order.Sort((a, b) => remainders[b].CompareTo(remainders[a]) != 0 ? remainders[b].CompareTo(remainders[a]) : a.CompareTo(b));
			for (int k = 0; k < order.Count && assigned < units; k++, assigned++) floors[order[k]]++;

			for (int i = 0; i < elementList.Count; i++) result.Add((elementList[i].Value, (float) ((double) floors[i] / scale)));
			return result;
		}

		[Obsolete("Dùng GetPercent.")]
		public float GetPerson(T value) => GetPercent(value);

		#endregion
	}
}
