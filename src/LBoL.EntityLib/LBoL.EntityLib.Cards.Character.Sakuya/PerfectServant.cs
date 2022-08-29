using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Sakuya;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class PerfectServant : Card
{
	public override ManaGroup GetXCostFromPooled(ManaGroup pooledMana)
	{
		return new ManaGroup
		{
			White = pooledMana.White,
			Blue = pooledMana.Blue,
			Philosophy = pooledMana.Philosophy
		};
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<PerfectServantUSe>(SynergyAmount(consumingMana, ManaColor.Blue));
		yield return BuffAction<PerfectServantWSe>(SynergyAmount(consumingMana, ManaColor.White, 2), 0, IsUpgraded ? 1 : 0);
	}
}
