using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class MomentPower : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		TempFirepower statusEffect = Battle.Player.GetStatusEffect<TempFirepower>();
		if (statusEffect != null)
		{
			int level = statusEffect.Level;
			yield return new RemoveStatusEffectAction(statusEffect);
			yield return BuffAction<Firepower>(level);
		}
	}
}
