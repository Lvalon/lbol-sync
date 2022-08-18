using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core;
using UnityEngine;
using UnityEngine.Audio;

namespace LBoL.Presentation;

public class AudioManager : Singleton<AudioManager>
{
	private class SfxEntry
	{
		public double ReplayLimit { get; }

		public float Volume { get; }

		public AudioClip Clip { get; }

		public AudioSource Source { get; set; }

		public List<AudioClip> Clips { get; }

		public List<AudioSource> Sources { get; }

		public double PreviousPlayTime { get; set; }

		public bool Randomized { get; }

		public int PreviousIndex { get; set; }

		public SfxEntry(double replayLimit, float volume, AudioClip clip)
		{
			ReplayLimit = replayLimit;
			Volume = Mathf.Clamp(volume, 0f, 1f);
			Clip = clip;
		}

		public SfxEntry(double replayLimit, float volume)
		{
			ReplayLimit = replayLimit;
			Volume = Mathf.Clamp(volume, 0f, 1f);
			Clips = new List<AudioClip>();
			Sources = new List<AudioSource>();
			Randomized = true;
		}
	}

	private class UiEntry
	{
		public float Volume { get; }

		public AudioClip Clip { get; }

		public List<AudioClip> Clips { get; }

		public bool Randomized { get; }

		public int PreviousIndex { get; set; }

		public UiEntry(AudioClip clip, float volume)
		{
			Clip = clip;
			Volume = volume;
		}

		public UiEntry(float volume)
		{
			Volume = volume;
			Clips = new List<AudioClip>();
			Randomized = true;
		}
	}

	private sealed class LoopAudioSource
	{
		private readonly AudioSource[] _sources = new AudioSource[2];

		private int _sourceIndex;

		public float DefaultVolume;

		private float _loopStart;

		private float _loopEnd;

		private float _nextLoop;

		private bool _looping;

		private int _currentIndex;

		private float _currentEnd;

		public AudioClip Clip => _sources[0].clip;

		public float Volume
		{
			get
			{
				return _sources[0].volume;
			}
			set
			{
				AudioSource obj = _sources[0];
				float volume = (_sources[1].volume = value);
				obj.volume = volume;
			}
		}

		public int Priority
		{
			get
			{
				return _sources[0].priority;
			}
			set
			{
				AudioSource obj = _sources[0];
				int priority = (_sources[1].priority = value);
				obj.priority = priority;
			}
		}

		public float Time => _sources[_currentIndex].time;

		public bool Layer0 { get; set; }

		public void OnUpdate()
		{
			if (_looping)
			{
				if (AudioSettings.dspTime + (double)((_loopEnd - _loopStart) / 2f) > (double)_nextLoop)
				{
					PrepareLoop();
				}
				if (AudioSettings.dspTime > (double)_currentEnd)
				{
					_currentIndex = 1 - _currentIndex;
					_currentEnd += _loopEnd - _loopStart;
				}
			}
		}

		private void PrepareLoop()
		{
			int num = 1 - _sourceIndex;
			_sources[num].time = _loopStart;
			_sources[num].PlayScheduled(_nextLoop);
			_sources[num].SetScheduledEndTime(_nextLoop + (_loopEnd - _loopStart));
			_nextLoop += _loopEnd - _loopStart;
			_sourceIndex = num;
		}

		public LoopAudioSource(GameObject go, AudioMixerGroup group)
		{
			_sources[0] = go.AddComponent<AudioSource>();
			_sources[0].outputAudioMixerGroup = group;
			_sources[1] = go.AddComponent<AudioSource>();
			_sources[1].outputAudioMixerGroup = group;
		}

		public void SetClip(AudioClip clip, float loopStart, float loopEnd, float volume = 1f)
		{
			AudioSource obj = _sources[0];
			AudioClip clip2 = (_sources[1].clip = clip);
			obj.clip = clip2;
			AudioSource obj2 = _sources[0];
			float time = (_sources[1].time = 0f);
			obj2.time = time;
			_loopStart = loopStart;
			_loopEnd = loopEnd;
			DefaultVolume = volume;
			_sourceIndex = 0;
			_currentIndex = 0;
		}

		public void ClearClip()
		{
			AudioSource obj = _sources[0];
			AudioClip clip = (_sources[1].clip = null);
			obj.clip = clip;
		}

