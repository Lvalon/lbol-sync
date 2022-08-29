using System;
using System.Collections.Generic;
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
			VnTextRevealAhead = 8f
		},
		[Locale.ZhHans] = new L10nInfo
		{
			VnTextRevealSpeed = 20f,
			VnTextRevealAhead = 4f
		},
		[Locale.ZhHant] = new L10nInfo
		{
			VnTextRevealSpeed = 20f,
			VnTextRevealAhead = 4f
		},
		[Locale.Ja] = new L10nInfo
		{
			VnTextRevealSpeed = 20f,
			VnTextRevealAhead = 4f
		}
	};

	public static L10nInfo Info { get; private set; }

	public static event Action LocaleChanged;

	private static async UniTask ReloadAsync()
	{
		await Localization.ReloadOthersAsync();
		await Library.ReloadLocalizationsAsync();
		await Keywords.ReloadAsync();
		await PuzzleFlags.ReloadAsync();
		foreach (UiBase item in UiManager.EnumerateAll())
		{
			await item.CustomLocalizationAsync();
		}
		Info = InfoTable[Localization.CurrentLocale];
		LocaleChanged?.Invoke();
		CrossPlatformHelper.SetWindowTitle("Product.Name".Localize());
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
