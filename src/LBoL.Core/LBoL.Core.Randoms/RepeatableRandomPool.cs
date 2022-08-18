using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core.SaveData;

namespace LBoL.Core.Randoms;

public sealed class RepeatableRandomPool<T> : IRandomPool<T>, IEnumerable<RandomPoolEntry<T>>, IEnumerable
{
	private readonly List<RandomPoolEntry<T>> _entries;

	public bool IsEmpty => _entries.Empty();

	public RepeatableRandomPool()
	{
		_entries = new List<RandomPoolEntry<T>>();
	}

	public RepeatableRandomPool(RepeatableRandomPool<T> other)
	{
		_entries = other._entries.ToList();
	}

	public void Add(RandomPoolEntry<T> entry)
	{
		_entries.Add(entry);
	}

	public void Add(T elem, float weight = 1f)
	{
		_entries.Add(new RandomPoolEntry<T>(elem, weight));
	}

	public void AddRange(IEnumerable<RandomPoolEntry<T>> range)
	{
		_entries.AddRange(range);
	}

	public void Remove(T elem)
	{
		_entries.RemoveAll((RandomPoolEntry<T> entry) => EqualityComparer<T>.Default.Equals(entry.Elem, elem));
	}

	public void Clear()
	{
		_entries.Clear();
	}

	public RepeatableRandomPool<T> Without(T elem)
	{
		RepeatableRandomPool<T> repeatableRandomPool = new RepeatableRandomPool<T>(this);
		repeatableRandomPool.Remove(elem);
		return repeatableRandomPool;
	}

	public IEnumerator<RandomPoolEntry<T>> GetEnumerator()
	{
		return _entries.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public T SampleOrDefault(Func<float, float, float> randomFunc)
	{
		if (!_entries.Empty())
		{
			return Sample(randomFunc);
		}
		return default;
	}

	public T SampleOrDefault(RandomGen rng)
	{
		return SampleOrDefault(rng.NextFloat);
	}

	public T Sample(Func<float, float, float> randomFunc)
	{
		if (_entries.Empty())
		{
			throw new InvalidOperationException("Cannot sample from empty pool");
		}
		float arg = _entries.Sum((RandomPoolEntry<T> entry) => entry.Weight);
		float num = randomFunc(0f, arg);
		foreach (RandomPoolEntry<T> entry in _entries)
		{
			if (num <= entry.Weight)
			{
				return entry.Elem;
			}
			num -= entry.Weight;
		}
		return _entries.Last().Elem;
	}

	public T Sample(RandomGen rng)
	{
		return Sample(rng.NextFloat);
	}

	public T[] SampleMany(Func<float, float, float> randomFunc, int m, bool ensureCount = true)
	{
		List<T> list = new List<T>();
		if (ensureCount)
		{
			while (m-- > 0)
			{
				list.Add(Sample(randomFunc));
			}
		}
		else
		{
			while (m-- > 0 && !IsEmpty)
			{
				list.Add(Sample(randomFunc));
			}
		}
		return list.ToArray();
	}

	public T[] SampleMany(RandomGen rng, int m, bool ensureCount = true)
	{
		return SampleMany(rng.NextFloat, m, ensureCount);
	}

	public RepeatableRandomPoolSaveData<T2> Save<T2>(Func<T, T2> converter)
	{
		RepeatableRandomPoolSaveData<T2> repeatableRandomPoolSaveData = new RepeatableRandomPoolSaveData<T2>();
		foreach (RandomPoolEntry<T> entry in _entries)
		{
			repeatableRandomPoolSaveData.Elems.Add(new RandomPoolEntrySaveData<T2>
			{
				Elem = converter(entry.Elem),
				Weight = entry.Weight
			});
		}
		return repeatableRandomPoolSaveData;
	}

	public static RepeatableRandomPool<T> Restore<T2>(RepeatableRandomPoolSaveData<T2> data, Func<T2, T> converter)
	{
		RepeatableRandomPool<T> repeatableRandomPool = new RepeatableRandomPool<T>();
		foreach (RandomPoolEntrySaveData<T2> elem in data.Elems)
		{
			T val = converter(elem.Elem);
			if (val != null)
			{
				repeatableRandomPool._entries.Add(new RandomPoolEntry<T>(val, elem.Weight));
			}
		}
		return repeatableRandomPool;
	}
}
