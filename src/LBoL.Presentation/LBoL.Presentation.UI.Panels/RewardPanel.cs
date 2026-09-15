using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Stations;
using LBoL.EntityLib.Exhibits.Common;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class RewardPanel : UiPanel<ShowRewardContent>
{
	private enum HeaderStatus
	{
		Default,
		Card
	}

	[SerializeField]
	private GameObject rewardRoot;

	[SerializeField]
	private RewardWidget rewardTemplate;

	[SerializeField]
	private Transform rewardLayout;

	[SerializeField]
	private GameObject selectCardRoot;

	[SerializeField]
	private Transform selectCardLayout;

	[SerializeField]
	private CardWidget cardWidget;

	[SerializeField]
	private Button returnButton;

	[SerializeField]
	private Button abandonButton;

	[SerializeField]
	private TextMeshProUGUI header;

	[SerializeField]
	private TextMeshProUGUI abandon;

	[SerializeField]
	private TextMeshProUGUI abandonMoney;

	[SerializeField]
	private GameObject bg;

	[SerializeField]
	private GameObject specialBg;

	[SerializeField]
	private Button nextButton;

	private IList<string> _defaultHeaders;

	private string _cardHeader;

	private string _abandonString;

	private string _abandonMoneyString;

	private string _abandonMaxHpString;

	private readonly List<RewardWidget> _rewardWidgets = new List<RewardWidget>();

	private bool _isGainingExhibit;

	private CardWidget _bufferedCardWidget;

	private const float XStart = -2300f;

	private readonly float[] _xDistance = new float[5] { 800f, 800f, 800f, 750f, 700f };

	private const float StartDelay = 0.1f;

	private const float FlyInTime = 0.45f;

	private const float PauseTime = 0.1f;

	private const float FlipTime = 0.35f;

	private const float CreateInterval = 0.05f;

	private const float FlipInterval = 0.05f;

	private const float Scale = 1.2f;

	public override PanelLayer Layer => PanelLayer.Top;

	public Vector3 AbandonPos => abandon.transform.position;

	private bool RewardVisible
	{
		get
		{
			return rewardRoot.activeSelf;
		}
		set
		{
			rewardRoot.SetActive(value);
		}
	}

	private bool CardVisible
	{
		get
		{
			return selectCardRoot.activeSelf;
		}
		set
		{
			selectCardRoot.SetActive(value);
		}
	}

	protected override void OnEnterGameRun()
	{
		GameRun.InteractionViewer.Register<RewardInteraction>(ViewReward);
	}

	protected override void OnLeaveGameRun()
	{
		GameRun.InteractionViewer.Unregister<RewardInteraction>(ViewReward);
	}

	private IEnumerator ViewReward(RewardInteraction interaction)
	{
		ShowRewardContent showRewardContent = new ShowRewardContent
		{
			RewardType = RewardType.Other
		};
		List<StationReward> rewards = Enumerable.Select(interaction.PendingExhibits, StationReward.CreateExhibit).ToList();
		showRewardContent.Rewards = rewards;
		Show(showRewardContent);
		UiManager.GetPanel<VnPanel>().SetNextButton(active: false);
		Singleton<GamepadNavigationManager>.Instance.SetPlayBoardTempLockActive(active: true);
		nextButton.gameObject.SetActive(value: true);
		specialBg.gameObject.SetActive(value: true);
		yield return new WaitUntil(() => !gameObject.activeSelf || (_rewardWidgets.Count == 0 && !_isGainingExhibit));
		Singleton<GamepadNavigationManager>.Instance.SetPlayBoardTempLockActive(active: false);
		if (gameObject.activeSelf)
		{
			Hide();
		}
	}

	public override void OnLocaleChanged()
	{
		_defaultHeaders = "Reward.Headers".LocalizeStrings();
		_cardHeader = "Reward.CardHeader".Localize();
		_abandonString = "Reward.Abandon".Localize();
		_abandonMoneyString = "Reward.AbandonMoney".Localize();
		_abandonMaxHpString = "Reward.AbandonMaxHp".Localize();
	}

	protected override void OnShowing(ShowRewardContent showRewardContent)
	{
		specialBg.gameObject.SetActive(value: false);
		nextButton.gameObject.SetActive(value: false);
		SetHeader(HeaderStatus.Default);
		if (showRewardContent.RewardType == RewardType.Station)
		{
			Station station = showRewardContent.Station;
			List<StationReward> list = station.Rewards;
			if (list == null)
			{
				Debug.LogError("Showing empty rewards");
				list = new List<StationReward>();
			}
			foreach (StationReward item in list)
			{
				RewardWidget rewardWidget = UnityEngine.Object.Instantiate(rewardTemplate, rewardLayout);
				rewardWidget.StationReward = item;
				rewardWidget.Click += () =>
				{
					StartCoroutine(CoAcquireReward(station, rewardWidget));
				};
				_rewardWidgets.Add(rewardWidget);
			}
			if (showRewardContent.ShowNextButton)
			{
				UiManager.GetPanel<VnPanel>().SetNextButton(active: true, 0, Hide);
			}
			RefreshNextButtonText();
		}
		else
		{
			foreach (StationReward reward in showRewardContent.Rewards)
			{
				RewardWidget rewardWidget2 = UnityEngine.Object.Instantiate(rewardTemplate, rewardLayout);
				rewardWidget2.StationReward = reward;
				rewardWidget2.Click += () =>
				{
					int preferredIndex = _rewardWidgets.IndexOf(rewardWidget2);
					if (reward.Type == StationRewardType.Money)
					{
						UiManager.GetPanel<SystemBoard>().CreateMoneyGainVisual(rewardWidget2.transform.position, reward.Money, transform);
						GameRun.GainMoney(reward.Money, triggerVisual: true, new VisualSourceData
						{
							SourceType = VisualSourceType.Reward,
							Index = _rewardWidgets.IndexOf(rewardWidget2)
						});
					}
					else if (reward.Type == StationRewardType.Exhibit)
					{
						StartCoroutine(CoGainExhibit(reward.Exhibit, _rewardWidgets.IndexOf(rewardWidget2)));
					}
					_rewardWidgets.Remove(rewardWidget2);
					UnityEngine.Object.Destroy(rewardWidget2.gameObject);
					ResetAllPositions();
					SelectRewardForGamepad(preferredIndex);
				};
				_rewardWidgets.Add(rewardWidget2);
			}
		}
		for (int num = _rewardWidgets.Count - 1; num >= 0; num--)
		{
			_rewardWidgets[num].SetGamepadNavigationOrigin();
		}
		ResetAllPositions(approaching: false);
		bg.transform.DOScaleY(1f, 0.2f).From(0.7f).SetUpdate(isIndependentUpdate: true);
		CanvasGroup component = GetComponent<CanvasGroup>();
		component.interactable = true;
		component.DOFade(1f, 0.2f).From(0f).SetUpdate(isIndependentUpdate: true);
		_isGainingExhibit = false;
		RewardVisible = true;
		CardVisible = false;
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			Button button = UiManager.GetPanel<VnPanel>().nextButton;
			Navigation navigation = button.navigation;
			navigation.mode = Navigation.Mode.Automatic;
			button.navigation = navigation;
		}
	}

	private IEnumerator CoGainExhibit(Exhibit rewardExhibit, int indexOf)
	{
		_isGainingExhibit = true;
		GetComponent<CanvasGroup>().interactable = false;
		yield return GameRun.GainExhibitRunner(rewardExhibit, triggerVisual: true, new VisualSourceData
		{
			SourceType = VisualSourceType.Reward,
			Index = indexOf
		});
		GetComponent<CanvasGroup>().interactable = true;
		_isGainingExhibit = false;
	}

	protected override void OnHided()
	{
		transform.DOKill();
		rewardLayout.DestroyChildren();
		selectCardLayout.DestroyChildren();
		_rewardWidgets.Clear();
		SetUnitGamepadSelectionBlocked(blocked: false);
		if ((bool)_bufferedCardWidget)
		{
			UnityEngine.Object.Destroy(_bufferedCardWidget.gameObject);
			_bufferedCardWidget = null;
		}
	}

	private void RefreshNextButtonText()
	{
		if (_rewardWidgets.Count > 0)
		{
			UiManager.GetPanel<VnPanel>().SetNextButton(active: true, 3, null, selectForGamepad: false);
		}
		else
		{
			UiManager.GetPanel<VnPanel>().SetNextButton(active: true, GameRun.CurrentStation.IsStageEnd ? 1 : 0);
		}
	}

	private IEnumerator CoAcquireReward(Station station, RewardWidget rewardWidget)
	{
		StationReward stationReward = rewardWidget.StationReward;
		int rewardIndex = _rewardWidgets.IndexOf(rewardWidget);
		bool shouldSelectReward = false;
		switch (stationReward.Type)
		{
		case StationRewardType.Money:
			AudioManager.PlayUi("MoneyAcquire");
			UiManager.GetPanel<SystemBoard>().CreateMoneyGainVisual(rewardWidget.transform.position, stationReward.Money, UiManager.GetPanel<GameRunVisualPanel>().transform);
			_rewardWidgets.Remove(rewardWidget);
			yield return station.AcquireRewardRunner(stationReward);
			UnityEngine.Object.Destroy(rewardWidget.gameObject);
			ResetAllPositions();
			shouldSelectReward = true;
			break;
		case StationRewardType.Card:
			ShowCardSelection(station, rewardWidget);
			break;
		case StationRewardType.Exhibit:
			yield return station.AcquireRewardRunner(stationReward);
			shouldSelectReward = true;
			break;
		case StationRewardType.Tool:
			_bufferedCardWidget = rewardWidget.ToolCardWidget;
			yield return station.AcquireRewardRunner(stationReward);
			_rewardWidgets.Remove(rewardWidget);
			UnityEngine.Object.Destroy(rewardWidget.gameObject);
			ResetAllPositions();
			shouldSelectReward = true;
			break;
		case StationRewardType.RemoveCard:
		{
			List<Card> list = GameRun.BaseDeckInBossRemoveReward.ToList();
			if (list.Count > 0)
			{
				ShowCardsPanel panel = UiManager.GetPanel<ShowCardsPanel>();
				yield return panel.ShowAsync(new ShowCardsPayload
				{
					Name = "Game.Deck".LocalizeFormat(),
					Description = "Cards.RemoveTips".LocalizeFormat(),
					Cards = list,
					CanCancel = true,
					InteractionType = InteractionType.Remove
				});
				if (!panel.IsCanceled)
				{
					Card selectedCard = panel.SelectedCard;
					GameRun.RemoveDeckCard(selectedCard);
					_rewardWidgets.Remove(rewardWidget);
					UnityEngine.Object.Destroy(rewardWidget.gameObject);
					ResetAllPositions();
					shouldSelectReward = true;
				}
			}
			else
			{
				Debug.LogWarning("No card is non-basic and non-misfortune, should not generate remove card reward.");
				_rewardWidgets.Remove(rewardWidget);
				UnityEngine.Object.Destroy(rewardWidget.gameObject);
				ResetAllPositions();
				shouldSelectReward = true;
			}
			break;
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
		RefreshNextButtonText();
		if (shouldSelectReward)
		{
			SelectRewardForGamepad(rewardIndex);
		}
	}

	public Vector3 OnGainExhibitReward(Exhibit exhibit)
	{
		RewardWidget rewardWidget = _rewardWidgets.Find((RewardWidget widget) => widget.StationReward.Exhibit == exhibit);
		Vector3 position = rewardWidget.transform.position;
		_rewardWidgets.Remove(rewardWidget);
		UnityEngine.Object.Destroy(rewardWidget.gameObject);
		ResetAllPositions();
		return position;
	}

	private void ShowCardSelection(Station station, RewardWidget rewardWidget)
	{
		SetUnitGamepadSelectionBlocked(blocked: true);
		selectCardRoot.GetComponent<CanvasGroup>().DOFade(1f, 0.2f).From(0f)
			.SetEase(Ease.OutCubic)
			.SetUpdate(isIndependentUpdate: true);
		abandonButton.interactable = true;
		List<Card> list = rewardWidget.StationReward.Cards;
		int total = list.Count;
		if (total > 5)
		{
			total = 5;
			list = list.Take(total).ToList();
			Debug.LogError("Too many cards in reward.");
		}
		List<CardWidget> widgets = new List<CardWidget>();
		foreach (Card item in list)
		{
			CardWidget cardWidget = UnityEngine.Object.Instantiate(this.cardWidget, selectCardLayout);
			cardWidget.Card = item;
			cardWidget.name = "Card:" + item.Name;
			Transform transform = cardWidget.transform;
			transform.localPosition = new Vector3(-2300f, 0f, 0f);
			transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
			transform.localScale = new Vector3(1.2f, 1.2f, 1f);
			widgets.Add(cardWidget);
		}
		bool slidePlayed = false;
		Sequence sequence = DOTween.Sequence();
		foreach (var item2 in widgets.WithIndices())
		{
			int i = item2.index;
			Transform target = item2.elem.transform;
			Sequence t = DOTween.Sequence().AppendInterval(0.1f + (float)i * 0.05f).AppendCallback(() =>
			{
				if (!slidePlayed)
				{
					AudioManager.PlayUi("CardSlide");
					slidePlayed = true;
				}
			})
				.Append(target.DOLocalMoveX(_xDistance[total - 1] * ((float)i - (float)(total - 1) / 2f), 0.45f).SetEase(Ease.OutCubic))
				.AppendInterval(0.1f + (float)i * 0.05f)
				.AppendCallback(() =>
				{
					AudioManager.PlayUi("CardFlip_" + (5 - total + i + 1));
				})
				.Append(target.DOLocalRotate(Vector3.zero, 0.35f).SetEase(Ease.OutQuad))
				.SetUpdate(isIndependentUpdate: true);
			sequence.Join(t);
		}
		sequence.SetTarget(selectCardRoot).SetLink(selectCardRoot).SetAutoKill(autoKillOnCompletion: true)
			.SetUpdate(isIndependentUpdate: true)
			.OnComplete(() =>
			{
				UniTask.Create(async () =>
				{
					if (GameMaster.ShowBriefHint && GameMaster.ShouldShowHint("XCost"))
					{
						CardWidget cardWidget2 = widgets.FirstOrDefault((CardWidget w) => w.Card.IsXCost);
						if ((object)cardWidget2 != null)
						{
							await UiManager.GetPanel<HintPanel>().ShowAsync(new HintPayload
							{
								HintKey = "XCost",
								Target = cardWidget2.RectTransform,
								CopyedGameObject = CloneCardWidget(cardWidget2).RectTransform
							});
						}
					}
					if (GameMaster.ShowDetailedHint && GameMaster.ShouldShowHint("AbilityCard"))
					{
						CardWidget cardWidget3 = widgets.FirstOrDefault((CardWidget w) => w.Card.CardType == CardType.Ability);
						if ((object)cardWidget3 != null)
						{
							await UiManager.GetPanel<HintPanel>().ShowAsync(new HintPayload
							{
								HintKey = "AbilityCard",
								Target = cardWidget3.RectTransform,
								CopyedGameObject = CloneCardWidget(cardWidget3).RectTransform
							});
						}
					}
					if (GameMaster.ShowDetailedHint && GameMaster.ShouldShowHint("FriendCard"))
					{
						CardWidget cardWidget4 = widgets.FirstOrDefault((CardWidget w) => w.Card.CardType == CardType.Friend);
						if ((object)cardWidget4 != null)
						{
							await UiManager.GetPanel<HintPanel>().ShowAsync(new HintPayload
							{
								HintKey = "FriendCard",
								Target = cardWidget4.RectTransform,
								CopyedGameObject = CloneCardWidget(cardWidget4).RectTransform
							});
						}
					}
					if (GameMaster.ShowBriefHint && GameMaster.ShouldShowHint("ToolCard"))
					{
						CardWidget cardWidget5 = widgets.FirstOrDefault((CardWidget w) => w.Card.CardType == CardType.Tool);
						if ((object)cardWidget5 != null)
						{
							await UiManager.GetPanel<HintPanel>().ShowAsync(new HintPayload
							{
								HintKey = "ToolCard",
								Target = cardWidget5.RectTransform,
								CopyedGameObject = CloneCardWidget(cardWidget5).RectTransform
							});
						}
					}
					bool flag = true;
					foreach (CardWidget widget in widgets)
					{
						ShowingCard cardInShowPile = widget.gameObject.AddComponent<ShowingCard>();
						cardInShowPile.SetScale(1.2f);
						Button button = widget.gameObject.AddComponent<Button>();
						button.navigation = new Navigation
						{
							mode = Navigation.Mode.None
						};
						GamepadCardController gamepadController = button.GetComponent<GamepadCardController>();
						if (flag)
						{
							gamepadController.SetNavigationOrigin(value: true);
							flag = false;
						}
						gamepadController.AddGamepadButton(GamepadButtonKey.X, cardInShowPile.OnGamepadClickCardDetail);
						gamepadController.CardCursor.OnSelectChanged.AddListener(cardInShowPile.OnGamepadSelectedChanged);
						button.onClick.AddListener(() =>
						{
							int preferredIndex = _rewardWidgets.IndexOf(rewardWidget);
							gamepadController.EnableNavigation = false;
							EventSystem.current.SetSelectedGameObject(null);
							button.enabled = false;
							CardSelectReturn();
							_rewardWidgets.Remove(rewardWidget);
							rewardWidget.ApproachingPosition = null;
							ResetAllPositions();
							_bufferedCardWidget = widget;
							UnityEngine.Object.Destroy(cardInShowPile);
							station.AcquireCardReward(rewardWidget.StationReward, widget.Card);
							abandonButton.interactable = false;
							foreach (CardWidget item3 in widgets)
							{
								Button component = item3.GetComponent<Button>();
								if (component != null)
								{
									component.enabled = false;
								}
							}
							if (_bufferedCardWidget != null)
							{
								Debug.LogError("[RewardPanel] AcquireCardReward didn't consume buffered card widget");
								UnityEngine.Object.Destroy(_bufferedCardWidget.gameObject);
								_bufferedCardWidget = null;
							}
							UnityEngine.Object.Destroy(rewardWidget.gameObject);
							RefreshNextButtonText();
							SelectRewardForGamepad(preferredIndex);
						});
					}
					if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
					{
						GamepadNavigationManager.RefreshSelection();
					}
				});
			});
		abandonButton.onClick.RemoveAllListeners();
		abandonButton.onClick.AddListener(() =>
		{
			CardSelectAbandon(rewardWidget, widgets);
		});
		abandonMoney.text = string.Format(_abandonMoneyString, GameRun.RewardCardAbandonMoney);
		if (GameRun != null && GameRun.Player.HasExhibit<XiaorenWan>())
		{
			XiaorenWan exhibit = GameRun.Player.GetExhibit<XiaorenWan>();
			abandonMoney.text += "\n";
			abandonMoney.text += string.Format(_abandonMaxHpString, exhibit.Value1);
		}
		abandon.text = _abandonString;
		returnButton.onClick.RemoveAllListeners();
		returnButton.onClick.AddListener(CardSelectReturn);
		SetHeader(HeaderStatus.Card);
		RewardVisible = false;
		CardVisible = true;
	}

	private void SetHeader(HeaderStatus status)
	{
		TextMeshProUGUI textMeshProUGUI = header;
		textMeshProUGUI.text = status switch
		{
			HeaderStatus.Default => _defaultHeaders[UnityEngine.Random.Range(0, _defaultHeaders.Count)], 
			HeaderStatus.Card => _cardHeader, 
			_ => throw new ArgumentOutOfRangeException("status", status, null), 
		};
	}

	private void CardSelectAbandon(RewardWidget rewardWidget, List<CardWidget> cardWidgets)
	{
		int preferredIndex = _rewardWidgets.IndexOf(rewardWidget);
		_rewardWidgets.Remove(rewardWidget);
		abandonButton.interactable = false;
		foreach (CardWidget cardWidget in cardWidgets)
		{
			Button component = cardWidget.GetComponent<Button>();
			if (component != null)
			{
				component.enabled = false;
			}
		}
		Singleton<GameMaster>.Instance.CurrentGameRun.AbandonReward(rewardWidget.StationReward);
		UnityEngine.Object.Destroy(rewardWidget.gameObject);
		CardSelectReturn();
		ResetAllPositions();
		SelectRewardForGamepad(preferredIndex);
	}

	private void CardSelectReturn()
	{
		RewardVisible = true;
		SetUnitGamepadSelectionBlocked(blocked: false);
		DOTween.Kill(selectCardRoot);
		TweenerCore<float, float, FloatOptions> tweenerCore = selectCardRoot.GetComponent<CanvasGroup>().DOFade(0f, 0.2f).SetUpdate(isIndependentUpdate: true)
			.SetAutoKill(autoKillOnCompletion: true)
			.From(1f);
		tweenerCore.onComplete = (TweenCallback)Delegate.Combine(tweenerCore.onComplete, (TweenCallback)(() =>
		{
			selectCardLayout.DestroyChildren();
			SetHeader(HeaderStatus.Default);
			CardVisible = false;
		}));
		RefreshNextButtonText();
		ResetAllPositions();
	}

	private void ResetAllPositions(bool approaching = true)
	{
		if (_rewardWidgets.Count <= 0)
		{
			return;
		}
		float num = (float)(-(_rewardWidgets.Count - 1)) * 750f / 2f;
		foreach (var (num2, rewardWidget) in _rewardWidgets.WithIndices())
		{
			if (approaching)
			{
				rewardWidget.ApproachingPosition = new Vector3(num + (float)num2 * 750f, 0f);
			}
			else
			{
				rewardWidget.transform.localPosition = new Vector3(num + (float)num2 * 750f, 0f);
			}
		}
	}

	private static void SetUnitGamepadSelectionBlocked(bool blocked)
	{
		PlayBoard panel = UiManager.GetPanel<PlayBoard>();
		if (panel != null)
		{
			panel.SetUnitGamepadSelectionBlocked(blocked);
		}
	}

	private void LateUpdate()
	{
		if (!IsVisible || _isGainingExhibit)
		{
			return;
		}
		CanvasGroup component = GetComponent<CanvasGroup>();
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice != InputDeviceType.Gamepad)
		{
			component.interactable = true;
			return;
		}
		bool flag = !UiManager.HasPanel<ShowCardsPanel>() || !UiManager.GetPanel<ShowCardsPanel>().IsVisible;
		if (component.interactable == flag)
		{
			return;
		}
		component.interactable = flag;
		if (!flag)
		{
			GameObject gameObject = EventSystem.current?.currentSelectedGameObject;
			if (gameObject != null && gameObject.transform.IsChildOf(transform))
			{
				EventSystem.current.SetSelectedGameObject(null);
			}
		}
	}

	private void SelectRewardForGamepad(int preferredIndex)
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad && _rewardWidgets.Count != 0)
		{
			int index = Mathf.Clamp(preferredIndex, 0, _rewardWidgets.Count - 1);
			GameObject gamepadTarget = _rewardWidgets[index].GamepadTarget;
			GamepadNavigationManager.SetOverrideOrigin(gamepadTarget, GetPanelName());
			GamepadNavigationManager.AsnycSelectGameObject(gamepadTarget, forceAsnyc: true);
		}
	}

	public CardWidget ExtractBufferedCard()
	{
		if (!_bufferedCardWidget)
		{
			Debug.LogWarning("[RewardPanel] Cannot extract buffered card: no buffered card");
			return null;
		}
		CardWidget bufferedCardWidget = _bufferedCardWidget;
		_bufferedCardWidget = null;
		bufferedCardWidget.HideTooltip();
		return bufferedCardWidget;
	}

	public CardWidget CloneCardWidget(CardWidget c)
	{
		CardWidget cardWidget = UnityEngine.Object.Instantiate(c, transform);
		cardWidget.Card = c.Card;
		return cardWidget;
	}
}
