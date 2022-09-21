using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class LightSpeed : Card
{
	public override bool Triggered
	{
		get
		{
			if (Battle != null)
			{
				return Battle.TurnDiscardHistory.NotEmpty();
			}
			return false;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (PlayInTriggered)
		{
			yield return new GainManaAction(Mana);
		}
	}
}
