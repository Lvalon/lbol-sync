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
public sealed class CloseMemory : Card
{
	private string ExtraDescription1 => LocalizeProperty("ExtraDescription1", decorated: true);

	private string ExtraDescription2 => LocalizeProperty("ExtraDescription2", decorated: true);

	public override bool FreeCost
	{
		get
		{
			if (Battle != null)
			{
				return Battle.Player.HasStatusEffect<Dunwu>();
			}
			return false;
		}
	}

	protected override string GetBaseDescription()
	{
		if (Battle == null)
		{
			return base.GetBaseDescription();
		}
		if (!Battle.Player.HasStatusEffect<Dunwu>())
		{
			return ExtraDescription2;
		}
		return ExtraDescription1;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new DrawManyCardAction(Value1);
		IsExile = true;
		if (!Battle.Player.HasStatusEffect<Dunwu>())
		{
			yield return new GainManaAction(ManaGroup.Blacks(Battle.HandZone.Count));
			foreach (Card item in Battle.HandZone)
			{
				item.IncreaseTurnCost(ManaGroup.Anys(1));
			}
		}
		yield return null;
	}
}
