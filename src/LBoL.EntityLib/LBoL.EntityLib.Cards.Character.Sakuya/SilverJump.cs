using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class SilverJump : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DebuffAction<Vulnerable>(selector.SelectedEnemy, 0, Value1);
		yield return new AddCardsToDrawZoneAction(Library.CreateCards<Knife>(Value2), DrawZoneTarget.Random);
		yield return new AddCardsToDiscardAction(Library.CreateCards<Knife>(Value2));
	}
}
