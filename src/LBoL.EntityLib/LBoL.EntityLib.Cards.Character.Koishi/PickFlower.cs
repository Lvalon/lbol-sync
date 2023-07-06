using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class PickFlower : Card
{
	private string ExtraDescription1 => LocalizeProperty("ExtraDescription1", decorated: true);

	private string ExtraDescription2 => LocalizeProperty("ExtraDescription2", decorated: true);

	protected override string GetBaseDescription()
	{
		if (Battle == null)
		{
			return base.GetBaseDescription();
		}
		if (!Battle.Player.HasStatusEffect<Chaowo>())
		{
			return ExtraDescription2;
		}
		return ExtraDescription1;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (!Battle.Player.HasStatusEffect<Chaowo>())
		{
			yield return BuffAction<BestFlower>(Value1);
			yield break;
		}
		foreach (Card item in Battle.EnumerateAllCards())
		{
			if (item.IsBasic)
			{
				item.DeltaDamage += Value2;
				item.DeltaBlock += Value2;
			}
		}
	}
}
