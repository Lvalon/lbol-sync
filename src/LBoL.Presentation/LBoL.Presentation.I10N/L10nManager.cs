using System;
using System.Collections.Generic;
using System.Globalization;
using Cysharp.Threading.Tasks;
using LBoL.Core;
using LBoL.Presentation.UI;
using UnityEngine;

namespace LBoL.Presentation.I10N;

public class L10nManager : Singleton<L10nManager>
{
	private static readonly Dictionary<Locale, L10nInfo> InfoTable = new Dictionary<Locale, L10nInfo>
	{
		[Locale.En] = new L10nInfo
		{
			VnTextRevealSpeed = 50f,
			VnTextRevealAhead = 8f,
			PreferItalicInFlavor = true,
			PreferShortName = true,
			PreferWideTooltip = true,
			HideExhibitRarity = true,
			Culture = new CultureInfo("en")
		},
		[Locale.ZhHans] = new L10nInfo
		{
			VnTextRevealSpeed = 20f,
			VnTextRevealAhead = 4f,
			Culture = new CultureInfo("zh-Hans")
		},
		[Locale.ZhHant] = new L10nInfo
		{
			VnTextRevealSpeed = 20f,
			VnTextRevealAhead = 4f,
			Culture = new CultureInfo("zh-Hant")
		},
		[Locale.Ja] = new L10nInfo
		{
			VnTextRevealSpeed = 20f,
			VnTextRevealAhead = 4f,
			Culture = new CultureInfo("ja")
		},
		[Locale.Ru] = new L10nInfo
		{
			VnTextRevealSpeed = 50f,
			VnTextRevealAhead = 8f,
			PreferShortName = true,
			PreferWideTooltip = true,
			HideExhibitRarity = true,
			Culture = new CultureInfo("ru")
		},
		[Locale.Es] = new L10nInfo
		{
			VnTextRevealSpeed = 50f,
			VnTextRevealAhead = 8f,
			PreferItalicInFlavor = true,
			PreferShortName = true,
			PreferWideTooltip = true,
			HideExhibitRarity = true,
			Culture = new CultureInfo("es")
		},
		[Locale.Pl] = new L10nInfo
		{
			VnTextRevealSpeed = 50f,
			VnTextRevealAhead = 8f,
			PreferShortName = true,
			PreferWideTooltip = true,
			HideExhibitRarity = true,
			Culture = new CultureInfo("pl")
		},
		[Locale.Pt] = new L10nInfo
		{
			VnTextRevealSpeed = 50f,
			VnTextRevealAhead = 8f,
			PreferShortName = true,
			PreferWideTooltip = true,
			HideExhibitRarity = true,
			Culture = new CultureInfo("pt")
		},
		[Locale.Fr] = new L10nInfo
		{
			VnTextRevealSpeed = 50f,
			VnTextRevealAhead = 8f,
			PreferShortName = true,
			PreferWideTooltip = true,
			HideExhibitRarity = true,
			Culture = new CultureInfo("fr")
		},
		[Locale.Tr] = new L10nInfo
		{
			VnTextRevealSpeed = 50f,
			VnTextRevealAhead = 8f,
			PreferShortName = true,
			PreferWideTooltip = true,
			HideExhibitRarity = true,
			Culture = new CultureInfo("tr")
		},
		[Locale.Ko] = new L10nInfo
		{
			VnTextRevealSpeed = 20f,
			VnTextRevealAhead = 4f,
			PreferShortName = true,
			Culture = new CultureInfo("ko")
		},
		[Locale.Vi] = new L10nInfo
		{
			VnTextRevealSpeed = 50f,
			VnTextRevealAhead = 8f,
			PreferShortName = true,
			PreferWideTooltip = true,
			HideExhibitRarity = true,
			Culture = new CultureInfo("vi")
		},
		[Locale.It] = new L10nInfo
		{
			VnTextRevealSpeed = 50f,
			VnTextRevealAhead = 8f,
			PreferShortName = true,
			PreferWideTooltip = true,
			HideExhibitRarity = true,
			Culture = new CultureInfo("it")
		},
		[Locale.De] = new L10nInfo
		{
			VnTextRevealSpeed = 50f,
			VnTextRevealAhead = 8f,
			PreferShortName = true,
			PreferWideTooltip = true,
			HideExhibitRarity = true,
			Culture = new CultureInfo("de")
		},
		[Locale.Uk] = new L10nInfo
		{
			VnTextRevealSpeed = 50f,
			VnTextRevealAhead = 8f,
			PreferShortName = true,
			PreferWideTooltip = true,
			HideExhibitRarity = true,
			Culture = new CultureInfo("uk")
		},
		[Locale.Hu] = new L10nInfo
		{
			VnTextRevealSpeed = 50f,
			VnTextRevealAhead = 8f,
			PreferShortName = true,
			PreferWideTooltip = true,
			HideExhibitRarity = true,
			Culture = new CultureInfo("hu")
		},
		[Locale.Celtic] = new L10nInfo
		{
			VnTextRevealSpeed = 50f,
			VnTextRevealAhead = 8f,
			PreferItalicInFlavor = true,
			PreferShortName = true,
			PreferWideTooltip = true,
			HideExhibitRarity = true,
			Culture = new CultureInfo("en")
		}
	};

	public static L10nInfo Info { get; private set; }

	public static event Action LocaleChanged;

	private static async UniTask ReloadAsync()
	{
		Info = InfoTable[Localization.CurrentLocale];
		await UniTask.WhenAll(new List<UniTask>
		{
			Localization.ReloadCommonAsync(),
			UnitNameTable.ReloadLocalizationAsync(),
			EntityNameTable.ReloadExtraLocalizationAsync(),
			Library.ReloadLocalizationsAsync(),
			Keywords.ReloadAsync(),
			PuzzleFlags.ReloadAsync(),
			Achievements.ReloadLocalizationAsync(),
			Packs.ReloadLocalizationAsync()
		});
		foreach (UiBase item in UiManager.EnumerateAll())
		{
			await item.CustomLocalizationAsync();
		}
		LocaleChanged?.Invoke();
		CrossPlatformHelper.SetWindowTitle("Game.Title".Localize());
	}

	public static UniTask InitializeAsync()
	{
		return ReloadAsync();
	}

	public static async UniTask SetLocaleAsync(Locale locale)
	{
		if (Localization.CurrentLocale != locale)
		{
			try
			{
				Localization.SetCurrentLocale(locale);
				GameMaster.SaveSys();
			}
			catch (Exception ex)
			{
				Debug.LogError("[Localization] set locale to " + locale.ToTag() + " failed: " + ex.Message);
			}
			await ReloadAsync();
		}
	}

	public static async UniTask ReloadLocalization()
	{
		await ReloadAsync();
	}
}
