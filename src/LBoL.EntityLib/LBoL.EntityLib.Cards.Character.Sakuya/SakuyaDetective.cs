using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class SakuyaDetective : Card
{
	[UsedImplicitly]
	public int BossDamage => GameRun?.FinalBossInitialDamage ?? 0;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		GameRun.FinalBossInitialDamage += Value1;
		yield return new DrawManyCardAction(Value2);
	}
}
