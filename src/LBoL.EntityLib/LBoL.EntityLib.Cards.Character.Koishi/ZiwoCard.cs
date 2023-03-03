using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class ZiwoCard : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (PlayInTriggered)
		{
			yield return BuffAction<Benwo>();
			yield break;
		}
		Benwo statusEffect = Battle.Player.GetStatusEffect<Benwo>();
		if (statusEffect != null)
		{
			yield return new RemoveStatusEffectAction(statusEffect);
			yield break;
		}
		Chaowo statusEffect2 = Battle.Player.GetStatusEffect<Chaowo>();
		if (statusEffect2 != null)
		{
			yield return new RemoveStatusEffectAction(statusEffect2);
		}
	}
}
