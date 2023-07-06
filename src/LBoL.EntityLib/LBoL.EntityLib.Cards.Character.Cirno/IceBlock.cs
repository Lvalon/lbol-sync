using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class IceBlock : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<Immune>(0, 1);
		yield return new LoseBlockShieldAction(Battle.Player, Battle.Player.Block, Battle.Player.Shield);
		if (Battle.Player.HasStatusEffect<Graze>())
		{
			yield return new RemoveStatusEffectAction(Battle.Player.GetStatusEffect<Graze>());
		}
		foreach (Card item in Battle.HandZone)
		{
			if (!item.IsRetain && !item.Summoned)
			{
				item.IsTempRetain = true;
			}
		}
		yield return new RequestEndPlayerTurnAction();
	}
}