		public void Play(float start)
		{
			if (start < 0f || start > _loopEnd - 2f)
			{
				start = 0f;
			}
			_sources[0].time = start;
			Volume = DefaultVolume;
			_nextLoop = (float)AudioSettings.dspTime + _loopEnd - start;
			_currentEnd = _nextLoop;
			_sources[0].Play();
			_sources[0].SetScheduledEndTime(AudioSettings.dspTime + (double)_loopEnd - (double)start);
			_looping = true;
			PrepareLoop();
		}

		public void Stop()
		{
			_sources[0].Stop();
			_sources[1].Stop();
		}
	}

	private const string MasterVolumeName = "MasterVolume";

	private const string BgmVolumeName = "BgmVolume";

	private const string UiVolumeName = "UiVolume";

	private const string SfxVolumeName = "SfxVolume";

	private const string IsBackgroundMuteName = "IsBackgroundMute";

	private readonly Dictionary<string, SfxEntry> _sfxTable = new Dictionary<string, SfxEntry>();

	private static Coroutine _bgmCoroutine;

	private static Coroutine _uiBgmCoroutine;

	private bool _initialized;

	private AudioMixer _mixer;

	private float _masterVolume;

	private AudioMixerGroup _bgmGroup;

	private AudioMixerGroup _sfxGroup;

	private AudioMixerGroup _uiGroup;

	private LoopAudioSource _bgmSource;

	private readonly Dictionary<string, UiEntry> _uiTable = new Dictionary<string, UiEntry>();

	private AudioSource _uiSource;

	private AudioSource _uiSourceInBgmMixer;

	private bool _isBackgroundMute;

	private bool _isApplicationFocused;

	private GameObject _sourceHolder;

	private const bool ALL_RANDOM = false;

	private const bool NO_REPLAY_LIMIT = false;

	private const double RE_PLAY_RATIO = 0.6;

	public string layer0Id;

	public float layer0Time;

	public bool inLayer0 = true;

	public bool playingUiBgm;

	public static AudioMixerGroup BgmGroup => GuardedGetInstance()._bgmGroup;

	public static float MasterVolume
	{
		get
		{
			return GuardedGetInstance().GetMasterVolume();
		}
		set
		{
			GuardedGetInstance().SetMasterVolume(value, setPrefs: true);
		}
	}

	public static float BgmVolume
	{
		get
		{
			return GuardedGetInstance().GetVolume("BgmVolume");
		}
		set
		{
			GuardedGetInstance().SetVolume("BgmVolume", value, setPrefs: true);
		}
	}

	public static float UiVolume
	{
		get
		{
			return GuardedGetInstance().GetVolume("UiVolume");
		}
		set
		{
			GuardedGetInstance().SetVolume("UiVolume", value, setPrefs: true);
		}
	}

	public static float SfxVolume
	{
		get
		{
			return GuardedGetInstance().GetVolume("SfxVolume");
		}
		set
		{
			GuardedGetInstance().SetVolume("SfxVolume", value, setPrefs: true);
		}
	}

	public static bool IsBackgroundMute
	{
		get
		{
			return GuardedGetInstance().GetIsBackgroundMute();
		}
		set
		{
			GuardedGetInstance().SetIsBackgroundMute(value);
		}
	}

	public static event Action<BgmConfig> BgmChanged;

	private void EnsureInitialized()
	{
		if (!_initialized)
		{
			throw new InvalidOperationException("AudioManager.InitializeAsync must be called before use.");
		}
	}

	private static AudioManager GuardedGetInstance()
	{
		AudioManager instance = Singleton<AudioManager>.Instance;
		instance.EnsureInitialized();
		return instance;
	}

	public static UniTask InitializeAsync(AudioMixer mixer)
	{
		return Singleton<AudioManager>.Instance.InternalInitializeAsync(mixer);
	}

	private void InitVolume(string volumeName)
	{
		if (PlayerPrefs.HasKey(volumeName))
		{
			SetVolume(volumeName, PlayerPrefs.GetFloat(volumeName));
		}
		else
		{
			PlayerPrefs.SetFloat(volumeName, GetVolume(volumeName));
		}
	}

