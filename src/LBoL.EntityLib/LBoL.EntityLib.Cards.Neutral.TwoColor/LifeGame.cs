using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class LifeGame : Card
{
	private string ExtraDescription1 => LocalizeProperty("ExtraDescription1", decorated: true);

	protected override int AdditionalDamage => Battle.Player.Hp;

	public override bool CanUse => Battle.HandZone.Count > Battle.Player.Hp;

	protected override string GetBaseDescription()
	{
		if (!DebutActive)
		{
			return ExtraDescription1;
		}
		return base.GetBaseDescription();
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (DebutActive && Value1 > 0)
		{
			yield return HealAction(Value1);
		}
	}
}
