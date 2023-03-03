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
public sealed class SakuyaUsage : Card
{
	public override bool Triggered => PlayTime >= Value2;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (PlayInTriggered)
		{
			yield return new ExileCardAction(this);
			yield return PerformAction.Effect(Battle.Player, "ExtraTime");
			yield return PerformAction.Sfx("ExtraTurnLaunch");
			yield return PerformAction.Animation(Battle.Player, "spell", 1.6f);
			yield return BuffAction<ExtraTurn>(1);
			yield return new RequestEndPlayerTurnAction();
		}
		else
		{
			yield return new DrawManyCardAction(Value1);
		}
	}
}
