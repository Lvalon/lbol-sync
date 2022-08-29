using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace LBoL.Presentation.UI.Panels;

public class MusicRoomPanel : UiPanel, IInputActionHandler
{
	[SerializeField]
	private Button returnButton;

	[SerializeField]
	private TextMeshProUGUI commentText;

	[SerializeField]
	private TextMeshProUGUI originText;

	[SerializeField]
	private TextMeshProUGUI artistText;

	[SerializeField]
	private TextMeshProUGUI usesText;

	[SerializeField]
	private TextMeshProUGUI timeText;

	[SerializeField]
	private CanvasGroup dialogGroup;

	[SerializeField]
	private Toggle playButton;

	[SerializeField]
	private Slider progressSlider;

	[SerializeField]
	private MusicWidget musicTemplate;

	[SerializeField]
	private Transform musicRoot;

	[SerializeField]
	private Transform discImage;

	[SerializeField]
	private Transform armParent;

	private readonly List<MusicWidget> _musicWidgets = new List<MusicWidget>();

	private AudioSource _audioSource;

	private CanvasGroup _canvasGroup;

	[Header("Spectrum Area")]
	[SerializeField]
	private RectTransform spectrumArea;

	[SerializeField]
	private Color barColor = Color.white;

	[SerializeField]
	private Color capColor = Color.white;

	[SerializeField]
	[Range(0f, 2f)]
	private float barDropSpeed = 1f;

	[SerializeField]
	private float barUpdateInterval = 0.02f;

	[SerializeField]
	private FFTWindow windowFunction = FFTWindow.Blackman;

	private const int Size = 8;

	private const int SpectrumSize = 128;

	private readonly float[] _spectrumData = new float[128];

	private readonly float[] _barValues = new float[8];

	private readonly float[] _bufferedBarValues = new float[8];

	private readonly RectTransform[] _bars = new RectTransform[8];

	private readonly RectTransform[] _caps = new RectTransform[8];

	private float _barUpdateTimeout;

	private void Awake()
	{
		musicRoot.DestroyChildren();
		foreach (var item2 in BgmConfig.AllConfig().WithIndices())
		{
			BgmConfig item = item2.elem;
			if (item.Show)
			{
				MusicWidget musicWidget = UnityEngine.Object.Instantiate(musicTemplate, musicRoot);
				musicWidget.SetMusic(item, item.No);
				_musicWidgets.Add(musicWidget);
			}
		}
		returnButton.onClick.AddListener(Hide);
		progressSlider.onValueChanged.AddListener((float value) =>
		{
			_audioSource.time = value * _audioSource.clip.length;
		});
		_audioSource = gameObject.GetOrAddComponent<AudioSource>();
		playButton.onValueChanged.AddListener((bool isOn) =>
		{
			if (!isOn)
			{
				_audioSource.Play();
				armParent.DOKill();
				armParent.DORotate(new Vector3(0f, 0f, -25f), 0.4f).SetEase(Ease.Linear).SetLink(gameObject)
					.SetUpdate(isIndependentUpdate: true);
			}
			else
			{
				_audioSource.Pause();
				armParent.DOKill();
				armParent.DORotate(new Vector3(0f, 0f, 0f), 0.4f).SetEase(Ease.Linear).SetLink(gameObject)
					.SetUpdate(isIndependentUpdate: true);
			}
		});
		InitSpectrumArea();
		StopMusic();
		_canvasGroup = GetComponent<CanvasGroup>();
	}

	protected override void OnShowing()
	{
		_audioSource.outputAudioMixerGroup = AudioManager.BgmGroup;
		dialogGroup.alpha = 0f;
		AudioManager.EnterMusicRoomFadeOutBgm();
		GameMaster.PlatformHandler.SetMainMenuInfo(MainMenuStatus.Music);
		_canvasGroup.interactable = true;
		UiManager.PushActionHandler(this);
	}

	protected override void OnHiding()
	{
		AudioManager.LeaveMusicRoomFadeInBgm();
		_audioSource.Stop();
		foreach (MusicWidget musicWidget in _musicWidgets)
		{
			musicWidget.IsSelect = false;
		}
		StopMusic();
		GameMaster.PlatformHandler.SetMainMenuInfo(MainMenuStatus.Idle);
		_canvasGroup.interactable = false;
		UiManager.PopActionHandler(this);
	}

	void IInputActionHandler.OnCancel()
	{
		returnButton.onClick.Invoke();
	}

	public async UniTask PlayMusic(BgmConfig config)
	{
		foreach (MusicWidget musicWidget in _musicWidgets)
		{
			musicWidget.Interactable = false;
			musicWidget.IsSelect = false;
		}
		armParent.DOKill();
		armParent.DORotate(new Vector3(0f, 0f, -25f), 0.4f).SetEase(Ease.Linear).SetLink(gameObject)
			.SetUpdate(isIndependentUpdate: true);
		string path = config.Folder + "/" + config.Path;
		try
		{
			_audioSource.time = 0f;
			discImage.localRotation = Quaternion.identity;
			AudioClip clip = await ResourcesHelper.LoadBgmAsync(path);
			_audioSource.clip = clip;
			playButton.isOn = false;
			playButton.interactable = true;
			_audioSource.Play();
			dialogGroup.DOKill();
			TweenerCore<float, float, FloatOptions> tweenerCore = dialogGroup.DOFade(0f, 0.4f);
			tweenerCore.onComplete = (TweenCallback)Delegate.Combine(tweenerCore.onComplete, (TweenCallback)(() =>
			{
				commentText.text = config.Comment;
				artistText.text = config.Artist;
				originText.text = "TopInfo.Original".Localize() + config.Original;
				usesText.text = config.Name;
			}));
			dialogGroup.DOFade(1f, 0.4f).SetDelay(0.4f);
			timeText.DOKill();
			progressSlider.interactable = true;
		}
		catch (Exception)
		{
			Debug.LogError("Cannot play bgm " + config.ID + " at '" + path + "'");
		}
		foreach (MusicWidget musicWidget2 in _musicWidgets)
		{
			musicWidget2.Interactable = true;
		}
	}

