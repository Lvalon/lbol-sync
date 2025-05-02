using System.Text;
using LBoL.Base;
using LBoL.Base.Extensions;
using TMPro;
using UnityEngine;

namespace LBoL.Core.Helpers;

public static class UiUtils
{
	public static readonly string XCostText = "<sprite=\"ManaSprite\" name=\"X\">";

	public static string ManaGroupToText(ManaGroup mana, bool loopOrder)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (mana.Total == 0)
		{
			stringBuilder.Append("<sprite=\"ManaSprite\" name=\"").Append(0).Append("\">");
			goto IL_022f;
		}
		if (mana.Any > 0)
		{
			if (mana.Any > 9)
			{
				stringBuilder.Append($"{mana.Any}x<sprite=\"ManaSprite\" name=\"1\">");
			}
			else
			{
				stringBuilder.Append("<sprite=\"ManaSprite\" name=\"").Append(mana.Any).Append("\">");
			}
		}
		bool flag = loopOrder && mana.TrivialColorCount == 2;
		if (flag)
		{
			if (mana.White > 0)
			{
				if (mana.Red > 0)
				{
					goto IL_00c4;
				}
			}
			else if (mana.Blue <= 0)
			{
				goto IL_00c8;
			}
			if (mana.Green > 0)
			{
				goto IL_00c4;
			}
			goto IL_00c8;
		}
		goto IL_00cc;
		IL_00c8:
		bool flag2 = false;
		goto IL_00ca;
		IL_00ca:
		flag = flag2;
		goto IL_00cc;
		IL_022f:
		return stringBuilder.ToString();
		IL_00c4:
		flag2 = true;
		goto IL_00ca;
		IL_00cc:
		foreach (ManaColor item in flag ? ManaColors.ColorsTrivialReversed : ManaColors.Colors)
		{
			int value = mana.GetValue(item);
			if (value > 9)
			{
				stringBuilder.Append($"{value}x");
				stringBuilder.Append("<sprite=\"ManaSprite\" name=\"").Append(item.ToShortName()).Append("\">");
				continue;
			}
			for (int i = 0; i < value; i++)
			{
				stringBuilder.Append("<sprite=\"ManaSprite\" name=\"").Append(item.ToShortName()).Append("\">");
			}
		}
		if (mana.Hybrid > 0)
		{
			int hybrid = mana.Hybrid;
			string value2 = (loopOrder ? ManaGroup.HybridColorShortNamesLoopOrder[mana.HybridColor] : ManaGroup.HybridColorShortNames[mana.HybridColor]);
			if (hybrid > 9)
			{
				stringBuilder.Append($"{hybrid}x");
				stringBuilder.Append("<sprite=\"ManaSprite\" name=\"").Append(value2).Append("\">");
			}
			else
			{
				for (int j = 0; j < hybrid; j++)
				{
					stringBuilder.Append("<sprite=\"ManaSprite\" name=\"").Append(value2).Append("\">");
				}
			}
		}
		goto IL_022f;
	}

	public static string BaseManaGroupToText(BaseManaGroup mana)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (ManaColor color in ManaColors.Colors)
		{
			for (int i = 0; i < mana.Value.GetValue(color); i++)
			{
				stringBuilder.Append("<sprite=\"BaseManaSprite\" name=\"").Append(color.ToShortName()).Append("\">");
			}
		}
		return stringBuilder.ToString();
	}

	public static string WrapByColor(string text, Color color)
	{
		return "<color=#" + ColorUtility.ToHtmlStringRGB(color) + ">" + text + "</color>";
	}

	public static string WrapNormalValue(int value)
	{
		return WrapByColor(value.ToString(), GlobalConfig.NormalColor);
	}

	public static Vector2 GetPreferredSize(TMP_Text text, float width, float height)
	{
		text.margin.Deconstruct(out var x, out var y, out var z, out var w);
		float num = x;
		float num2 = y;
		float num3 = z;
		float num4 = w;
		text.GetPreferredValues(width - num - num3, height - num2 - num4).Deconstruct(out w, out z);
		float x2 = w;
		float y2 = z;
		return new Vector2(x2, y2);
	}
}
