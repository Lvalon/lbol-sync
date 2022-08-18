using System;
using System.Globalization;
using System.Linq;

namespace LBoL.Core;

public sealed class SemVer : IEquatable<SemVer>
{
	public int Major { get; }

	public int Minor { get; }

	public int Patch { get; }

	public string Label { get; }

	public SemVer(int major, int minor, int patch, string label)
	{
		Major = major;
		Minor = minor;
		Patch = patch;
		Label = label;
	}

	public static bool TryParse(string str, out SemVer semVer)
	{
		semVer = null;
		if (str == null)
		{
			return false;
		}
		ReadOnlySpan<char> readOnlySpan = MemoryExtensions.Trim(str);
		int num = readOnlySpan.IndexOf('.');
		if (num < 0)
		{
			return false;
		}
		ReadOnlySpan<char> readOnlySpan2 = readOnlySpan;
		int length = num - 0;
		if (!int.TryParse(readOnlySpan2.Slice(0, length), NumberStyles.None, null, out var result))
		{
			return false;
		}
		readOnlySpan2 = readOnlySpan;
		int length2 = readOnlySpan2.Length;
		length = num + 1;
		int length3 = length2 - length;
		readOnlySpan = readOnlySpan2.Slice(length, length3);
		int num2 = readOnlySpan.IndexOf('.');
		if (num2 < 0)
		{
			return false;
		}
		readOnlySpan2 = readOnlySpan;
		length3 = num2 - 0;
		if (!int.TryParse(readOnlySpan2.Slice(0, length3), NumberStyles.None, null, out var result2))
		{
			return false;
		}
		readOnlySpan2 = readOnlySpan;
		int length4 = readOnlySpan2.Length;
		length3 = num2 + 1;
		length = length4 - length3;
		readOnlySpan = readOnlySpan2.Slice(length3, length);
		ReadOnlySpan<char> readOnlySpan3 = null;
		int num3 = readOnlySpan.IndexOf('-');
		if (num3 >= 0)
		{
			readOnlySpan2 = readOnlySpan;
			int length5 = readOnlySpan2.Length;
			length = num3 + 1;
			length3 = length5 - length;
			readOnlySpan3 = readOnlySpan2.Slice(length, length3);
			readOnlySpan2 = readOnlySpan;
			length3 = num3 - 0;
			readOnlySpan = readOnlySpan2.Slice(0, length3);
		}
		if (!int.TryParse(readOnlySpan, NumberStyles.None, null, out var result3))
		{
			return false;
		}
		string text = ((readOnlySpan3 == null) ? null : new string(readOnlySpan3));
		if (text != null && text.Any((char c) => !char.IsLetter(c) && !char.IsDigit(c)))
		{
			return false;
		}
		semVer = new SemVer(result, result2, result3, text);
		return true;
	}

	public override string ToString()
	{
		if (Label == null)
		{
			return $"{Major}.{Minor}.{Patch}-{Label}";
		}
		return $"{Major}.{Minor}.{Patch}";
	}

	public bool Equals(SemVer other)
	{
		if (other == null)
		{
			return false;
		}
		if (this == other)
		{
			return true;
		}
		if (Major == other.Major && Minor == other.Minor && Patch == other.Patch)
		{
			return Label == other.Label;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (this != obj)
		{
			if (obj is SemVer other)
			{
				return Equals(other);
			}
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Major, Minor, Patch, Label);
	}
}
