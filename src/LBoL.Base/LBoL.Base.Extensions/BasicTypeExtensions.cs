using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace LBoL.Base.Extensions;

public static class BasicTypeExtensions
{
	public struct RangeEnumerator(int start, int end) : IEnumerator<int>, IEnumerator, IDisposable
	{
		private int _current = start - 1;

		private readonly int _end = end;

		public int Current => _current;

		object IEnumerator.Current => Current;

		public bool MoveNext()
		{
			_current++;
			return _current < _end;
		}

		public void Reset()
		{
			throw new NotSupportedException();
		}

		public void Dispose()
		{
		}
	}

	public static void Times(this int times, Action action)
	{
		for (int i = 0; i < times; i++)
		{
			action();
		}
	}

	public static void Times(this int times, Action<int> action)
	{
		for (int i = 0; i < times; i++)
		{
			action(i);
		}
	}

	public static IEnumerable<T> Times<T>(this int times, Func<T> func)
	{
		int i = 0;
		while (i < times)
		{
			yield return func();
			int num = i + 1;
			i = num;
		}
	}

	public static IEnumerable<T> Times<T>(this int times, Func<int, T> func)
	{
		int i = 0;
		while (i < times)
		{
			yield return func(i);
			int num = i + 1;
			i = num;
		}
	}

	public static RangeEnumerator GetEnumerator(this Range range)
	{
		Index start = range.Start;
		Index end = range.End;
		if (start.IsFromEnd || end.IsFromEnd)
		{
			throw new InvalidOperationException($"Cannot enumerate range {range} because it contains from-end indices");
		}
		return new RangeEnumerator(start.Value, end.Value);
	}

	public static int Count(this Range range)
	{
		Index start = range.Start;
		Index end = range.End;
		if (start.IsFromEnd || end.IsFromEnd)
		{
			throw new InvalidOperationException($"Cannot enumerate range {range} because it contains from-end indices");
		}
		return end.Value - start.Value;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsNaN(this float value)
	{
		return float.IsNaN(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsInfinity(this float value)
	{
		return float.IsInfinity(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsPositiveInfinity(this float value)
	{
		return float.IsPositiveInfinity(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsNegativeInfinity(this float value)
	{
		return float.IsNegativeInfinity(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsNullOrEmpty(this string src)
	{
		return string.IsNullOrEmpty(src);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool IsNullOrWhiteSpace(this string src)
	{
		return string.IsNullOrWhiteSpace(src);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string Join(this string separator, string[] value)
	{
		return string.Join(separator, value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string Join<T>(this string separator, IEnumerable<T> value)
	{
		return string.Join(separator, value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string RemoveStart(this string src, string start)
	{
		if (!src.StartsWith(start))
		{
			throw new ArgumentException(src + " is not starts with " + start);
		}
		int length = src.Length;
		int length2 = start.Length;
		int length3 = length - length2;
		return src.Substring(length2, length3);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string TryRemoveStart(this string src, string start)
	{
		if (!src.StartsWith(start))
		{
			return src;
		}
		int length = src.Length;
		int length2 = start.Length;
		int length3 = length - length2;
		return src.Substring(length2, length3);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string RemoveEnd(this string src, string end)
	{
		if (!src.EndsWith(end))
		{
			throw new ArgumentException(src + " is not ends with " + end);
		}
		int length = src.Length - end.Length - 0;
		return src.Substring(0, length);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string TryRemoveEnd(this string src, string end)
	{
		if (!src.EndsWith(end))
		{
			return src;
		}
		int length = src.Length - end.Length - 0;
		return src.Substring(0, length);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static TimeSpan Hours(this double value)
	{
		return TimeSpan.FromHours(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static TimeSpan Hours(this float value)
	{
		return TimeSpan.FromHours(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static TimeSpan Hours(this int value)
	{
		return TimeSpan.FromHours(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static TimeSpan Minutes(this double value)
	{
		return TimeSpan.FromMinutes(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static TimeSpan Minutes(this float value)
	{
		return TimeSpan.FromMinutes(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static TimeSpan Minutes(this int value)
	{
		return TimeSpan.FromMinutes(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static TimeSpan Seconds(this double value)
	{
		return TimeSpan.FromSeconds(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static TimeSpan Seconds(this float value)
	{
		return TimeSpan.FromSeconds(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static TimeSpan Seconds(this int value)
	{
		return TimeSpan.FromSeconds(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static TimeSpan Milliseconds(this double value)
	{
		return TimeSpan.FromMilliseconds(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static TimeSpan Milliseconds(this float value)
	{
		return TimeSpan.FromMilliseconds(value);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static TimeSpan Milliseconds(this int value)
	{
		return TimeSpan.FromMilliseconds(value);
	}
}
