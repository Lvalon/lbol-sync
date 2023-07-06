using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Neutral.NoColor;

namespace LBoL.EntityLib.Cards.Other.Enemy;

[UsedImplicitly]
public sealed class MoonTipsBag : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> cards = new List<Card>
		{
			Library.CreateCard<MoonTipsAttack>(),
			Library.CreateCard<MoonTipsDefense>(),
			Library.CreateCard<MoonTipsHeal>()
		};
		MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(cards)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		Card selectedCard = interaction.SelectedCard;
		if (!(selectedCard is MoonTipsAttack))
		{
			if (!(selectedCard is MoonTipsDefense))
			{
				if (selectedCard is MoonTipsHeal)
				{
					yield return HealAction(selectedCard.Value1);
				}
			}
			else
			{
				yield return DefenseAction(0, selectedCard.Value1, BlockShieldType.Direct);
			}
			yield break;
		}
		List<Shoot> list = Library.CreateCards<Shoot>(selectedCard.Value1).ToList();
		foreach (Shoot item in list)
		{
			item.IsReplenish = true;
		}
		yield return new AddCardsToDrawZoneAction(list, DrawZoneTarget.Random);
	}
}
