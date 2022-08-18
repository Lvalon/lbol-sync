using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Sakuya;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

public sealed class TRSakuyaW2 : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new ApplyStatusEffectAction<MendedClockSe>(Battle.Player, Battle.Player.Hp);
		yield return new AddCardsToDrawZoneAction(new Card[1] { Library.CreateCard<RSakuyaW2>() }, DrawZoneTarget.Random);
	}
}
