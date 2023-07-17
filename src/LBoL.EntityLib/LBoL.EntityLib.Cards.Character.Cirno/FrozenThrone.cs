using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class FrozenThrone : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<FrozenThroneSe>(1);
		if (IsUpgraded)
		{
			FrozenThroneSe statusEffect = Battle.Player.GetStatusEffect<FrozenThroneSe>();
			if (statusEffect != null)
			{
				yield return statusEffect.TakeEffect();
			}
		}
	}
}
