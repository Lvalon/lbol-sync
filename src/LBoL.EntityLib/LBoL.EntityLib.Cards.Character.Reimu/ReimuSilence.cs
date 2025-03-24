using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Reimu;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class ReimuSilence : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (Config.Damage.HasValue && Config.UpgradedDamage.HasValue)
		{
			yield return BuffAction<ReimuSilenceSe>(IsUpgraded ? Config.UpgradedDamage.Value : Config.Damage.Value, 0, Value1);
		}
		else
		{
			yield return BuffAction<ReimuSilenceSe>(IsUpgraded ? 25 : 20, 0, Value1);
		}
		yield return new DrawManyCardAction(Value1);
	}
}
