using System;

namespace LBoL.Base;

public sealed class RandomGen
{
	private static readonly RandomGen InitGen = new RandomGen((ulong)DateTime.Now.Ticks);

	private const ulong Multiplier = 6364136223846793005uL;

	private const ulong Increment = 1442695040888963407uL;

	public ulong State { get; private set; } = 5573589319906701683uL;

	public static ulong GetRandomSeed()
	{
		return InitGen.NextULong();
	}

	public static ulong ParseSeed(string seedStr)
	{
		if (seedStr.Length > 13)
		{
			throw new OverflowException();
		}
		ulong num = 0uL;
		checked
		{
			foreach (char c in seedStr)
			{
				if (c >= '0' && c <= '9')
				{
					num = num * 36 + (uint)(c - 48);
					continue;
				}
				if (c >= 'a' && c <= 'z')
				{
					num = num * 36 + (uint)(c - 97) + 10;
					continue;
				}
				if (c >= 'A' && c <= 'Z')
				{
					num = num * 36 + (uint)(c - 65) + 10;
					continue;
				}
				throw new ArgumentException($"Seed strings contains invalid character: {c}");
			}
			return num;
		}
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
		char[] array = new char[13];
		for (int num = 12; num >= 0; num--)
		{
			uint num2 = (uint)(seed % 36);
			seed /= 36;
			if (num2 > 9)
			{
				array[num] = (char)(97 + (num2 - 10));
			}
			else
			{
				array[num] = (char)(48 + num2);
			}
		}
		return new string(array);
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
		return NextFloat() * (b - a);
	}
}
