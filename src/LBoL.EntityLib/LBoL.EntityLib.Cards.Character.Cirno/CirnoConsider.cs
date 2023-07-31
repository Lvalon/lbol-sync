using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class CirnoConsider : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<CirnoConsider> list = Library.CreateCards<CirnoConsider>(2, IsUpgraded).ToList();
		CirnoConsider first = list[0];
		CirnoConsider cirnoConsider = list[1];
		first.ShowWhichDescription = 1;
		cirnoConsider.ShowWhichDescription = 2;
		first.SetBattle(Battle);
		cirnoConsider.SetBattle(Battle);
		MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(list)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		if (interaction.SelectedCard == first)
		{
			yield return DefenseAction();
		}
		else
		{
			yield return new DrawManyCardAction(Value1);
		}
	}
}