	private float GetVolume(string volumeName)
	{
		if (!_mixer.GetFloat(volumeName, out var value))
		{
			throw new ArgumentException("Cannot get '" + volumeName + "' of AudioMixer", "volumeName");
		}
		return Mathf.Clamp01(Mathf.Pow(10f, value / 20f));
	}

	private float GetMasterVolume()
	{
		return GetVolume("MasterVolume");
	}

	private void SetVolume(string volumeName, float value, bool setPrefs = false)
	{
		float value2 = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;
		if (!_mixer.SetFloat(volumeName, value2))
		{
			throw new ArgumentException("Cannot set '" + volumeName + "' of AudioMixer", "volumeName");
		}
		if (setPrefs)
		{
			PlayerPrefs.SetFloat(volumeName, value);
		}
	}

	private void InternalSetMasterVolume(float value)
	{
		value = ((!_isBackgroundMute) ? value : (_isApplicationFocused ? value : 0f));
		float value2 = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;
		if (!_mixer.SetFloat("MasterVolume", value2))
		{
			throw new ArgumentException("Cannot set 'MasterVolume' of AudioMixer", "MasterVolume");
		}
	}

	private void SetMasterVolume(float value, bool setPrefs = false)
	{
		InternalSetMasterVolume(value);
		_masterVolume = value;
		if (setPrefs)
		{
			PlayerPrefs.SetFloat("MasterVolume", value);
		}
	}

	private bool GetIsBackgroundMute()
	{
		return _isBackgroundMute;
	}

	private void SetIsBackgroundMute(bool mute)
	{
		if (mute != _isBackgroundMute)
		{
			_isBackgroundMute = mute;
			InternalSetMasterVolume(_masterVolume);
			PlayerPrefs.SetInt("IsBackgroundMute", mute ? 1 : 0);
		}
	}

