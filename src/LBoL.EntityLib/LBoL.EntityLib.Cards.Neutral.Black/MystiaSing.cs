using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Neutral.Black;

[UsedImplicitly]
public sealed class MystiaSing : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		foreach (BattleAction item in DebuffAction<TempFirepowerNegative>(selector.GetUnits(Battle), Value1))
		{
			yield return item;
		}
		yield return new GainPowerAction(Value1);
		yield return new AddCardsToDiscardAction(Library.CreateCards<Shadow>(Value2));
	}
}
