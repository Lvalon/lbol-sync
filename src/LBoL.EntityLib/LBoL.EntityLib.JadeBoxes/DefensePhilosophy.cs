using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.JadeBoxes;

[UsedImplicitly]
public sealed class DefensePhilosophy : JadeBox
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.CardUsed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (args.Card.CardType == CardType.Defense)
		{
			yield return new GainManaAction(Mana);
			if (Battle.HandZone.Count > 0)
			{
				yield return new DiscardAction(Battle.HandZone.First());
			}
		}
	}
}
