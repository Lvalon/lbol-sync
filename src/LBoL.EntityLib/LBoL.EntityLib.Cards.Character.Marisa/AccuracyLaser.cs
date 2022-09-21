using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class AccuracyLaser : Card
{
	public override IEnumerable<BattleAction> OnRetain()
	{
		if (Zone == CardZone.Hand)
		{
			DecreaseBaseCost(Mana);
		}
		return null;
	}

	protected override void SetGuns()
	{
		CardGuns = new Guns(GunName, Value1);
	}
}
