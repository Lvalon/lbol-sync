using System;
using System.Text;
using LBoL.Base;
using LBoL.Base.Extensions;
using TMPro;
using UnityEngine;

namespace LBoL.Core.Helpers;

public static class UiUtils
{
	public static readonly string XCostText = "<sprite=\"ManaSprite\" name=\"X\">";

	public static string ManaGroupToText(ManaGroup mana)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (mana.Total == 0)
		{
			stringBuilder.Append("<sprite=\"ManaSprite\" name=\"").Append(0).Append("\">");
		}
		else
		{
			if (mana.Any > 0)
			{
				if (mana.Any > 9)
				{
					throw new ArgumentException("ManaGroup.Any is greater than 9");
				}
				stringBuilder.Append("<sprite=\"ManaSprite\" name=\"").Append(mana.Any).Append("\">");
			}
			foreach (ManaColor color in ManaColors.Colors)
			{
				for (int i = 0; i < mana.GetValue(color); i++)
				{
					stringBuilder.Append("<sprite=\"ManaSprite\" name=\"").Append(color.ToShortName()).Append("\">");
				}
			}
		}
		return stringBuilder.ToString();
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

	public static string WrapFluctuatedValue(int baseValue, int value)
	{
		if (value > baseValue)
		{
			return WrapByColor(value.ToString(), GlobalConfig.IncreaseColor);
		}
		if (value < baseValue)
		{
			return WrapByColor(value.ToString(), GlobalConfig.DecreaseColor);
		}
		return WrapNormalValue(value);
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
