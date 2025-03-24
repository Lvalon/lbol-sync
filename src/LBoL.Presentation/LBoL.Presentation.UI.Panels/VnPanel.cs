using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using LBoL.Core.Dialogs;
using LBoL.Core.SaveData;
using LBoL.Core.Stations;
using LBoL.Core.Units;
using LBoL.EntityLib.Adventures;
using LBoL.Presentation.Environments;
using LBoL.Presentation.I10N;
using LBoL.Presentation.UI.Dialogs;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using LBoL.Presentation.Units;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Yarn;

namespace LBoL.Presentation.UI.Panels;

public class VnPanel : UiPanel
{
	[Serializable]
	public class AdvSlotEntry
	{
		public RawImage front;

		public RawImage back;
	}

	private class NextLineCharacterName
	{
		public readonly Unit Unit;

		public readonly bool IsLeft;

		public NextLineCharacterName(Unit unit, bool left)
		{
			bool isLeft = left;
			Unit = unit;
			IsLeft = isLeft;
		}
	}

	private class ProtraitSlot
	{
		private PortraitGroup _portraits;

		public Image Image { get; }

		public string Name { get; }

		public Transform LocalTransform { get; }

		public bool IsActive
		{
			get
			{
				return Image.gameObject.activeSelf;
			}
			set
			{
				Image.gameObject.SetActive(value);
			}
		}

		public ProtraitSlot(Image i, string n, Transform transform)
		{
			Image = i;
			Name = n;
			LocalTransform = transform;
		}

		public void Load(string portraitName, string defaultSprite)
		{
			_portraits = PortraitGroup.Load(portraitName);
			Image.sprite = Get(defaultSprite);
			IsActive = Get(defaultSprite) != null;
		}

		public void Release()
		{
			IsActive = false;
			Image.sprite = null;
			_portraits?.Release();
			_portraits = null;
		}

		public Sprite Get(string spriteName)
		{
			return _portraits.Get(spriteName);
		}
	}

	private class SimpleSlot
	{
		public Image Image { get; }

		public string Name { get; }

		public bool IsActive
		{
			get
			{
				return Image.gameObject.activeSelf;
			}
			set
			{
				Image.gameObject.SetActive(value);
			}
		}

		public SimpleSlot(Image image, string n)
		{
			Image = image;
			Name = n;
		}

		public void Clear()
		{
			IsActive = false;
			Image.sprite = null;
		}
	}

	private class AdvSlot
	{
		private readonly RawImage _foreImage;

		private readonly RawImage _backImage;

		private string _path;

		private float _scale;

		private float _alpha;

		public bool IsActive
		{
			get
			{
				return _foreImage.gameObject.activeSelf;
			}
			set
			{
				_foreImage.gameObject.SetActive(value);
				if (!value)
				{
					_backImage.gameObject.SetActive(value: false);
				}
			}
		}

		public AdvSlot(RawImage fore, RawImage back)
		{
			_foreImage = fore;
			_backImage = back;
		}

		private RawImage GetImage(bool front)
		{
			if (!front)
			{
				return _backImage;
			}
			return _foreImage;
		}

		public void SetImage(bool front, string path, float alpha, bool isSlotFour = false)
		{
			if (front)
			{
				_path = path;
				_alpha = alpha;
				_scale = 1f;
			}
			Texture2D texture = ResourcesHelper.LoadAdventureImage(path);
			RawImage image = GetImage(front);
			image.texture = texture;
			image.color = new Color(1f, 1f, 1f, alpha);
			if (isSlotFour)
			{
				image.rectTransform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
			}
		}

		public void SetAlpha(bool front, float alpha)
		{
			if (front)
			{
				_alpha = alpha;
			}
			GetImage(front).color = new Color(1f, 1f, 1f, alpha);
		}

		public IEnumerator CrossfadeImage(string path, float time)
		{
			_path = path;
			_alpha = 1f;
			Texture2D texture = ResourcesHelper.LoadAdventureImage(path);
			if (IsActive)
			{
				_backImage.texture = texture;
				_backImage.gameObject.SetActive(value: true);
				yield return _foreImage.DOFade(0f, time).WaitForCompletion();
				_foreImage.texture = texture;
				_foreImage.color = Color.white;
				_backImage.texture = null;
				_backImage.gameObject.SetActive(value: false);
			}
			else
			{
				IsActive = true;
				_foreImage.texture = texture;
				yield return _foreImage.DOFade(1f, time).From(0f).WaitForCompletion();
			}
		}

		public YieldInstruction FadeAsync(bool front, float alpha, float time)
		{
			if (front)
			{
				_alpha = alpha;
			}
			return GetImage(front).DOFade(alpha, time).WaitForCompletion();
		}

		public void SetScale(bool front, float scale)
		{
			if (front)
			{
				_scale = scale;
			}
			GetImage(front).transform.localScale = new Vector3(scale, scale, scale);
		}

		public YieldInstruction ZoomAsync(bool front, float scale, float time)
		{
			if (front)
			{
				_scale = scale;
			}
			return GetImage(front: true).transform.DOScale(scale, time).SetEase(Ease.OutQuint).WaitForCompletion();
		}

		public void Clear()
		{
			IsActive = false;
			_foreImage.texture = null;
			_foreImage.gameObject.SetActive(value: false);
			_backImage.texture = null;
			_backImage.gameObject.SetActive(value: false);
		}

		public AdvSlotSaveData Save()
		{
			if (_backImage.gameObject.activeSelf)
			{
				Debug.LogError("[VnPanel] Saving while back image is active");
			}
			if (_foreImage.gameObject.activeSelf)
			{
				return new AdvSlotSaveData
				{
					Path = _path,
					Alpha = _alpha,
					Scale = _scale
				};
			}
			return null;
		}

		public void Restore(AdvSlotSaveData saveData)
		{
			if (saveData != null)
			{
				_path = saveData.Path;
				_alpha = saveData.Alpha;
				_scale = saveData.Scale;
				Texture2D texture = ResourcesHelper.LoadAdventureImage(_path);
				_foreImage.texture = texture;
				_foreImage.color = new Color(1f, 1f, 1f, _alpha);
				_foreImage.transform.localScale = new Vector3(_scale, _scale, _scale);
				_foreImage.gameObject.SetActive(value: true);
			}
			else
			{
				Clear();
			}
		}
	}

	[SerializeField]
	private GameObject root;

	[SerializeField]
	private GameObject textRoot;

	[SerializeField]
	private TextMeshProUGUI mainText;

	[SerializeField]
	private GameObject comicTextRoot;

	[SerializeField]
	private TextMeshProUGUI comicText;

	[SerializeField]
	private Button nextLineButton;

	[SerializeField]
	private GameObject optionsRoot;

	[SerializeField]
	private OptionWidget[] optionWidgets;

	[SerializeField]
	private Transform simpleSlotRoot;

	[SerializeField]
	private AdvSlotEntry[] advSlots;

	[SerializeField]
	private Transform[] characterSlotList;

	[SerializeField]
	private GameObject leftCharacterNameRoot;

	[SerializeField]
	private TextMeshProUGUI leftCharacterNameText;

	[SerializeField]
	private GameObject rightCharacterNameRoot;

	[SerializeField]
	private TextMeshProUGUI rightCharacterNameText;

	[SerializeField]
	private Image adventureFrame;

	[SerializeField]
	private GameObject adventureTitle;

	[SerializeField]
	private TextMeshProUGUI adventureTitleText;

	[SerializeField]
	private GameObject enemyTitleRoot;

	[SerializeField]
	private Image enemyTitleBack;

	[SerializeField]
	private TextMeshProUGUI enemyName;

	[SerializeField]
	private TextMeshProUGUI enemyTitle;

	[SerializeField]
	private GameObject optionSourceLayout;

	[SerializeField]
	private CardWidget cardWidgetTemplate;

	[SerializeField]
	private MuseumExhibitWidget exhibitWidgetTemplate;

	public Button nextButton;

	[SerializeField]
	private TextMeshProUGUI nextButtonText;

	[SerializeField]
	private Image skipIcon;

	[SerializeField]
	private TextMeshProUGUI tempArtText;

	private readonly List<CardWidget> _cardWidgets = new List<CardWidget>();

	private readonly List<MuseumExhibitWidget> _exhibitWidgets = new List<MuseumExhibitWidget>();

	private GameObject _activeTextRoot;

	private TextMeshProUGUI _activeText;

	private bool _allScreenMode;

	private string _nextString;

	private string _nextStageString;

	private string _skipString;

	private string _skipShopString;

	private bool _canSkipAll;

	private bool _allSkipping;

