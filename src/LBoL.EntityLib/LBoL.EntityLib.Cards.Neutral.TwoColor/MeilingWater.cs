using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class MeilingWater : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		yield return BuffAction<Firepower>(Value1);
		if (Battle.DrawZone.Count > 0)
		{
			for (int i = 1; i <= Value2; i++)
			{
				if (Battle.DrawZone.Count == 0)
				{
					break;
				}
				if (Battle.HandZone.Count == Battle.MaxHand)
				{
					break;
				}
				List<Card> list = Battle.DrawZone.Where((Card card2) => card2.CardType == CardType.Attack).ToList();
				if (list.Count > 0)
				{
					Card card = list.Sample(GameRun.BattleRng);
					card.SetTurnCost(Mana);
					yield return new MoveCardAction(card, CardZone.Hand);
				}
			}
		}
		yield return DebuffAction<MeilingWaterSe>(Battle.Player, Value1);
	}
}
