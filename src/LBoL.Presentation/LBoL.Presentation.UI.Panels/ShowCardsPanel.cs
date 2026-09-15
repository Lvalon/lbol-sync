using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Exhibits;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.Dialogs;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace LBoL.Presentation.UI.Panels;

public class ShowCardsPanel : UiPanel<ShowCardsPayload>, IInputActionHandler
{
	private enum OrderStatus
	{
		Actual,
		Index,
		Type,
		Rarity
	}

	private enum CardFilter
	{
		AllCards,
		DreamCardsOnly,
		FollowCardsOnly
	}

	[SerializeField]
	private Button returnButton;

	[SerializeField]
	private DeckHolder deckHolder;

	[SerializeField]
	private Button topHideButton;

	[SerializeField]
	private Image portrait;

	[SerializeField]
	private CommonToggleWidget actualOrderToggle;

	[SerializeField]
	private CommonToggleWidget indexOrderToggle;

	[SerializeField]
	private CommonToggleWidget typeOrderToggle;

	[SerializeField]
	private CommonToggleWidget rarityOrderToggle;

	[SerializeField]
	private CommonToggleWidget followCardOnlyToggle;

	[SerializeField]
	private CommonToggleWidget dreamCardOnlyToggle;

	[SerializeField]
	private AssociationList<string, Sprite> characterPortraits;

	[SerializeField]
	private GameObject minimizedButton;

	private int _currentCharacterIndex;

	private bool _canCancel;

	private InteractionType _showType;

	private CanvasGroup _canvasGroup;

	private bool _showingCardOrder;

	private CardFilter _cardFilterStatus;

	public override PanelLayer Layer => PanelLayer.Top;

	public bool IsCanceled { get; private set; }

	public Card SelectedCard { get; private set; }

	public Card TransformCard { get; private set; }

	private ShowCardsPayload Payload { get; set; }

	private bool ShowingCardOrder
	{
		get
		{
			return _showingCardOrder;
		}
		set
		{
			if (_showingCardOrder != value)
			{
				_showingCardOrder = value;
				RefreshCardOrder();
			}
		}
	}

	public void Awake()
	{
		returnButton.onClick.AddListener(CancelHide);
		topHideButton.onClick.AddListener(CancelHide);
		deckHolder.Clear();
		_canvasGroup = GetComponent<CanvasGroup>();
		actualOrderToggle.toggle.onValueChanged.AddListener((bool on) =>
		{
			CardOrderToggle(on, OrderStatus.Actual);
		});
		indexOrderToggle.toggle.onValueChanged.AddListener((bool on) =>
		{
			CardOrderToggle(on, OrderStatus.Index);
		});
		typeOrderToggle.toggle.onValueChanged.AddListener((bool on) =>
		{
			CardOrderToggle(on, OrderStatus.Type);
		});
		rarityOrderToggle.toggle.onValueChanged.AddListener((bool on) =>
		{
			CardOrderToggle(on, OrderStatus.Rarity);
		});
		dreamCardOnlyToggle.toggle.onValueChanged.AddListener((bool on) =>
		{
			CardFilterToggle(on, CardFilter.DreamCardsOnly);
		});
		followCardOnlyToggle.toggle.onValueChanged.AddListener((bool on) =>
		{
			CardFilterToggle(on, CardFilter.FollowCardsOnly);
		});
		SimpleTooltipSource.CreateWithGeneralKey(actualOrderToggle.gameObject, "Game.ActualOrder", "Game.ActualOrderExplain");
		SimpleTooltipSource.CreateWithGeneralKey(indexOrderToggle.gameObject, "Game.IndexOrder", "Game.IndexOrderExplain");
		SimpleTooltipSource.CreateWithGeneralKey(typeOrderToggle.gameObject, "Game.TypeOrder", "Game.TypeOrderExplain");
		SimpleTooltipSource.CreateWithGeneralKey(rarityOrderToggle.gameObject, "Game.RarityOrder", "Game.RarityOrderExplain");
	}

	public override void OnLocaleChanged()
	{
		deckHolder.OnLocaleChanged();
	}

