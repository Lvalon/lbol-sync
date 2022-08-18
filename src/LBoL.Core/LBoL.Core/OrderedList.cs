using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace LBoL.Core;

public sealed class OrderedList<T> : ICollection<T>, IEnumerable<T>, IEnumerable, IReadOnlyList<T>, IReadOnlyCollection<T>
{
	private readonly IComparer<T> _comparer;

	private readonly IEqualityComparer<T> _equalityComparer = EqualityComparer<T>.Default;

	private readonly List<T> _innerList = new List<T>();

	public T this[int index] => _innerList[index];

	public int Count => _innerList.Count;

	public bool IsReadOnly => false;

	public OrderedList(IEnumerable<T> source)
		: this(source, (IComparer<T>)Comparer<T>.Default)
	{
	}

	public OrderedList(IEnumerable<T> source, IComparer<T> comparer)
	{
		_comparer = comparer;
		_innerList.AddRange(source.OrderBy((T t) => t, comparer));
	}

	public OrderedList(IEnumerable<T> source, Comparison<T> comparison)
		: this(source, (IComparer<T>)Comparer<T>.Create(comparison))
	{
	}

	public OrderedList(IComparer<T> comparer)
	{
		_comparer = comparer;
	}

	public OrderedList(Comparison<T> comparison)
		: this((IComparer<T>)Comparer<T>.Create(comparison))
	{
	}

	public OrderedList()
		: this((IComparer<T>)Comparer<T>.Default)
	{
	}

	private int LowerBound(T item)
	{
		int num = 0;
		int num2 = _innerList.Count;
		while (num != num2)
		{
			int num3 = (num + num2) / 2;
			if (_comparer.Compare(item, _innerList[num3]) <= 0)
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

	private int UpperBound(T item)
	{
		int num = 0;
		int num2 = _innerList.Count;
		while (num != num2)
		{
			int num3 = (num + num2) / 2;
			if (_comparer.Compare(item, _innerList[num3]) < 0)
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

	private (int, int) EqualRange(T item)
	{
		return (LowerBound(item), UpperBound(item));
	}

	public IEnumerator<T> GetEnumerator()
	{
		return _innerList.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(T item)
	{
		int index = UpperBound(item);
		_innerList.Insert(index, item);
	}

	public void Clear()
	{
		_innerList.Clear();
	}

	public int IndexOf(T item)
	{
		(int, int) tuple = EqualRange(item);
		int item2 = tuple.Item1;
		int item3 = tuple.Item2;
		for (int i = item2; i < item3; i++)
		{
			if (_equalityComparer.Equals(_innerList[i], item))
			{
				return i;
			}
		}
		return -1;
	}

	public bool Contains(T item)
	{
		return IndexOf(item) >= 0;
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		_innerList.CopyTo(array, arrayIndex);
	}

	public bool Remove(T item)
	{
		int num = IndexOf(item);
		if (num < 0)
		{
			return false;
		}
		_innerList.RemoveAt(num);
		return true;
	}

	public IReadOnlyList<T> AsReadOnly()
	{
		return _innerList.AsReadOnly();
	}
}
