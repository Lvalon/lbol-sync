using System;
using LBoL.Core.Cards;
using UnityEngine;

namespace LBoL.Core.Battle.BattleActions;

public class UpgradeCardAction : SimpleAction
{
	public Card Card { get; }

	public UpgradeCardAction(Card card)
	{
		if (!card.CanUpgrade)
		{
			throw new InvalidOperationException("Cannot upgrade " + card.Name);
		}
		Card = card;
	}

	protected override void ResolvePhase()
	{
		if (Card.CanUpgrade)
		{
			Card.Upgrade();
		}
		else
		{
			Debug.LogError("Cannot upgrade " + Card.Name);
		}
	}

	public override string ExportDebugDetails()
	{
		return "Card = " + Card.Name;
	}
}
