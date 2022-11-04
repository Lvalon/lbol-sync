using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace LBoL.Base;

[Serializable]
public sealed class AssociationList<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IReadOnlyDictionary<TKey, TValue>, IReadOnlyCollection<KeyValuePair<TKey, TValue>>
{
	[Serializable]
	public sealed class Entry
	{
		public TKey key;

		public TValue value;
	}

	private IEqualityComparer _keyComparer = EqualityComparer<TKey>.Default;

	private IEqualityComparer _valueComparer = EqualityComparer<TValue>.Default;

	[SerializeField]
	internal List<Entry> entries = new List<Entry>();

	public int Count => entries.Count;

	public bool IsReadOnly => false;

	public TValue this[TKey key]
	{
		get
		{
			foreach (Entry entry in entries)
			{
				if (_keyComparer.Equals(entry.key, key))
				{
					return entry.value;
				}
			}
			throw new KeyNotFoundException($"Cannot find '{key}' in association-list");
		}
		set
		{
			foreach (Entry entry in entries)
			{
				if (_keyComparer.Equals(entry.key, key))
				{
					entry.value = value;
					return;
				}
			}
			entries.Add(new Entry
			{
				key = key,
				value = value
			});
		}
	}

	IEnumerable<TKey> IReadOnlyDictionary<TKey, TValue>.Keys => Keys;

	IEnumerable<TValue> IReadOnlyDictionary<TKey, TValue>.Values => Values;

	public ICollection<TKey> Keys => entries.Select((Entry e) => e.key).ToList();

	public ICollection<TValue> Values => entries.Select((Entry e) => e.value).ToList();

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return entries.Select((Entry entry) => new KeyValuePair<TKey, TValue>(entry.key, entry.value)).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(KeyValuePair<TKey, TValue> item)
	{
		entries.Add(new Entry
		{
			key = item.Key,
			value = item.Value
		});
	}

	public void Clear()
	{
		entries.Clear();
	}

	public Entry EntryAt(int index)
	{
		return entries[index];
	}

	public bool Contains(KeyValuePair<TKey, TValue> item)
	{
		return entries.Any((Entry entry) => _keyComparer.Equals(entry.key, item.Key) && _valueComparer.Equals(entry.value, item.Value));
	}

	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		if (array.Length - arrayIndex < entries.Count)
		{
			throw new ArgumentException("Destination array was not long enough.");
		}
		foreach (Entry entry in entries)
		{
			array[arrayIndex++] = new KeyValuePair<TKey, TValue>(entry.key, entry.value);
		}
	}

	public bool Remove(KeyValuePair<TKey, TValue> item)
	{
		var (key, value) = item;
		return entries.RemoveAll((Entry entry) => _keyComparer.Equals(entry.key, key) && _valueComparer.Equals(entry.value, value)) > 0;
	}

	public void Add(TKey key, TValue value)
	{
		entries.Add(new Entry
		{
			key = key,
			value = value
		});
	}

	public bool ContainsKey(TKey key)
	{
		return entries.Exists((Entry entry) => _keyComparer.Equals(entry.key, key));
	}

	public bool Remove(TKey key)
	{
		return entries.RemoveAll((Entry entry) => _keyComparer.Equals(entry.key, key)) > 0;
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		foreach (Entry entry in entries)
		{
			if (_keyComparer.Equals(entry.key, key))
			{
				value = entry.value;
				return true;
			}
		}
		value = default;
		return false;
	}
}
