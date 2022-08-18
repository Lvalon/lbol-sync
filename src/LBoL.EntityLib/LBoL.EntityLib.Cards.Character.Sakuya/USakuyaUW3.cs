using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.StatusEffects.Sakuya;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

public sealed class USakuyaUW3 : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new LoseBlockShieldAction(Battle.Player, Battle.Player.Block / 2, Battle.Player.Shield / 2);
		yield return new ApplyStatusEffectAction<ExtraTurn>(Battle.Player, Value1);
		yield return new ApplyStatusEffectAction<PrivateVisionSe>(Battle.Player, Value1);
	}
}