	protected override void OnShowing(ShowCardsPayload payload)
	{
		Payload = payload;
		IsCanceled = false;
		int order = GameRun.Player.Config.Order;
		if (order != _currentCharacterIndex)
		{
			_currentCharacterIndex = order;
			portrait.sprite = characterPortraits[GameRun.Player.Config.Id];
		}
		portrait.rectTransform.DOLocalMoveX(-400f, 0.3f).From(-1400f).SetEase(Ease.OutCubic);
		deckHolder.SetTitle(payload.Name, payload.Description);
		if (Payload.HideActualOrder)
		{
			SetCards(OrderStatus.Index, create: true);
			indexOrderToggle.toggle.SetIsOnWithoutNotify(value: true);
			actualOrderToggle.toggle.interactable = false;
			actualOrderToggle.SetLock(interactable: false);
		}
		else
		{
			SetCards(OrderStatus.Actual, create: true);
			actualOrderToggle.toggle.SetIsOnWithoutNotify(value: true);
			actualOrderToggle.toggle.interactable = true;
			actualOrderToggle.SetLock(interactable: true);
		}
		_canCancel = payload.CanCancel;
		minimizedButton.SetActive(!payload.CanCancel);
		Singleton<GamepadNavigationManager>.Instance.SetPlayBoardTempLockActive(active: true);
		_showType = payload.InteractionType;
		returnButton.gameObject.SetActive(_canCancel);
		_canvasGroup.interactable = true;
		ResetCardFilters();
		UiManager.PushActionHandler(this);
	}

	private void SetCards(OrderStatus order, bool create)
	{
		if (Payload == null)
		{
			return;
		}
		List<Card> list = order switch
		{
			OrderStatus.Actual => Payload.Cards.ToList(), 
			OrderStatus.Index => Payload.Cards.OrderBy((Card card2) => card2.Config.Index).ToList(), 
			OrderStatus.Type => (from card2 in Payload.Cards
				orderby card2.CardType, card2.Config.Index
				select card2).ToList(), 
			OrderStatus.Rarity => (from card2 in Payload.Cards
				orderby card2.Config.Rarity, card2.Config.Index
				select card2).ToList(), 
			_ => throw new ArgumentOutOfRangeException("order", order, null), 
		};
		if (create)
		{
			deckHolder.Clear();
			foreach (Card card in list)
			{
				CardWidget cardWidget = deckHolder.AddCardWidget(card);
				if (GameRun.Player.HasExhibit<ZhinengYinxiang>())
				{
					int? cardInstanceId = GameRun.Player.GetExhibit<ZhinengYinxiang>().CardInstanceId;
					if (cardInstanceId.HasValue && cardInstanceId.Value == card.InstanceId)
					{
						cardWidget.ShowStickerYinxiang = true;
					}
				}
				switch (Payload.InteractionType)
				{
				case InteractionType.Upgrade:
					if (Payload.PayCards != null && Payload.PayCards.Contains(card))
					{
						cardWidget.gameObject.GetOrAddComponent<Button>().onClick.AddListener(() =>
						{
							UiManager.GetDialog<UpgradeCardDialog>().Show(new UpgradeCardContent
							{
								Card = card,
								OnConfirm = () =>
								{
									SelectedCard = card;
									Hide();
								},
								Price = Payload.Price,
								Money = Payload.Money
							});
							GamepadNavigationManager.SetOverrideOrigin(cardWidget.GetComponent<GamepadCardController>().CardCursor.gameObject, "ShowCardsPanel");
						});
						break;
					}
					cardWidget.gameObject.GetOrAddComponent<Button>().onClick.AddListener(() =>
					{
						UiManager.GetDialog<UpgradeCardDialog>().Show(new UpgradeCardContent
						{
							Card = card,
							OnConfirm = () =>
							{
								SelectedCard = card;
								Hide();
							}
						});
						GamepadNavigationManager.SetOverrideOrigin(cardWidget.GetComponent<GamepadCardController>().CardCursor.gameObject, "ShowCardsPanel");
					});
					break;
				case InteractionType.Remove:
					cardWidget.gameObject.GetOrAddComponent<Button>().onClick.AddListener(() =>
					{
						UiManager.GetDialog<RemoveCardDialog>().Show(new RemoveCardContent
						{
							Card = card,
							OnConfirm = () =>
							{
								SelectedCard = card;
								Hide();
							}
						});
						GamepadNavigationManager.SetOverrideOrigin(cardWidget.GetComponent<GamepadCardController>().CardCursor.gameObject, "ShowCardsPanel");
					});
					break;
				case InteractionType.Transform:
					cardWidget.gameObject.GetOrAddComponent<Button>().onClick.AddListener(() =>
					{
						UiManager.GetDialog<TransformCardDialog>().Show(new TransformCardContent
						{
							Card = card,
							TransformCard = TransformCard,
							OnConfirm = () =>
							{
								SelectedCard = card;
								Hide();
							}
						});
						GamepadNavigationManager.SetOverrideOrigin(cardWidget.GetComponent<GamepadCardController>().CardCursor.gameObject, "ShowCardsPanel");
					});
					break;
				default:
					throw new ArgumentOutOfRangeException();
				case InteractionType.None:
					break;
				}
			}
		}
		else
		{
			deckHolder.SetOrder(list);
		}
		RefreshCardOrder();
	}

