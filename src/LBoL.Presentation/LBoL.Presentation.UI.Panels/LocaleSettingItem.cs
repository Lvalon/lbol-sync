using System.Collections.Generic;
using System.Linq;
using LBoL.Core;

namespace LBoL.Presentation.UI.Panels;

public sealed class LocaleSettingItem
{
	private static readonly List<LocaleSettingItem> _locales = new List<LocaleSettingItem>
	{
		new LocaleSettingItem
		{
			Name = "English",
			Locale = Locale.En
		},
		new LocaleSettingItem
		{
			Name = "简体中文",
			Locale = Locale.ZhHans
		},
		new LocaleSettingItem
		{
			Name = "繁體中文",
			Locale = Locale.ZhHant
		},
		new LocaleSettingItem
		{
			Name = "日本語",
			Locale = Locale.Ja
		},
		new LocaleSettingItem
		{
			Name = "한국어",
			Locale = Locale.Ko
		},
		new LocaleSettingItem
		{
			Name = "Русский",
			Locale = Locale.Ru
		},
		new LocaleSettingItem
		{
			Name = "Polski",
			Locale = Locale.Pl
		},
		new LocaleSettingItem
		{
			Name = "Français",
			Locale = Locale.Fr
		},
		new LocaleSettingItem
		{
			Name = "Español",
			Locale = Locale.Es
		},
		new LocaleSettingItem
		{
			Name = "Tiếng Việt",
			Locale = Locale.Vi
		},
		new LocaleSettingItem
		{
			Name = "Українська",
			Locale = Locale.Uk
		},
		new LocaleSettingItem
		{
			Name = "Deutsch",
			Locale = Locale.De
		},
		new LocaleSettingItem
		{
			Name = "Magyar",
			Locale = Locale.Hu
		},
		new LocaleSettingItem
		{
			Name = "Português",
			Locale = Locale.Pt
		}
	};

	public string Name { get; private set; }

	public Locale Locale { get; private set; }

	public static IReadOnlyList<LocaleSettingItem> All => _locales.Select((LocaleSettingItem item) => new LocaleSettingItem
	{
		Name = GetCurrentLocaleName(item.Name, item.Locale),
		Locale = item.Locale
	}).ToList().AsReadOnly();

	public static IReadOnlyList<LocaleSettingItem> AllNoLocale => _locales.AsReadOnly();

	private static string GetCurrentLocaleName(string name, Locale locale)
	{
		Locale currentLocale = Localization.CurrentLocale;
		if (locale == currentLocale)
		{
			return name;
		}
		string text = locale.ToLocaleName();
		if (text != "")
		{
			return name + " / " + text;
		}
		return name;
	}
}