	private async UniTask InternalInitializeAsync(AudioMixer mixer)
	{
		if (_initialized)
		{
			return;
		}
		GameObject go = gameObject;
		_sourceHolder = new GameObject
		{
			name = "SourceHolder"
		};
		_sourceHolder.transform.SetParent(transform);
		_mixer = mixer;
		_bgmGroup = _mixer.FindMatchingGroups("Bgm")[0];
		_sfxGroup = _mixer.FindMatchingGroups("Sfx")[0];
		_uiGroup = mixer.FindMatchingGroups("Ui")[0];
		InitVolume("MasterVolume");
		_masterVolume = GetMasterVolume();
		InitVolume("BgmVolume");
		InitVolume("UiVolume");
		InitVolume("SfxVolume");
		if (PlayerPrefs.HasKey("IsBackgroundMute"))
		{
			_isBackgroundMute = PlayerPrefs.GetInt("IsBackgroundMute") != 0;
		}
		else
		{
			Debug.Log("Cannot find IsBackgroundMute in PlayerPrefs");
			_isBackgroundMute = false;
			PlayerPrefs.SetInt("IsBackgroundMute", 0);
		}
		_isApplicationFocused = Application.isFocused;
		PlayerPrefs.Save();
		_bgmSource = new LoopAudioSource(go, _bgmGroup)
		{
			Priority = 10
		};
		int length2;
		foreach (SfxConfig config in SfxConfig.AllConfig())
		{
			string path = config.Folder + "/" + config.Path;
			int num = path.IndexOf('{');
			int num2 = path.IndexOf('}');
			if (num < 0 && num2 < 0)
			{
				try
				{
					AudioClip clip = await ResourcesHelper.LoadSfxAsync(path);
					SfxEntry value = new SfxEntry(config.Rep, config.Volume, clip);
					_sfxTable.Add(config.Name, value);
				}
				catch (Exception ex)
				{
					Debug.LogError("Cannot load SFX at " + path + ": " + ex.Message);
				}
			}
			else if (num >= 0 && num < num2)
			{
				if (path.IndexOf('{', num + 1) >= 0 || path.IndexOf('}', num2 + 1) > 0)
				{
					Debug.LogError("Invalid SFX path: " + path);
					continue;
				}
				int num3 = path.IndexOf('-', num + 1, num2 - num - 1);
				if (num3 < 0)
				{
					Debug.LogError("Invalid SFX path: " + path);
					continue;
				}
				string text = path;
				int num4 = num + 1;
				int length = num3 - num4;
				string text2 = text.Substring(num4, length);
				string text3 = path;
				length = num3 + 1;
				num4 = num2 - length;
				string text4 = text3.Substring(length, num4);
				length2 = text2.Length;
				if (length2 != text4.Length)
				{
					Debug.LogError("Invalid SFX path: " + path);
					continue;
				}
				if (!int.TryParse(text2, out var result) || !int.TryParse(text4, out var end) || result >= end)
				{
					Debug.LogError("Invalid SFX path: " + path);
					continue;
				}
				string text5 = path;
				num4 = num - 0;
				string prefix = text5.Substring(0, num4);
				string text6 = path;
				int length3 = text6.Length;
				num4 = num2 + 1;
				length = length3 - num4;
				string suffix = text6.Substring(num4, length);
				SfxEntry entry = new SfxEntry(config.Rep, config.Volume);
				for (int i = result; i <= end; i = length)
				{
					string path2 = prefix + i.ToString().PadLeft(length2, '0') + suffix;
					try
					{
						AudioClip item = await ResourcesHelper.LoadSfxAsync(path2);
						entry.Clips.Add(item);
					}
					catch (Exception ex2)
					{
						Debug.LogError("Cannot load SFX at " + path + ": " + ex2.Message);
					}
					length = i + 1;
				}
				_sfxTable.Add(config.Name, entry);
			}
			else
			{
				Debug.LogError("Invalid SFX path: " + path);
			}
		}
		foreach (SfxEntry value2 in _sfxTable.Values)
		{
			if (value2.Randomized)
			{
				foreach (AudioClip clip3 in value2.Clips)
				{
					AudioSource audioSource = gameObject.AddComponent<AudioSource>();
					audioSource.clip = clip3;
					audioSource.outputAudioMixerGroup = _sfxGroup;
					audioSource.volume = value2.Volume;
					value2.Sources.Add(audioSource);
				}
			}
			else
			{
				value2.Source = gameObject.AddComponent<AudioSource>();
				value2.Source.clip = value2.Clip;
				value2.Source.outputAudioMixerGroup = _sfxGroup;
				value2.Source.volume = value2.Volume;
			}
		}
		_uiSource = gameObject.AddComponent<AudioSource>();
		_uiSource.outputAudioMixerGroup = _uiGroup;
		_uiSourceInBgmMixer = gameObject.AddComponent<AudioSource>();
		_uiSourceInBgmMixer.outputAudioMixerGroup = _bgmGroup;
		foreach (UiSoundConfig config2 in UiSoundConfig.AllConfig())
		{
			string path = config2.Folder + "/" + config2.Path;
			int num5 = path.IndexOf('{');
			int num6 = path.IndexOf('}');
			if (num5 < 0 && num6 < 0)
			{
				try
				{
					AudioClip clip2 = await ResourcesHelper.LoadUiSoundAsync(config2.Folder + "/" + config2.Path);
					_uiTable.Add(config2.Name, new UiEntry(clip2, config2.Volume));
				}
				catch (Exception ex3)
				{
					Debug.LogError("Cannot load Ui at " + path + ": " + ex3.Message);
				}
			}
			else if (num5 >= 0 && num5 < num6)
			{
				if (path.IndexOf('{', num5 + 1) >= 0 || path.IndexOf('}', num6 + 1) > 0)
				{
					Debug.LogError("Invalid Ui path: " + path);
					continue;
				}
				int num7 = path.IndexOf('-', num5 + 1, num6 - num5 - 1);
				if (num7 < 0)
				{
					Debug.LogError("Invalid Ui path: " + path);
					continue;
				}
				string text7 = path;
				int length = num5 + 1;
				int num4 = num7 - length;
				string text8 = text7.Substring(length, num4);
				string text9 = path;
				num4 = num7 + 1;
				length = num6 - num4;
				string text10 = text9.Substring(num4, length);
				int end = text8.Length;
				if (end != text10.Length)
				{
					Debug.LogError("Invalid Ui path: " + path);
					continue;
				}
				if (!int.TryParse(text8, out var result2) || !int.TryParse(text10, out length2) || result2 >= length2)
				{
					Debug.LogError("Invalid Ui path: " + path);
					continue;
				}
				string text11 = path;
				length = num5 - 0;
				string suffix = text11.Substring(0, length);
				string text12 = path;
				int length4 = text12.Length;
				length = num6 + 1;
				num4 = length4 - length;
				string prefix = text12.Substring(length, num4);
				UiEntry entry2 = new UiEntry(config2.Volume);
				for (int i = result2; i <= length2; i = num4)
				{
					string path3 = suffix + i.ToString().PadLeft(end, '0') + prefix;
					try
					{
						AudioClip item2 = await ResourcesHelper.LoadUiSoundAsync(path3);
						entry2.Clips.Add(item2);
					}
					catch (Exception ex4)
					{
						Debug.LogError("Cannot load Ui at " + path + ": " + ex4.Message);
					}
					num4 = i + 1;
				}
				_uiTable.Add(config2.Name, entry2);
			}
			else
			{
				Debug.LogError("Invalid Ui path: " + path);
			}
		}
		_initialized = true;
	}

