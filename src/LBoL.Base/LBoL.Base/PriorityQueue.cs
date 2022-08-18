using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace LBoL.Base;

public class PriorityQueue<TElement, TPriority>
{
	private int _size;

	private (TElement Element, TPriority Priority)[] _nodes = Array.Empty<(TElement, TPriority)>();

	private readonly IComparer<TPriority> _comparer;

	private void Grow(int minCapacity)
	{
		int num = Math.Max(_nodes.Length * 2, _nodes.Length + 4);
		if (num < minCapacity)
		{
			num = minCapacity;
		}
		Array.Resize(ref _nodes, num);
	}

	public int EnsureCapacity(int capacity)
	{
		if (capacity < 0)
		{
			throw new ArgumentOutOfRangeException("capacity", capacity, "Cannot set capacity to negative size");
		}
		if (_nodes.Length < capacity)
		{
			Grow(capacity);
		}
		return _nodes.Length;
	}

	public void TrimExcess()
	{
		int num = (int)((double)_nodes.Length * 0.9);
		if (_size < num)
		{
			Array.Resize(ref _nodes, _size);
		}
	}

	public void Clear()
	{
		if (RuntimeHelpers.IsReferenceOrContainsReferences<(TElement, TPriority)>())
		{
			Array.Clear(_nodes, 0, _size);
		}
		_size = 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static int GetParent(int index)
	{
		return index - 1 >> 1;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static int GetLeft(int index)
	{
		return (index << 1) + 1;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static int GetRight(int index)
	{
		return (index << 1) + 2;
	}

	private void Adjust(int index)
	{
		while (true)
		{
			int num = index;
			int left = GetLeft(index);
			int right = GetRight(index);
			if (left < _size && _comparer.Compare(_nodes[left].Priority, _nodes[index].Priority) < 0)
			{
				index = left;
			}
			if (right < _size && _comparer.Compare(_nodes[right].Priority, _nodes[index].Priority) < 0)
			{
				index = right;
			}
			if (index != num)
			{
				ref(TElement, TPriority) reference = ref _nodes[index];
				ref(TElement Element, TPriority Priority) reference2 = ref _nodes[num];
				(TElement, TPriority) tuple = _nodes[num];
				(TElement, TPriority) tuple2 = _nodes[index];
				reference = tuple;
				reference2 = tuple2;
				continue;
			}
			break;
		}
	}

	public PriorityQueue([MaybeNull] IComparer<TPriority> comparer = null)
	{
		_comparer = comparer ?? Comparer<TPriority>.Default;
	}

	public void Enqueue(TElement element, TPriority priority)
	{
		if (_nodes.Length == _size)
		{
			Grow(_size + 1);
		}
		int num = _size;
		_size++;
		int parent;
		while (num > 0 && _comparer.Compare(priority, _nodes[parent = GetParent(num)].Priority) < 0)
		{
			_nodes[num] = _nodes[parent];
			num = parent;
		}
		_nodes[num] = (Element: element, Priority: priority);
	}

	public TElement Peek()
	{
		if (_size == 0)
		{
			throw new InvalidOperationException("Cannot peek empty priority-queue");
		}
		return _nodes[0].Element;
	}

	public bool TryPeek([MaybeNullWhen(false)] out TElement element, [MaybeNullWhen(false)] out TPriority priority)
	{
		if (_size == 0)
		{
			element = default;
			priority = default;
			return false;
		}
		(element, priority) = _nodes[0];
		return true;
	}

	public TElement Dequeue()
	{
		if (_size == 0)
		{
			throw new InvalidOperationException("Cannot dequeue empty priority-queue");
		}
		TElement item = _nodes[0].Element;
		_size--;
		_nodes[0] = _nodes[_size];
		if (RuntimeHelpers.IsReferenceOrContainsReferences<(TElement, TPriority)>())
		{
			_nodes[_size] = default;
		}
		Adjust(0);
		return item;
	}

	public bool TryDequeue([MaybeNullWhen(false)] out TElement element, [MaybeNullWhen(false)] out TPriority priority)
	{
		if (_size == 0)
		{
			element = default;
			priority = default;
			return false;
		}
		(element, priority) = _nodes[0];
		_size--;
		_nodes[0] = _nodes[_size];
		if (RuntimeHelpers.IsReferenceOrContainsReferences<(TElement, TPriority)>())
		{
			_nodes[_size] = default;
		}
		Adjust(0);
		return true;
	}
}
