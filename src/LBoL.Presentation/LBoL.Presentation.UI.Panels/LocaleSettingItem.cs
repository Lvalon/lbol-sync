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
			Name = "日本語",
			Locale = Locale.Ja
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
			Name = "Русский",
			Locale = Locale.Ru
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
			Name = "Deutsch",
			Locale = Locale.De
		},
		new LocaleSettingItem
		{
			Name = "Tiếng Việt",
			Locale = Locale.Vi,
			IsSwitchAvailable = false
		},
		new LocaleSettingItem
		{
			Name = "Magyar",
			Locale = Locale.Hu,
			IsSwitchAvailable = false
		},
		new LocaleSettingItem
		{
			Name = "Português",
			Locale = Locale.Pt,
			IsSwitchAvailable = false
		},
		new LocaleSettingItem
		{
			Name = "한국어",
			Locale = Locale.Ko,
			IsSwitchAvailable = false
		},
		new LocaleSettingItem
		{
			Name = "Polski",
			Locale = Locale.Pl,
			IsSwitchAvailable = false
		},
		new LocaleSettingItem
		{
			Name = "Українська",
			Locale = Locale.Uk,
			IsSwitchAvailable = false
		}
	};

	public string Name { get; private set; }

	public Locale Locale { get; private set; }

	public bool IsSwitchAvailable { get; private set; } = true;

	public static IReadOnlyList<LocaleSettingItem> All => (from item in GetAvailableLocales()
		select new LocaleSettingItem
		{
			Name = GetCurrentLocaleName(item.Name, item.Locale),
			Locale = item.Locale,
			IsSwitchAvailable = item.IsSwitchAvailable
		}).ToList().AsReadOnly();

	public static IReadOnlyList<LocaleSettingItem> AllNoLocale => GetAvailableLocales().ToList().AsReadOnly();

	private static string GetCurrentLocaleName(string name, Locale locale)
	{
		return name;
	}

	private static IEnumerable<LocaleSettingItem> GetAvailableLocales()
	{
		if (!PlatformPresentationSettings.isSwitchLayout)
		{
			return _locales;
		}
		return _locales.Where((LocaleSettingItem item) => item.IsSwitchAvailable);
	}
}
