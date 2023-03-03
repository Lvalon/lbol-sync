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
public sealed class ExtraTurnEveryone : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return PerformAction.Effect(Battle.Player, "ExtraTime");
		yield return PerformAction.Sfx("ExtraTurnLaunch");
		yield return PerformAction.Animation(Battle.Player, "spell", 1.6f);
		yield return BuffAction<ExtraTurn>(1);
		foreach (BattleAction item in DebuffAction<ExtraTurn>(Battle.EnemyGroup.Alives, 1))
		{
			yield return item;
		}
		yield return new RequestEndPlayerTurnAction();
	}
}
