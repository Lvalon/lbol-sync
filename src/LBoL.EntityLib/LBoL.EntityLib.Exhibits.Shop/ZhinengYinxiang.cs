using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Attributes;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.EntityLib.Exhibits.Shop;

[UsedImplicitly]
public sealed class ZhinengYinxiang : Exhibit
{
	[UsedImplicitly]
	[LocalizeProperty(IsDecorated = true)]
	internal string ExtraDescription { get; set; }

	[UsedImplicitly]
	public string HoldedCard => TryGetGameRunCard()?.Name;

	private Card TryGetGameRunCard()
	{
		GameRunController gameRun = GameRun;
		if (gameRun != null)
		{
			int? cardInstanceId = CardInstanceId;
			if (cardInstanceId.HasValue)
			{
				int instanceId = cardInstanceId.GetValueOrDefault();
				Card card = gameRun.BaseDeck.FirstOrDefault((Card c) => c.InstanceId == instanceId);
				if (card == null)
				{
					Debug.LogError($"Cannot find card with ID {instanceId} in base-deck");
				}
				return card;
			}
		}
		return null;
	}

	protected override string GetBaseDescription()
	{
		if (!CardInstanceId.HasValue)
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription;
	}

	protected override IEnumerator SpecialGain(PlayerUnit player)
	{
		List<Card> baseDeck = GameRun.BaseDeck;
		if (baseDeck.Count == 0)
		{
			Debug.LogError("Gain " + DebugName + " while base-deck is empty.");
			yield break;
		}
		SelectCardInteraction interaction = new SelectCardInteraction(1, 1, baseDeck)
		{
			Source = this,
			CanCancel = false
		};
		yield return GameRun.InteractionViewer.View(interaction);
		Card card = interaction.SelectedCards[0];
		CardInstanceId = card.InstanceId;
		NotifyChanged();
	}

	protected override void OnAdded(PlayerUnit player)
	{
		HandleGameRunEvent(GameRun.DeckCardsRemoved, (CardsEventArgs args) =>
		{
			int? cardInstanceId = CardInstanceId;
			if (cardInstanceId.HasValue)
			{
				int instanceId = cardInstanceId.GetValueOrDefault();
				if (args.Cards.Any((Card card) => card.InstanceId == instanceId))
				{
					CardInstanceId = null;
					NotifyChanged();
				}
			}
		});
	}

	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs args)
	{
		int? cardInstanceId = CardInstanceId;
		if (cardInstanceId.HasValue)
		{
			int instanceId = cardInstanceId.GetValueOrDefault();
			Card card = Battle.DrawZone.FirstOrDefault((Card card2) => card2.InstanceId == instanceId);
			if (card == null)
			{
				Debug.LogError($"Cannot find card with ID {instanceId} in draw-zone");
			}
			else
			{
				yield return new MoveCardToDrawZoneAction(card, DrawZoneTarget.Top);
			}
		}
	}

	public override IEnumerable<Card> EnumerateRelativeCards()
	{
		foreach (Card item in base.EnumerateRelativeCards())
		{
			yield return item;
		}
		Card card = TryGetGameRunCard();
		if (card != null)
		{
			yield return card;
		}
	}
}
