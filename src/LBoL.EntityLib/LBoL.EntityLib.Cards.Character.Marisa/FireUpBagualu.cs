using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class FireUpBagualu : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<Charging>(Value1);
		Burst statusEffect = Battle.Player.GetStatusEffect<Burst>();
		yield return BuffAction<Firepower>((statusEffect != null) ? (statusEffect.DamageRate * Value2) : Value2);
	}
}
