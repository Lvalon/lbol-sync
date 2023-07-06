using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class UnlimitedTime : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Type[] array = LimitedStopTimeCard.All.SampleManyOrAll(Value1, GameRun.BattleCardRng);
		List<LimitedStopTimeCard> list = new List<LimitedStopTimeCard>();
		Type[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			LimitedStopTimeCard limitedStopTimeCard = (LimitedStopTimeCard)Library.CreateCard(array2[i]);
			limitedStopTimeCard.Limited = false;
			list.Add(limitedStopTimeCard);
		}
		if (list.Count > 0)
		{
			MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(list)
			{
				Source = this
			};
			yield return new InteractionAction(interaction);
			Card selectedCard = interaction.SelectedCard;
			selectedCard.SetTurnCost(Mana);
			selectedCard.IsEthereal = true;
			selectedCard.IsExile = true;
			yield return new AddCardsToHandAction(selectedCard);
		}
	}
}