	private static void CancelBgmCoroutine()
	{
		Singleton<AudioManager>.Instance._bgmSource.Volume = 1f;
		if (_bgmCoroutine != null)
		{
			Singleton<AudioManager>.Instance.StopCoroutine(_bgmCoroutine);
			_bgmCoroutine = null;
		}
	}

	private IEnumerator CoFadeOutAndPlayBgm(BgmConfig config, float fadeOutInterval, float fadeInInterval, float start, bool layer0)
	{
		string path = config.Folder + "/" + config.Path;
		AudioClip newBgm = null;
		yield return UniTask.ToCoroutine(async () =>
		{
			try
			{
				newBgm = await ResourcesHelper.LoadBgmAsync(path);
			}
			catch (Exception ex)
			{
				Debug.LogError("Cannot load BGM at " + path + ": " + ex.Message);
			}
		});
		if (!(newBgm == null))
		{
			yield return CoFadeOutBgm(fadeOutInterval);
			_bgmSource.SetClip(newBgm, config.LoopStart.GetValueOrDefault(), config.LoopEnd ?? newBgm.length);
			_bgmSource.Layer0 = layer0;
			_bgmSource.Play(start);
			BgmChanged?.Invoke(config);
			if (fadeInInterval > 0f)
			{
				yield return CoFadeInBgm(fadeInInterval);
			}
			else
			{
				_bgmSource.Volume = _bgmSource.DefaultVolume;
			}
		}
	}

	private IEnumerator CoFadeInBgm(float interval)
	{
		if (_bgmSource.Clip != null && interval > 0f)
		{
			float remain = interval;
			while (remain > 0f)
			{
				remain = Math.Max(remain - Time.deltaTime, 0f);
				_bgmSource.Volume = _bgmSource.DefaultVolume - remain / interval;
				yield return null;
			}
		}
		_bgmSource.Volume = _bgmSource.DefaultVolume;
		_bgmCoroutine = null;
	}

	private IEnumerator CoFadeOutBgm(float interval)
	{
		float startVol = _bgmSource.Volume;
		if (_bgmSource.Clip != null)
		{
			if (interval > 0f)
			{
				float remain = interval;
				while (remain > 0f)
				{
					remain = Math.Max(remain - Time.deltaTime, 0f);
					_bgmSource.Volume = remain / interval * startVol;
					yield return null;
				}
			}
			_bgmSource.Stop();
			ResourcesHelper.Release(_bgmSource.Clip);
			_bgmSource.ClearClip();
		}
		_bgmCoroutine = null;
	}

	public static void FadeOutBgm(float interval)
	{
		GuardedGetInstance().InternalFadeOutBgm(interval);
	}

	private void InternalFadeOutBgm(float interval)
	{
		CancelBgmCoroutine();
		_bgmCoroutine = Singleton<AudioManager>.Instance.StartCoroutine(CoFadeOutBgm(interval));
	}

	public static void StopBgm()
	{
		GuardedGetInstance().InternalStopBgm();
	}

	private void InternalStopBgm()
	{
		CancelBgmCoroutine();
		if (_bgmSource.Clip != null)
		{
			ResourcesHelper.Release(_bgmSource.Clip);
			_bgmSource.ClearClip();
		}
	}

	public static void PlayBgm(string id, float startTime = 0f, bool layer0 = false)
	{
		FadeOutAndPlayBgm(id, 0f, 0f, startTime, layer0);
	}

