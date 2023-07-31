using System;

namespace LBoL.Base;

public sealed class RandomGen
{
	private static readonly RandomGen InitGen = new RandomGen((ulong)DateTime.Now.Ticks);

	private static readonly char[] ForwardTable = new char[32]
	{
		'0', '2', '3', '4', '5', '6', '7', '8', '9', 'a',
		'b', 'c', 'd', 'e', 'f', 'g', 'h', 'j', 'k', 'm',
		'n', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x',
		'y', 'z'
	};

	private static readonly uint?[] ReverseTable = new uint?[128]
	{
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, null, null,
		null, null, null, null, null, null, null, null, 0u, null,
		1u, 2u, 3u, 4u, 5u, 6u, 7u, 8u, null, null,
		null, null, null, null, null, 9u, 10u, 11u, 12u, 13u,
		14u, 15u, 16u, null, 17u, 18u, null, 19u, 20u, null,
		21u, 22u, 23u, 24u, 25u, 26u, 27u, 28u, 29u, 30u,
		31u, null, null, null, null, null, null, 9u, 10u, 11u,
		12u, 13u, 14u, 15u, 16u, null, 17u, 18u, null, 19u,
		20u, null, 21u, 22u, 23u, 24u, 25u, 26u, 27u, 28u,
		29u, 30u, 31u, null, null, null, null, null
	};

	private static readonly uint Base = (uint)ForwardTable.Length;

	public static readonly int MaxSeedSize = 13;

	private const ulong Multiplier = 6364136223846793005uL;

	private const ulong Increment = 1442695040888963407uL;

	public ulong State { get; private set; } = 5573589319906701683uL;

	public static ulong GetRandomSeed()
	{
		return InitGen.NextULong();
	}

	public static bool IsValidSeedChar(char c)
	{
		if (c < ReverseTable.Length)
		{
			return ReverseTable[(uint)c].HasValue;
		}
		return false;
	}

	public static ulong ParseSeed(string seedStr)
	{
		if (seedStr.Length > MaxSeedSize)
		{
			throw new OverflowException();
		}
		ulong num = 0uL;
		int num2 = 0;
		while (num2 < seedStr.Length)
		{
			char c = seedStr[num2];
			if (c < ReverseTable.Length)
			{
				uint? num3 = ReverseTable[(uint)c];
				if (num3.HasValue)
				{
					uint valueOrDefault = num3.GetValueOrDefault();
					num = checked(num * Base + valueOrDefault);
					num2++;
					continue;
				}
			}
			throw new ArgumentException($"Seed strings contains invalid character: {c}");
		}
		return num;
	}

	public static bool TryParseSeed(string seedStr, out ulong result)
	{
		try
		{
			result = ParseSeed(seedStr);
			return true;
		}
		catch
		{
			result = 0uL;
			return false;
		}
	}

	public static string SeedToString(ulong seed)
	{
		Span<char> span = stackalloc char[MaxSeedSize];
		for (int num = MaxSeedSize - 1; num >= 0; num--)
		{
			ulong num2 = seed % Base;
			seed /= Base;
			span[num] = ForwardTable[num2];
		}
		return new string(span);
	}

	private RandomGen()
	{
	}

	public RandomGen(ulong seed)
	{
		State = seed + 1442695040888963407L;
		Next();
	}

	public static RandomGen FromState(ulong state)
	{
		return new RandomGen
		{
			State = state
		};
	}

	public uint Next()
	{
		ulong state = State;
		State = state * 6364136223846793005L + 1442695040888963407L;
		uint num = (uint)(((state >> 18) ^ state) >> 27);
		uint num2 = (uint)(state >> 59);
		return (num >> (int)num2) | (num << ((int)(0L - (long)num2) & 0x1F));
	}

	public uint Next(uint max)
	{
		if (max == 0)
		{
			return 0u;
		}
		uint num = max + 1;
		uint num2 = (uint)(0L - (long)num) % num;
		uint num3;
		do
		{
			num3 = Next();
		}
		while (num3 < num2);
		return num3 % num;
	}

	public ulong NextULong()
	{
		ulong num = Next();
		ulong num2 = Next();
		return (num << 32) | num2;
	}

	public int NextInt(int a, int b)
	{
		if (a > b)
		{
			throw new ArgumentException($"a({a}) is greater than b{b}");
		}
		uint max = (uint)(b - a);
		return (int)(Next(max) + a);
	}

	public double NextDouble()
	{
		return (double)Next() * 1.0 / 4294967296.0;
	}

	public double NextDouble(double a, double b)
	{
		if (a > b)
		{
			throw new ArgumentException($"a({a}) is greater than b{b}");
		}
		return NextDouble() * (b - a);
	}

	public float NextFloat()
	{
		return (float)Next() * 1f / 4.2949673E+09f;
	}

	public float NextFloat(float a, float b)
	{
		return a + NextFloat() * (b - a);
	}
}
