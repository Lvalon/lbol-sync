using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.NoColor;

[UsedImplicitly]
public sealed class OtherBlock : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		for (int i = 0; i < Value1; i++)
		{
			if (Battle.DrawZone.Where((Card c) => c.Config.Owner.Length > 0).Count((Card c) => c.Config.Owner != Battle.Player.Id) > 0)
			{
				Card card = Battle.DrawZone.Where((Card c) => c.Config.Owner.Length > 0).FirstOrDefault((Card c) => c.Config.Owner != Battle.Player.Id);
				yield return new DrawSelectedCardAction(card);
			}
			else
			{
				yield return new DrawCardAction();
			}
		}
	}
}