	public static void FadeOutAndPlayBgm(string id, float fadeOutInterval = 1f, float fadeInInterval = 0f, float startTime = 0f, bool layer0 = false)
	{
		GuardedGetInstance().InternalFadeOutAndPlayBgm(id, fadeOutInterval, fadeInInterval, startTime, layer0);
	}

	private void InternalFadeOutAndPlayBgm(string id, float fadeOutInterval, float fadeInInterval, float startTime, bool layer0)
	{
		BgmConfig bgmConfig = BgmConfig.FromID(id);
		if (bgmConfig == null)
		{
			throw new ArgumentException("Bgm '" + id + "' not found in config");
		}
		if (bgmConfig.LoopStart > bgmConfig.LoopEnd)
		{
			throw new ArgumentException($"Bgm '{id}' loop-start ({bgmConfig.LoopStart}) > loop-end ({bgmConfig.LoopEnd})");
		}
		CancelBgmCoroutine();
		_bgmCoroutine = StartCoroutine(CoFadeOutAndPlayBgm(bgmConfig, fadeOutInterval, fadeInInterval, startTime, layer0));
	}

	public static void PlaySfx(string sfxName)
	{
		GuardedGetInstance().PlaySfxHandler(sfxName);
	}

	public static void PlaySfx(string sfxName, float delay)
	{
		GuardedGetInstance().StartCoroutine(PlaySfxRunner(sfxName, delay));
	}

	private static IEnumerator PlaySfxRunner(string sfxName, float delay)
	{
		yield return new WaitForSeconds(delay);
		PlaySfx(sfxName);
	}

	private void PlaySfxHandler(string sfxName)
	{
		if (!sfxName.IsNullOrEmpty() && !(sfxName == "Empty"))
		{
			if (!_sfxTable.TryGetValue(sfxName, out var value))
			{
				Debug.LogWarning("Sfx with name " + sfxName + " not found");
			}
			else if (AudioSettings.dspTime > value.PreviousPlayTime + value.ReplayLimit)
			{
				InternalPlaySfx(value);
			}
			else if (AudioSettings.dspTime > value.PreviousPlayTime + value.ReplayLimit * 0.6)
			{
				InternalPlaySfxOneMore(value);
			}
		}
	}

	private void InternalPlaySfx(SfxEntry entry)
	{
		AudioSource sfxSource = GetSfxSource(entry);
		InternalPlaySfxImmediately(sfxSource);
		entry.PreviousPlayTime = AudioSettings.dspTime;
	}

	private void InternalPlaySfx(SfxEntry entry, double scheduledTime)
	{
		AudioSource sfxSource = GetSfxSource(entry);
		InternalPlaySfxScheduled(sfxSource, scheduledTime);
		entry.PreviousPlayTime = scheduledTime;
	}

	private void InternalPlaySfxOneMore(SfxEntry entry)
	{
		double scheduledTime = entry.PreviousPlayTime + entry.ReplayLimit;
		InternalPlaySfx(entry, scheduledTime);
	}

	private AudioSource GetSfxSource(SfxEntry entry)
	{
		AudioSource result;
		if (entry.Randomized)
		{
			int count = entry.Sources.Count;
			int num = UnityEngine.Random.Range(0, count - 1);
			if (num >= entry.PreviousIndex)
			{
				num++;
			}
			result = entry.Sources[num];
			entry.PreviousIndex = num;
		}
		else
		{
			result = entry.Source;
		}
		return result;
	}

	private void InternalPlaySfxImmediately(AudioSource template)
	{
		AudioSource audioSource = _sourceHolder.AddComponent<AudioSource>();
		audioSource.clip = template.clip;
		audioSource.outputAudioMixerGroup = template.outputAudioMixerGroup;
		audioSource.volume = template.volume;
		audioSource.Play();
		UnityEngine.Object.Destroy(audioSource, audioSource.clip.length + 1f);
	}

	private void InternalPlaySfxScheduled(AudioSource template, double scheduledTime)
	{
		double num = scheduledTime - AudioSettings.dspTime;
		if (num >= 0.0)
		{
			AudioSource audioSource = _sourceHolder.AddComponent<AudioSource>();
			audioSource.clip = template.clip;
			audioSource.outputAudioMixerGroup = template.outputAudioMixerGroup;
			audioSource.volume = template.volume;
			audioSource.PlayScheduled(scheduledTime);
			UnityEngine.Object.Destroy(audioSource, (float)num + audioSource.clip.length + 1f);
		}
		else
		{
			Debug.LogWarning("一个音效的预定下次播放时间，早于当前时间，舍弃这次预定。");
		}
	}

