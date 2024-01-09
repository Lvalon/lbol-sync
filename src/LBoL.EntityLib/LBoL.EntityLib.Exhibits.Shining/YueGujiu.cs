using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class YueGujiu : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.CardUsed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (Owner.IsInTurn && args.Card.IsExile && args.ConsumingMana != ManaGroup.Empty)
		{
			NotifyActivating();
			yield return new GainManaAction(Mana);
		}
	}
}
