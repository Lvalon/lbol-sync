using System;
using System.Collections.Generic;
using UnityEngine;

namespace LBoL.Core;

public static class LocalizationExtensions
{
	public static string Localize(this string key, bool decorate = true)
	{
		return Localization.Localize(key, decorate);
	}

	public static string TryLocalize(this string key, bool decorate = true)
	{
		return Localization.TryLocalize(key, decorate);
	}

	public static string LocalizeFormat(this string key, params object[] args)
	{
		return Localization.LocalizeFormat(key, args);
	}

	public static IList<string> LocalizeStrings(this string key, bool decorate = true)
	{
		return Localization.LocalizeStrings(key, decorate);
	}

	public static string LocalizeWithChar(this string key, GameRunController gameRun, bool decorate = true)
	{
		if (gameRun?.Player == null)
		{
			return key.Localize(decorate);
		}
		string text = (key + "." + gameRun.Player.Id).TryLocalize(decorate);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return key.Localize(decorate);
	}

	public static string LocalizeFormatWithChar(this string key, GameRunController gameRun, params object[] args)
	{
		if (gameRun?.Player == null)
		{
			return key.LocalizeFormat(args);
		}
		string text = key + "." + gameRun.Player.Id;
		string text2 = text.TryLocalize(decorate: false);
		if (!string.IsNullOrEmpty(text2))
		{
			try
			{
				text2 = text2.SequenceFormat(args);
				return StringDecorator.Decorate(text2);
			}
			catch (Exception ex)
			{
				Debug.LogError("[Localization] " + text + " formatting failed: " + ex.Message);
			}
		}
		return key.LocalizeFormat(args);
	}
}
