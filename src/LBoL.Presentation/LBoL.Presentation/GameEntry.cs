using System;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.PlatformHandlers;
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

	public bool CanFadeOut { get; private set; }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
	private static void InitBeforeLogo()
	{
		PlatformHandler platformHandler = new SteamPlatformHandler();
		if (!platformHandler.Init())
		{
			Application.Quit();
		}
		else
		{
			_platformHandler = platformHandler;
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
		await UniTask.WaitUntil(() => CanFadeOut);
		if (!Application.isEditor || showIntro)
		{
			await (Tween)FadeOut();
		}
		await initializeCoroutine;
		IsIntroEnd = true;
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
		_ = 9;
		try
		{
			ConfigDataManager.Initialize();
			await ResourcesHelper.InitializeAsync();
			await UniTask.Yield();
			await AudioManager.InitializeAsync(audioMixer);
			await Library.RegisterAllAsync();
			await L10nManager.InitializeAsync();
			await GunManager.InitializeAsync();
			await EffectManager.InitializeAsync();
			CardWidget.LoadSprites();
			await UiManager.LoadDialogAsync<UpgradeCardDialog>();
			await UiManager.LoadDialogAsync<MessageDialog>();
			await UiManager.LoadPanelAsync<TopMessagePanel>(show: true);
		}
		catch (Exception exception)
		{
			Debug.LogError("Loading failed");
			Debug.LogException(exception);
			return;
		}
		Application.wantsToQuit += GameMaster.OnWantsToQuit;
		CanFadeOut = true;
		GameMaster.StartupEnterMainMenu(this);
	}
}
