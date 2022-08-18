using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.StatusEffects.Sakuya;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

public sealed class USakuyaUU1 : Card
{
	[UsedImplicitly]
	public ManaGroup ManaC => ManaGroup.Colorlesses(1);

	public override IEnumerable<BattleAction> OnDraw()
	{
		DecreaseBaseCost(ManaGroup.Anys(1));
		return null;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new ApplyStatusEffectAction<ExtraTurn>(Battle.Player, Value1);
		yield return new ApplyStatusEffectAction<MoonTimerSe>(Battle.Player, Value1);
	}
}
