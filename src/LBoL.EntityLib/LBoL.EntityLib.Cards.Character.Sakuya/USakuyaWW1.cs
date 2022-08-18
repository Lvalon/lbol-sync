using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.StatusEffects.Basic;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

public sealed class USakuyaWW1 : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new ApplyStatusEffectAction<Graze>(Battle.Player, Value1, 1);
		yield return new ApplyStatusEffectAction<NextTurnGraze>(Battle.Player, Value2, 1);
	}
}
