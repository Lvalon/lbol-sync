using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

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
	private CanvasGroup dialogGroup;

	[SerializeField]
	private MusicWidget musicTemplate;

	[SerializeField]
	private Transform musicRoot;

	[SerializeField]
	private Transform discImage;

	[SerializeField]
	private Transform armParent;

	[SerializeField]
	private Toggle playToggle;

	[SerializeField]
	private Toggle loopToggle;

	[SerializeField]
	private Image loopImage;

	[SerializeField]
	private List<AudioSource> audioSourceList;

	private readonly List<MusicWidget> _musicWidgets = new List<MusicWidget>();

	private int _currentAudioIndex;

	private int _loopAudioIndex;

	private bool _isLoading;

	private CanvasGroup _canvasGroup;

	private BgmConfig _currentPlayingConfig;

	private float _loopStart;

	private float _loopEnd;

	private float _nextLoop;

	private float _currentLoop;

	private double _tempPauseStartTime;

	private double _tempPauseEndTime;

	[Header("Spectrum Area")]
	[SerializeField]
	private RectTransform spectrumArea;

	[SerializeField]
	private Color barColor = Color.white;

	[SerializeField]
	private Color capColor = Color.white;

	[Range(0f, 2f)]
	[SerializeField]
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

	private int CurrentWidgetIndex => _musicWidgets.FindIndex((MusicWidget widget) => widget.IsSelect);

	private void Awake()
	{
		musicRoot.DestroyChildren();
		foreach (var item2 in BgmConfig.AllConfig().WithIndices())
		{
			BgmConfig item = item2.elem;
			MusicWidget musicWidget = UnityEngine.Object.Instantiate(musicTemplate, musicRoot);
			musicWidget.SetMusic(item, item.No);
			if (_musicWidgets.Count == 0)
			{
				musicWidget.gameObject.AddComponent<GamepadNavigationOrigin>();
			}
			_musicWidgets.Add(musicWidget);
		}
		returnButton.onClick.AddListener(Hide);
		playToggle.onValueChanged.AddListener((bool isOn) =>
		{
			if (!isOn)
			{
				audioSourceList[_currentAudioIndex].Play();
				armParent.DOKill();
				armParent.DOLocalRotate(new Vector3(0f, 0f, -25f), 0.4f).SetEase(Ease.Linear).SetLink(gameObject)
					.SetUpdate(isIndependentUpdate: true);
				_tempPauseEndTime = AudioSettings.dspTime;
				_currentLoop += (float)(_tempPauseEndTime - _tempPauseStartTime);
				_nextLoop += (float)(_tempPauseEndTime - _tempPauseStartTime);
				if (loopToggle.isOn && _loopAudioIndex != _currentAudioIndex)
				{
					audioSourceList[1 - _currentAudioIndex].time = _loopStart;
					audioSourceList[1 - _currentAudioIndex].PlayScheduled(_nextLoop);
					audioSourceList[1 - _currentAudioIndex].SetScheduledEndTime(_nextLoop + (_loopEnd - _loopStart));
					_loopAudioIndex = 1 - _currentAudioIndex;
				}
			}
			else
			{
				audioSourceList[0].Pause();
				audioSourceList[1].Pause();
				armParent.DOKill();
				armParent.DOLocalRotate(new Vector3(0f, 0f, 0f), 0.4f).SetEase(Ease.Linear).SetLink(gameObject)
					.SetUpdate(isIndependentUpdate: true);
				_tempPauseStartTime = AudioSettings.dspTime;
			}
		});
		loopToggle.onValueChanged.AddListener((bool isOn) =>
		{
			if (isOn)
			{
				loopImage.transform.DOLocalRotate(new Vector3(0f, 0f, -360f), 5f, RotateMode.FastBeyond360).SetEase(Ease.Linear).From(Vector3.zero)
					.SetLoops(-1)
					.SetUpdate(isIndependentUpdate: true)
					.SetLink(gameObject);
			}
			else
			{
				Transform transform = loopImage.transform;
				transform.DOKill();
				transform.localEulerAngles = Vector3.zero;
				if (_loopAudioIndex != _currentAudioIndex)
				{
					audioSourceList[_loopAudioIndex].Stop();
					audioSourceList[_loopAudioIndex].time = 0f;
					_loopAudioIndex = _currentAudioIndex;
				}
				float num = audioSourceList[_currentAudioIndex].clip.length - audioSourceList[_currentAudioIndex].time;
				audioSourceList[_currentAudioIndex].SetScheduledEndTime(AudioSettings.dspTime + (double)num);
			}
		});
		InitSpectrumArea();
		StopMusic();
		_canvasGroup = GetComponent<CanvasGroup>();
	}

	protected override void OnShowing()
	{
		audioSourceList[0].outputAudioMixerGroup = AudioManager.BgmGroup;
		audioSourceList[1].outputAudioMixerGroup = AudioManager.BgmGroup;
		_currentAudioIndex = 0;
		dialogGroup.alpha = 0f;
		_tempPauseStartTime = 0.0;
		_tempPauseEndTime = 0.0;
		loopToggle.SetIsOnWithoutNotify(value: false);
		playToggle.SetIsOnWithoutNotify(value: true);
		playToggle.interactable = false;
		loopToggle.interactable = false;
		AudioManager.EnterMusicRoomFadeOutBgm();
		GameMaster.PlatformHandler.SetMainMenuInfo(MainMenuStatus.Music);
		_canvasGroup.interactable = true;
		UiManager.PushActionHandler(this);
	}

	public override void OnLocaleChanged()
	{
		foreach (MusicWidget musicWidget in _musicWidgets)
		{
			musicWidget.RefreshLocalization();
		}
		if (_currentPlayingConfig != null)
		{
			BgmConfig currentPlayingConfig = _currentPlayingConfig;
			commentText.text = (currentPlayingConfig.ID + ".Comment").TryLocalize() ?? "";
			artistText.text = currentPlayingConfig.Artist;
			originText.text = "TopInfo.Original".Localize() + (currentPlayingConfig.ID + ".Original").Localize();
			usesText.text = (currentPlayingConfig.ID + ".Name").Localize();
		}
	}

	protected override void OnHiding()
	{
		_currentPlayingConfig = null;
		AudioManager.LeaveMusicRoomFadeInBgm();
		audioSourceList[0].Stop();
		audioSourceList[1].Stop();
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
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			AudioManager.Button(1);
		}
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
		armParent.DOLocalRotate(new Vector3(0f, 0f, -25f), 0.4f).SetEase(Ease.Linear).SetLink(gameObject)
			.SetUpdate(isIndependentUpdate: true);
		string path = config.Folder + "/" + config.Path;
		try
		{
			_isLoading = true;
			discImage.localRotation = Quaternion.identity;
			AudioClip audioClip = await ResourcesHelper.LoadBgmAsync(path);
			audioSourceList[0].time = 0f;
			audioSourceList[0].clip = audioClip;
			audioSourceList[0].Play();
			audioSourceList[1].clip = audioClip;
			audioSourceList[0].volume = config.Volume;
			audioSourceList[1].volume = config.Volume;
			playToggle.isOn = false;
			playToggle.interactable = true;
			loopToggle.interactable = true;
			_currentAudioIndex = 0;
			_loopAudioIndex = 0;
			_currentPlayingConfig = config;
			dialogGroup.DOKill();
			TweenerCore<float, float, FloatOptions> tweenerCore = dialogGroup.DOFade(0f, 0.4f);
			tweenerCore.onComplete = (TweenCallback)Delegate.Combine(tweenerCore.onComplete, (TweenCallback)(() =>
			{
				commentText.text = (config.ID + ".Comment").TryLocalize() ?? "";
				artistText.text = config.Artist;
				originText.text = "TopInfo.Original".Localize() + (config.ID + ".Original").Localize();
				usesText.text = (config.ID + ".Name").Localize();
			}));
			dialogGroup.DOFade(1f, 0.4f).SetDelay(0.4f);
			float? loopStart = config.LoopStart;
			if (loopStart.HasValue)
			{
				float s = loopStart.GetValueOrDefault();
				_loopStart = s;
			}
			else
			{
				_loopStart = 0f;
			}
			loopStart = config.LoopEnd;
			if (loopStart.HasValue)
			{
				float e = loopStart.GetValueOrDefault();
				_loopEnd = e;
			}
			else
			{
				_loopEnd = audioClip.length;
			}
			_nextLoop = (float)AudioSettings.dspTime + _loopEnd;
			_currentLoop = _nextLoop;
			_isLoading = false;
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

	private void PrepareLoop()
	{
		float time = audioSourceList[_loopAudioIndex].time;
		audioSourceList[_loopAudioIndex].SetScheduledEndTime(AudioSettings.dspTime + (double)_loopEnd - (double)time);
		int num = 1 - _loopAudioIndex;
		audioSourceList[num].time = _loopStart;
		audioSourceList[num].PlayScheduled(_nextLoop);
		audioSourceList[num].SetScheduledEndTime(_nextLoop + (_loopEnd - _loopStart));
		_nextLoop += _loopEnd - _loopStart;
		_loopAudioIndex = num;
	}

	public void StopMusic()
	{
		_currentPlayingConfig = null;
		dialogGroup.DOFade(0f, 0.4f);
		audioSourceList[0].Stop();
		audioSourceList[0].clip = null;
		audioSourceList[1].Stop();
		audioSourceList[1].clip = null;
		playToggle.SetIsOnWithoutNotify(value: true);
		playToggle.interactable = false;
		Transform transform = loopImage.transform;
		transform.DOKill();
		transform.localEulerAngles = Vector3.zero;
		loopToggle.SetIsOnWithoutNotify(value: false);
		armParent.DOKill();
		armParent.DOLocalRotate(new Vector3(0f, 0f, 0f), 0.4f).SetEase(Ease.Linear).SetLink(gameObject)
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
		if (AudioSettings.dspTime + (double)((_loopEnd - _loopStart) / 2f) > (double)_nextLoop && loopToggle.isOn && !playToggle.isOn)
		{
			PrepareLoop();
		}
		if (AudioSettings.dspTime > (double)_currentLoop && loopToggle.isOn && !playToggle.isOn)
		{
			_currentAudioIndex = 1 - _currentAudioIndex;
			_currentLoop += _loopEnd - _loopStart;
		}
		if (audioSourceList[_currentAudioIndex].isPlaying)
		{
			_ = audioSourceList[_currentAudioIndex].time;
			float length = audioSourceList[_currentAudioIndex].clip.length;
			if (loopToggle.isOn)
			{
				length -= length - _loopEnd;
			}
			discImage.localEulerAngles = new Vector3(0f, 0f, audioSourceList[_currentAudioIndex].time * -10f);
			audioSourceList[_currentAudioIndex].GetSpectrumData(_spectrumData, 0, windowFunction);
		}
		else if (!loopToggle.isOn && !playToggle.isOn && CurrentWidgetIndex != -1 && !_isLoading)
		{
			if (CurrentWidgetIndex == _musicWidgets.Count - 1)
			{
				_musicWidgets[0].PlayThis();
			}
			else
			{
				_musicWidgets[CurrentWidgetIndex + 1].PlayThis();
			}
		}
		else
		{
			Array.Clear(_spectrumData, 0, _spectrumData.Length);
		}
		UpdateSpectrumArea();
	}
}
