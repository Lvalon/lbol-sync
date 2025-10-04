using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class GameResultPanel : UiPanel<GameResultData>
{
	private struct StringTableEntry
	{
		public string Name;

		public string Description;
	}

	private bool _resultVisible;

	private bool _desVisible;

	private bool _returnVisible;

	[Header("总体")]
	[FormerlySerializedAs("resultText")]
	[SerializeField]
	private TextMeshProUGUI resultTitle;

	[FormerlySerializedAs("descriptionText")]
	[SerializeField]
	private TextMeshProUGUI resultDescription;

	[SerializeField]
	private Button returnButton;

	[SerializeField]
	private Image portrait;

	[SerializeField]
	private Image shadow;

	[SerializeField]
	private CanvasGroup BottomRoot;

	[Header("计分详情组件")]
	[SerializeField]
	private CanvasGroup scoreGroup;

	[SerializeField]
	private CanvasGroup detailRoot;

	[FormerlySerializedAs("bgButton")]
	[SerializeField]
	private Button skipButton;

	[FormerlySerializedAs("scoreContent")]
	[SerializeField]
	private Transform scoreDetailContent;

	[SerializeField]
	private ScoreWidget scoreTemplate;

	[FormerlySerializedAs("totalScore")]
	[SerializeField]
	private TextMeshProUGUI totalScoreText;

	[SerializeField]
	private TextMeshProUGUI deltaScoreText;

	[Header("经验面板组件")]
	[SerializeField]
	private CanvasGroup expRoot;

	[SerializeField]
	private Image expSlider;

	[SerializeField]
	private ParticleSystem expParticle;

	[SerializeField]
	private TextMeshProUGUI expText;

	[SerializeField]
	private CardPackWidget cardPackTemplate;

	[SerializeField]
	private Transform cardPackRoot;

	[SerializeField]
	private Vector2 cardPackStartPos;

	[SerializeField]
	private Vector2 cardPackSpacing;

	[Header("升级面板组件")]
	[SerializeField]
	private Transform levelUpRoot;

	[SerializeField]
	private Button levelUpBgButton;

	[SerializeField]
	private List<CardWidget> levelUpCards;

	[SerializeField]
	private List<ParticleSystem> levelUpParticles;

	[SerializeField]
	private MuseumExhibitWidget levelUpExhibit;

	[SerializeField]
	private List<Image> levelUpCardMasks;

	[SerializeField]
	private Image levelUpExhibitMask;

	[SerializeField]
	private Image exhibitImage;

	[SerializeField]
	private GameObject sideTip;

	[SerializeField]
	private string fakeCardId;

	[Header("切换面板组件")]
	[SerializeField]
	private Transform tabToggleRoot;

	[SerializeField]
	private Button tabDetail;

	[SerializeField]
	private Button tabFold;

	[Header("杂项")]
	[SerializeField]
	private AssociationList<string, Sprite> characterPortraits;

	[SerializeField]
	private AssociationList<string, Sprite> characterDefeatPortraits;

	[SerializeField]
	private Material grayMaterial;

	[SerializeField]
	private Transform grayGroup;

	private const float Delay = 1f;

	private string _winString;

	private string _loseString;

	private string _normalString;

	private string _trueEndFailString;

	private string _trueEndString;

	private string _badString;

	private string _returnString;

	private List<CardPackWidget> _cardPackWidgets = new List<CardPackWidget>();

	private List<ScoreWidget> _scoreWidgets = new List<ScoreWidget>();

	private Dictionary<string, StringTableEntry> _stringTable;

	private Sequence _curRunner;

	private int _deltaExp;

	private int _curExp;

	private int _curMaxExp;

	private int _curLevel;

	private float _expMultiplier;

	public override PanelLayer Layer => PanelLayer.Bottom;

	public bool ResultVisible
	{
		get
		{
			return _resultVisible;
		}
		set
		{
			_resultVisible = value;
			resultTitle.gameObject.SetActive(value);
		}
	}

	public bool DesVisible
	{
		get
		{
			return _desVisible;
		}
		set
		{
			_desVisible = value;
			resultDescription.gameObject.SetActive(value);
		}
	}

	public bool ReturnVisible
	{
		get
		{
			return _returnVisible;
		}
		set
		{
			_returnVisible = value;
			returnButton.gameObject.SetActive(value);
			tabToggleRoot.gameObject.SetActive(value);
			if (value)
			{
				EventSystem.current.SetSelectedGameObject(returnButton.gameObject);
			}
		}
	}

	public override async UniTask CustomLocalizationAsync()
	{
		_winString = "GameResult.Win".Localize();
		_loseString = "GameResult.Lose".Localize();
		_normalString = "GameResult.NormalEnd".Localize();
		_trueEndFailString = "GameResult.TrueEndFail".Localize();
		_trueEndString = "GameResult.TrueEnd".Localize();
		_badString = "GameResult.BadEnd".Localize();
		_stringTable = await Localization.LoadFileAsync<StringTableEntry>("BluePoint");
	}

	public void Awake()
	{
		ResultVisible = false;
		DesVisible = false;
		ReturnVisible = false;
		returnButton.onClick.AddListener(Hide);
		skipButton.onClick.AddListener(() =>
		{
			_curRunner?.Complete(withCallbacks: true);
		});
		levelUpBgButton.onClick.AddListener(() =>
		{
			levelUpRoot.gameObject.SetActive(value: false);
			BottomRoot.interactable = true;
			EventSystem.current.SetSelectedGameObject(returnButton.gameObject);
		});
		tabDetail.onClick.AddListener(() =>
		{
			if (!levelUpRoot.gameObject.activeInHierarchy)
			{
				DOTween.Sequence().AppendCallback(() =>
				{
					EventSystem.current.SetSelectedGameObject(null);
					detailRoot.transform.localScale = Vector3.one;
					detailRoot.gameObject.SetActive(value: true);
					tabDetail.interactable = false;
					tabFold.interactable = false;
					tabFold.GetComponent<CanvasGroup>().alpha = 0f;
					tabFold.gameObject.SetActive(value: true);
				}).Join(tabToggleRoot.GetComponent<RectTransform>().DOAnchorPosY(-800f, 0.6f))
					.Join(expRoot.DOFade(0f, 0.4f))
					.Join(expRoot.transform.DOScaleY(0f, 0.6f))
					.Join(detailRoot.DOFade(1f, 0.4f))
					.Join(tabDetail.GetComponent<CanvasGroup>().DOFade(0f, 0.4f))
					.Join(tabFold.GetComponent<CanvasGroup>().DOFade(1f, 0.4f))
					.OnComplete(() =>
					{
						tabDetail.gameObject.SetActive(value: false);
						tabFold.interactable = true;
						expRoot.gameObject.SetActive(value: false);
					})
					.SetLink(gameObject)
					.SetUpdate(isIndependentUpdate: true);
			}
		});
		tabFold.onClick.AddListener(() =>
		{
			if (!levelUpRoot.gameObject.activeInHierarchy)
			{
				DOTween.Sequence().AppendCallback(() =>
				{
					EventSystem.current.SetSelectedGameObject(null);
					expRoot.transform.localScale = Vector3.one;
					expRoot.gameObject.SetActive(value: true);
					tabDetail.interactable = false;
					tabFold.interactable = false;
					tabDetail.GetComponent<CanvasGroup>().alpha = 0f;
					tabDetail.gameObject.SetActive(value: true);
				}).Join(tabToggleRoot.GetComponent<RectTransform>().DOAnchorPosY(0f, 0.6f))
					.Join(expRoot.DOFade(1f, 0.4f))
					.Join(detailRoot.transform.DOScaleY(0f, 0.6f))
					.Join(detailRoot.DOFade(0f, 0.4f))
					.Join(tabDetail.GetComponent<CanvasGroup>().DOFade(1f, 0.4f))
					.Join(tabFold.GetComponent<CanvasGroup>().DOFade(0f, 0.4f))
					.OnComplete(() =>
					{
						tabFold.gameObject.SetActive(value: false);
						tabDetail.interactable = true;
						detailRoot.gameObject.SetActive(value: false);
					})
					.SetLink(gameObject)
					.SetUpdate(isIndependentUpdate: true);
			}
		});
		levelUpRoot.gameObject.SetActive(value: false);
		foreach (CardWidget levelUpCard in levelUpCards)
		{
			levelUpCard.GetComponent<ShowingCard>().SetScale(1.2f, 1.4f);
		}
	}

	private void RefreshExp()
	{
		_curMaxExp = ExpHelper.GetExpForLevel(_curLevel);
		expText.text = $"{_curExp}/{_curMaxExp}";
		expSlider.fillAmount = (float)_curExp / (float)_curMaxExp;
	}

	protected override void OnShowing(GameResultData payload)
	{
		scoreGroup.gameObject.SetActive(value: false);
		expRoot.gameObject.SetActive(value: false);
		deltaScoreText.gameObject.SetActive(value: false);
		tabToggleRoot.gameObject.SetActive(value: false);
		tabFold.gameObject.SetActive(value: false);
		switch (payload.Type)
		{
		case GameResultType.Failure:
			Lose();
			break;
		case GameResultType.NormalEnd:
			Win(GameResultType.NormalEnd);
			break;
		case GameResultType.TrueEnd:
			Win(GameResultType.TrueEnd);
			break;
		case GameResultType.TrueEndFail:
			Win(GameResultType.TrueEndFail);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		if (payload.Type == GameResultType.Failure)
		{
			portrait.sprite = characterDefeatPortraits[payload.PlayerId];
			shadow.sprite = characterDefeatPortraits[payload.PlayerId];
		}
		else
		{
			portrait.sprite = characterPortraits[payload.PlayerId];
			shadow.sprite = characterPortraits[payload.PlayerId];
		}
		scoreDetailContent.DestroyChildren();
		_scoreWidgets.Clear();
		foreach (ScoreData scoreData in payload.ScoreDatas)
		{
			if (!_stringTable.TryGetValue(scoreData.Id, out var value))
			{
				value = new StringTableEntry
				{
					Name = "<" + scoreData.Id + ".Name>",
					Description = "<" + scoreData.Id + ".Description>"
				};
			}
			object[] nameArguments = scoreData.NameArguments;
			string title = ((nameArguments != null) ? string.Format(value.Name, nameArguments) : value.Name);
			object[] descriptionArguments = scoreData.DescriptionArguments;
			string description = ((descriptionArguments != null) ? string.Format(value.Description, descriptionArguments) : value.Description);
			ScoreWidget scoreWidget = UnityEngine.Object.Instantiate(scoreTemplate, scoreDetailContent);
			scoreWidget.SetContent(title, scoreData.Num, scoreData.TotalBluePoint);
			SimpleTooltipSource.CreateDirect(scoreWidget.gameObject, title, description);
			_scoreWidgets.Add(scoreWidget);
		}
		if (payload.DebugExp > 0)
		{
			ScoreWidget scoreWidget2 = UnityEngine.Object.Instantiate(scoreTemplate, scoreDetailContent);
			scoreWidget2.SetContent("Debug", 0, payload.DebugExp);
			_scoreWidgets.Add(scoreWidget2);
		}
		if (payload.DifficultyMultipler != 0f)
		{
			_deltaExp = (int)((float)payload.BluePoint / payload.DifficultyMultipler);
		}
		else
		{
			_deltaExp = 0;
		}
		totalScoreText.text = "0";
		deltaScoreText.text = $"+{_deltaExp}";
		_expMultiplier = payload.DifficultyMultipler;
		_curLevel = ExpHelper.GetLevelForTotalExp(payload.PreviousTotalExp);
		if (_curLevel > 0)
		{
			_curExp = payload.PreviousTotalExp - ExpHelper.GetMaxExpForLevel(_curLevel - 1);
		}
		else
		{
			_curExp = payload.PreviousTotalExp;
		}
		RefreshExp();
		for (int i = 0; i < ExpHelper.MaxLevel; i++)
		{
			CardPackWidget pack = UnityEngine.Object.Instantiate(cardPackTemplate, cardPackRoot);
			RectTransform component = pack.GetComponent<RectTransform>();
			int num = i / 2;
			int num2 = i % 2;
			float num3 = cardPackStartPos.x + (float)num * cardPackSpacing.x;
			float y = cardPackStartPos.y - (float)num2 * cardPackSpacing.y;
			if (num2 == 1)
			{
				num3 += 190f;
			}
			component.anchoredPosition = new Vector2(num3, y);
			_cardPackWidgets.Add(pack);
			if (i < _curLevel)
			{
				pack.Unlock();
			}
			int ci = i + 1;
			pack.Button.onClick.AddListener(() =>
			{
				if (!pack.IsLock)
				{
					ShowLevelUpPanel(ci, instant: true);
				}
			});
		}
		foreach (CardPackWidget item in _cardPackWidgets.Where((CardPackWidget cardPackWidget, int num4) => num4 % 2 == 1).ToList())
		{
			item.transform.SetAsLastSibling();
		}
		foreach (ParticleSystem levelUpParticle in levelUpParticles)
		{
			levelUpParticle.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
		}
	}

	protected override void OnShown()
	{
		StartCoroutine(Runner());
	}

	protected override void OnHiding()
	{
		if (GameMaster.Status == GameMaster.GameMasterStatus.MainMenu)
		{
			AudioManager.EnterLayer0();
		}
	}

	private void Win(GameResultType resultType)
	{
		AudioManager.Victory(resultType == GameResultType.TrueEnd);
		resultTitle.text = _winString;
		TextMeshProUGUI textMeshProUGUI = resultDescription;
		textMeshProUGUI.text = resultType switch
		{
			GameResultType.NormalEnd => _normalString, 
			GameResultType.TrueEndFail => _trueEndFailString, 
			GameResultType.TrueEnd => _trueEndString, 
			_ => throw new ArgumentOutOfRangeException("resultType", resultType, null), 
		};
	}

	private void Lose()
	{
		AudioManager.Fail(GameMaster.Status == GameMaster.GameMasterStatus.MainMenu);
		resultTitle.text = _loseString;
		resultDescription.text = _badString;
		Image[] componentsInChildren = grayGroup.GetComponentsInChildren<Image>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].material = grayMaterial;
		}
		RawImage[] componentsInChildren2 = grayGroup.GetComponentsInChildren<RawImage>();
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			componentsInChildren2[i].material = grayMaterial;
		}
	}

	private IEnumerator Runner()
	{
		Sequence sequence = DOTween.Sequence();
		sequence.AppendCallback(() =>
		{
			ResultVisible = true;
			skipButton.gameObject.SetActive(value: true);
			EventSystem.current.SetSelectedGameObject(skipButton.gameObject);
		});
		sequence.Append(resultTitle.DOFade(1f, 0.5f).From(0f));
		sequence.AppendInterval(0.5f);
		sequence.AppendCallback(() =>
		{
			DesVisible = true;
		});
		sequence.Append(resultDescription.DOFade(1f, 0.5f).From(0f));
		sequence.AppendInterval(1f);
		sequence.Append(resultDescription.DOFade(0f, 0.5f).From(1f));
		sequence.AppendCallback(() =>
		{
			skipButton.gameObject.SetActive(value: false);
		});
		sequence.SetUpdate(isIndependentUpdate: true);
		_curRunner = sequence;
		yield return sequence.WaitForCompletion();
		Sequence sequence2 = DOTween.Sequence();
		sequence2.AppendCallback(() =>
		{
			scoreGroup.gameObject.SetActive(value: true);
			skipButton.gameObject.SetActive(value: true);
		});
		sequence2.Append(scoreGroup.DOFade(1f, 0.5f).From(0f));
		foreach (ScoreWidget scoreWidget in _scoreWidgets)
		{
			sequence2.Append(scoreWidget.transform.DOScaleX(1f, 0.4f).From(2f));
			sequence2.Join(scoreWidget.GetComponent<CanvasGroup>().DOFade(1f, 0.2f).From(0f));
			sequence2.Join(detailRoot.GetComponent<ScrollRect>().DONormalizedPos(Vector2.zero, 0.2f));
		}
		sequence2.AppendCallback(() =>
		{
			deltaScoreText.gameObject.SetActive(value: true);
		});
		sequence2.Append(deltaScoreText.DOFade(1f, 0.5f).From(0f));
		int lerp1 = _deltaExp;
		sequence2.Append(DOTween.To(() => lerp1, (int value) =>
		{
			lerp1 = value;
			deltaScoreText.text = $"+{lerp1}";
		}, 0, 1f));
		int lerp2 = 0;
		sequence2.Join(DOTween.To(() => lerp2, (int value) =>
		{
			lerp2 = value;
			totalScoreText.text = lerp2.ToString();
		}, _deltaExp, 1f));
		sequence2.Append(deltaScoreText.DOFade(0f, 0.5f).From(1f));
		int lerp4 = _deltaExp;
		sequence2.AppendCallback(() =>
		{
			deltaScoreText.text = $"X{_expMultiplier:0.00} " + "GameResult.DifficultyFactor".Localize();
		});
		sequence2.Append(deltaScoreText.DOFade(1f, 0.5f).From(0f));
		_deltaExp = (int)((float)_deltaExp * _expMultiplier);
		sequence2.Append(DOTween.To(() => lerp4, (int value) =>
		{
			lerp4 = value;
			totalScoreText.text = lerp4.ToString();
		}, _deltaExp, 1f));
		sequence2.AppendInterval(1f);
		sequence2.Append(detailRoot.DOFade(0f, 0.5f).From(1f));
		sequence2.AppendCallback(() =>
		{
			expRoot.gameObject.SetActive(value: true);
			detailRoot.gameObject.SetActive(value: false);
		});
		sequence2.Append(expRoot.DOFade(1f, 0.5f).From(0f));
		sequence2.AppendCallback(() =>
		{
			skipButton.gameObject.SetActive(value: false);
		});
		sequence2.SetUpdate(isIndependentUpdate: true);
		_curRunner = sequence2;
		yield return sequence2.WaitForCompletion();
		while (_deltaExp != 0)
		{
			if (_curLevel >= ExpHelper.MaxLevel)
			{
				expText.text = "MAX/MAX";
				expSlider.fillAmount = 1f;
				break;
			}
			bool isLevelUp = false;
			Sequence sequence3 = DOTween.Sequence();
			sequence3.AppendCallback(() =>
			{
				skipButton.gameObject.SetActive(value: true);
			});
			if (_curExp + _deltaExp >= _curMaxExp)
			{
				_deltaExp -= _curMaxExp - _curExp;
				sequence3.Append(expSlider.DOFillAmount(1f, 1f));
				int lerp5 = _curExp;
				sequence3.Join(DOTween.To(() => lerp5, (int value) =>
				{
					lerp5 = value;
					expText.text = $"{lerp5}/{_curMaxExp}";
				}, _curMaxExp, 1f));
				sequence3.AppendCallback(() =>
				{
					expParticle.Play();
					_cardPackWidgets[_curLevel].Unlock(instant: false);
				});
				sequence3.AppendInterval(1f);
				sequence3.AppendCallback(() =>
				{
					isLevelUp = true;
					ShowLevelUpPanel(_curLevel + 1);
				});
			}
			else
			{
				sequence3.Append(expSlider.DOFillAmount((float)(_curExp + _deltaExp) / (float)_curMaxExp, 1f));
				int lerp6 = _curExp;
				sequence3.Join(DOTween.To(() => lerp6, (int value) =>
				{
					lerp6 = value;
					_curExp = value;
					expText.text = $"{lerp6}/{_curMaxExp}";
				}, _curExp + _deltaExp, 1f));
				_deltaExp = 0;
			}
			sequence3.AppendCallback(() =>
			{
				skipButton.gameObject.SetActive(value: false);
			});
			sequence3.SetUpdate(isIndependentUpdate: true);
			_curRunner = sequence3;
			yield return sequence3.WaitForCompletion();
			if (isLevelUp)
			{
				yield return new WaitUntil(() => !levelUpRoot.gameObject.activeSelf);
				_curLevel++;
				_curExp = 0;
				RefreshExp();
			}
			if (_deltaExp <= 0)
			{
				break;
			}
		}
		ReturnVisible = true;
		returnButton.GetComponent<CanvasGroup>().DOFade(1f, 0.5f).From(0f);
		tabToggleRoot.GetComponent<CanvasGroup>().DOFade(1f, 0.5f).From(0f);
	}

	private void ShowLevelUpPanel(int level, bool instant = false)
	{
		List<Card> list = new List<Card>();
		ExpConfig expConfig = ExpConfig.AllConfig().First((ExpConfig config) => config.Level == level);
		foreach (string unlockCard in expConfig.UnlockCards)
		{
			Card item = Library.CreateCard(unlockCard);
			list.Add(item);
		}
		Exhibit exhibit = null;
		if (expConfig.UnlockExhibits.Count > 0)
		{
			exhibit = Library.CreateExhibit(expConfig.UnlockExhibits[0]);
		}
		for (int num = 0; num < 3; num++)
		{
			if (list.Count > num)
			{
				levelUpCards[num].Card = list[num];
				GameMaster.RevealCard(list[num].Id);
			}
			else
			{
				levelUpCards[num].Card = Library.CreateCard(fakeCardId);
			}
		}
		foreach (Image levelUpCardMask in levelUpCardMasks)
		{
			levelUpCardMask.gameObject.SetActive(value: false);
		}
		levelUpExhibit.gameObject.SetActive(exhibit != null);
		levelUpExhibitMask.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 360f);
		if (instant)
		{
			levelUpExhibit.Exhibit = exhibit;
			levelUpExhibitMask.gameObject.SetActive(value: false);
			exhibitImage.color = Color.white;
			sideTip.SetActive(value: true);
			levelUpExhibit.OpenTooltip();
		}
		else
		{
			levelUpBgButton.interactable = false;
			sideTip.SetActive(value: false);
			levelUpExhibit.IsLock = true;
			levelUpExhibit.Exhibit = exhibit;
			for (int num2 = 0; num2 < 3; num2++)
			{
				levelUpCards[num2].gameObject.SetActive(value: false);
				levelUpCardMasks[num2].gameObject.SetActive(value: true);
			}
			Sequence sequence = DOTween.Sequence();
			sequence.Join(levelUpRoot.GetComponent<CanvasGroup>().DOFade(1f, 0.2f).From(0f));
			sequence.AppendCallback(() =>
			{
				for (int i = 0; i < 3; i++)
				{
					levelUpCards[i].gameObject.SetActive(value: true);
				}
			});
			sequence.Append(levelUpExhibitMask.DOFade(0f, 0.8f).From(1f));
			sequence.Join(levelUpExhibitMask.GetComponent<RectTransform>().DOAnchorPosY(200f, 0.8f).SetRelative());
			sequence.Join(exhibitImage.DOColor(Color.white, 0.2f).From(Color.black));
			foreach (var item4 in levelUpCardMasks.WithIndices())
			{
				int item2 = item4.index;
				Image item3 = item4.elem;
				int index = item2;
				sequence.Join(item3.DOFade(0f, 0.2f).From(1f).SetDelay(0.2f * (float)index)
					.OnPlay(() =>
					{
						levelUpParticles[index].Play();
						AudioManager.PlayUi("UpgradeCardTemp");
					}));
			}
			sequence.SetLink(gameObject).OnComplete(() =>
			{
				foreach (Image levelUpCardMask2 in levelUpCardMasks)
				{
					levelUpCardMask2.gameObject.SetActive(value: false);
				}
				levelUpExhibitMask.gameObject.SetActive(value: false);
				levelUpBgButton.interactable = true;
				levelUpExhibit.OpenTooltip();
			});
			sequence.SetDelay(1f).SetUpdate(isIndependentUpdate: true);
		}
		GameMaster.RevealExhibit(exhibit?.Id);
		levelUpRoot.gameObject.SetActive(value: true);
		BottomRoot.interactable = false;
		EventSystem.current.SetSelectedGameObject(levelUpExhibit.exhibitWidget.gameObject);
		foreach (ParticleSystem levelUpParticle in levelUpParticles)
		{
			levelUpParticle.Stop(withChildren: true, ParticleSystemStopBehavior.StopEmittingAndClear);
		}
	}

	public bool OnInputCancel()
	{
		if (levelUpRoot.gameObject.activeInHierarchy)
		{
			levelUpBgButton.onClick?.Invoke();
		}
		else if (ReturnVisible)
		{
			returnButton.onClick.Invoke();
		}
		else
		{
			skipButton.onClick.Invoke();
		}
		return true;
	}
}
