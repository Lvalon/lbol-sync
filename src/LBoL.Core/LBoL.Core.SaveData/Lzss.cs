using System.Collections.Generic;

namespace LBoL.Core.SaveData;

internal static class Lzss
{
	private const int N = 4096;

	private const int F = 18;

	private const uint Threshold = 2u;

	private const int Nil = 4096;

	public static IEnumerable<byte> Encode(IEnumerable<byte> bytes)
	{
		int[] lson = new int[4097];
		int[] rson = new int[4353];
		int[] dad = new int[4097];
		int matchPosition = 0;
		byte[] textBuf = new byte[4113];
		byte[] codeBuf = new byte[17];
		for (int i = 4097; i <= 4352; i++)
		{
			rson[i] = 4096;
		}
		for (int j = 0; j < 4096; j++)
		{
			dad[j] = 4096;
		}
		codeBuf[0] = 0;
		byte b = 1;
		int codeBufPtr = 1;
		int s = 0;
		int r = 4078;
		int matchLength = default;
		using (IEnumerator<byte> enumerator = bytes.GetEnumerator())
		{
			int len = 0;
			while (len < 18 && enumerator.MoveNext())
			{
				textBuf[r + len] = enumerator.Current;
				int num = len + 1;
				len = num;
			}
			if (len == 0)
			{
				yield break;
			}
			for (int k = 1; k <= 18; k++)
			{
				InsertNode(r - k);
			}
			InsertNode(r);
			do
			{
				if (matchLength > len)
				{
					matchLength = len;
				}
				if ((long)matchLength <= 2L)
				{
					matchLength = 1;
					codeBuf[0] |= b;
					codeBuf[codeBufPtr++] = textBuf[r];
				}
				else
				{
					codeBuf[codeBufPtr++] = (byte)matchPosition;
					codeBuf[codeBufPtr++] = (byte)(((ulong)(matchPosition >> 4) & 0xF0uL) | (ulong)((long)matchLength - 3L));
				}
				int i2;
				if ((b <<= 1) == 0)
				{
					i2 = 0;
					while (i2 < codeBufPtr)
					{
						yield return codeBuf[i2];
						int num = i2 + 1;
						i2 = num;
					}
					codeBuf[0] = 0;
					b = 1;
					codeBufPtr = 1;
				}
				int num2 = matchLength;
				i2 = 0;
				while (i2 < num2 && enumerator.MoveNext())
				{
					byte current = enumerator.Current;
					DeleteNode(s);
					textBuf[s] = current;
					if (s < 17)
					{
						textBuf[s + 4096] = current;
					}
					s = (s + 1) & 0xFFF;
					r = (r + 1) & 0xFFF;
					InsertNode(r);
					int num = i2 + 1;
					i2 = num;
				}
				while (i2++ < num2)
				{
					DeleteNode(s);
					s = (s + 1) & 0xFFF;
					r = (r + 1) & 0xFFF;
					int num = len - 1;
					len = num;
					if (num > 0)
					{
						InsertNode(r);
					}
				}
			}
			while (len > 0);
		}
		if (codeBufPtr > 1)
		{
			int len = 0;
			while (len < codeBufPtr)
			{
				yield return codeBuf[len];
				int num = len + 1;
				len = num;
			}
		}
		void DeleteNode(int node)
		{
			if (dad[node] != 4096)
			{
				int num3;
				if (rson[node] == 4096)
				{
					num3 = lson[node];
				}
				else if (lson[node] == 4096)
				{
					num3 = rson[node];
				}
				else
				{
					num3 = lson[node];
					if (rson[num3] != 4096)
					{
						do
						{
							num3 = rson[num3];
						}
						while (rson[num3] != 4096);
						rson[dad[num3]] = lson[num3];
						dad[lson[num3]] = dad[num3];
						lson[num3] = lson[node];
						dad[lson[node]] = num3;
					}
					rson[num3] = rson[node];
					dad[rson[node]] = num3;
				}
				dad[num3] = dad[node];
				if (rson[dad[node]] == node)
				{
					rson[dad[node]] = num3;
				}
				else
				{
					lson[dad[node]] = num3;
				}
				dad[node] = 4096;
			}
		}
		void InsertNode(int node)
		{
			int num3 = 1;
			int num4 = 4097 + textBuf[node];
			rson[node] = (lson[node] = 4096);
			matchLength = 0;
			while (true)
			{
				if (num3 >= 0)
				{
					if (rson[num4] == 4096)
					{
						rson[num4] = node;
						dad[node] = num4;
						return;
					}
					num4 = rson[num4];
				}
				else
				{
					if (lson[num4] == 4096)
					{
						lson[num4] = node;
						dad[node] = num4;
						return;
					}
					num4 = lson[num4];
				}
				int l;
				for (l = 1; l < 18; l++)
				{
					if ((num3 = textBuf[node + l] - textBuf[num4 + l]) != 0)
					{
						break;
					}
				}
				if (l > matchLength)
				{
					matchPosition = num4;
					if ((matchLength = l) >= 18)
					{
						break;
					}
				}
			}
			dad[node] = dad[num4];
			lson[node] = lson[num4];
			rson[node] = rson[num4];
			dad[lson[num4]] = node;
			dad[rson[num4]] = node;
			if (rson[dad[num4]] == num4)
			{
				rson[dad[num4]] = node;
			}
			else
			{
				lson[dad[num4]] = node;
			}
			dad[num4] = 4096;
		}
	}

	public static IEnumerable<byte> Decode(IEnumerable<byte> bytes)
	{
		byte[] textBuf = new byte[4096];
		int r = 4078;
		uint flags = 0u;
		using IEnumerator<byte> enumerator = bytes.GetEnumerator();
		while (true)
		{
			uint num;
			flags = (num = flags >> 1);
			if ((num & 0x100) == 0)
			{
				if (!enumerator.MoveNext())
				{
					break;
				}
				flags = (uint)(enumerator.Current | 0xFF00);
			}
			if ((flags & 1) == 1)
			{
				if (enumerator.MoveNext())
				{
					byte c = enumerator.Current;
					yield return c;
					textBuf[r++] = c;
					r &= 0xFFF;
					continue;
				}
				break;
			}
			if (enumerator.MoveNext())
			{
				uint i = enumerator.Current;
				if (enumerator.MoveNext())
				{
					uint j = enumerator.Current;
					i |= (j & 0xF0) << 4;
					j = (j & 0xF) + 2;
					for (uint k = 0u; k <= j; k++)
					{
						byte c = textBuf[(i + k) & 0xFFF];
						yield return c;
						textBuf[r++] = c;
						r &= 0xFFF;
					}
					continue;
				}
				break;
			}
			break;
		}
	}
}
