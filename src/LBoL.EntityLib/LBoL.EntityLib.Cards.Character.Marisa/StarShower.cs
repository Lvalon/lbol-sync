using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class StarShower : Card
{
	public override bool Triggered
	{
		get
		{
			if (Battle?.Player == null)
			{
				return false;
			}
			return !Battle.Player.HasStatusEffect<Charging>();
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		yield return BuffAction<Charging>(PlayInTriggered ? Value2 : Value1);
	}
}
