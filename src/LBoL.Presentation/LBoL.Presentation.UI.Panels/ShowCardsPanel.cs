using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Exhibits.Common;
using LBoL.Presentation.UI.Dialogs;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;
using UnityEngine.UI;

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
	private AssociationList<string, Sprite> characterPortraits;

	[SerializeField]
	private GameObject minimizedButton;

	private int _currentCharacterIndex;

	private bool _canCancel;

	private ShowCardsType _showType;

	private CanvasGroup _canvasGroup;

	public override PanelLayer Layer => PanelLayer.Top;

	public bool IsCanceled { get; private set; }

	public Card SelectedCard { get; private set; }

	public Card TransformCard { get; private set; }

	private ShowCardsPayload Payload { get; set; }

	public void Awake()
	{
		returnButton.onClick.AddListener(CancelHide);
		topHideButton.onClick.AddListener(CancelHide);
		deckHolder.Clear();
		_canvasGroup = GetComponent<CanvasGroup>();
		actualOrderToggle.toggle.onValueChanged.AddListener((bool on) =>
		{
			CardOrder(on, OrderStatus.Actual);
		});
		indexOrderToggle.toggle.onValueChanged.AddListener((bool on) =>
		{
			CardOrder(on, OrderStatus.Index);
		});
		typeOrderToggle.toggle.onValueChanged.AddListener((bool on) =>
		{
			CardOrder(on, OrderStatus.Type);
		});
		rarityOrderToggle.toggle.onValueChanged.AddListener((bool on) =>
		{
			CardOrder(on, OrderStatus.Rarity);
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
			SetCards(OrderStatus.Index);
			indexOrderToggle.toggle.SetIsOnWithoutNotify(value: true);
			actualOrderToggle.toggle.interactable = false;
			actualOrderToggle.SetLock(interactable: false);
		}
		else
		{
			SetCards(OrderStatus.Actual);
			actualOrderToggle.toggle.SetIsOnWithoutNotify(value: true);
			actualOrderToggle.toggle.interactable = true;
			actualOrderToggle.SetLock(interactable: true);
		}
		_canCancel = payload.CanCancel;
		minimizedButton.SetActive(!payload.CanCancel);
		_showType = payload.ShowType;
		returnButton.gameObject.SetActive(_canCancel);
		_canvasGroup.interactable = true;
		UiManager.PushActionHandler(this);
	}

	private void SetCards(OrderStatus order, bool create = true)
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
			{
				foreach (Card card in list)
				{
					CardWidget cardWidget = deckHolder.AddCardWidget(card);
					if (GameRun.Player.HasExhibit<ZhinengYinxiang>())
					{
						int? cardInstanceId = GameRun.Player.GetExhibit<ZhinengYinxiang>().CardInstanceId;
						if (cardInstanceId.HasValue && cardInstanceId.Value == card.InstanceId)
						{
							cardWidget.ShowExhibit = true;
						}
					}
					switch (Payload.ShowType)
					{
					case ShowCardsType.Upgrade:
						if (Payload.PayCards != null && Payload.PayCards.Contains(card))
						{
							cardWidget.gameObject.AddComponent<Button>().onClick.AddListener(() =>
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
							});
							break;
						}
						cardWidget.gameObject.AddComponent<Button>().onClick.AddListener(() =>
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
						});
						break;
					case ShowCardsType.Remove:
						cardWidget.gameObject.AddComponent<Button>().onClick.AddListener(() =>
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
						});
						break;
					case ShowCardsType.Transform:
						cardWidget.gameObject.AddComponent<Button>().onClick.AddListener(() =>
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
						});
						break;
					default:
						throw new ArgumentOutOfRangeException();
					case ShowCardsType.None:
						break;
					}
				}
				return;
			}
		}
		deckHolder.SetOrder(list);
	}

	private void CardOrder(bool on, OrderStatus orderStatus)
	{
		if (on)
		{
			SetCards(orderStatus);
		}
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
			CancelHide();
		}
	}

	void IInputActionHandler.OnToggleBaseDeck()
	{
		if (_showType == ShowCardsType.None)
		{
			Hide();
		}
	}

	void IInputActionHandler.OnToggleDrawZone()
	{
		if (_showType == ShowCardsType.None)
		{
			Hide();
		}
	}

	void IInputActionHandler.OnToggleDiscardZone()
	{
		if (_showType == ShowCardsType.None)
		{
			Hide();
		}
	}

	void IInputActionHandler.OnToggleExileZone()
	{
		if (_showType == ShowCardsType.None)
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
			Name = "Game.Deck".Localize(),
			Description = (interaction.Description ?? "Cards.UpgradeTips".Localize()),
			Cards = interaction.PendingCards.ToList(),
			CanCancel = interaction.CanCancel,
			ShowType = ShowCardsType.Upgrade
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
			Name = "Game.Deck".Localize(),
			Description = (interaction.Description ?? "Cards.RemoveTips".Localize()),
			Cards = interaction.PendingCards.ToList(),
			CanCancel = interaction.CanCancel,
			ShowType = ShowCardsType.Remove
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
			Name = "Game.Deck".Localize(),
			Description = (interaction.Description ?? "Cards.TransformTips".Localize()),
			Cards = interaction.PendingCards.ToList(),
			CanCancel = interaction.CanCancel,
			ShowType = ShowCardsType.Transform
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
}
