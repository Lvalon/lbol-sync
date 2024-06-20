using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class PeaceDraw : Card
{
	public override bool Triggered
	{
		get
		{
			if (Battle != null)
			{
				return Battle.Player.HasStatusEffect<MoodPeace>();
			}
			return false;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (Battle.Player.HasStatusEffect<MoodPeace>())
		{
			yield return new DrawManyCardAction(Value1);
		}
		else
		{
			yield return BuffAction<MoodPeace>();
		}
	}
}
