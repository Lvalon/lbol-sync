using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using LBoL.Base.Extensions;
using UnityEngine;

namespace LBoL.Core;

internal class FaultTolerantArray<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IReadOnlyList<T>, IReadOnlyCollection<T>
{
	private readonly T[] _inner;

	private readonly T _defaultValue;

	private readonly string _errorFormatter;

	public int Count => _inner.Length;

	public bool IsReadOnly => true;

	public T this[int index]
	{
		get
		{
			if (index >= 0 && index < _inner.Length)
			{
				return _inner[index];
			}
			Debug.LogError(string.Format(_errorFormatter, index));
			return _defaultValue;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public FaultTolerantArray(IEnumerable<T> elem, T defaultValue, string errorFormatter)
	{
		_inner = elem.ToArray();
		_defaultValue = defaultValue;
		_errorFormatter = errorFormatter;
	}

	public static FaultTolerantArray<T> Empty(T defaultValue, string errorFormatter)
	{
		return new FaultTolerantArray<T>(Enumerable.Empty<T>(), defaultValue, errorFormatter);
	}

	public IEnumerator<T> GetEnumerator()
	{
		return ((IEnumerable<T>)_inner).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void Add(T item)
	{
		throw new NotSupportedException();
	}

	public void Clear()
	{
		throw new NotSupportedException();
	}

	public bool Contains(T item)
	{
		return Enumerable.Contains(_inner, item);
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		_inner.CopyTo(array, arrayIndex);
	}

	public bool Remove(T item)
	{
		throw new NotSupportedException();
	}

	public int IndexOf(T item)
	{
		return CollectionsExtensions.IndexOf(_inner, item);
	}

	public void Insert(int index, T item)
	{
		throw new NotSupportedException();
	}

	public void RemoveAt(int index)
	{
		throw new NotSupportedException();
	}
}