	public static void PlayUi(string key, bool bgmMixer = false)
	{
		GuardedGetInstance().InternalPlayUi(key, bgmMixer);
	}

	private void InternalPlayUi(string key, bool bgmMixer)
	{
		if (!_uiTable.TryGetValue(key, out var value))
		{
			Debug.LogWarning("Ui sound '" + key + "' not found");
		}
		else if (bgmMixer)
		{
			_uiSourceInBgmMixer.PlayOneShot(GetUiClip(value), value.Volume);
		}
		else
		{
			_uiSource.PlayOneShot(GetUiClip(value), value.Volume);
		}
	}

	private AudioClip GetUiClip(UiEntry entry)
	{
		AudioClip result;
		if (entry.Randomized)
		{
			int count = entry.Clips.Count;
			int num = UnityEngine.Random.Range(0, count - 1);
			if (num >= entry.PreviousIndex)
			{
				num++;
			}
			result = entry.Clips[num];
			entry.PreviousIndex = num;
		}
		else
		{
			result = entry.Clip;
		}
		return result;
	}

	private void StopUiBgm()
	{
		_bgmSource.Volume = 1f;
		_uiSourceInBgmMixer.Stop();
		if (_uiBgmCoroutine != null)
		{
			StopCoroutine(_uiBgmCoroutine);
			_uiBgmCoroutine = null;
		}
	}

	private void Update()
	{
		_bgmSource.OnUpdate();
	}

	private void OnApplicationFocus(bool focus)
	{
		if (_isApplicationFocused != focus)
		{
			_isApplicationFocused = focus;
			InternalSetMasterVolume(_masterVolume);
		}
	}

	public static void LeaveLayer0()
	{
		GuardedGetInstance().StopUiBgm();
		if (Singleton<AudioManager>.Instance._bgmSource.Layer0)
		{
			Singleton<AudioManager>.Instance.layer0Time = Singleton<AudioManager>.Instance._bgmSource.Time;
		}
		Singleton<AudioManager>.Instance.inLayer0 = false;
	}

	public static void EnterLayer0()
	{
		GuardedGetInstance().StopUiBgm();
		FadeOutAndPlayBgm(Singleton<AudioManager>.Instance.layer0Id, 2f, 2f, Singleton<AudioManager>.Instance.layer0Time, layer0: true);
		Singleton<AudioManager>.Instance.inLayer0 = true;
	}

	public static void EnterMainMenu()
	{
		GuardedGetInstance().StopUiBgm();
		Singleton<AudioManager>.Instance.layer0Id = "MainMenu";
		Singleton<AudioManager>.Instance.layer0Time = 0f;
		PlayBgm(Singleton<AudioManager>.Instance.layer0Id, 0f, layer0: true);
	}

	public static void EnterStage(int level, bool intoLayer0 = true)
	{
		GuardedGetInstance().StopUiBgm();
		if (level > 4 || level < 1)
		{
			Debug.LogWarning("没有对应的场景音乐：目前场景音乐是绑定在Stage的Level值上的");
			return;
		}
		string text = "Stage" + level;
		if (intoLayer0)
		{
			if (text != Singleton<AudioManager>.Instance.layer0Id)
			{
				Singleton<AudioManager>.Instance.layer0Id = text;
				Singleton<AudioManager>.Instance.layer0Time = 0f;
				Singleton<AudioManager>.Instance.inLayer0 = true;
				PlayBgm(Singleton<AudioManager>.Instance.layer0Id, 0f, layer0: true);
			}
			else if (!Singleton<AudioManager>.Instance.inLayer0)
			{
				EnterLayer0();
			}
		}
		else
		{
			Singleton<AudioManager>.Instance.layer0Id = text;
			Singleton<AudioManager>.Instance.layer0Time = 0f;
		}
	}

	public static void PlayEliteBgm()
	{
		int act = Singleton<GameMaster>.Instance.CurrentGameRun.CurrentStation.Act;
		if (act == 1 || act == 2)
		{
			PlayInLayer1("Elite2");
		}
		else
		{
			PlayInLayer1("Elite1");
		}
	}

