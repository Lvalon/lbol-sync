using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Neutral.Green;

[UsedImplicitly]
public sealed class QianGui : Card
{
	private string ExtraDescription1 => LocalizeProperty("ExtraDescription1", decorated: true);

	protected override string GetBaseDescription()
	{
		if (!DebutActive)
		{
			return ExtraDescription1;
		}
		return base.GetBaseDescription();
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (PlayInTriggered)
		{
			yield return BuffAction<Graze>(Value1);
		}
	}
}