	public void StopMusic()
	{
		dialogGroup.DOFade(0f, 0.4f);
		_audioSource.Stop();
		_audioSource.clip = null;
		timeText.text = "0:00/0:00";
		progressSlider.interactable = false;
		progressSlider.SetValueWithoutNotify(0f);
		playButton.SetIsOnWithoutNotify(value: true);
		playButton.interactable = false;
		armParent.DOKill();
		armParent.DORotate(new Vector3(0f, 0f, 0f), 0.4f).SetEase(Ease.Linear).SetLink(gameObject)
			.SetUpdate(isIndependentUpdate: true);
	}

	private void InitSpectrumArea()
	{
		Vector2 sizeDelta = spectrumArea.sizeDelta;
		float x = sizeDelta.x;
		float y = sizeDelta.y;
		float y2 = y * 0.01f;
		float num = x / 8f;
		float num2 = num * 0.8f;
		float num3 = (num - num2) / 2f;
		for (int i = 0; i < 8; i++)
		{
			GameObject gameObject = new GameObject($"Bar {i:00}", typeof(RectTransform));
			RectTransform rectTransform = (RectTransform)gameObject.transform;
			rectTransform.SetParent(spectrumArea, worldPositionStays: false);
			rectTransform.pivot = Vector2.zero;
			rectTransform.anchorMin = Vector2.zero;
			rectTransform.anchorMax = Vector2.zero;
			rectTransform.anchoredPosition = new Vector2(num3, 0f);
			rectTransform.sizeDelta = new Vector2(num2, y);
			gameObject.AddComponent<RawImage>().color = barColor;
			_bars[i] = rectTransform;
			GameObject gameObject2 = new GameObject($"Cap {i:00}", typeof(RectTransform));
			RectTransform rectTransform2 = (RectTransform)gameObject2.transform;
			rectTransform2.SetParent(spectrumArea, worldPositionStays: false);
			rectTransform2.pivot = Vector2.zero;
			rectTransform2.anchorMin = Vector2.zero;
			rectTransform2.anchorMax = Vector2.zero;
			rectTransform2.anchoredPosition = new Vector2(num3, 0f);
			rectTransform2.sizeDelta = new Vector2(num2, y2);
			gameObject2.AddComponent<RawImage>().color = capColor;
			_caps[i] = rectTransform2;
			num3 += num;
		}
	}

	private void UpdateSpectrumArea()
	{
		_barUpdateTimeout -= Time.unscaledDeltaTime;
		if (_barUpdateTimeout < 0f)
		{
			_barUpdateTimeout = barUpdateInterval;
			int num = 1;
			for (int i = 0; i < 8; i++)
			{
				int num2 = num / 2;
				_barValues[i] = 0f;
				for (int j = num2; j < num; j++)
				{
					_barValues[i] += _spectrumData[j];
				}
				_barValues[i] = Math.Min(_barValues[i], 1f);
				num *= 2;
			}
		}
		for (int k = 0; k < 8; k++)
		{
			if (_bufferedBarValues[k] < _barValues[k])
			{
				_bufferedBarValues[k] = _barValues[k];
			}
			else
			{
				_bufferedBarValues[k] = Mathf.MoveTowards(_bufferedBarValues[k], _barValues[k], barDropSpeed * Time.deltaTime);
			}
		}
		float y = spectrumArea.sizeDelta.y;
		for (int l = 0; l < 8; l++)
		{
			RectTransform obj = _bars[l];
			Vector2 sizeDelta = obj.sizeDelta;
			sizeDelta.y = _barValues[l] * y;
			obj.sizeDelta = sizeDelta;
			RectTransform obj2 = _caps[l];
			Vector2 anchoredPosition = obj2.anchoredPosition;
			anchoredPosition.y = _bufferedBarValues[l] * y;
			obj2.anchoredPosition = anchoredPosition;
		}
	}

	private void Update()
	{
		if (_audioSource.isPlaying)
		{
			float time = _audioSource.time;
			float length = _audioSource.clip.length;
			progressSlider.SetValueWithoutNotify(_audioSource.time / _audioSource.clip.length);
			discImage.localEulerAngles = new Vector3(0f, 0f, _audioSource.time * 4f);
			timeText.text = SecondsToString(time.FloorToInt()) + "/" + SecondsToString(length.RoundToInt());
			_audioSource.GetSpectrumData(_spectrumData, 0, windowFunction);
		}
		else
		{
			Array.Clear(_spectrumData, 0, _spectrumData.Length);
		}
		UpdateSpectrumArea();
		static string SecondsToString(int seconds)
		{
			var (num, num2) = seconds.DivRem(60);
			return num + ":" + num2.ToString("00");
		}
	}
}
