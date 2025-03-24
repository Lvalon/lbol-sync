using System;
using System.Globalization;

namespace LBoL.Core;

public sealed class SemVer : IEquatable<SemVer>
{
	public int Major { get; }

	public int Minor { get; }

	public int Patch { get; }

	public int? CommitCount { get; }

	public SemVer(int major, int minor, int patch, int? commitCount)
	{
		Major = major;
		Minor = minor;
		Patch = patch;
		CommitCount = commitCount;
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
		if (!int.TryParse(readOnlySpan2.Slice(0, num), NumberStyles.None, null, out var result))
		{
			return false;
		}
		readOnlySpan2 = readOnlySpan;
		int num2 = num + 1;
		readOnlySpan = readOnlySpan2.Slice(num2, readOnlySpan2.Length - num2);
		int num3 = readOnlySpan.IndexOf('.');
		if (num3 < 0)
		{
			return false;
		}
		readOnlySpan2 = readOnlySpan;
		if (!int.TryParse(readOnlySpan2.Slice(0, num3), NumberStyles.None, null, out var result2))
		{
			return false;
		}
		readOnlySpan2 = readOnlySpan;
		num2 = num3 + 1;
		readOnlySpan = readOnlySpan2.Slice(num2, readOnlySpan2.Length - num2);
		ReadOnlySpan<char> readOnlySpan3 = null;
		int num4 = readOnlySpan.IndexOf('.');
		if (num4 >= 0)
		{
			readOnlySpan2 = readOnlySpan;
			num2 = num4 + 1;
			readOnlySpan3 = readOnlySpan2.Slice(num2, readOnlySpan2.Length - num2);
			readOnlySpan2 = readOnlySpan;
			readOnlySpan = readOnlySpan2.Slice(0, num4);
		}
		if (!int.TryParse(readOnlySpan, NumberStyles.None, null, out var result3))
		{
			return false;
		}
		int? commitCount = null;
		if (readOnlySpan3 != null)
		{
			if (!int.TryParse(readOnlySpan3, NumberStyles.None, null, out var result4))
			{
				return false;
			}
			commitCount = result4;
		}
		semVer = new SemVer(result, result2, result3, commitCount);
		return true;
	}

	public override string ToString()
	{
		if (CommitCount.HasValue)
		{
			return $"{Major}.{Minor}.{Patch}.{CommitCount}";
		}
		return $"{Major}.{Minor}.{Patch}";
	}

	public bool EqualsWithoutCount(SemVer other)
	{
		if (other == null)
		{
			return false;
		}
		if (this == other)
		{
			return true;
		}
		if (Major == other.Major && Minor == other.Minor)
		{
			return Patch == other.Patch;
		}
		return false;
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
			return CommitCount == other.CommitCount;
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
		return HashCode.Combine(Major, Minor, Patch, CommitCount);
	}
}
