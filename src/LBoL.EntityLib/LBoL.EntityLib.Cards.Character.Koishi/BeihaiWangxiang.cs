using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class BeihaiWangxiang : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		CastBlockShieldAction defense = new CastBlockShieldAction(Battle.Player, Battle.Player, Shield);
		yield return defense;
		float num = defense.Args.Shield / 2f;
		if ((int)num > 0)
		{
			yield return DebuffAction<Constrain>(Battle.Player, (int)num);
		}
	}
}