	private VnExtraSettings _extraSettings;

	private DialogStorage _storage;

	private readonly List<SimpleTooltipSource> _optionTooltipList = new List<SimpleTooltipSource>();

	private Action _nextButtonHandler;

	private readonly Vector2 _debutSize = new Vector2(3840f, 800f);

	private const float RevealMaxTime = 30f;

	private CanvasGroup _canvasGroup;

	private RuntimeCommandHandler _commandHandler;

	private readonly Dictionary<string, ProtraitSlot> _characterSlots = new Dictionary<string, ProtraitSlot>();

	private readonly Dictionary<string, SimpleSlot> _simpleSlots = new Dictionary<string, SimpleSlot>();

	private readonly List<AdvSlot> _advSlots = new List<AdvSlot>();

	private DialogRunner _dialogRunner;

	private DialogLinePhase _currentLineShowing;

	private Adventure _currentAdventure;

	private bool _shouldShowNextLine;

	private float _totalRevealTime;

	private float _currentRevealTime;

	[MaybeNull]
	private string _nextLineAsVariable;

	private bool _userSkipping;

	private List<DialogOptionData> _optionDataCache;

	private Coroutine _runningCoroutine;

	private DialogOption[] _options;

	private int? _selectedOptionId;

	private bool _showNextLineInstantly;

	private bool _noWait;

	private NextLineCharacterName _nextLineCharacterName;

	private Unit _leftCharacterNameUnit;

	private Unit _rightCharacterNameUnit;

	private Sequence _dialogTween;

	private int _comicPhase;

	public override PanelLayer Layer => PanelLayer.VisualNovel;

	public bool IsTempLocked { get; set; }

	public int? NextButtonStringIndex { get; private set; }

	public bool AllScreenMode
	{
		get
		{
			return _allScreenMode;
		}
		set
		{
			_allScreenMode = value;
			if (value)
			{
				_activeTextRoot = comicTextRoot;
				_activeText = comicText;
				textRoot.SetActive(value: false);
				mainText.gameObject.SetActive(value: false);
				NextButtonRect.sizeDelta = new Vector2(3840f, 2160f);
			}
			else
			{
				_activeTextRoot = textRoot;
				_activeText = mainText;
				comicTextRoot.SetActive(value: false);
				comicText.gameObject.SetActive(value: false);
				NextButtonRect.sizeDelta = NextButtonDefaultSize;
			}
			_activeText.text = string.Empty;
			_activeTextRoot.SetActive(value: true);
			_activeText.gameObject.SetActive(value: true);
		}
	}

	private RectTransform NextButtonRect { get; set; }

	private Vector2 NextButtonDefaultSize { get; set; }

	private bool Skipping
	{
		get
		{
			if (!_userSkipping)
			{
				return _allSkipping;
			}
			return true;
		}
	}

	public bool IsRunning => _runningCoroutine != null;

	public bool CanSkipAll => _canSkipAll;

	private Sequence DialogTween
	{
		get
		{
			return _dialogTween;
		}
		set
		{
			_dialogTween.Complete();
			_dialogTween.Kill();
			_dialogTween = value;
			_dialogTween.Play();
		}
	}

	public override async UniTask CustomLocalizationAsync()
	{
		_nextString = "Game.Next".Localize();
		_nextStageString = "Game.NextStage".Localize();
		_skipString = "Reward.Skip".Localize();
		_skipShopString = "Shop.Skip".Localize();
		TextMeshProUGUI textMeshProUGUI = nextButtonText;
		textMeshProUGUI.text = NextButtonStringIndex switch
		{
			0 => _nextString, 
			1 => _nextStageString, 
			2 => _skipShopString, 
			_ => _skipString, 
		};
		if (_dialogRunner != null)
		{
			await _dialogRunner.ReloadLocalizationAsync();
			if (_currentLineShowing != null)
			{
				_currentRevealTime = _totalRevealTime;
				_activeText.text = _currentLineShowing.GetLocalizedText(_dialogRunner);
			}
			OptionWidget[] array = optionWidgets;
			foreach (OptionWidget optionWidget in array)
			{
				if (optionWidget.isActiveAndEnabled)
				{
					optionWidget.GetComponentInChildren<TextMeshProUGUI>().text = optionWidget.Option.GetLocalizedText(_dialogRunner);
				}
			}
		}
		if (_leftCharacterNameUnit != null)
		{
			leftCharacterNameText.text = (L10nManager.Info.PreferShortName ? _leftCharacterNameUnit.GetName().ToString(colored: true, NounCase.Nominative, UnitNameStyle.Short) : _leftCharacterNameUnit.GetName().ToString(colored: true));
		}
		if (_rightCharacterNameUnit != null)
		{
			rightCharacterNameText.text = (L10nManager.Info.PreferShortName ? _rightCharacterNameUnit.GetName().ToString(colored: true, NounCase.Nominative, UnitNameStyle.Short) : _rightCharacterNameUnit.GetName().ToString(colored: true));
		}
		if (_currentAdventure != null)
		{
			adventureTitleText.text = _currentAdventure.Title;
		}
	}

	private string HandleLineArgument(string arg, string format)
	{
		if (arg.StartsWith('@'))
		{
			ReadOnlySpan<char> readOnlySpan = arg;
			ReadOnlySpan<char> readOnlySpan2 = readOnlySpan.Slice(1, readOnlySpan.Length - 1);
			if (MemoryExtensions.Equals(readOnlySpan2, "PlayerName", StringComparison.Ordinal))
			{
				UnitName obj = GameRun?.Player.GetName() ?? UnitNameTable.GetDefaultPlayerName();
				(bool colored, NounCase @case, UnitNameStyle style) tuple = UnitName.ParseFormat(format);
				NounCase item = tuple.@case;
				UnitNameStyle item2 = tuple.style;
				return obj.ToString(colored: true, item, item2);
			}
			if (MemoryExtensions.Equals(readOnlySpan2, "PlayerShortName", StringComparison.Ordinal))
			{
				UnitName obj2 = GameRun?.Player.GetName() ?? UnitNameTable.GetDefaultPlayerName();
				(bool colored, NounCase @case, UnitNameStyle style) tuple2 = UnitName.ParseFormat(format);
				NounCase item3 = tuple2.@case;
				UnitNameStyle item4 = tuple2.style;
				return obj2.ToString(colored: true, item3, (item4 == UnitNameStyle.Default) ? UnitNameStyle.Short : item4);
			}
			if (readOnlySpan2.StartsWith("Exhibit-", StringComparison.Ordinal))
			{
				readOnlySpan = readOnlySpan2;
				int length = "Exhibit-".Length;
				return LBoL.Core.Library.CreateExhibit(new string(readOnlySpan.Slice(length, readOnlySpan.Length - length))).GetName().ToString(format);
			}
			if (readOnlySpan2.StartsWith("Card-", StringComparison.Ordinal))
			{
				readOnlySpan = readOnlySpan2;
				int length = "Card-".Length;
				return LBoL.Core.Library.CreateCard(new string(readOnlySpan.Slice(length, readOnlySpan.Length - length))).GetName().ToString(format);
			}
			throw new ArgumentException("Invalid argument in dialog: " + arg);
		}
		return arg;
	}

	public void SetNextButton(bool active, int? index = null, Action call = null)
	{
		if (call != null)
		{
			_nextButtonHandler = call;
		}
		nextButton.gameObject.SetActive(active);
		nextButton.interactable = active;
		if (index.HasValue)
		{
			NextButtonStringIndex = index;
			TextMeshProUGUI textMeshProUGUI = nextButtonText;
			textMeshProUGUI.text = index switch
			{
				0 => _nextString, 
				1 => _nextStageString, 
				2 => _skipShopString, 
				_ => _skipString, 
			};
		}
	}

	private void SetUserSkipping(bool value)
	{
		_userSkipping = value;
		skipIcon.gameObject.SetActive(value);
	}

