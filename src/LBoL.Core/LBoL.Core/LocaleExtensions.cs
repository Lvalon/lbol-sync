using System;

namespace LBoL.Core;

public static class LocaleExtensions
{
	public static string ToTag(this Locale locale)
	{
		return locale switch
		{
			Locale.En => "en", 
			Locale.ZhHans => "zh-Hans", 
			Locale.ZhHant => "zh-Hant", 
			Locale.Ja => "ja", 
			_ => throw new ArgumentOutOfRangeException("locale", locale, null), 
		};
	}

	public static string ToAlpha2Name(this Locale locale)
	{
		return locale switch
		{
			Locale.En => "en", 
			Locale.ZhHans => "zh", 
			Locale.ZhHant => "zh", 
			Locale.Ja => "ja", 
			_ => throw new ArgumentOutOfRangeException("locale", locale, null), 
		};
	}
}
