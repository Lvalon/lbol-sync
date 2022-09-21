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
			Locale.Ru => "ru", 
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
			Locale.Ru => "ru", 
			_ => throw new ArgumentOutOfRangeException("locale", locale, null), 
		};
	}

	public static Locale? TryParseLocaleTag(this string tag)
	{
		return tag switch
		{
			"en" => (Locale?)Locale.En, 
			"zh-Hans" => Locale.ZhHans, 
			"zh-Hant" => Locale.ZhHant, 
			"ja" => Locale.Ja, 
			"ru" => Locale.Ru, 
			_ => null, 
		};
	}
}
