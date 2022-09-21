using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Stations;
using LBoL.Presentation.Effect;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class SystemBoard : UiPanel
{
	private int _hp;

	private int _maxHp;

	private int _money;

	private bool _isEnterNextStage;

	private SimpleTooltipSource _characterTs;

	private SimpleTooltipSource _hpTs;

	private SimpleTooltipSource _moneyTs;

	private SimpleTooltipSource _difficultyTs;

	private SimpleTooltipSource _puzzleTs;

	private SimpleTooltipSource _stageTs;

	private SimpleTooltipSource _levelTs;

	private IList<string> _numbers;

	private readonly List<BaseManaWidget> _baseManaWidgets = new List<BaseManaWidget>();

	private bool _hasMoneyGainVisual;

	private float _moneyGainDelay = 0.8f;

	private Coroutine _timerCoroutine;

	private const float ExplodeTime = 0.3f;

	private const float PauseTime = 0.2f;

	private const float AbsorbTime = 0.3f;

	private const float HeartRatio1 = 0.7f;

	private const float HeartRatio2 = 0.3f;

	private int _heartIndex = -1;

	[Header("DynamicValues")]
	[SerializeField]
	private GameObject hpObj;

	[SerializeField]
	private GameObject moneyObj;

	[SerializeField]
	private GameObject levelObj;

	[SerializeField]
	private TextMeshProUGUI hpValue;

	[SerializeField]
	private Image heartImage;

	[SerializeField]
	private List<Sprite> heartSprites;

	[SerializeField]
	private TextMeshProUGUI moneyValue;

	[SerializeField]
	private TextMeshProUGUI levelValue;

	[SerializeField]
	private GameObject stageObj;

	[SerializeField]
	private TextMeshProUGUI stageValue;

	[SerializeField]
	private GameObject moneyParticle;

	[SerializeField]
	private GameObject bigMoneyParticle;

	[Header("Buttons")]
	[SerializeField]
	private Button mapButton;

	[SerializeField]
	private Button deckButton;

	[SerializeField]
	private Button menuButton;

	[SerializeField]
	private TextMeshProUGUI deckSize;

	[Header("Infos")]
	[SerializeField]
	private GameObject characterRaycast;

	[SerializeField]
	private Image characterImage;

	[SerializeField]
	private Image difficultyImage;

	[SerializeField]
	private TextMeshProUGUI puzzleRankText;

	[SerializeField]
	private AssociationList<GameDifficulty, Sprite> difficultyTable;

	[SerializeField]
	private TextMeshProUGUI gameMode;

	[SerializeField]
	private TextMeshProUGUI gameVersion;

	[SerializeField]
	private Button gameSeedButton;

	[SerializeField]
	private TextMeshProUGUI gameSeed;

	[SerializeField]
	private TextMeshProUGUI gameSeedCopyHint;

	[SerializeField]
	private TextMeshProUGUI gameSaveHint;

	[SerializeField]
	private BaseManaWidget baseManaTemplate;

	[SerializeField]
	private AssociationList<ManaColor, Sprite> baseManaSpriteTable;

	[FormerlySerializedAs("baseManalayout")]
	[SerializeField]
	private Transform baseManaLayout;

	[SerializeField]
	private TextMeshProUGUI playedTime;

	[SerializeField]
	private TextMeshProUGUI doremyLevel;

	public override PanelLayer Layer => PanelLayer.Base;

	private int HeartIndex
	{
		get
		{
			return _heartIndex;
		}
		set
		{
			if (_heartIndex != value)
			{
				_heartIndex = value;
				heartImage.sprite = heartSprites[_heartIndex];
			}
		}
	}

	public Button DeckButton => deckButton;

	private void Awake()
	{
		baseManaLayout.DestroyChildren();
		mapButton.onClick.AddListener(ToggleMapPanel);
		deckButton.onClick.AddListener(ShowBaseDeck);
		menuButton.onClick.AddListener(OnMenuClicked);
		_characterTs = SimpleTooltipSource.CreateDirect(characterRaycast, "").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		_hpTs = SimpleTooltipSource.CreateDirect(hpObj, "").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		_moneyTs = SimpleTooltipSource.CreateDirect(moneyObj, "").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		_difficultyTs = SimpleTooltipSource.CreateDirect(difficultyImage.gameObject, "").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		_puzzleTs = SimpleTooltipSource.CreateDirect(puzzleRankText.gameObject, "").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		_stageTs = SimpleTooltipSource.CreateDirect(stageObj, "").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Max);
		_levelTs = SimpleTooltipSource.CreateDirect(levelObj, "").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Max);
		SimpleTooltipSource.CreateWithGeneralKey(mapButton.gameObject, "Map.Map").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Max);
		SimpleTooltipSource.CreateWithGeneralKey(deckButton.gameObject, "Game.Deck").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Max);
		SimpleTooltipSource.CreateWithGeneralKey(menuButton.gameObject, "System.SystemMenu").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Max);
		SimpleTooltipSource.CreateWithTooltipKey(baseManaLayout.gameObject, "BaseMana").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		doremyLevel.gameObject.SetActive(value: false);
		InitialVersionAndSeed();
	}

	public override void OnLocaleChanged()
	{
		_numbers = "UI.Numbers".LocalizeStrings();
		GameRunController gameRun = GameRun;
		if (gameRun != null)
		{
			SetCharacter(GameRun.Player.Id, GameRun.Player.Name);
			SetStageLevel(gameRun.CurrentStage?.Level ?? 0);
			SetLevel(gameRun.CurrentStage?.Level ?? 0);
		}
	}

	protected override void OnEnterGameRun()
	{
		HandleGameRunEvent(GameRun.StageEntered, (GameEventArgs args) =>
		{
			OnStageEntered();
		});
		HandleGameRunEvent(GameRun.BaseManaChanged, (GameEventArgs args) =>
		{
			SetBaseMana(GameRun.BaseMana);
		});
		SetTooltips();
		SetMaxHp(GameRun.Player.MaxHp);
		SetHp(GameRun.Player.Hp);
		SetHeart();
		SetMoney(GameRun.Money);
		SetBaseMana(GameRun.BaseMana);
		OnDeckChanged();
		SetCharacter(GameRun.Player.Id, GameRun.Player.Name);
		SetDifficulty();
		SetSeed();
		SetGameMode();
		SetStageLevel(GameRun.CurrentStage?.Level ?? 0);
		if (_timerCoroutine != null)
		{
			Debug.LogWarning("Timer coroutine is not null while entering game-run");
		}
		playedTime.text = "0:00";
		_timerCoroutine = StartCoroutine(CoTimer());
	}

	private IEnumerator CoTimer()
	{
		float delta = 0.5f;
		while (true)
		{
			yield return null;
			delta -= Time.deltaTime;
			if (delta < 0f)
			{
				delta = 0.5f;
				int num = Math.DivRem(Singleton<GameMaster>.Instance.CurrentGameRunPlayedSeconds, 60, out var result);
				playedTime.text = $"{num}:{result:00}";
			}
		}
	}

	protected override void OnLeaveGameRun()
	{
		playedTime.gameObject.SetActive(value: false);
		StopCoroutine(_timerCoroutine);
	}

	private void OnStageEntered()
	{
		SetStageLevel(GameRun.CurrentStage.Level);
		SetLevel(0);
	}

	private void SetStageLevel(int level)
	{
		string text;
		string text2;
		if (level == 4)
		{
			text = "Tooltip.FinalStage";
			text2 = (text + ".Name").Localize();
		}
		else
		{
			text = "Tooltip.Stage";
			text2 = string.Format((text + ".Name").Localize(), _numbers[level]);
		}
		string description = StringDecorator.Decorate((text + ".Description").Localize());
		_stageTs.SetDirect(text2, description);
		stageValue.text = text2;
	}

	public void EnterStation(Station station)
	{
		SetLevel(station.Level);
	}

	private void SetBaseMana(ManaGroup baseMana)
	{
		foreach (BaseManaWidget baseManaWidget2 in _baseManaWidgets)
		{
			UnityEngine.Object.Destroy(baseManaWidget2.gameObject);
		}
		_baseManaWidgets.Clear();
		foreach (ManaColor item in baseMana.EnumerateComponents())
		{
			BaseManaWidget baseManaWidget = UnityEngine.Object.Instantiate(baseManaTemplate, baseManaLayout);
			baseManaWidget.SetColor(item);
			_baseManaWidgets.Add(baseManaWidget);
		}
	}

	public IReadOnlyList<BaseManaWidget> GetBaseManaWidgets()
	{
		return _baseManaWidgets.AsReadOnly();
	}

	private void SetLevel(int level)
	{
		_levelTs.SetWithTooltipKeyAndArgs("Level", level);
		levelValue.text = _levelTs.Title;
	}

	private void SetTooltips()
	{
		_characterTs.SetWithTooltipKeyAndArgs("Character", GameRun.Player.Name);
		_hpTs.SetWithTooltipKeyAndArgs("Hp", GameRun.Player.Hp);
		_moneyTs.SetWithTooltipKeyAndArgs("Money", GameRun.Money);
		_difficultyTs.SetWithTooltipKey("Difficulty" + GameRun.Difficulty);
		_stageTs.SetWithTooltipKeyAndArgs("Stage", _numbers[GameRun.CurrentStage?.Index ?? 1]);
		_levelTs.SetWithTooltipKeyAndArgs("Level", GameRun.CurrentStage?.Level ?? 0);
		string text = "";
		int puzzleLevel = PuzzleFlags.GetPuzzleLevel(GameRun.Puzzles);
		foreach (var item2 in PuzzleFlags.EnumerateComponents(GameRun.Puzzles).WithIndices())
		{
			int item = item2.index;
			PuzzleFlagDisplayWord displayWord = PuzzleFlags.GetDisplayWord(item2.elem);
			text = text + _numbers[item + 1] + "UI.Divide".Localize() + displayWord.Description + "\n";
		}
		string title = string.Format("StartGame.Puzzles".Localize(), _numbers[puzzleLevel]);
		_puzzleTs.SetDirect(title, text);
	}

	public void CreateMoneyGainVisual(Vector3 from, int money, Transform parent, float duration = 1f)
	{
		AudioManager.PlayUi("MoneyAcquire");
		_moneyGainDelay = duration;
		_hasMoneyGainVisual = true;
		int num = money;
		int num2 = 0;
		int num3 = 0;
		while (num > 120)
		{
			num -= 100;
			num3++;
		}
		while (num > 8)
		{
			num -= 5;
			num2++;
		}
		RectTransform rectTransform = (RectTransform)moneyObj.transform;
		rectTransform.TransformPoint(rectTransform.rect.center);
		for (int i = 0; i < num; i++)
		{
			EffectManager.CreateEffectBullet(new Point
			{
				Type = Point.PointType.Money,
				TargetPosition = rectTransform.TransformPoint(rectTransform.rect.center)
			}, from, parent);
		}
		for (int j = 0; j < num2; j++)
		{
			EffectManager.CreateEffectBullet(new Point
			{
				Type = Point.PointType.BigMoney,
				TargetPosition = rectTransform.TransformPoint(rectTransform.rect.center)
			}, from, parent);
		}
		for (int k = 0; k < num3; k++)
		{
			EffectManager.CreateEffectBullet(new Point
			{
				Type = Point.PointType.SuperBigMoney,
				TargetPosition = rectTransform.TransformPoint(rectTransform.rect.center)
			}, from, parent);
		}
	}

	private void SetHp(int hp)
	{
		_hp = hp;
		hpValue.text = $"{_hp}/{_maxHp}";
	}

	private void SetMaxHp(int maxHp)
	{
		_maxHp = maxHp;
		hpValue.text = $"{_hp}/{_maxHp}";
	}

	private void SetMoney(int money)
	{
		_money = money;
		moneyValue.text = money.ToString();
	}

	public void OnHpChanged()
	{
		DOTween.Kill(hpValue, complete: true);
		DOTween.To(() => _hp, SetHp, GameRun.Player.Hp, 1f).SetTarget(hpValue).OnComplete(SetHeart);
		_hpTs.SetWithTooltipKeyAndArgs("Hp", GameRun.Player.Hp);
	}

	public void OnMaxHpChanged()
	{
		DOTween.Kill(hpValue, complete: true);
		DOTween.To(() => _hp, SetHp, GameRun.Player.Hp, 1f).SetTarget(hpValue).OnComplete(SetHeart);
		DOTween.To(() => _maxHp, SetMaxHp, GameRun.Player.MaxHp, 1f).SetTarget(hpValue);
		_hpTs.SetWithTooltipKeyAndArgs("Hp", GameRun.Player.Hp);
	}

	private void SetHeart()
	{
		float num = (float)_hp / (float)_maxHp;
		int num2 = ((num < 0.3f) ? 2 : ((num < 0.7f) ? 1 : 0));
		int heartIndex = num2;
		HeartIndex = heartIndex;
	}

	public void OnMoneyChanged()
	{
		DOTween.Kill(moneyValue, complete: true);
		TweenerCore<int, int, NoOptions> t = DOTween.To(() => _money, SetMoney, GameRun.Money, 1f).SetTarget(moneyValue);
		if (_hasMoneyGainVisual)
		{
			t.SetDelay(_moneyGainDelay);
		}
		_moneyTs.SetWithTooltipKeyAndArgs("Money", GameRun.Money);
	}

	public void OnDeckChanged()
	{
		deckSize.text = GameRun.BaseDeck.Count.ToString();
	}

	public void ShowBaseDeck()
	{
		ShowCardsPayload payload = new ShowCardsPayload
		{
			Name = "Game.Deck".Localize(),
			Description = "Cards.Show".Localize(),
			Cards = GameRun.BaseDeck
		};
		UiManager.GetPanel<ShowCardsPanel>().Show(payload);
	}

	private void OnMenuClicked()
	{
		SettingPanel panel = UiManager.GetPanel<SettingPanel>();
		if (!panel.IsVisible)
		{
			panel.Show(SettingsPanelType.InGame);
		}
	}

	public void ToggleMapPanel()
	{
		MapPanel panel = UiManager.GetPanel<MapPanel>();
		if (panel.IsVisible)
		{
			panel.Hide();
		}
		else
		{
			panel.Show();
		}
	}

	private void SetCharacter(string characterName, string fullName)
	{
		characterImage.sprite = ResourcesHelper.LoadCharacterAvatarSprite(characterName);
		_characterTs.SetWithTooltipKeyAndArgs("Character", fullName);
	}

	private void SetDifficulty()
	{
		difficultyImage.sprite = difficultyTable.GetValueOrDefault(GameRun.Difficulty);
		int puzzleLevel = PuzzleFlags.GetPuzzleLevel(GameRun.Puzzles);
		puzzleRankText.gameObject.SetActive(puzzleLevel > 0);
		puzzleRankText.text = puzzleLevel.ToString();
	}

	private void InitialVersionAndSeed()
	{
		gameVersion.text = VersionInfo.Current.Version;
		gameSeedButton.onClick.AddListener(CopySeed);
		gameSeedCopyHint.gameObject.SetActive(value: false);
		gameSaveHint.gameObject.SetActive(value: false);
	}

	private void SetSeed()
	{
		gameSeed.text = RandomGen.SeedToString(GameRun.RootSeed);
	}

	private void CopySeed()
	{
		GUIUtility.systemCopyBuffer = gameSeed.text;
		StartCoroutine(CopySeedRunner());
	}

	private IEnumerator CopySeedRunner()
	{
		gameSeedCopyHint.gameObject.SetActive(value: true);
		yield return new WaitForSeconds(0.5f);
		gameSeedCopyHint.gameObject.SetActive(value: false);
	}

	public void ShowGameSaveHint()
	{
		gameSaveHint.gameObject.SetActive(value: true);
		gameSaveHint.DOKill(complete: true);
		DOTween.Sequence().Append(gameSaveHint.DOFade(1f, 0.2f).From(0f)).AppendInterval(2f)
			.Append(gameSaveHint.DOFade(0f, 0.2f))
			.OnComplete(() =>
			{
				gameSaveHint.gameObject.SetActive(value: false);
			})
			.SetUpdate(isIndependentUpdate: true)
			.SetAutoKill(autoKillOnCompletion: true);
	}

	private void SetGameMode()
	{
		gameMode.text = GameRun.Mode.ToString();
	}

	public void SetDoremyLevel(int level, bool show)
	{
		if (level < 0)
		{
			level = 0;
			Debug.LogWarning("Doremy Level out of range.");
		}
		if (level > 10)
		{
			level = 10;
			Debug.LogWarning("Doremy Level out of range.");
		}
		doremyLevel.text = string.Format("System.DoremyLevel".Localize(), "UI.Numbers".LocalizeStrings()[level]);
		doremyLevel.gameObject.SetActive(show);
	}
}
