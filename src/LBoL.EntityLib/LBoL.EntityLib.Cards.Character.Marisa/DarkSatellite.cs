using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class DarkSatellite : Card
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
			return Battle.BattleCardUsageHistory.Last().Config.Colors.Contains(ManaColor.Black);
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		if (PlayInTriggered)
		{
			yield return new DrawManyCardAction(Value1);
		}
	}
}
