using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class DiamondBlizzard : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> cards = new List<Card>
		{
			Library.CreateCard<DiamondBlizzardCold>(),
			Library.CreateCard<DiamondBlizzardDefense>()
		};
		MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(cards)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		Card card = interaction.SelectedCard;
		if (card is DiamondBlizzardCold)
		{
			yield return AttackAction(selector, GunName + "Cold");
		}
		else
		{
			yield return AttackAction(selector);
		}
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		if (card is DiamondBlizzardCold)
		{
			foreach (BattleAction item in DebuffAction<Cold>(Battle.AllAliveEnemies, 0, 0, 0, 0, startAutoDecreasing: true, 0.1f))
			{
				yield return item;
			}
		}
		else
		{
			yield return DefenseAction(cast: false);
		}
	}
}
