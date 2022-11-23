using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Basic;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class IceBlock : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new CastBlockShieldAction(Battle.Player, Block.Block, 0);
		yield return new RequestEndPlayerTurnAction();
		if (Battle.TurnCardUsageHistory.Count == 0)
		{
			yield return new ApplyStatusEffectAction<NextTurnColdAll>(Battle.Player);
			int item = Battle.CalculateBlockShield(this, 0f, Shield.Shield).shield;
			if (item > 0)
			{
				yield return BuffAction<NextTurnGainShield>(item);
			}
		}
	}
}
