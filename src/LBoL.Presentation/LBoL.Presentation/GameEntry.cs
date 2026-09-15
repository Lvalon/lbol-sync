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
using UnityEngine.UI;

namespace LBoL.Presentation;

public class GameEntry : MonoBehaviour
{
	private static PlatformHandler _platformHandler;

	private static UniTask _audioTask;

	[SerializeField]
	private RawImage aliothStudio;

	[SerializeField]
	private RawImage shanghaiAlice;

	[SerializeField]
	private AudioMixer audioMixer;

	[SerializeField]
	private Texture2D cursorTexture;

	[SerializeField]
	private bool showIntro;

	private const float FadeTime = 0.6f;

	private const float ShowTime = 1.2f;

	public static bool PostJobEnd { get; private set; }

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
		DisplayInfo mainWindowDisplayInfo = Screen.mainWindowDisplayInfo;
		if (!ResolutionHelper.IsValidAspect(size) || size.x > mainWindowDisplayInfo.width || size.y > mainWindowDisplayInfo.height)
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
		PostJobEnd = false;
		GameObject gameObject = new GameObject("[Platform Runner]");
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		gameObject.AddComponent<PlatformHandlerRunner>().PlatformHandler = _platformHandler;
		DOTween.Init().SetCapacity(300, 30);
		aliothStudio.gameObject.SetActive(value: true);
		shanghaiAlice.gameObject.SetActive(value: true);
		aliothStudio.color = aliothStudio.color.WithA(0f);
		shanghaiAlice.color = shanghaiAlice.color.WithA(0f);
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
		return DOTween.Sequence().Append(aliothStudio.DOFade(1f, 0.6f)).AppendInterval(1.2f)
			.Append(aliothStudio.DOFade(0f, 0.6f))
			.Append(shanghaiAlice.DOFade(1f, 0.6f))
			.AppendInterval(1.2f);
	}

	private Sequence FadeOut()
	{
		return DOTween.Sequence().Append(shanghaiAlice.DOFade(0f, 0.6f));
	}

	public static UniTask GetAudioTask()
	{
		return _audioTask;
	}

	private async Task InitializeRestAsync()
	{
		int? saveIndex = null;
		try
		{
			ConfigDataManager.Initialize();
			await UniTask.NextFrame();
			_audioTask = AudioManager.InitializeAsync(audioMixer).Preserve();
			await _audioTask;
			await ResourcesHelper.PreInitializeAsync();
			await ResourcesHelper.InitializeAsync();
			await UniTask.Yield();
			await Library.RegisterAllAsync();
			await GunManager.InitializeAsync();
			await EffectManager.InitializeAsync();
			await CardWidget.LoadSprites();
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
		GameMaster.InitializePlayerPrefs(cursorTexture);
		GameMaster.StartupEnterMainMenu(saveIndex);
		await PostInitializeTask();
	}

	private async Task PostInitializeTask()
	{
		await ResourcesHelper.PostInitializeAsync();
		await Singleton<EffectManager>.Instance.PostInitializeAsync();
		await Singleton<AudioManager>.Instance.LateInitializeAsync();
		PostJobEnd = true;
	}
}
