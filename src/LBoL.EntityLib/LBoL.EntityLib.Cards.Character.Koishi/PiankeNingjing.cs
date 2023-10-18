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
public sealed class PiankeNingjing : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		if (!IsUpgraded)
		{
			if (Battle.Player.HasStatusEffect<Chaowo>())
			{
				yield return new RemoveStatusEffectAction(Battle.Player.GetStatusEffect<Chaowo>());
				yield return new DrawManyCardAction(Value1);
			}
			yield break;
		}
		Benwo statusEffect = Battle.Player.GetStatusEffect<Benwo>();
		if (statusEffect != null)
		{
			yield return new RemoveStatusEffectAction(statusEffect);
			yield return new DrawManyCardAction(Value1);
			yield break;
		}
		Chaowo statusEffect2 = Battle.Player.GetStatusEffect<Chaowo>();
		if (statusEffect2 != null)
		{
			yield return new RemoveStatusEffectAction(statusEffect2);
			yield return new DrawManyCardAction(Value1);
			yield break;
		}
		Dunwu statusEffect3 = Battle.Player.GetStatusEffect<Dunwu>();
		if (statusEffect3 != null)
		{
			yield return new RemoveStatusEffectAction(statusEffect3);
			yield return new DrawManyCardAction(Value1);
		}
	}
}
