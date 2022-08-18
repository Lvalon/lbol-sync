using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using LBoL.Core.SaveData;
using UnityEngine;

namespace LBoL.Core.Randoms;

public sealed class UniqueRandomPool<T> : IRandomPool<T>, IEnumerable<RandomPoolEntry<T>>, IEnumerable
{
	private readonly List<RandomPoolEntry<T>> _entries;

	private readonly RepeatableRandomPool<T> _fallbackPool;

	private readonly bool _fallback;

	public bool IsEmpty => _entries.Count == 0;

	public UniqueRandomPool(bool fallback = false)
	{
		_entries = new List<RandomPoolEntry<T>>();
		_fallbackPool = new RepeatableRandomPool<T>();
		_fallback = fallback;
	}

	public UniqueRandomPool(UniqueRandomPool<T> other)
	{
		_entries = other._entries.ToList();
		_fallbackPool = new RepeatableRandomPool<T>(other._fallbackPool);
		_fallback = other._fallback;
	}

	public void Add(T elem, float weight = 1f)
	{
		if (!(weight <= 0f))
		{
			_entries.Add(new RandomPoolEntry<T>(elem, weight));
			if (_fallback)
			{
				_fallbackPool.Add(new RandomPoolEntry<T>(elem, weight));
			}
		}
	}

	public void Remove(T elem, bool removeFallback = true)
	{
		_entries.RemoveAll((RandomPoolEntry<T> entry) => EqualityComparer<T>.Default.Equals(entry.Elem, elem));
		if (removeFallback && _fallback)
		{
			_fallbackPool.Remove(elem);
		}
	}

	public void Clear()
	{
		_entries.Clear();
		if (_fallback)
		{
			_fallbackPool.Clear();
		}
	}

	public UniqueRandomPool<T> Without(T elem)
	{
		UniqueRandomPool<T> uniqueRandomPool = new UniqueRandomPool<T>(this);
		uniqueRandomPool.Remove(elem);
		return uniqueRandomPool;
	}

	public T SampleOrDefault(Func<float, float, float> randomFunc)
	{
		if (!IsEmpty)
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
		if (IsEmpty)
		{
			if (_fallback)
			{
				Debug.LogWarning("Random sampling from fallback pool [" + string.Join(", ", _fallbackPool.Select((RandomPoolEntry<T> e) => e.Elem)) + "]");
				return _fallbackPool.Sample(randomFunc);
			}
			throw new InvalidOperationException("Cannot sample from empty pool");
		}
		float arg = _entries.Sum((RandomPoolEntry<T> entry) => entry.Weight);
		float num = randomFunc(0f, arg);
		foreach (RandomPoolEntry<T> entry in _entries)
		{
			if (num <= entry.Weight)
			{
				_entries.Remove(entry);
				return entry.Elem;
			}
			num -= entry.Weight;
		}
		RandomPoolEntry<T> randomPoolEntry = _entries.Last();
		_entries.Remove(randomPoolEntry);
		return randomPoolEntry.Elem;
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

	public IEnumerator<RandomPoolEntry<T>> GetEnumerator()
	{
		return _entries.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public UniqueRandomPoolSaveData<T2> Save<T2>(Func<T, T2> converter)
	{
		UniqueRandomPoolSaveData<T2> uniqueRandomPoolSaveData = new UniqueRandomPoolSaveData<T2>
		{
			Fallback = _fallback
		};
		foreach (RandomPoolEntry<T> entry in _entries)
		{
			uniqueRandomPoolSaveData.Elems.Add(new RandomPoolEntrySaveData<T2>
			{
				Elem = converter(entry.Elem),
				Weight = entry.Weight
			});
		}
		if (_fallback)
		{
			foreach (RandomPoolEntry<T> item in _fallbackPool)
			{
				uniqueRandomPoolSaveData.FallbackElems.Add(new RandomPoolEntrySaveData<T2>
				{
					Elem = converter(item.Elem),
					Weight = item.Weight
				});
			}
		}
		return uniqueRandomPoolSaveData;
	}

	public static UniqueRandomPool<T> Restore<T2>(UniqueRandomPoolSaveData<T2> data, Func<T2, T> converter)
	{
		UniqueRandomPool<T> uniqueRandomPool = new UniqueRandomPool<T>(data.Fallback);
		foreach (RandomPoolEntrySaveData<T2> elem in data.Elems)
		{
			T val = converter(elem.Elem);
			if (val != null)
			{
				uniqueRandomPool._entries.Add(new RandomPoolEntry<T>(val, elem.Weight));
			}
		}
		if (data.Fallback)
		{
			foreach (RandomPoolEntrySaveData<T2> fallbackElem in data.FallbackElems)
			{
				T val2 = converter(fallbackElem.Elem);
				if (val2 != null)
				{
					uniqueRandomPool._fallbackPool.Add(new RandomPoolEntry<T>(val2, fallbackElem.Weight));
				}
			}
		}
		return uniqueRandomPool;
	}
}
