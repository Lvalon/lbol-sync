using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class ColdSnap : Card
{
	[UsedImplicitly]
	public int BlueCount
	{
		get
		{
			if (Battle == null)
			{
				return 0;
			}
			return Battle.DrawZone.Count((Card card) => card.Config.Colors.Contains(ManaColor.Blue));
		}
	}

	private string ExtraDescription1 => LocalizeProperty("ExtraDescription1", decorated: true);

	protected override string GetBaseDescription()
	{
		if (Battle == null || BlueCount >= Value1)
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription1;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (Battle.HandZone.Count >= Battle.MaxHand || Battle.DrawZone.Count <= 0)
		{
			yield break;
		}
		List<Card> cards = Battle.DrawZone.Where((Card card) => card.Config.Colors.Contains(ManaColor.Blue)).Take(Value1).ToList();
		if (cards.Count <= 0)
		{
			yield break;
		}
		foreach (Card item in cards)
		{
			if (Battle.HandZone.Count == Battle.MaxHand)
			{
				break;
			}
			yield return new MoveCardAction(item, CardZone.Hand);
		}
		List<Card> list = cards.Where((Card card) => card.Zone == CardZone.Hand).ToList();
		if (list.Count <= 0)
		{
			yield break;
		}
		foreach (Card item2 in list)
		{
			item2.NotifyActivating();
		}
		yield return DefenseAction(0, Value2 * list.Count, BlockShieldType.Direct, cast: false);
	}
}
