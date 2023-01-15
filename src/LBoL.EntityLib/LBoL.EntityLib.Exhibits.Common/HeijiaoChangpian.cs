using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class HeijiaoChangpian : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.CardDrawn, OnCardDrawn);
	}

	private IEnumerable<BattleAction> OnCardDrawn(CardEventArgs args)
	{
		if (args.Card.CardType == CardType.Status)
		{
			NotifyActivating();
			yield return new GainManaAction(Mana);
		}
	}
}