	private void CardOrderToggle(bool on, OrderStatus orderStatus)
	{
		if (on)
		{
			SetCards(orderStatus, create: false);
		}
	}

	private void ResetCardFilters()
	{
		_cardFilterStatus = CardFilter.AllCards;
		dreamCardOnlyToggle.toggle.SetIsOnWithoutNotify(value: false);
		followCardOnlyToggle.toggle.SetIsOnWithoutNotify(value: false);
		int num = deckHolder.cards.Keys.Count((Card c) => c.IsDreamCard);
		dreamCardOnlyToggle.gameObject.SetActive(num > 0);
		num = deckHolder.cards.Keys.Count((Card c) => c.IsFollowCard);
		followCardOnlyToggle.gameObject.SetActive(num > 0);
	}

	private void SetCardFilterStatus(CardFilter status)
	{
		_cardFilterStatus = status;
		Card key;
		CardWidget value;
		switch (status)
		{
		case CardFilter.AllCards:
		{
			foreach (KeyValuePair<Card, CardWidget> card3 in deckHolder.cards)
			{
				card3.Deconstruct(out key, out value);
				value.gameObject.SetActive(value: true);
			}
			break;
		}
		case CardFilter.DreamCardsOnly:
		{
			foreach (KeyValuePair<Card, CardWidget> card4 in deckHolder.cards)
			{
				card4.Deconstruct(out key, out value);
				Card card2 = key;
				value.gameObject.SetActive(card2.IsDreamCard);
			}
			break;
		}
		case CardFilter.FollowCardsOnly:
		{
			foreach (KeyValuePair<Card, CardWidget> card5 in deckHolder.cards)
			{
				card5.Deconstruct(out key, out value);
				Card card = key;
				value.gameObject.SetActive(card.IsFollowCard);
			}
			break;
		}
		default:
			throw new ArgumentOutOfRangeException("status", status, null);
		}
	}

	private void CardFilterToggle(bool on, CardFilter filter)
	{
		SetCardFilterStatus(on ? filter : CardFilter.AllCards);
	}

	protected override void OnShown()
	{
		topHideButton.interactable = true;
	}

	protected override void OnHiding()
	{
		topHideButton.interactable = false;
		_canvasGroup.interactable = false;
		UiManager.PopActionHandler(this);
		Singleton<GamepadNavigationManager>.Instance.SetPlayBoardTempLockActive(active: false);
	}

	protected override void OnHided()
	{
		deckHolder.Clear();
	}

	private void CancelHide()
	{
		if (_canCancel)
		{
			IsCanceled = true;
			Hide();
		}
	}

	public void OnCancel()
	{
		if (_canCancel)
		{
			if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
			{
				AudioManager.Button(1);
			}
			CancelHide();
		}
	}

	void IInputActionHandler.OnToggleBaseDeck()
	{
		if (_showType == InteractionType.None)
		{
			Hide();
		}
	}

	void IInputActionHandler.OnToggleDrawZone()
	{
		if (_showType == InteractionType.None)
		{
			Hide();
		}
	}

	void IInputActionHandler.OnToggleDiscardZone()
	{
		if (_showType == InteractionType.None)
		{
			Hide();
		}
	}

	void IInputActionHandler.OnToggleExileZone()
	{
		if (_showType == InteractionType.None)
		{
			Hide();
		}
	}

	public void RemoveCardsIfContains(IEnumerable<Card> cards)
	{
		deckHolder.RemoveCardsIfContains(cards);
	}

	protected override void OnEnterGameRun()
	{
		GameRun.InteractionViewer.Register<UpgradeCardInteraction>(ViewUpgradeCard);
		GameRun.InteractionViewer.Register<RemoveCardInteraction>(ViewRemoveCard);
		GameRun.InteractionViewer.Register<TransformCardInteraction>(ViewTransformCard);
	}

	protected override void OnLeaveGameRun()
	{
		GameRun.InteractionViewer.Unregister<UpgradeCardInteraction>(ViewUpgradeCard);
		GameRun.InteractionViewer.Unregister<RemoveCardInteraction>(ViewRemoveCard);
		GameRun.InteractionViewer.Unregister<TransformCardInteraction>(ViewTransformCard);
	}

