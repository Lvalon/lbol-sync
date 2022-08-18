using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class Qingshan : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.CardExiled, OnCardExiled);
	}

	private IEnumerable<BattleAction> OnCardExiled(CardEventArgs args)
	{
		if (args.Card == this)
		{
			yield return new GainManaAction(Mana);
		}
	}
}
