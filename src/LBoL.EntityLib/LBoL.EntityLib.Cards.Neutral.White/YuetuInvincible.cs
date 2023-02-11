using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Neutral.White;

[UsedImplicitly]
public sealed class YuetuInvincible : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<Invincible>(0, Value1);
		yield return new AddCardsToDrawZoneAction(Library.CreateCards<YuetuYuyi>(Value2), DrawZoneTarget.Random);
	}
}