	public void Awake()
	{
		_canvasGroup = root.GetComponent<CanvasGroup>();
		if (!_canvasGroup)
		{
			_canvasGroup = root.AddComponent<CanvasGroup>();
		}
		_commandHandler = RuntimeCommandHandler.Create(this);
		Transform[] array = characterSlotList;
		foreach (Transform transform in array)
		{
			Image component = transform.GetComponent<Image>();
			if ((bool)component)
			{
				ProtraitSlot protraitSlot = new ProtraitSlot(component, transform.name, transform);
				_characterSlots.Add(protraitSlot.Name, protraitSlot);
				protraitSlot.IsActive = false;
			}
		}
		foreach (Transform item in simpleSlotRoot)
		{
			Image component2 = item.GetComponent<Image>();
			if ((bool)component2)
			{
				SimpleSlot simpleSlot = new SimpleSlot(component2, item.name);
				_simpleSlots.Add(simpleSlot.Name, simpleSlot);
				simpleSlot.IsActive = false;
			}
		}
		AdvSlotEntry[] array2 = advSlots;
		foreach (AdvSlotEntry advSlotEntry in array2)
		{
			AdvSlot advSlot = new AdvSlot(advSlotEntry.front, advSlotEntry.back);
			advSlot.Clear();
			_advSlots.Add(advSlot);
		}
		foreach (var item2 in optionWidgets.WithIndices())
		{
			var (i2, optionWidget) = item2;
			optionWidget.AddListener(() =>
			{
				OnClickOption(i2);
			});
			optionWidget.gameObject.SetActive(value: false);
		}
		nextLineButton.onClick.AddListener(OnClickNextLine);
		NextButtonRect = nextLineButton.GetComponent<RectTransform>();
		NextButtonDefaultSize = NextButtonRect.sizeDelta;
		HideContent();
		cardWidgetTemplate.gameObject.SetActive(value: false);
		exhibitWidgetTemplate.gameObject.SetActive(value: false);
		optionSourceLayout.SetActive(value: false);
		nextButton.onClick.AddListener(() =>
		{
			if (!IsTempLocked)
			{
				_nextButtonHandler?.Invoke();
			}
		});
		nextButton.gameObject.SetActive(value: false);
		skipIcon.gameObject.SetActive(value: false);
		tempArtText.gameObject.SetActive(value: false);
	}

	protected override void OnShowing()
	{
		GameMaster.ShowPoseAnimation = false;
	}

	protected override void OnHided()
	{
		GameMaster.ShowPoseAnimation = true;
	}

	public void UserSkipDialog(bool skip)
	{
		if (skip)
		{
			if (_totalRevealTime != 0f)
			{
				_currentRevealTime = _totalRevealTime;
			}
			SetUserSkipping(value: true);
		}
		else
		{
			SetUserSkipping(value: false);
		}
	}

	private void OnClickOption(int i)
	{
		if (IsTempLocked)
		{
			return;
		}
		ClearOptionSource();
		if (!(_dialogRunner.CurrentPhase is DialogOptionsPhase dialogOptionsPhase))
		{
			Debug.LogError("Not in option phase");
			return;
		}
		if (i < 0 || i >= dialogOptionsPhase.Options.Length)
		{
			Debug.LogError($"Button index {i} out of options range (0 - {dialogOptionsPhase.Options.Length - 1})");
			return;
		}
		DialogOption dialogOption = dialogOptionsPhase.Options[i];
		OptionWidget[] array = optionWidgets;
		for (int j = 0; j < array.Length; j++)
		{
			array[j].gameObject.SetActive(value: false);
		}
		_selectedOptionId = dialogOption.Id;
	}

	public bool HandleNavigateAction(NavigateDirection dir)
	{
		return false;
	}

	public bool HandleSelectionFromKey(int i)
	{
		if (!IsRunning)
		{
			return false;
		}
		if (IsTempLocked)
		{
			return false;
		}
		if (optionsRoot.activeSelf)
		{
			List<DialogOption> list = _options.Where((DialogOption option) => option.Available).ToList();
			if (i >= 0 && i < list.Count)
			{
				_selectedOptionId = list[i].Id;
			}
			return true;
		}
		return false;
	}

	public bool HandleConfirmAction()
	{
		if (IsTempLocked)
		{
			return false;
		}
		if (IsRunning)
		{
			OnClickNextLine();
			return true;
		}
		return false;
	}

	public bool HandleCancelAction()
	{
		if (IsTempLocked)
		{
			return false;
		}
		if (IsRunning && CanSkipAll)
		{
			UiManager.GetDialog<MessageDialog>().Show(new MessageContent
			{
				TextKey = "SkipDialog",
				Buttons = DialogButtons.ConfirmCancel,
				OnConfirm = SkipAll
			});
			return true;
		}
		return false;
	}

	private void OnClickNextLine()
	{
		if (!IsTempLocked)
		{
			if (_totalRevealTime > 0f)
			{
				_currentRevealTime = _totalRevealTime;
			}
			else
			{
				_shouldShowNextLine = true;
			}
		}
	}

	private DialogOptionData GetOptionDataCache(int index)
	{
		if (_optionDataCache == null)
		{
			_optionDataCache = (from _ in Enumerable.Range(0, index + 1)
				select new DialogOptionData()).ToList();
		}
		else if (_optionDataCache.Count <= index)
		{
			_optionDataCache = _optionDataCache.Concat(from _ in Enumerable.Range(0, index + 1 - _optionDataCache.Count)
				select new DialogOptionData()).ToList();
		}
		return _optionDataCache[index];
	}

	private IEnumerator HideCharacter(string slotName)
	{
		if (!_characterSlots.TryGetValue(slotName, out var value))
		{
			Debug.LogError("[Dialog]: Cannot remove character at slot '" + slotName + "': no such slot.");
		}
		else
		{
			value.Release();
		}
		yield break;
	}

	private IEnumerator InternalShowEnemyTitle(string eName, string title)
	{
		yield return new WaitForSeconds(1f);
		enemyName.text = eName;
		enemyTitle.text = title;
		enemyTitleRoot.SetActive(value: true);
		Sequence sequence = DOTween.Sequence();
		sequence.Join(enemyName.DOFade(1f, 0.2f).From(0f));
		sequence.Join(enemyTitle.DOFade(1f, 0.2f).From(0f));
		sequence.Join(enemyTitleBack.DOFade(1f, 0.2f).From(0f));
		sequence.Join(enemyName.transform.DOLocalMoveX(10f, 0.4f).From(80f).SetEase(Ease.OutSine));
		sequence.Join(enemyTitle.transform.DOLocalMoveX(-20f, 0.4f).From(-160f).SetEase(Ease.OutSine));
		yield return sequence.SetUpdate(isIndependentUpdate: true).WaitForCompletion();
		Sequence sequence2 = DOTween.Sequence();
		sequence2.Join(enemyName.transform.DOLocalMoveX(-10f, 4f).From(10f).SetEase(Ease.OutSine));
		sequence2.Join(enemyTitle.transform.DOLocalMoveX(20f, 4f).From(-20f).SetEase(Ease.OutSine));
		yield return sequence2.SetUpdate(isIndependentUpdate: true).WaitForCompletion();
		Sequence sequence3 = DOTween.Sequence();
		sequence3.Join(enemyName.DOFade(0f, 0.2f).From(1f));
		sequence3.Join(enemyTitle.DOFade(0f, 0.2f).From(1f));
		sequence3.Join(enemyTitleBack.DOFade(0f, 0.2f).From(1f));
		yield return sequence3.SetUpdate(isIndependentUpdate: true).WaitForCompletion();
		enemyTitleRoot.SetActive(value: false);
	}

	private IEnumerator ShowEnemyTitle(string name, string title)
	{
		return InternalShowEnemyTitle(name, title);
	}

	private void SetCharacterName()
	{
		if (_nextLineCharacterName != null)
		{
			if (_nextLineCharacterName.IsLeft)
			{
				leftCharacterNameRoot.SetActive(value: true);
				rightCharacterNameRoot.SetActive(value: false);
				_leftCharacterNameUnit = _nextLineCharacterName.Unit;
				leftCharacterNameText.text = (L10nManager.Info.PreferShortName ? _leftCharacterNameUnit.GetName().ToString(colored: true, NounCase.Nominative, UnitNameStyle.Short) : _leftCharacterNameUnit.GetName().ToString(colored: true));
				_rightCharacterNameUnit = null;
			}
			else
			{
				leftCharacterNameRoot.SetActive(value: false);
				rightCharacterNameRoot.SetActive(value: true);
				_rightCharacterNameUnit = _nextLineCharacterName.Unit;
				rightCharacterNameText.text = (L10nManager.Info.PreferShortName ? _rightCharacterNameUnit.GetName().ToString(colored: true, NounCase.Nominative, UnitNameStyle.Short) : _rightCharacterNameUnit.GetName().ToString(colored: true));
				_leftCharacterNameUnit = null;
			}
			_nextLineCharacterName = null;
		}
		else
		{
			leftCharacterNameRoot.SetActive(value: false);
			rightCharacterNameRoot.SetActive(value: false);
			_leftCharacterNameUnit = null;
			_rightCharacterNameUnit = null;
		}
	}