	public static void PlayBossBgm()
	{
		PlayInLayer1("Elite1");
	}

	public static void PlayShopBgm()
	{
		PlayInLayer1("Shop");
	}

	public static void PlayGapBgm()
	{
		PlayInLayer1("Gap");
	}

	public static void PlayAdventureBgm(int index = 1)
	{
		PlayInLayer1("Adventure" + index);
	}

	private static void PlayInLayer1(string bgmName)
	{
		LeaveLayer0();
		if (Singleton<AudioManager>.Instance.playingUiBgm)
		{
			Singleton<AudioManager>.Instance.playingUiBgm = false;
			PlayBgm(bgmName);
		}
		else
		{
			FadeOutAndPlayBgm(bgmName);
		}
	}

	public static void Button(int index = 0)
	{
		PlayUi(index switch
		{
			0 => "ButtonClick0", 
			1 => "ButtonClick1", 
			2 => "ButtonHover", 
			_ => throw new ArgumentOutOfRangeException("index", index, null), 
		});
	}

	public static void Card(int index = 0)
	{
		PlayUi(index switch
		{
			0 => "CardHover", 
			1 => "CardHandUse", 
			2 => "CardHandCancel", 
			3 => "CardShow", 
			4 => "CardHide", 
			_ => throw new ArgumentOutOfRangeException("index", index, null), 
		});
	}

	public static void WinBattle()
	{
		PlayUi("WinBattle", bgmMixer: true);
		if (Singleton<AudioManager>.Instance.inLayer0)
		{
			CancelBgmCoroutine();
			_uiBgmCoroutine = Singleton<AudioManager>.Instance.StartCoroutine(Singleton<AudioManager>.Instance.BgmVolumeRunner(0.7f, 4.3f, 1f));
		}
		else
		{
			StopBgm();
			_uiBgmCoroutine = Singleton<AudioManager>.Instance.StartCoroutine(WinEliteRunner());
		}
	}

	private static IEnumerator WinEliteRunner()
	{
		yield return new WaitForSeconds(5f);
		EnterLayer0();
		_uiBgmCoroutine = null;
	}

	private IEnumerator BgmVolumeRunner(float downTime, float bottomTime, float upTime)
	{
		playingUiBgm = true;
		float startVol = _bgmSource.Volume;
		if (_bgmSource.Clip != null && downTime > 0f)
		{
			float remain = downTime;
			while (remain > 0f)
			{
				remain = Math.Max(remain - Time.deltaTime, 0f);
				_bgmSource.Volume = remain / downTime * startVol;
				yield return null;
			}
		}
		yield return new WaitForSeconds(bottomTime);
		playingUiBgm = false;
		if (_bgmSource.Clip != null && upTime > 0f)
		{
			float remain = upTime;
			while (remain > 0f)
			{
				remain = Math.Max(remain - Time.deltaTime, 0f);
				_bgmSource.Volume = (_bgmSource.DefaultVolume - remain / upTime) * startVol;
				yield return null;
			}
		}
		_bgmCoroutine = null;
	}

	public static void WinBoss()
	{
		FadeOutBgm(0.4f);
		PlayUi("WinBoss2", bgmMixer: true);
		_uiBgmCoroutine = Singleton<AudioManager>.Instance.StartCoroutine(WinBossRunner());
	}

	private static IEnumerator WinBossRunner()
	{
		yield return new WaitForSeconds(22f);
		PlayBgm("Adventure2");
		_uiBgmCoroutine = null;
	}

	public static void EnterMusicRoomFadeOutBgm()
	{
		GuardedGetInstance().InternalEnterMusicRoomFadeOutBgm();
	}

	private void InternalEnterMusicRoomFadeOutBgm()
	{
		DOTween.To(() => _bgmSource.Volume, (float x) =>
		{
			_bgmSource.Volume = x;
		}, 0f, 1f);
	}

	public static void LeaveMusicRoomFadeInBgm()
	{
		GuardedGetInstance().InternalLeaveMusicRoomFadeInBgm();
	}

	private void InternalLeaveMusicRoomFadeInBgm()
	{
		DOTween.To(() => _bgmSource.Volume, (float x) =>
		{
			_bgmSource.Volume = x;
		}, _bgmSource.DefaultVolume, 1f);
	}
}