	private IEnumerator ViewUpgradeCard(UpgradeCardInteraction interaction)
	{
		if (interaction.Description != null)
		{
			deckHolder.SetTitle("Game.Deck".Localize(), interaction.Description);
		}
		else
		{
			GameEntity source = interaction.Source;
			if (source != null)
			{
				deckHolder.SetTitle("Game.Deck".Localize(), source.Name + ": " + source.Description);
			}
		}
		ShowCardsPayload showCardsPayload = new ShowCardsPayload
		{
			Name = "Game.Deck".LocalizeFormat(),
			Description = (interaction.Description ?? "Cards.UpgradeTips".LocalizeFormat()),
			Cards = interaction.PendingCards.ToList(),
			CanCancel = interaction.CanCancel,
			InteractionType = InteractionType.Upgrade
		};
		showCardsPayload.CanCancel = interaction.CanCancel;
		yield return ShowAsync(showCardsPayload);
		if (IsCanceled)
		{
			interaction.Cancel();
			yield break;
		}
		interaction.SelectedCard = SelectedCard;
		SelectedCard = null;
	}

	private IEnumerator ViewRemoveCard(RemoveCardInteraction interaction)
	{
		if (interaction.Description != null)
		{
			deckHolder.SetTitle("Game.Deck".LocalizeFormat(), interaction.Description);
		}
		else
		{
			GameEntity source = interaction.Source;
			if (source != null)
			{
				deckHolder.SetTitle("Game.Deck".LocalizeFormat(), source.Name + ": " + source.Description);
			}
		}
		ShowCardsPayload showCardsPayload = new ShowCardsPayload
		{
			Name = "Game.Deck".LocalizeFormat(),
			Description = (interaction.Description ?? "Cards.RemoveTips".LocalizeFormat()),
			Cards = interaction.PendingCards.ToList(),
			CanCancel = interaction.CanCancel,
			InteractionType = InteractionType.Remove
		};
		showCardsPayload.CanCancel = interaction.CanCancel;
		yield return ShowAsync(showCardsPayload);
		if (IsCanceled)
		{
			interaction.Cancel();
			yield break;
		}
		interaction.SelectedCard = SelectedCard;
		SelectedCard = null;
	}

	private IEnumerator ViewTransformCard(TransformCardInteraction interaction)
	{
		if (interaction.Description != null)
		{
			deckHolder.SetTitle("Game.Deck".Localize(), interaction.Description);
		}
		else
		{
			GameEntity source = interaction.Source;
			if (source != null)
			{
				deckHolder.SetTitle("Game.Deck".Localize(), source.Name + ": " + source.Description);
			}
		}
		TransformCard = interaction.TransformCard;
		ShowCardsPayload showCardsPayload = new ShowCardsPayload
		{
			Name = "Game.Deck".LocalizeFormat(),
			Description = (interaction.Description ?? "Cards.TransformTips".LocalizeFormat()),
			Cards = interaction.PendingCards.ToList(),
			CanCancel = interaction.CanCancel,
			InteractionType = InteractionType.Transform
		};
		showCardsPayload.CanCancel = interaction.CanCancel;
		yield return ShowAsync(showCardsPayload);
		if (IsCanceled)
		{
			interaction.Cancel();
			yield break;
		}
		interaction.SelectedCard = SelectedCard;
		SelectedCard = null;
	}

	public IEnumerator ShowAsync(ShowCardsPayload payload)
	{
		Show(payload);
		yield return new WaitWhile(() => IsVisible);
	}

	public void BeginShowEnemyMoveOrder()
	{
		ShowingCardOrder = true;
	}

	public void EndShowEnemyMoveOrder()
	{
		ShowingCardOrder = false;
	}

	private void RefreshCardOrder()
	{
		if (GameMaster.ShowCardOrder || ShowingCardOrder)
		{
			ShowCardsOrder();
		}
		else
		{
			HideCardsOrder();
		}
	}

	private void ShowCardsOrder()
	{
		if (Payload.HideActualOrder)
		{
			return;
		}
		List<CardWidget> list = deckHolder.cards.Values.ToList();
		foreach (var item3 in list.WithIndices())
		{
			int item = item3.index;
			CardWidget item2 = item3.elem;
			bool top = false;
			bool bottom = false;
			switch (Payload.CardZone)
			{
			case ShowCardZone.Draw:
				top = item == 0;
				bottom = item == list.Count - 1;
				break;
			case ShowCardZone.Discard:
				top = item == list.Count - 1;
				bottom = item == 0;
				break;
			}
			item2.ShowDeckIndex(item + 1, top, bottom);
		}
	}

	private void HideCardsOrder()
	{
		foreach (CardWidget value in deckHolder.cards.Values)
		{
			value.HideDeckIndex();
		}
	}
}
