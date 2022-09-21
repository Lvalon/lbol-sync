using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Presentation.UI.Dialogs;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class ShowCardsPanel : UiPanel<ShowCardsPayload>, IInputActionHandler
{
	[Range(0f, 10f)]
	public int sampleCount;

	[SerializeField]
	private Button returnButton;

	[SerializeField]
	private DeckWidget deckWidget;

	[SerializeField]
	private Button topHideButton;

	[SerializeField]
	private Image portrait;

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

	public void Awake()
	{
		returnButton.onClick.AddListener(CancelHide);
		topHideButton.onClick.AddListener(CancelHide);
		deckWidget.Init();
		_canvasGroup = GetComponent<CanvasGroup>();
	}

	public override void OnLocaleChanged()
	{
		deckWidget.OnLocaleChanged();
	}

	protected override void OnShowing(ShowCardsPayload payload)
	{
		IsCanceled = false;
		int order = GameRun.Player.Config.Order;
		if (order != _currentCharacterIndex)
		{
			_currentCharacterIndex = order;
			portrait.sprite = characterPortraits[GameRun.Player.Config.Id];
		}
		portrait.rectTransform.DOLocalMoveX(-400f, 0.3f).From(-1400f).SetEase(Ease.OutCubic);
		deckWidget.SetTitle(payload.Name, payload.Description);
		foreach (Card card in payload.Cards)
		{
			CardWidget cardWidget = deckWidget.AddCardWidget(card);
			switch (payload.ShowType)
			{
			case ShowCardsType.Upgrade:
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
			case ShowCardsType.Delete:
				cardWidget.gameObject.AddComponent<Button>().onClick.AddListener(() =>
				{
					SelectedCard = card;
					Hide();
				});
				break;
			default:
				throw new ArgumentOutOfRangeException();
			case ShowCardsType.None:
				break;
			}
		}
		_ = payload.Cards.Count;
		_canCancel = payload.CanCancel;
		minimizedButton.SetActive(!payload.CanCancel);
		_showType = payload.ShowType;
		returnButton.gameObject.SetActive(_canCancel);
		_canvasGroup.interactable = true;
		UiManager.PushActionHandler(this);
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
		deckWidget.Clear();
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
		deckWidget.RemoveCardsIfContains(cards);
	}

	protected override void OnEnterGameRun()
	{
		GameRun.InteractionViewer.Register<RemoveCardInteraction>(ViewRemoveCard);
		GameRun.InteractionViewer.Register<UpgradeCardInteraction>(ViewUpgradeCard);
	}

	protected override void OnLeaveGameRun()
	{
		GameRun.InteractionViewer.Unregister<RemoveCardInteraction>(ViewRemoveCard);
		GameRun.InteractionViewer.Unregister<UpgradeCardInteraction>(ViewUpgradeCard);
	}

	private IEnumerator ViewUpgradeCard(UpgradeCardInteraction interaction)
	{
		if (interaction.Description != null)
		{
			deckWidget.SetTitle("Game.Deck".Localize(), interaction.Description);
		}
		else
		{
			GameEntity source = interaction.Source;
			if (source != null)
			{
				deckWidget.SetTitle("Game.Deck".Localize(), source.Name + ": " + source.Description);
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
			deckWidget.SetTitle("Game.Deck".Localize(), interaction.Description);
		}
		else
		{
			GameEntity source = interaction.Source;
			if (source != null)
			{
				deckWidget.SetTitle("Game.Deck".Localize(), source.Name + ": " + source.Description);
			}
		}
		ShowCardsPayload showCardsPayload = new ShowCardsPayload
		{
			Name = "Game.Deck".Localize(),
			Description = (interaction.Description ?? "Cards.RemoveTips".Localize()),
			Cards = interaction.PendingCards.ToList(),
			CanCancel = interaction.CanCancel,
			ShowType = ShowCardsType.Delete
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
