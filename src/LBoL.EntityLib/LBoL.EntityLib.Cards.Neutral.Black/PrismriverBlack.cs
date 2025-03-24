using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Enemy;

namespace LBoL.EntityLib.Cards.Neutral.Black;

[UsedImplicitly]
public sealed class PrismriverBlack : Card
{
	[UsedImplicitly]
	public int Light => 1;

	protected override string GetBaseDescription()
	{
		if (DebutActive || !IsUpgraded)
		{
			return base.GetBaseDescription();
		}
		return GetExtraDescription1;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new GainManaAction(Mana);
		yield return new DrawManyCardAction(Value1);
		yield return new AddCardsToDiscardAction(Library.CreateCards<Yueguang>(Light));
		if (TriggeredAnyhow)
		{
			yield return new GainPowerAction(Value2);
		}
	}
}
