using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class KuosanJiejie : Card
{
	public override ManaGroup GetXCostFromPooled(ManaGroup pooledMana)
	{
		return new ManaGroup
		{
			White = pooledMana.White,
			Red = pooledMana.Red,
			Philosophy = pooledMana.Philosophy
		};
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		int white = SynergyAmount(consumingMana, ManaColor.White);
		int red = SynergyAmount(consumingMana, ManaColor.Red);
		if (white > 0)
		{
			bool cast = true;
			for (int i = 0; i < white; i++)
			{
				yield return new CastBlockShieldAction(Battle.Player, Battle.Player, Block, BlockShieldType.Normal, cast);
				cast = false;
			}
		}
		if (red <= 0)
		{
			yield break;
		}
		Guns guns = new Guns(GunName, red);
		foreach (GunPair gunPair in guns.GunPairs)
		{
			yield return AttackAction(selector, gunPair);
			foreach (EnemyUnit alife in Battle.EnemyGroup.Alives)
			{
				yield return CardPerformAction(0, PerformTargetType.TargetSelf, alife);
				yield return CardPerformAction(1, PerformTargetType.Player);
			}
		}
	}
}
