using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class KoishiPotential : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (Battle.BattleShouldEnd || Battle.DrawZone.Count <= 0)
		{
			yield break;
		}
		List<Card> list = Battle.DrawZone.Take(Value1).ToList();
		if (list.Count > 0)
		{
			MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(list)
			{
				Source = this
			};
			yield return new InteractionAction(interaction);
			Card selectedCard = interaction.SelectedCard;
			if (selectedCard != null)
			{
				selectedCard.IsTempExile = true;
				PlayCardAction playCardAction = new PlayCardAction(selectedCard);
				playCardAction.Args.PlayTwice = true;
				yield return playCardAction;
			}
		}
	}
}
