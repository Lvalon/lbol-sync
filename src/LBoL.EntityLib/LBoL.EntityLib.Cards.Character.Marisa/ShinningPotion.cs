using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class ShinningPotion : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		if (Overdrive(Value2))
		{
			yield return OverdriveAction(Value2);
			yield return new AddCardsToDrawZoneAction(Library.CreateCards<Potion>(Value2), DrawZoneTarget.Random);
		}
		else
		{
			yield return new AddCardsToDrawZoneAction(Library.CreateCards<Potion>(1), DrawZoneTarget.Random);
		}
	}
}
