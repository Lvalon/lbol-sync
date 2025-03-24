using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class AsteroidBelt : Card
{
	public override bool Triggered
	{
		get
		{
			if (Battle == null)
			{
				return false;
			}
			if (Battle.BattleCardUsageHistory.Count == 0)
			{
				return false;
			}
			return Battle.BattleCardUsageHistory.Last().Config.Colors.Contains(ManaColor.Red);
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		CardGuns = new Guns(GunName, Value1, multiGun: false);
		foreach (GunPair gunPair in CardGuns.GunPairs)
		{
			yield return AttackAction(selector, gunPair);
		}
		if (TriggeredAnyhow)
		{
			yield return BuffAction<Charging>(Value2);
		}
	}
}
