using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;

namespace LBoL.Base.Extensions;

public static class CollectionsExtensions
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool Empty<T>(this IReadOnlyCollection<T> collection)
	{
		return collection.Count == 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool NotEmpty<T>(this IReadOnlyCollection<T> collection)
	{
		return collection.Count > 0;
	}

	public static IEnumerable<(int index, T elem)> WithIndices<T>(this IEnumerable<T> source)
	{
		int i = 0;
		foreach (T item in source)
		{
			yield return (index: i++, elem: item);
		}
	}

	public static void Shuffle<T>(this IList<T> list, Func<int, int, int> rand)
	{
		int count = list.Count;
		while (count-- > 0)
		{
			int num = rand(0, count);
			int index = num;
			int index2 = count;
			T val = list[count];
			T val2 = list[num];
			T val3 = (list[index] = val);
			val3 = (list[index2] = val2);
		}
	}

	public static void Shuffle<T>(this IList<T> list, RandomGen rand)
	{
		list.Shuffle(rand.NextInt);
	}

	[return: MaybeNull]
	public static T SampleOrDefault<T>(this IEnumerable<T> source, Func<int, int, int> rand)
	{
		if (source is IReadOnlyList<T> readOnlyList)
		{
			if (readOnlyList.Count == 0)
			{
				return default;
			}
			return readOnlyList[rand(0, readOnlyList.Count - 1)];
		}
		using IEnumerator<T> enumerator = source.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			return default;
		}
		T current = enumerator.Current;
		int num = 0;
		while (enumerator.MoveNext())
		{
			num++;
			if (rand(0, num) == 0)
			{
				current = enumerator.Current;
			}
		}
		return current;
	}

	[return: MaybeNull]
	public static T SampleOrDefault<T>(this IEnumerable<T> source, RandomGen rand)
	{
		return source.SampleOrDefault(rand.NextInt);
	}

	public static T Sample<T>(this IEnumerable<T> source, Func<int, int, int> rand)
	{
		if (source is IReadOnlyList<T> readOnlyList)
		{
			if (readOnlyList.Count == 0)
			{
				throw new ArgumentException("Cannot sample from empty source");
			}
			return readOnlyList[rand(0, readOnlyList.Count - 1)];
		}
		using IEnumerator<T> enumerator = source.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			throw new ArgumentException("Cannot sample from empty source");
		}
		T current = enumerator.Current;
		int num = 0;
		while (enumerator.MoveNext())
		{
			num++;
			if (rand(0, num) == 0)
			{
				current = enumerator.Current;
			}
		}
		return current;
	}

	public static T Sample<T>(this IEnumerable<T> source, RandomGen rand)
	{
		return source.Sample(rand.NextInt);
	}

	public static T[] SampleManyOrAll<T>(this IEnumerable<T> source, int count, Func<int, int, int> rand)
	{
		if (count < 0)
		{
			throw new ArgumentException("Count for SampleMany should not be negative", "count");
		}
		if (count == 0)
		{
			return Array.Empty<T>();
		}
		T[] array = new T[count];
		using IEnumerator<T> enumerator = source.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			return Array.Empty<T>();
		}
		array[0] = enumerator.Current;
		for (int i = 1; i < count; i++)
		{
			if (!enumerator.MoveNext())
			{
				return array.Take(i).ToArray();
			}
			array[i] = enumerator.Current;
			int num = rand(0, i);
			if (i != num)
			{
				T[] array2 = array;
				int num2 = i;
				T[] array3 = array;
				int num3 = num;
				T val = array[num];
				T val2 = array[i];
				array2[num2] = val;
				array3[num3] = val2;
			}
		}
		int num4 = count;
		while (enumerator.MoveNext())
		{
			int num5 = rand(0, num4);
			if (num5 < count)
			{
				array[num5] = enumerator.Current;
			}
			num4++;
		}
		return array;
	}

	public static T[] SampleManyOrAll<T>(this IEnumerable<T> source, int count, RandomGen rng)
	{
		return source.SampleManyOrAll(count, rng.NextInt);
	}

	public static T[] SampleMany<T>(this IEnumerable<T> source, int count, Func<int, int, int> rand)
	{
		if (count < 0)
		{
			throw new ArgumentException("Count for SampleMany should not be negative", "count");
		}
		if (count == 0)
		{
			return Array.Empty<T>();
		}
		T[] array = new T[count];
		using IEnumerator<T> enumerator = source.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			throw new ArgumentException($"Elements not enough for SampleMany({count})");
		}
		array[0] = enumerator.Current;
		for (int i = 1; i < count; i++)
		{
			if (!enumerator.MoveNext())
			{
				throw new ArgumentException($"Elements not enough for SampleMany({count})");
			}
			array[i] = enumerator.Current;
			int num = rand(0, i);
			if (i != num)
			{
				T[] array2 = array;
				int num2 = i;
				T[] array3 = array;
				int num3 = num;
				T val = array[num];
				T val2 = array[i];
				array2[num2] = val;
				array3[num3] = val2;
			}
		}
		int num4 = count;
		while (enumerator.MoveNext())
		{
			int num5 = rand(0, num4);
			if (num5 < count)
			{
				array[num5] = enumerator.Current;
			}
			num4++;
		}
		return array;
	}

	public static T[] SampleMany<T>(this IEnumerable<T> source, int count, RandomGen rng)
	{
		return source.SampleMany(count, rng.NextInt);
	}

	public static int IndexOf<T>(this IReadOnlyList<T> list, T elem)
	{
		EqualityComparer<T> equalityComparer = EqualityComparer<T>.Default;
		for (int i = 0; i < list.Count; i++)
		{
			if (equalityComparer.Equals(list[i], elem))
			{
				return i;
			}
		}
		return -1;
	}

	public static T TryGetValue<T>(this T[] array, int index)
	{
		if (index < 0 || index >= array.Length)
		{
			return default;
		}
		return array[index];
	}

	public static bool TryGetValue<T>(this T[] array, int index, out T result)
	{
		if (index >= 0 && index < array.Length)
		{
			result = array[index];
			return true;
		}
		result = default;
		return false;
	}

	public static void TrySetValue<T>(this T[] array, int index, T value)
	{
		if (index >= 0 && index < array.Length)
		{
			array[index] = value;
		}
	}

	public static T TryGetValue<T>(this IReadOnlyList<T> list, int index)
	{
		if (index < 0 || index >= list.Count)
		{
			return default;
		}
		return list[index];
	}

	public static bool TryGetValue<T>(this IReadOnlyList<T> list, int index, out T result)
	{
		if (index >= 0 && index < list.Count)
		{
			result = list[index];
			return true;
		}
		result = default;
		return false;
	}

	public static void TrySetValue<T>(this IList<T> list, int index, T value)
	{
		if (index >= 0 && index < list.Count)
		{
			list[index] = value;
		}
	}

	public static TValue GetValueOrDefault<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key, TValue defaultValue = default(TValue))
	{
		if (!dictionary.TryGetValue(key, out var value))
		{
			return defaultValue;
		}
		return value;
	}

	public static IEnumerable<(T1, T2)> Zip<T1, T2>(this IEnumerable<T1> seq1, IEnumerable<T2> seq2)
	{
		using IEnumerator<T1> iter1 = seq1.GetEnumerator();
		using IEnumerator<T2> iter2 = seq2.GetEnumerator();
		while (iter1.MoveNext() && iter2.MoveNext())
		{
			yield return (iter1.Current, iter2.Current);
		}
	}

	public static IEnumerable<(T1, T2, T3)> Zip<T1, T2, T3>(this IEnumerable<T1> seq1, IEnumerable<T2> seq2, IEnumerable<T3> seq3)
	{
		using IEnumerator<T1> iter1 = seq1.GetEnumerator();
		using IEnumerator<T2> iter2 = seq2.GetEnumerator();
		using IEnumerator<T3> iter3 = seq3.GetEnumerator();
		while (iter1.MoveNext() && iter2.MoveNext() && iter3.MoveNext())
		{
			yield return (iter1.Current, iter2.Current, iter3.Current);
		}
	}

	public static IEnumerable<int> AsEnumerable(this Range range)
	{
		if (range.Start.IsFromEnd || range.End.IsFromEnd)
		{
			throw new ArgumentException($"Cannot enumerate range {range}");
		}
		int value = range.Start.Value;
		int value2 = range.End.Value;
		int num = value;
		int end = value2;
		if (num > end)
		{
			throw new ArgumentException($"Cannot enumerate range {range}");
		}
		for (int elem = num; elem < end; elem = value2)
		{
			yield return elem;
			value2 = elem + 1;
		}
	}

	public static IEnumerable<(int, int)> Zip(this Range range1, Range range2)
	{
		if (range1.Start.IsFromEnd || range2.Start.IsFromEnd || range1.End.IsFromEnd || range2.End.IsFromEnd)
		{
			throw new ArgumentException($"Cannot zip range {range1} and {range2}");
		}
		int value = range1.Start.Value;
		int value2 = range2.Start.Value;
		int value3 = range1.End.Value;
		int value4 = range2.End.Value;
		int start1 = value;
		int start2 = value2;
		int num = value3;
		int num2 = value4;
		if (start1 > num || start2 > num2)
		{
			throw new ArgumentException($"Cannot zip range {range1} and {range2}");
		}
		int count = Math.Min(num - start1, num2 - start2);
		for (int i = 0; i < count; i = value3)
		{
			yield return (start1 + i, start2 + i);
			value3 = i + 1;
		}
	}

	private static T ExtremaByEnumerator<T, TKey>(IEnumerable<T> source, Func<T, TKey> selector, Func<TKey, TKey, int> comparer, bool returnDefault)
	{
		using IEnumerator<T> enumerator = source.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			if (returnDefault)
			{
				return default;
			}
			throw new InvalidOperationException("Sequence is empty");
		}
		T val = enumerator.Current;
		TKey arg = selector(val);
		while (enumerator.MoveNext())
		{
			T current = enumerator.Current;
			TKey val2 = selector(current);
			if (comparer(arg, val2) < 0)
			{
				val = current;
				arg = val2;
			}
		}
		return val;
	}

	private static T ExtremaBy<T, TKey>(this IEnumerable<T> source, Func<T, TKey> selector, Func<TKey, TKey, int> comparer, bool returnDefault)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (selector == null)
		{
			throw new ArgumentNullException("selector");
		}
		if (comparer == null)
		{
			throw new ArgumentNullException("comparer");
		}
		return ExtremaByEnumerator(source, selector, comparer, returnDefault);
	}

	public static T MaxBy<T, TKey>(this IEnumerable<T> source, Func<T, TKey> selector, IComparer<TKey> comparer)
	{
		return source.ExtremaBy(selector, comparer.Compare, returnDefault: false);
	}

	public static T MaxBy<T, TKey>(this IEnumerable<T> source, Func<T, TKey> selector)
	{
		return source.MaxBy(selector, Comparer<TKey>.Default);
	}

	public static T MaxByOrDefault<T, TKey>(this IEnumerable<T> source, Func<T, TKey> selector, IComparer<TKey> comparer)
	{
		return source.ExtremaBy(selector, comparer.Compare, returnDefault: true);
	}

	public static T MaxByOrDefault<T, TKey>(this IEnumerable<T> source, Func<T, TKey> selector)
	{
		return source.MaxByOrDefault(selector, Comparer<TKey>.Default);
	}

	public static T MinBy<T, TKey>(this IEnumerable<T> source, Func<T, TKey> selector, IComparer<TKey> comparer)
	{
		return source.ExtremaBy(selector, (TKey a, TKey b) => -Math.Sign(comparer.Compare(a, b)), returnDefault: false);
	}

	public static T MinBy<T, TKey>(this IEnumerable<T> source, Func<T, TKey> selector)
	{
		return source.MinBy(selector, Comparer<TKey>.Default);
	}

	public static T MinByOrDefault<T, TKey>(this IEnumerable<T> source, Func<T, TKey> selector, IComparer<TKey> comparer)
	{
		return source.ExtremaBy(selector, (TKey a, TKey b) => -Math.Sign(comparer.Compare(a, b)), returnDefault: true);
	}

	public static T MinByOrDefault<T, TKey>(this IEnumerable<T> source, Func<T, TKey> selector)
	{
		return source.MinByOrDefault(selector, Comparer<TKey>.Default);
	}

	public static ReadOnlyCollection<T> AsReadOnly<T>(this T[] array)
	{
		return Array.AsReadOnly(array);
	}

	public static int LowerBound<T, TKey>(this IReadOnlyList<T> source, TKey key, Func<T, TKey> keySelector, IComparer<TKey> keyComparer)
	{
		int num = 0;
		int num2 = source.Count;
		while (num != num2)
		{
			int num3 = (num + num2) / 2;
			if (keyComparer.Compare(key, keySelector(source[num3])) <= 0)
			{
				num2 = num3;
			}
			else
			{
				num = num3 + 1;
			}
		}
		return num;
	}

	public static int LowerBound<T, TKey>(this IReadOnlyList<T> source, TKey key, Func<T, TKey> keySelector, Comparison<TKey> keyComparison)
	{
		return source.LowerBound(key, keySelector, Comparer<TKey>.Create(keyComparison));
	}

	public static int LowerBound<T, TKey>(this IReadOnlyList<T> source, TKey key, Func<T, TKey> keySelector)
	{
		return source.LowerBound(key, keySelector, Comparer<TKey>.Default);
	}

	public static int LowerBound<T>(this IReadOnlyList<T> source, T value, IComparer<T> comparer)
	{
		int num = 0;
		int num2 = source.Count;
		while (num != num2)
		{
			int num3 = (num + num2) / 2;
			if (comparer.Compare(value, source[num3]) <= 0)
			{
				num2 = num3;
			}
			else
			{
				num = num3 + 1;
			}
		}
		return num;
	}

	public static int LowerBound<T>(this IReadOnlyList<T> source, T value, Comparison<T> comparison)
	{
		return source.LowerBound(value, Comparer<T>.Create(comparison));
	}

	public static int LowerBound<T>(this IReadOnlyList<T> source, T value)
	{
		return source.LowerBound(value, Comparer<T>.Default);
	}

	public static int UpperBound<T, TKey>(this IReadOnlyList<T> source, TKey key, Func<T, TKey> keySelector, IComparer<TKey> comparer)
	{
		int num = 0;
		int num2 = source.Count;
		while (num != num2)
		{
			int num3 = (num + num2) / 2;
			if (comparer.Compare(key, keySelector(source[num3])) < 0)
			{
				num2 = num3;
			}
			else
			{
				num = num3 + 1;
			}
		}
		return num;
	}

	public static int UpperBound<T, TKey>(this IReadOnlyList<T> source, TKey key, Func<T, TKey> keySelector, Comparison<TKey> comparison)
	{
		return source.UpperBound(key, keySelector, Comparer<TKey>.Create(comparison));
	}

	public static int UpperBound<T, TKey>(this IReadOnlyList<T> source, TKey key, Func<T, TKey> keySelector)
	{
		return source.UpperBound(key, keySelector, Comparer<TKey>.Default);
	}

	public static int UpperBound<T>(this IReadOnlyList<T> source, T value, IComparer<T> comparer)
	{
		int num = 0;
		int num2 = source.Count;
		while (num != num2)
		{
			int num3 = (num + num2) / 2;
			if (comparer.Compare(value, source[num3]) < 0)
			{
				num2 = num3;
			}
			else
			{
				num = num3 + 1;
			}
		}
		return num;
	}

	public static int UpperBound<T>(this IReadOnlyList<T> source, T value, Comparison<T> comparison)
	{
		return source.UpperBound(value, Comparer<T>.Create(comparison));
	}

	public static int UpperBound<T>(this IReadOnlyList<T> source, T value)
	{
		return source.UpperBound(value, Comparer<T>.Default);
	}

	public static Range EqualRange<T, TKey>(this IReadOnlyList<T> source, TKey key, Func<T, TKey> keySelector, IComparer<TKey> comparer)
	{
		return source.LowerBound(key, keySelector, comparer)..source.UpperBound(key, keySelector, comparer);
	}

	public static Range EqualRange<T, TKey>(this IReadOnlyList<T> source, TKey key, Func<T, TKey> keySelector, Comparison<TKey> comparison)
	{
		return source.LowerBound(key, keySelector, comparison)..source.UpperBound(key, keySelector, comparison);
	}

	public static Range EqualRange<T, TKey>(this IReadOnlyList<T> source, TKey key, Func<T, TKey> keySelector)
	{
		return source.EqualRange(key, keySelector, Comparer<TKey>.Default);
	}

	public static Range EqualRange<T>(this IReadOnlyList<T> source, T item, IComparer<T> comparer)
	{
		return source.LowerBound(item, comparer)..source.UpperBound(item, comparer);
	}

	public static Range EqualRange<T>(this IReadOnlyList<T> source, T item, Comparison<T> comparison)
	{
		return source.LowerBound(item, comparison)..source.UpperBound(item, comparison);
	}

	public static Range EqualRange<T>(this IReadOnlyList<T> source, T item)
	{
		return source.EqualRange(item, Comparer<T>.Default);
	}

	public static IEnumerable<T> EnumerateEqualRange<T, TKey>(this IReadOnlyList<T> source, TKey key, Func<T, TKey> keySelector, IComparer<TKey> comparer)
	{
		foreach (int item in source.EqualRange(key, keySelector, comparer))
		{
			yield return source[item];
		}
	}

	public static IEnumerable<T> EnumerateEqualRange<T, TKey>(this IReadOnlyList<T> source, TKey key, Func<T, TKey> keySelector, Comparison<TKey> comparison)
	{
		return source.EnumerateEqualRange(key, keySelector, Comparer<TKey>.Create(comparison));
	}

	public static IEnumerable<T> EnumerateEqualRange<T, TKey>(this IReadOnlyList<T> source, TKey key, Func<T, TKey> keySelector)
	{
		return source.EnumerateEqualRange(key, keySelector, Comparer<TKey>.Default);
	}

	public static IEnumerable<T> EnumerateEqualRange<T>(this IReadOnlyList<T> source, T item, IComparer<T> comparer)
	{
		foreach (int item2 in source.EqualRange(item, comparer))
		{
			yield return source[item2];
		}
	}

	public static IEnumerable<T> EnumerateEqualRange<T>(this IReadOnlyList<T> source, T item, Comparison<T> comparison)
	{
		return source.EnumerateEqualRange(item, Comparer<T>.Create(comparison));
	}

	public static IEnumerable<T> EnumerateEqualRange<T>(this IReadOnlyList<T> source, T item)
	{
		return source.EnumerateEqualRange(item, Comparer<T>.Default);
	}
}
