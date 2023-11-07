using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Neutral.Colorless.YijiSkills;

namespace LBoL.EntityLib.Cards.Neutral.Colorless;

[UsedImplicitly]
public sealed class YijiSkill : Card
{
	private readonly List<Type> _types = new List<Type>
	{
		typeof(YijiEarthSpike),
		typeof(YijiPurify),
		typeof(YijiGraze)
	};

	private readonly List<Type> _upgradedTypes = new List<Type> { typeof(YijiFirepower) };

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> list = new List<Card>();
		List<Type> list2 = _types.ToList();
		if (IsUpgraded)
		{
			list2.AddRange(_upgradedTypes);
		}
		list2.Shuffle(GameRun.BattleCardRng);
		for (int i = 0; i < Value1 && list2.Count > i; i++)
		{
			list.Add(Library.CreateCard(list2[i]));
		}
		SelectCardInteraction interaction = new SelectCardInteraction(1, 1, list)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		foreach (Card selectedCard in interaction.SelectedCards)
		{
			if (!(selectedCard is OptionCard optionCard))
			{
				continue;
			}
			optionCard.SetBattle(Battle);
			foreach (BattleAction item in optionCard.TakeEffectActions())
			{
				yield return item;
			}
		}
	}
}