	private IEnumerator CoRevealText(string content, float speed, float ahead)
	{
		_activeText.text = content;
		_activeText.ForceMeshUpdate();
		int characterCount = _activeText.textInfo.characterCount;
		if (characterCount != 0)
		{
			_totalRevealTime = Mathf.Min(((float)characterCount + ahead) / speed, 30f);
			_currentRevealTime = 0f;
			do
			{
				SetCharColors(_activeText, _currentRevealTime / _totalRevealTime, ahead);
				_currentRevealTime += Time.unscaledDeltaTime;
				yield return null;
			}
			while (_currentRevealTime < _totalRevealTime);
			SetCharColors(_activeText, 1f, ahead);
			_totalRevealTime = (_currentRevealTime = 0f);
		}
		static void SetCharColors(TextMeshProUGUI text, float revealProgress, float num2)
		{
			TMP_TextInfo textInfo = text.textInfo;
			int characterCount2 = textInfo.characterCount;
			float num = ((float)characterCount2 + num2) * revealProgress;
			for (int i = 0; i < characterCount2; i++)
			{
				TMP_CharacterInfo tMP_CharacterInfo = textInfo.characterInfo[i];
				if (tMP_CharacterInfo.isVisible)
				{
					byte a = (byte)(((num - (float)i) / num2).Clamp01() * 255f);
					int materialReferenceIndex = tMP_CharacterInfo.materialReferenceIndex;
					int vertexIndex = tMP_CharacterInfo.vertexIndex;
					Color32[] colors = textInfo.meshInfo[materialReferenceIndex].colors32;
					colors[vertexIndex] = colors[vertexIndex].WithA(a);
					colors[vertexIndex + 1] = colors[vertexIndex + 1].WithA(a);
					colors[vertexIndex + 2] = colors[vertexIndex + 2].WithA(a);
					colors[vertexIndex + 3] = colors[vertexIndex + 3].WithA(a);
				}
			}
			text.UpdateVertexData();
		}
	}

