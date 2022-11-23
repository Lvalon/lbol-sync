using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Character.Cirno.FairySupport;
using LBoL.EntityLib.StatusEffects.Basic;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class SunnyDefense : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		if (Battle.Player.HasStatusEffect<Reflect>())
		{
			yield return new CastBlockShieldAction(Battle.Player, Battle.Player, 0, Battle.Player.GetStatusEffect<Reflect>().Level, BlockShieldType.Direct, cast: false);
		}
		yield return new AddCardsToHandAction(Library.CreateCard<FairySupportSunny>());
	}
}
