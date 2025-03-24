using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class KoishiFire : Card
{
	public override bool Triggered
	{
		get
		{
			if (Battle != null)
			{
				if (!Battle.Player.HasStatusEffect<MoodPeace>())
				{
					return Battle.Player.HasStatusEffect<MoodPassion>();
				}
				return true;
			}
			return false;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (TriggeredAnyhow)
		{
			if (Battle.Player.HasStatusEffect<MoodPeace>())
			{
				yield return BuffAction<Spirit>(Value1);
			}
			else
			{
				yield return BuffAction<Firepower>(Value1 + Value2);
			}
		}
		else
		{
			yield return BuffAction<Firepower>(Value1);
		}
	}
}
