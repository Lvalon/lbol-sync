using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class Yinhe : Card
{
	public override IEnumerable<BattleAction> OnRetain()
	{
		if (Zone == CardZone.Hand)
		{
			DeltaBlock += Value1;
		}
		return null;
	}
}
