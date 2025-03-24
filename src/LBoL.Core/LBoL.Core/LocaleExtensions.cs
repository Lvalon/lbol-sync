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
			Locale.Es => "es", 
			Locale.Pl => "pl", 
			Locale.Pt => "pt", 
			Locale.Fr => "fr", 
			Locale.Tr => "tr", 
			Locale.Ko => "ko", 
			Locale.Vi => "vi", 
			Locale.It => "it", 
			Locale.De => "de", 
			Locale.Uk => "uk", 
			Locale.Hu => "hu", 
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
			Locale.Es => "es", 
			Locale.Pl => "pl", 
			Locale.Pt => "pt", 
			Locale.Fr => "fr", 
			Locale.Tr => "tr", 
			Locale.Ko => "ko", 
			Locale.Vi => "vi", 
			Locale.It => "it", 
			Locale.De => "de", 
			Locale.Uk => "uk", 
			Locale.Hu => "hu", 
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
			"es" => Locale.Es, 
			"pl" => Locale.Pl, 
			"pt" => Locale.Pt, 
			"fr" => Locale.Fr, 
			"tr" => Locale.Tr, 
			"ko" => Locale.Ko, 
			"vi" => Locale.Vi, 
			"it" => Locale.It, 
			"de" => Locale.De, 
			"uk" => Locale.Uk, 
			"hu" => Locale.Hu, 
			_ => null, 
		};
	}
}
