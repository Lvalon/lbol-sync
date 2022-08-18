using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.StatusEffects.Sakuya;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

public sealed class RSakuyaW1 : Card
{
	public override IEnumerable<BattleAction> OnDraw()
	{
		if (Battle.HandZone.Count == 1)
		{
			yield return new ApplyStatusEffectAction<Firepower>(Battle.Player, Value2);
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new ApplyStatusEffectAction<QuickSilverSe>(Battle.Player, Value1);
	}
}
