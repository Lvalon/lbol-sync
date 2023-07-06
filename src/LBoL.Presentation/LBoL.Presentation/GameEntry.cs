using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Helpers;
using LBoL.Core.PlatformHandlers;
using LBoL.Core.SaveData;
using LBoL.Presentation.Bullet;
using LBoL.Presentation.Effect;
using LBoL.Presentation.I10N;
using LBoL.Presentation.UI;
using LBoL.Presentation.UI.Dialogs;
using LBoL.Presentation.UI.Panels;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;
using UnityEngine.Audio;

namespace LBoL.Presentation;

public class GameEntry : MonoBehaviour
{
	private static PlatformHandler _platformHandler;

	[SerializeField]
	private SpriteRenderer bg;

	[SerializeField]
	private SpriteRenderer logo;

	[SerializeField]
	private SpriteRenderer zun;

	[SerializeField]
	private AudioMixer audioMixer;

	[SerializeField]
	private bool showIntro;

	private const float FadeTime = 0.6f;

	private const float ShowTime = 1.2f;

	public bool IsIntroEnd { get; private set; }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
	private static void InitBeforeLogo()
	{
		PlatformHandler platformHandler = new SteamPlatformHandler();
		if (!platformHandler.Init())
		{
			Application.Quit();
			return;
		}
		_platformHandler = platformHandler;
		Vector2Int size = new Vector2Int(Screen.width, Screen.height);
		if (!ResolutionHelper.IsValidAspect(size))
		{
			IReadOnlyList<Vector2Int> availableResolutions = ResolutionHelper.GetAvailableResolutions();
			if (availableResolutions.Count == 0)
			{
				Debug.LogError($"No avaliable resolutions found for screen size {size.x} x {size.y}");
				return;
			}
			Vector2Int vector2Int = availableResolutions.Last();
			Debug.LogWarning($"Window size is invalid for this game, trying to resize to {vector2Int.x} x {vector2Int.y}");
			Screen.SetResolution(vector2Int.x, vector2Int.y, Screen.fullScreen);
		}
	}

	private void Awake()
	{
		GameObject gameObject = new GameObject("[Platform Runner]");
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		gameObject.AddComponent<PlatformHandlerRunner>().PlatformHandler = _platformHandler;
		DOTween.Init().SetCapacity(300, 30);
		bg.gameObject.SetActive(value: true);
		logo.gameObject.SetActive(value: true);
		zun.gameObject.SetActive(value: true);
		bg.color = bg.color.WithA(0f);
		logo.color = logo.color.WithA(0f);
		zun.color = zun.color.WithA(0f);
		StartAsync();
	}

	private async UniTask StartAsync()
	{
		Task initializeCoroutine = InitializeRestAsync();
		if (!Application.isEditor || showIntro)
		{
			await (Tween)FadeIn();
		}
		if (!Application.isEditor || showIntro)
		{
			await (Tween)FadeOut();
		}
		IsIntroEnd = true;
		await initializeCoroutine;
	}

	private Sequence FadeIn()
	{
		return DOTween.Sequence().Append(bg.DOFade(1f, 0.6f)).Join(logo.DOFade(1f, 0.6f))
			.AppendInterval(1.2f)
			.Append(logo.DOFade(0f, 0.6f))
			.Append(zun.DOFade(1f, 0.6f))
			.AppendInterval(1.2f);
	}

	private Sequence FadeOut()
	{
		return DOTween.Sequence().Append(bg.DOFade(0f, 0.6f)).Join(zun.DOFade(0f, 0.6f));
	}

	private async Task InitializeRestAsync()
	{
		int? saveIndex = null;
		try
		{
			ConfigDataManager.Initialize();
			await UniTask.NextFrame();
			await AudioManager.InitializeAsync(audioMixer);
			await ResourcesHelper.InitializeAsync();
			await UniTask.Yield();
			await Library.RegisterAllAsync();
			await GunManager.InitializeAsync();
			await EffectManager.InitializeAsync();
			CardWidget.LoadSprites();
			await UniTask.WaitUntil(() => IsIntroEnd);
			string path = Path.Combine(_platformHandler.GetSaveDataFolder(), GameMaster.SysFileName);
			Locale? locale = null;
			if (File.Exists(path))
			{
				try
				{
					SysSaveData sysSaveData = SaveDataHelper.DeserializeSys(File.ReadAllBytes(path));
					saveIndex = sysSaveData.SaveIndex;
					string locale2 = sysSaveData.Locale;
					locale = ((locale2 != null) ? new Locale?(EnumHelper<Locale>.Parse(locale2)) : ((Locale?)null));
				}
				catch (Exception exception)
				{
					Debug.LogError("Failed to load sys save data");
					Debug.LogException(exception);
				}
			}
			if (!locale.HasValue)
			{
				await UniTask.WaitUntil(() => UiManager.IsInitialized);
				await UiManager.LoadPanelAsync<StartupSelectLocalePanel>();
				locale = await UiManager.GetPanel<StartupSelectLocalePanel>().ShowAsync(_platformHandler.GetDefaultLocale());
			}
			Localization.SetCurrentLocale(locale.Value);
			await L10nManager.InitializeAsync();
			await UiManager.LoadDialogAsync<MessageDialog>();
			await UiManager.LoadDialogAsync<UpgradeCardDialog>();
			await UiManager.LoadDialogAsync<RemoveCardDialog>();
			await UiManager.LoadDialogAsync<TransformCardDialog>();
			await UiManager.LoadPanelAsync<TopMessagePanel>(show: true);
		}
		catch (Exception exception2)
		{
			Debug.LogError("Loading failed");
			Debug.LogException(exception2);
			return;
		}
		Application.wantsToQuit += GameMaster.OnWantsToQuit;
		GameMaster.StartupEnterMainMenu(saveIndex);
	}
}
