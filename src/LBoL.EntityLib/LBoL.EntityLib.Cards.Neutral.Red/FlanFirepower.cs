using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Neutral.Red;

[UsedImplicitly]
public sealed class FlanFirepower : Card
{
	[UsedImplicitly]
	public int Count
	{
		get
		{
			if (Battle != null)
			{
				return Battle.HandZone.Count((Card card) => card != this);
			}
			return 0;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (Count > 0)
		{
			yield return BuffAction<Firepower>(Count);
		}
		foreach (Card item in Battle.HandZone.Where((Card card) => card != this))
		{
			item.IsEthereal = true;
		}
	}
}
