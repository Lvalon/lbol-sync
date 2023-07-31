using System.Collections.Generic;
using System.Linq;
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
		List<DiamondBlizzard> list = Library.CreateCards<DiamondBlizzard>(2, IsUpgraded).ToList();
		DiamondBlizzard first = list[0];
		DiamondBlizzard diamondBlizzard = list[1];
		first.ShowWhichDescription = 1;
		diamondBlizzard.ShowWhichDescription = 2;
		first.SetBattle(Battle);
		diamondBlizzard.SetBattle(Battle);
		MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(list)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		Card card = interaction.SelectedCard;
		if (card == first)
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
		if (card == first)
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
