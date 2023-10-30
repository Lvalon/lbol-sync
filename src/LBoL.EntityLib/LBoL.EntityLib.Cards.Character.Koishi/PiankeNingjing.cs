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
			if (Battle.Player.HasStatusEffect<MindPeace>())
			{
				yield return new RemoveStatusEffectAction(Battle.Player.GetStatusEffect<MindPeace>());
				yield return new DrawManyCardAction(Value1);
			}
			yield break;
		}
		MindPassion statusEffect = Battle.Player.GetStatusEffect<MindPassion>();
		if (statusEffect != null)
		{
			yield return new RemoveStatusEffectAction(statusEffect);
			yield return new DrawManyCardAction(Value1);
			yield break;
		}
		MindPeace statusEffect2 = Battle.Player.GetStatusEffect<MindPeace>();
		if (statusEffect2 != null)
		{
			yield return new RemoveStatusEffectAction(statusEffect2);
			yield return new DrawManyCardAction(Value1);
			yield break;
		}
		MindEnlight statusEffect3 = Battle.Player.GetStatusEffect<MindEnlight>();
		if (statusEffect3 != null)
		{
			yield return new RemoveStatusEffectAction(statusEffect3);
			yield return new DrawManyCardAction(Value1);
		}
	}
}
