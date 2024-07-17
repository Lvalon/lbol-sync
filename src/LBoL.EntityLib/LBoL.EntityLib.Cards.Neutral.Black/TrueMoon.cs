using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.StatusEffects.Neutral.Black;

namespace LBoL.EntityLib.Cards.Neutral.Black;

[UsedImplicitly]
public sealed class TrueMoon : Card
{
	public override ManaGroup? PlentifulMana => Mana;

	private string ExtraDescription1 => LocalizeProperty("ExtraDescription1", decorated: true);

	protected override string GetBaseDescription()
	{
		if (!PlentifulHappenThisTurn)
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription1;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction(cast: false);
		yield return BuffAction<Firepower>(Value1);
		yield return BuffAction<UseCardToLoseGame>(0, 0, 0, Value2);
	}
}
