using System.Collections.Generic;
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
		}
	};

	public string Name { get; private set; }

	public Locale Locale { get; private set; }

	public static IReadOnlyList<LocaleSettingItem> All => _locales.AsReadOnly();
}