	private IEnumerator ShowOptions(DialogOption[] options)
	{
		OptionWidget[] array = optionWidgets;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.SetActive(value: false);
		}
		foreach (var (num, dialogOption) in options.WithIndices())
		{
			if (dialogOption.Available)
			{
				if (num >= optionWidgets.Length)
				{
					Debug.LogWarning("[Dialog] Cannot show more options: " + dialogOption.GetLocalizedText(_dialogRunner));
					continue;
				}
				OptionWidget obj = optionWidgets[num];
				obj.GetComponentInChildren<TextMeshProUGUI>().text = dialogOption.GetLocalizedText(_dialogRunner);
				obj.gameObject.SetActive(value: true);
				obj.GetComponentInChildren<Button>().interactable = dialogOption.Data.IsActive;
				obj.enabled = dialogOption.Data.IsActive;
			}
		}
		optionsRoot.SetActive(value: true);
		_options = options;
		_selectedOptionId = null;
		yield return new WaitUntil(() => _selectedOptionId.HasValue);
		_dialogRunner.SelectOption(_selectedOptionId.Value);
		optionsRoot.SetActive(value: false);
		_options = null;
		_selectedOptionId = null;
	}

	public Vector3 GetOptionWorldPosition(int index)
	{
		if (index < 0)
		{
			int? selectedOptionId = _selectedOptionId;
			if (selectedOptionId.HasValue)
			{
				int valueOrDefault = selectedOptionId.GetValueOrDefault();
				index = valueOrDefault;
			}
			else
			{
				index = 0;
			}
		}
		return optionsRoot.transform.GetChild(index).position;
	}

	private IEnumerator RunCommand(string command, [MaybeNull] RuntimeCommandHandler extraCommandHandler = null)
	{
		if (extraCommandHandler != null && extraCommandHandler.TryHandleCommand(command, out var result))
		{
			if (result != null)
			{
				yield return result;
			}
			if (GameRun != null)
			{
				GameMaster.GameRunFailCheck();
			}
		}
		else if (_commandHandler.TryHandleCommand(command, out result))
		{
			if (result != null)
			{
				yield return result;
			}
			if (GameRun != null)
			{
				GameMaster.GameRunFailCheck();
			}
		}
		else
		{
			Debug.LogWarning("[Dialog] Command: \"" + command.Replace("\"", "\\\"") + "\" not handled");
		}
	}

	private AdventureSaveData SaveAdventureState(string jumpTargetNodeName)
	{
		if (_runningCoroutine == null || _currentAdventure == null)
		{
			throw new InvalidOperationException("[VnPanel] Cannot save adventure state while not in adventure");
		}
		return new AdventureSaveData
		{
			AdventureId = _currentAdventure.Id,
			NodeName = jumpTargetNodeName,
			StorageYaml = _storage.Save(),
			Slots = _advSlots.Select((AdvSlot slot) => slot.Save()).ToArray()
		};
	}

	public Coroutine RunDialog(string vnName, DialogStorage storage, Yarn.Library library, [MaybeNull] RuntimeCommandHandler extraCommandHandler = null, [MaybeNull] string startNode = null, [MaybeNull] Adventure adventure = null, [MaybeNull] VnExtraSettings extraSettings = null)
	{
		if (_runningCoroutine != null)
		{
			throw new InvalidOperationException("Already in dialog");
		}
		_canSkipAll = false;
		_allSkipping = false;
		_extraSettings = extraSettings;
		_storage = storage ?? new DialogStorage();
		_runningCoroutine = StartCoroutine(CoRunDialog(vnName, _storage, library, extraCommandHandler, startNode, adventure));
		return _runningCoroutine;
	}

	public Coroutine RestoreAdventure(string vnName, Adventure adventure, AdventureSaveData saveData, DialogStorage storage, Yarn.Library library, [MaybeNull] RuntimeCommandHandler extraCommandHandler, [MaybeNull] VnExtraSettings extraSettings = null)
	{
		if (_runningCoroutine != null)
		{
			throw new InvalidOperationException("Already in dialog");
		}
		_storage = storage;
		_canSkipAll = false;
		_allSkipping = false;
		_extraSettings = extraSettings;
		adventureFrame.gameObject.SetActive(value: true);
		adventureTitle.gameObject.SetActive(value: true);
		int num = saveData.Slots.Length;
		foreach (var (num2, advSlot) in _advSlots.WithIndices())
		{
			if (num2 < num)
			{
				advSlot.Restore(saveData.Slots[num2]);
			}
			else
			{
				advSlot.Clear();
			}
		}
		_runningCoroutine = StartCoroutine(CoRunDialog(vnName, _storage, library, extraCommandHandler, saveData.NodeName, adventure));
		return _runningCoroutine;
	}

	public void Stop()
	{
		StopAllCoroutines();
		End();
	}

	public void SkipAll()
	{
		if (!_canSkipAll)
		{
			Debug.LogError("[VnPanel] Cannot skip all while not enabled");
		}
		else
		{
			_allSkipping = true;
		}
	}

	private IEnumerator CoRunDialog(string vnName, DialogStorage storage, Yarn.Library library, [MaybeNull] RuntimeCommandHandler extraCommandHandler = null, [MaybeNull] string startNode = null, [MaybeNull] Adventure adventure = null)
	{
		UniTask<DialogRunner> task = DialogRunner.LoadAsync(vnName, storage, library);
		DialogRunner runner = null;
		Exception exception = null;
		yield return UniTask.ToCoroutine(async () =>
		{
			try
			{
				runner = await task;
			}
			catch (Exception ex)
			{
				exception = ex;
			}
		});
		if (runner != null)
		{
			_dialogRunner = runner;
			_dialogRunner.LineArgumentHandler = HandleLineArgument;
			if (adventure != null)
			{
				_currentAdventure = adventure;
				if (adventure is Debut)
				{
					NextButtonRect.sizeDelta = _debutSize;
				}
				int music = adventure.Config.Music;
				if (adventure.Config.HideUlt)
				{
					UiManager.GetPanel<UltimateSkillPanel>().HideInDialog();
				}
				else
				{
					UiManager.GetPanel<UltimateSkillPanel>().ShowInDialog();
				}
				tempArtText.gameObject.SetActive(adventure.Config.TempArt);
				if (music != 0)
				{
					AudioManager.PlayAdventureBgm(music);
				}
				adventureTitleText.text = _currentAdventure.Title;
			}
			else if (vnName == "Opening")
			{
				AudioManager.PlayAdventureBgm();
			}
			_canvasGroup.alpha = 0f;
			root.SetActive(value: true);
			yield return _canvasGroup.DOFade(1f, 0.3f).SetUpdate(isIndependentUpdate: true).WaitForCompletion();
			_activeTextRoot.SetActive(value: true);
			VnExtraSettings extraSettings = _extraSettings;
			if (extraSettings != null && extraSettings.HideLoadingBeforeStart)
			{
				yield return UiManager.HideLoading();
			}
			foreach (DialogPhase item4 in _dialogRunner.Phases(startNode))
			{
				if (_allSkipping)
				{
					break;
				}
				if (!(item4 is DialogLinePhase dialogLinePhase))
				{
					if (!(item4 is DialogOptionsPhase { Options: var options }))
					{
						if (item4 is DialogCommandPhase dialogCommandPhase)
						{
							if (!TryHandleSpecialCommand(dialogCommandPhase.Text))
							{
								yield return RunCommand(dialogCommandPhase.Text, extraCommandHandler);
							}
						}
						else
						{
							Debug.LogError("Unknown yarn phase type: " + item4.GetType().Name);
						}
						continue;
					}
					foreach (var item5 in options.WithIndices())
					{
						int item = item5.index;
						DialogOption item2 = item5.elem;
						item2.Data = GetOptionDataCache(item);
						optionWidgets[item].SetOptionData(item2);
						if (item2.Data.Title != null)
						{
							SimpleTooltipSource item3 = SimpleTooltipSource.CreateDirect(optionWidgets[item].gameObject, item2.Data.Title.Localize(), item2.Data.Content.Localize()).WithPosition(TooltipDirection.Top, TooltipAlignment.Max);
							_optionTooltipList.Add(item3);
						}
					}
					yield return ShowOptions(options);
					_optionDataCache.Clear();
					foreach (SimpleTooltipSource optionTooltip in _optionTooltipList)
					{
						UnityEngine.Object.Destroy(optionTooltip);
					}
					_optionTooltipList.Clear();
					continue;
				}
				_currentLineShowing = dialogLinePhase;
				SetCharacterName();
				if (_nextLineAsVariable != null)
				{
					_dialogRunner.VariableStorage.SetValue(_nextLineAsVariable, dialogLinePhase.GetLocalizedText(_dialogRunner));
					_nextLineAsVariable = null;
				}
				else if (_showNextLineInstantly)
				{
					_activeText.text = dialogLinePhase.GetLocalizedText(_dialogRunner);
					_showNextLineInstantly = false;
				}
				else if (Skipping)
				{
					_activeText.text = dialogLinePhase.GetLocalizedText(_dialogRunner);
				}
				else
				{
					yield return CoRevealText(dialogLinePhase.GetLocalizedText(_dialogRunner), L10nManager.Info.VnTextRevealSpeed, L10nManager.Info.VnTextRevealAhead);
					_shouldShowNextLine = false;
					yield return new WaitUntil(() => _shouldShowNextLine || Skipping || _noWait);
				}
				_noWait = false;
			}
			if (vnName == "Opening" && adventure == null)
			{
				AudioManager.EnterLayer0();
			}
			extraSettings = _extraSettings;
			if (extraSettings != null && extraSettings.ShowLoadingAfterEnd)
			{
				yield return UiManager.ShowLoading();
			}
			yield return _canvasGroup.DOFade(0f, 0.3f).SetUpdate(isIndependentUpdate: true).WaitForCompletion();
			End();
		}
		else if (exception != null)
		{
			Debug.LogError(exception);
		}
	}

	private void End()
	{
		ClearOptionSource();
		foreach (ProtraitSlot value in _characterSlots.Values)
		{
			value.Release();
		}
		foreach (SimpleSlot value2 in _simpleSlots.Values)
		{
			value2.Clear();
		}
		foreach (AdvSlot advSlot in _advSlots)
		{
			advSlot.Clear();
		}
		_optionDataCache?.Clear();
		optionsRoot.SetActive(value: false);
		_runningCoroutine = null;
		_dialogRunner = null;
		_currentLineShowing = null;
		_extraSettings = null;
		HideContent();
	}

	public void HideContent()
	{
		AllScreenMode = false;
		_currentAdventure = null;
		_activeText.text = string.Empty;
		_nextLineAsVariable = null;
		_nextLineCharacterName = null;
		SetCharacterName();
		enemyTitleRoot.SetActive(value: false);
		adventureTitle.SetActive(value: false);
		adventureFrame.gameObject.SetActive(value: false);
		optionsRoot.SetActive(value: false);
		tempArtText.gameObject.SetActive(value: false);
		root.SetActive(value: false);
	}

	public void ShowOptionSource(OptionWidget source)
	{
		ClearOptionSource();
		float num = 50f;
		float num2 = 0f;
		source.IsThisSourceActive = true;
		optionSourceLayout.SetActive(value: true);
		optionSourceLayout.GetComponent<CanvasGroup>().DOKill();
		optionSourceLayout.GetComponent<CanvasGroup>().DOFade(1f, 0.2f).From(0f);
		float z;
		float y;
		float x;
		foreach (Card item in source.SourceCard)
		{
			CardWidget cardWidget = UnityEngine.Object.Instantiate(cardWidgetTemplate, optionSourceLayout.transform);
			cardWidget.gameObject.SetActive(value: true);
			cardWidget.Card = item;
			cardWidget.GetComponent<RectTransform>().anchoredPosition = new Vector2(num, 0f);
			_cardWidgets.Add(cardWidget);
			cardWidget.gameObject.GetComponent<ShowingCard>().SetScale(0.7f, 0.7f);
			cardWidget.transform.localScale.Deconstruct(out z, out y, out x);
			float num3 = z;
			float num4 = y;
			num += cardWidget.gameObject.GetComponent<RectTransform>().sizeDelta.x * num3 + 20f;
			num2 = cardWidget.gameObject.GetComponent<RectTransform>().sizeDelta.y * num4;
		}
		int num5 = 0;
		float num6 = num;
		foreach (Exhibit item2 in source.SourceExhibit)
		{
			MuseumExhibitWidget museumExhibitWidget = UnityEngine.Object.Instantiate(exhibitWidgetTemplate, optionSourceLayout.transform);
			museumExhibitWidget.gameObject.SetActive(value: true);
			museumExhibitWidget.Exhibit = item2;
			museumExhibitWidget.GetComponent<RectTransform>().anchoredPosition = new Vector2(num6, (num5 % 2 == 0) ? (-70) : 70);
			_exhibitWidgets.Add(museumExhibitWidget);
			museumExhibitWidget.transform.localScale.Deconstruct(out x, out y, out z);
			float num7 = x;
			float num8 = y;
			if (num5 == 0)
			{
				num += museumExhibitWidget.gameObject.GetComponent<RectTransform>().sizeDelta.x * num7 + 20f;
				num6 += museumExhibitWidget.gameObject.GetComponent<RectTransform>().sizeDelta.x * num7 * 0.5f + 10f;
			}
			else
			{
				num += museumExhibitWidget.gameObject.GetComponent<RectTransform>().sizeDelta.x * num7 * 0.5f + 10f;
				num6 += museumExhibitWidget.gameObject.GetComponent<RectTransform>().sizeDelta.x * num7 * 0.5f + 10f;
			}
			if (num5 % 2 != 0)
			{
				museumExhibitWidget.transform.SetAsFirstSibling();
			}
			num5++;
			num2 = ((museumExhibitWidget.gameObject.GetComponent<RectTransform>().sizeDelta.y * num8 > num2) ? (museumExhibitWidget.gameObject.GetComponent<RectTransform>().sizeDelta.y * num8) : num2);
		}
		optionSourceLayout.GetComponent<RectTransform>().sizeDelta = new Vector2(num + 30f, num2 + 100f);
	}

	public void ClearOptionSource()
	{
		optionSourceLayout.GetComponent<CanvasGroup>().DOFade(0f, 0.2f).From(1f)
			.OnComplete(() =>
			{
				optionSourceLayout.SetActive(value: false);
			});
		foreach (MuseumExhibitWidget exhibitWidget in _exhibitWidgets)
		{
			UnityEngine.Object.Destroy(exhibitWidget.gameObject);
		}
		foreach (CardWidget cardWidget in _cardWidgets)
		{
			UnityEngine.Object.Destroy(cardWidget.gameObject);
		}
		_exhibitWidgets.Clear();
		_cardWidgets.Clear();
		OptionWidget[] array = optionWidgets;
		for (int num = 0; num < array.Length; num++)
		{
			array[num].IsThisSourceActive = false;
		}
	}

	[RuntimeCommand("enableSkipAll", "")]
	[UsedImplicitly]
	public void EnableSkipAll()
	{
		_canSkipAll = true;
	}

	[RuntimeCommand("wait", "")]
	[UsedImplicitly]
	public IEnumerator Wait(float seconds)
	{
		yield return new WaitForSeconds(seconds);
	}

	[RuntimeCommand("jump", "")]
	[UsedImplicitly]
	public void Jump(string nodeName)
	{
		_dialogRunner.Jump(nodeName);
	}

	[RuntimeCommand("saveAndJump", "")]
	[UsedImplicitly]
	public void SaveAndJump(string nodeName)
	{
		GameMaster.RequestSaveGameRunInAdventure(SaveAdventureState(nodeName));
		_dialogRunner.Jump(nodeName);
	}

	[RuntimeCommand("varLine", "")]
	[UsedImplicitly]
	public void VarLine(string varName)
	{
		_nextLineAsVariable = "$" + varName;
	}

	[RuntimeCommand("showInstantly", "")]
	[UsedImplicitly]
	public void ShowInstantly()
	{
		_showNextLineInstantly = true;
	}

	[RuntimeCommand("noWait", "")]
	[UsedImplicitly]
	public void NoWait()
	{
		_noWait = true;
	}

	[RuntimeCommand("optionCard", "")]
	[UsedImplicitly]
	public void OptionCard(int index, string cardId, bool? isUpgraded = null)
	{
		Card card = LBoL.Core.Library.CreateCard(cardId);
		if (!isUpgraded.HasValue)
		{
			GameRun?.UpgradeNewDeckCardOnFlags(card);
		}
		else if (isUpgraded.Value)
		{
			card.Upgrade();
		}
		GetOptionDataCache(index - 1).AddCard(card, isRandomResult: false);
		GameMaster.RevealCard(cardId);
	}

	[RuntimeCommand("optionRandomCard", "")]
	[UsedImplicitly]
	public void OptionRandomCard(int index, string cardId, bool isUpgraded = false)
	{
		Card card = LBoL.Core.Library.CreateCard(cardId);
		if (isUpgraded)
		{
			card.Upgrade();
		}
		GameRun?.UpgradeNewDeckCardOnFlags(card);
		GetOptionDataCache(index - 1).AddCard(card, isRandomResult: true);
		GameMaster.RevealCard(cardId);
	}

	[RuntimeCommand("optionExhibit", "")]
	[UsedImplicitly]
	public void OptionExhibit(int index, string exhibitId, string message = null)
	{
		Exhibit exhibit = LBoL.Core.Library.CreateExhibit(exhibitId);
		if (message != null)
		{
			MethodInfo method = exhibit.GetType().GetMethod(message);
			if (method != null)
			{
				method.Invoke(exhibit, null);
			}
		}
		GetOptionDataCache(index - 1).AddExhibit(exhibit, isRandomResult: false);
		GameMaster.RevealExhibit(exhibitId);
	}

	[RuntimeCommand("optionRandomExhibit", "")]
	[UsedImplicitly]
	public void OptionRandomExhibit(int index, string exhibitId)
	{
		GetOptionDataCache(index - 1).AddExhibit(LBoL.Core.Library.CreateExhibit(exhibitId), isRandomResult: true);
		GameMaster.RevealExhibit(exhibitId);
	}

	[RuntimeCommand("optionActive", "")]
	[UsedImplicitly]
	public void OptionActive(int index, bool active)
	{
		GetOptionDataCache(index - 1).IsActive = active;
	}

	[RuntimeCommand("optionTooltip", "")]
	[UsedImplicitly]
	public void OptionTooltip(int index, string title, string content)
	{
		GetOptionDataCache(index - 1).AddTooltip(title, content);
	}

	[RuntimeCommand("showUsInSupply", "")]
	[UsedImplicitly]
	public void SowUsInSupply(bool hasPowerExhibit)
	{
		if (hasPowerExhibit)
		{
			UiManager.GetPanel<UltimateSkillPanel>().ShowInDialog();
		}
		else
		{
			UiManager.GetPanel<UltimateSkillPanel>().HideInDialog();
		}
	}

	[RuntimeCommand("sfx", "")]
	[UsedImplicitly]
	public void PlaySfx(string audioName)
	{
		AudioManager.PlaySfx(audioName);
	}

	[RuntimeCommand("uiSound", "")]
	[UsedImplicitly]
	public void PlayUiSound(string audioName)
	{
		AudioManager.PlayUi(audioName);
	}

	[RuntimeCommand("shake", "")]
	[UsedImplicitly]
	public void Shake(int shakeLevel = 0)
	{
		GameDirector.ShakeUi(shakeLevel);
	}

	[RuntimeCommand("setAdventureImage", "")]
	[UsedImplicitly]
	public void SetAdventureImage(string suffix, int slotIndex = 0, float alpha = 1f)
	{
		if (_currentAdventure == null)
		{
			Debug.Log("Cannot set adventure image without currentAdventureName, call <<setAdventure>> first");
			return;
		}
		if (!_advSlots.TryGetValue(slotIndex, out var result))
		{
			Debug.LogError($"Cannot find adventure slot {slotIndex}");
			return;
		}
		adventureFrame.gameObject.SetActive(value: true);
		adventureTitle.gameObject.SetActive(value: true);
		result.SetImage(front: true, _currentAdventure.Id + suffix, alpha, slotIndex == 4);
		result.IsActive = true;
	}

	[RuntimeCommand("setAdventureImageAlpha", "")]
	[UsedImplicitly]
	public void SetAdventureImageAlpha(float alpha, int slotIndex = 0, bool front = true)
	{
		if (_advSlots.TryGetValue(slotIndex, out var result))
		{
			result.SetAlpha(front, alpha);
		}
		else
		{
			Debug.LogError($"Cannot find adventure slot {slotIndex}");
		}
	}

	[RuntimeCommand("fadeAdventureImageAlpha", "")]
	[UsedImplicitly]
	public IEnumerator FadeAdventureImageAlpha(float alpha, float time, int slotIndex = 0, bool front = true)
	{
		if (_advSlots.TryGetValue(slotIndex, out var result))
		{
			yield return result.FadeAsync(front, alpha, time);
		}
		else
		{
			Debug.LogError($"Cannot find adventure slot {slotIndex}");
		}
	}

	[RuntimeCommand("setAdventureImageScale", "")]
	[UsedImplicitly]
	public void SetAdventureImageScale(float scale, int slotIndex = 0, bool front = true)
	{
		if (_advSlots.TryGetValue(slotIndex, out var result))
		{
			result.SetScale(front, scale);
		}
		else
		{
			Debug.LogError($"Cannot find adventure slot {slotIndex}");
		}
	}

	[RuntimeCommand("zoomAdventureImage", "")]
	[UsedImplicitly]
	public IEnumerator ZoomAdventureImage(float scale, float time, int slotIndex = 0, bool front = true)
	{
		if (_advSlots.TryGetValue(slotIndex, out var result))
		{
			yield return result.ZoomAsync(front, scale, time);
		}
		else
		{
			Debug.LogError($"Cannot find adventure slot {slotIndex}");
		}
	}

	[RuntimeCommand("crossfadeAdventureImage", "")]
	[UsedImplicitly]
	public IEnumerator CrossfadeAdventureImage(string suffix, float time, int slotIndex = 0)
	{
		AdvSlot result;
		if (_currentAdventure == null)
		{
			Debug.LogError("Cannot set adventure image while current adventure is null");
		}
		else if (_advSlots.TryGetValue(slotIndex, out result))
		{
			yield return result.CrossfadeImage(_currentAdventure.Id + suffix, time);
		}
		else
		{
			Debug.LogError($"Cannot find adventure slot {slotIndex}");
		}
	}

	[RuntimeCommand("clearAdventureImage", "")]
	[UsedImplicitly]
	public void ClearAdventureImage(int slotIndex = 0)
	{
		if (_advSlots.TryGetValue(slotIndex, out var result))
		{
			result.Clear();
		}
		else
		{
			Debug.LogError($"Cannot find adventure slot {slotIndex}");
		}
	}

	[RuntimeCommand("lPlayerName", "")]
	[UsedImplicitly]
	public void LeftPlayerName()
	{
		_nextLineCharacterName = new NextLineCharacterName(GameRun.Player, left: true);
	}

	[RuntimeCommand("rPlayerName", "")]
	[UsedImplicitly]
	public void RightPlayerName()
	{
		_nextLineCharacterName = new NextLineCharacterName(GameRun.Player, left: false);
	}

	[RuntimeCommand("lEnemyName", "")]
	[UsedImplicitly]
	public void LeftEnemyName(string enemyId)
	{
		EnemyUnit unit = LBoL.Core.Library.CreateEnemyUnit(enemyId);
		_nextLineCharacterName = new NextLineCharacterName(unit, left: true);
	}

	[RuntimeCommand("rEnemyName", "")]
	[UsedImplicitly]
	public void RightEnemyName(string enemyId)
	{
		EnemyUnit unit = LBoL.Core.Library.CreateEnemyUnit(enemyId);
		_nextLineCharacterName = new NextLineCharacterName(unit, left: false);
	}

	[RuntimeCommand("enemyTitle", "")]
	[UsedImplicitly]
	public void EnemyTitle(string enemyId)
	{
		enemyTitleRoot.transform.localPosition = new Vector3(-650f, 400f);
		EnemyTitleHandler(enemyId);
	}

	[RuntimeCommand("enemyTitleR", "")]
	[UsedImplicitly]
	public void EnemyTitleR(string enemyId)
	{
		enemyTitleRoot.transform.localPosition = new Vector3(1000f, -440f);
		EnemyTitleHandler(enemyId);
	}

	private void EnemyTitleHandler(string enemyId)
	{
		EnemyUnit enemyUnit = LBoL.Core.Library.CreateEnemyUnit(enemyId);
		StartCoroutine(ShowEnemyTitle(enemyUnit.FullName, enemyUnit.Title));
	}

	[RuntimeCommand("enemyAppear", "")]
	[UsedImplicitly]
	public IEnumerator CharacterEnter(int index, float time = 1f)
	{
		GameDirector.RevealEnemy(index, withStatus: false);
		GameDirector.EnemyDebutAnimation(index);
		yield return new WaitForSeconds(time);
	}

	[RuntimeCommand("stopBgm", "")]
	[UsedImplicitly]
	public void StopBgm()
	{
		AudioManager.FadeOutBgm(1f);
	}

	[RuntimeCommand("bgm", "")]
	[UsedImplicitly]
	public void PlayBgm(string bgmName)
	{
		AudioManager.PlayBgm(bgmName);
	}

	[RuntimeCommand("bgmStage", "")]
	[UsedImplicitly]
	public void PlayStageBgm()
	{
		AudioManager.EnterLayer0();
	}

	[RuntimeCommand("bgmElite", "")]
	[UsedImplicitly]
	public void PlayEliteBgm()
	{
		AudioManager.PlayEliteBgm(null);
	}

	[RuntimeCommand("bgmBoss", "")]
	[UsedImplicitly]
	public void PlayBossBgm(string bgmId)
	{
		AudioManager.PlayBossBgm(bgmId);
	}

	[RuntimeCommand("battle", "")]
	[UsedImplicitly]
	public IEnumerator RunBattle(string enemyGroupName, bool reopenVnPanel = true)
	{
		yield return UiManager.ShowLoading(0.1f).ToCoroutine();
		EnemyGroup group = LBoL.Core.Library.GenerateEnemyGroup(GameRun, enemyGroupName);
		GameDirector.MovePlayer(group.PlayerRootV2);
		foreach (EnemyUnit item in group)
		{
			yield return GameDirector.LoadEnemyAsync(item, group.FormationName).ToCoroutine();
		}
		root.SetActive(value: false);
		UiManager.Hide<BackgroundPanel>();
		yield return UiManager.HideLoading(0.1f).ToCoroutine();
		yield return GameMaster.BattleFlow(group);
		GameDirector.ClearEnemies();
		if (reopenVnPanel)
		{
			root.SetActive(value: true);
		}
	}

	[RuntimeCommand("setVisible", "")]
	[UsedImplicitly]
	public void SetVisible(bool visible)
	{
		root.SetActive(visible);
	}

	[RuntimeCommand("showRewards", "")]
	[UsedImplicitly]
	public IEnumerator ShowRewards()
	{
		Station currentStation = GameRun.CurrentStation;
		RewardPanel rewardPanel = UiManager.GetPanel<RewardPanel>();
		rewardPanel.Show(new ShowRewardContent
		{
			Station = currentStation,
			ShowNextButton = true
		});
		yield return new WaitWhile(() => rewardPanel.IsVisible);
		SetNextButton(active: false);
	}

	[RuntimeCommand("hideBackground", "")]
	[UsedImplicitly]
	public void HideBackground()
	{
		UiManager.Hide<BackgroundPanel>();
	}

	private bool TryHandleSpecialCommand(string command)
	{
		string text = command.TrimStart();
		if (text.StartsWith("log ", StringComparison.Ordinal))
		{
			string text2 = text;
			Debug.Log(text2.Substring(4, text2.Length - 4));
			return true;
		}
		return false;
	}

	[RuntimeCommand("gainPower", "")]
	[UsedImplicitly]
	public void GainPower(int power)
	{
		GameRun.GainPower(power);
	}

	[RuntimeCommand("playFinalStageEffect", "")]
	[UsedImplicitly]
	public void PlayFinalStageEffect()
	{
		LBoL.Presentation.Environments.Environment.PlayFinalStageEffect();
	}

	private int SlotDirection(string slot)
	{
		if (slot.StartsWith("l"))
		{
			return -1;
		}
		if (slot.StartsWith("r"))
		{
			return 1;
		}
		return 0;
	}

	private Vector2 DarkPosition(string slot)
	{
		return new Vector2(120 * SlotDirection(slot), -60f);
	}

	private Sequence SpriteSwitchTween(string slotName, string sprite, float duration, bool dark)
	{
		Sequence sequence = DOTween.Sequence().SetAutoKill(autoKillOnCompletion: false).Pause();
		if (!_characterSlots.TryGetValue(slotName, out var slot))
		{
			Debug.LogError("Cannot highlight slot '" + slotName + "': no such slot.");
			return sequence;
		}
		Image topSprite = slot.Image.transform.GetChild(0).GetComponent<Image>();
		topSprite.color = Color.white;
		Image image = topSprite;
		Color color = topSprite.color;
		float? a = 0f;
		image.color = color.With(null, null, null, a);
		topSprite.sprite = slot.Get(sprite);
		sequence.Join(topSprite.DOFade(1f, duration)).Append(slot.Image.DOColor(Color.white, 0f)).OnComplete(() =>
		{
			slot.Image.sprite = slot.Get(sprite);
			slot.Image.color = Color.white;
			Image image2 = topSprite;
			Color color2 = topSprite.color;
			float? a2 = 0f;
			image2.color = color2.With(null, null, null, a2);
		});
		return sequence;
	}

	private IEnumerator HighlightSlots(params (string slotName, string sprite)[] highlightSlots)
	{
		Sequence sequence = DOTween.Sequence().Pause();
		float num = 0.35f;
		HashSet<string> hashSet = new HashSet<string>(_characterSlots.Keys);
		hashSet.ExceptWith(highlightSlots.Select(((string slotName, string sprite) pair) => pair.slotName));
		for (int num2 = 0; num2 < highlightSlots.Length; num2++)
		{
			var (text, text2) = highlightSlots[num2];
			if (!_characterSlots.TryGetValue(text, out var value))
			{
				Debug.LogError("Cannot highlight slot '" + text + "': no such slot.");
				continue;
			}
			if (text2 != null)
			{
				sequence.Join(SpriteSwitchTween(text, text2, num * 0.25f, dark: false));
			}
			else
			{
				sequence.Join(value.Image.DOColor(Color.white, num));
			}
			sequence.Join(value.LocalTransform.DOLocalMove(new Vector2(0f, 0f), num).SetEase(Ease.OutCubic));
		}
		foreach (string item in hashSet)
		{
			ProtraitSlot protraitSlot = _characterSlots[item];
			sequence.Join(protraitSlot.Image.DOColor(Color.gray, num));
			sequence.Join(protraitSlot.LocalTransform.DOLocalMove(DarkPosition(protraitSlot.Name), num).SetEase(Ease.OutCubic));
		}
		DialogTween = sequence;
		yield break;
	}

	[RuntimeCommand("l", "")]
	[UsedImplicitly]
	public IEnumerator HighlightL(string spriteName = null)
	{
		return HighlightSlots(("l", spriteName));
	}

	[RuntimeCommand("r", "")]
	[UsedImplicitly]
	public IEnumerator HighlightR(string spriteName = null)
	{
		return HighlightSlots(("r", spriteName));
	}

	[RuntimeCommand("hide", "")]
	[UsedImplicitly]
	public IEnumerator Hide(string slotName)
	{
		return HideCharacter(slotName);
	}

	[RuntimeCommand("highlight", "")]
	[UsedImplicitly]
	public IEnumerator Highlight(params string[] slotsAndSprites)
	{
		(string, string)[] array = new (string, string)[slotsAndSprites.Length];
		for (int i = 0; i < slotsAndSprites.Length; i++)
		{
			string text = slotsAndSprites[i];
			int num = text.IndexOf(':');
			(string, string) valueTuple;
			if (num < 0)
			{
				valueTuple = (text, null);
			}
			else
			{
				string item = text.Substring(0, num);
				string text2 = text;
				int num2 = num + 1;
				valueTuple = (item, text2.Substring(num2, text2.Length - num2));
			}
			(string slot, string sprite) pair = valueTuple;
			if (array.Any(((string slot, string sprite) p) => p.slot == pair.slot))
			{
				throw new ArgumentException("Duplicated slot name: " + pair.slot);
			}
			array[i] = pair;
		}
		return HighlightSlots(array);
	}

	[RuntimeCommand("showPlayer", "")]
	[UsedImplicitly]
	public void ShowPlayer(string slotName, string defaultSprite = "默认")
	{
		ShowCharacter(slotName, GameRun.Player, defaultSprite);
	}

	[RuntimeCommand("showEnemy", "")]
	[UsedImplicitly]
	public void ShowEnemy(string slotName, string enemyId, string defaultSprite = "默认")
	{
		EnemyUnit unit = LBoL.Core.Library.CreateEnemyUnit(enemyId);
		ShowCharacter(slotName, unit, defaultSprite);
	}

	private void ShowCharacter(string slotName, Unit unit, string defaultSprite, float duration = 0.5f)
	{
		if (!_characterSlots.TryGetValue(slotName, out var value))
		{
			Debug.LogError("[Dialog]: Cannot show character at slot '" + slotName + "': no such slot.");
		}
		Sequence sequence = DOTween.Sequence().Pause();
		if (value != null)
		{
			value.Load(unit.Id, defaultSprite);
			sequence.Join(value.Image.DOColor(Color.white, duration).From(new Color(0f, 0f, 0f, 0f)));
			sequence.Join(value.LocalTransform.DOLocalMove(new Vector3(0f, 0f, 0f), duration).From(DarkPosition(value.Name)).SetEase(Ease.OutCubic));
		}
		DialogTween = sequence;
	}

	[RuntimeCommand("dialogEnd", "")]
	[UsedImplicitly]
	public IEnumerator DialogEnd()
	{
		Sequence sequence = DOTween.Sequence().SetAutoKill(autoKillOnCompletion: false).Pause();
		float duration = 0.35f;
		foreach (string item in new HashSet<string>(_characterSlots.Keys))
		{
			ProtraitSlot protraitSlot = _characterSlots[item];
			sequence.Join(protraitSlot.Image.DOColor(Color.black, duration));
			sequence.Join(protraitSlot.Image.DOFade(0f, duration));
			sequence.Join(protraitSlot.LocalTransform.DOLocalMove(DarkPosition(protraitSlot.Name), duration).SetEase(Ease.OutCubic));
		}
		DialogTween = sequence;
		yield break;
	}

	public void ResetComic()
	{
		SimpleSlot simpleSlot = _simpleSlots["bg"];
		simpleSlot.IsActive = true;
		Image image = simpleSlot.Image;
		image.sprite = null;
		image.color = Color.white;
		image.DOFade(1f, 0.1f).From(0f);
		_comicPhase = 0;
		AllScreenMode = true;
		ClearAllSlotsExpectBackground();
	}

	private void ClearAllSlotsExpectBackground()
	{
		foreach (SimpleSlot value in _simpleSlots.Values)
		{
			if (value.Name != "bg")
			{
				value.Clear();
			}
		}
	}

	[RuntimeCommand("nextComic", "")]
	[UsedImplicitly]
	public IEnumerator NextComic()
	{
		_activeText.text = string.Empty;
		_comicPhase++;
		switch (_comicPhase)
		{
		case 1:
			LoadComic("c1", "11");
			break;
		case 2:
			LoadComic("c2", "12");
			break;
		case 3:
			LoadComic("c3", "13");
			if (!Skipping)
			{
				yield return new WaitForSeconds(0.5f);
			}
			LoadComic("c4", "13a");
			if (!Skipping)
			{
				PlayUiSound("PosterLaunch");
			}
			break;
		case 4:
			LoadComic("cd", "13b", fadeIn: false);
			PosterRotateIn(Skipping);
			break;
		case 5:
			ClearAllSlotsExpectBackground();
			LoadComic("c1", "21");
			if (!Skipping)
			{
				yield return new WaitForSeconds(1f);
			}
			LoadComic("c2", "22");
			break;
		case 6:
			LoadComic("c3", "23");
			if (!Skipping)
			{
				yield return new WaitForSeconds(1f);
			}
			LoadComic("c4", "24");
			if (!Skipping)
			{
				yield return new WaitForSeconds(1.5f);
			}
			LoadComic("c5", "24a");
			break;
		case 7:
			ClearAllSlotsExpectBackground();
			LoadComic("c1", "31");
			break;
		case 8:
			LoadComic("c2", "32");
			break;
		case 9:
			LoadComic("c3", "32a");
			break;
		case 10:
			ClearAllSlotsExpectBackground();
			LoadComic("c1", "41");
			LoadComic("c2", "41a", fadeIn: false);
			LoadComic("c3", "41b");
			OrbEnter(Skipping);
			if (!Skipping)
			{
				yield return new WaitForSeconds(1f);
			}
			LoadComic("c4", "42");
			break;
		case 11:
			LoadComic("c5", "43");
			LoadComic("c6", "43a", fadeIn: false);
			StartBranchBlink(Skipping);
			break;
		case 12:
			LoadComic("c7", "44");
			EndBranchBlink();
			break;
		case 13:
			ClearAllSlotsExpectBackground();
			LoadComic("c1", "51");
			break;
		case 14:
			LoadComic("c2", "52");
			if (!Skipping)
			{
				yield return new WaitForSeconds(1f);
			}
			LoadComic("c3", "53");
			break;
		}
	}

	private void LoadComic(string slotName, string comicName, bool fadeIn = true)
	{
		Sprite sprite = Resources.Load<Sprite>("Sprite/StoryComic/Opening/" + comicName);
		if (sprite == null)
		{
			Debug.LogError("Comic sprite not found: " + comicName);
		}
		bool flag = false;
		foreach (SimpleSlot value in _simpleSlots.Values)
		{
			if (value.Name == slotName)
			{
				value.Image.sprite = sprite;
				value.Image.gameObject.SetActive(value: true);
				if (fadeIn)
				{
					value.Image.DOFade(1f, 0.1f).From(0f);
				}
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			Debug.LogWarning("Not found slot name: " + slotName);
		}
	}

	private void PosterRotateIn(bool skipping)
	{
		Image image = _simpleSlots["cd"].Image;
		DOTween.Sequence().Join(image.transform.DOScale(1f, 0.3f).From(0.2f).SetEase(Ease.InSine)).Join(image.transform.DOLocalRotate(Vector3.zero, 0.3f).From(new Vector3(0f, 0f, 1000f)).SetEase(Ease.InSine))
			.OnComplete(() =>
			{
				if (!skipping)
				{
					PlayUiSound("PosterHit");
				}
				simpleSlotRoot.DOShakePosition(0.2f, 200f, 20);
			})
			.SetUpdate(isIndependentUpdate: true)
			.SetAutoKill(autoKillOnCompletion: true);
	}

	private void OrbEnter(bool skipping)
	{
		Image image = _simpleSlots["c2"].Image;
		image.transform.localPosition = new Vector3(350f, -280f);
		DOTween.Sequence().AppendCallback(() =>
		{
			if (!skipping)
			{
				PlayUiSound("OrbEnter");
			}
		}).AppendInterval(0.4f)
			.Append(image.transform.DOLocalMove(Vector3.zero, 0.4f).SetEase(Ease.OutCubic))
			.SetAutoKill(autoKillOnCompletion: true)
			.SetUpdate(isIndependentUpdate: true);
	}

	private void StartBranchBlink(bool skipping)
	{
		Image image = _simpleSlots["c6"].Image;
		DOTween.Sequence().Append(image.DOFade(1f, 0.1f).From(0f)).AppendCallback(() =>
		{
			if (!skipping)
			{
				PlayUiSound("BranchBlink");
			}
		})
			.AppendInterval(0.1f)
			.Append(image.DOFade(0f, 0.1f))
			.AppendInterval(0.1f)
			.SetLoops(3)
			.SetAutoKill(autoKillOnCompletion: true)
			.SetUpdate(isIndependentUpdate: true);
	}

	private void EndBranchBlink()
	{
		_simpleSlots["c6"].Image.gameObject.SetActive(value: false);
	}
}
