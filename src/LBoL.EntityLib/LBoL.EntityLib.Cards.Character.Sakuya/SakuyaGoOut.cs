using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class SakuyaGoOut : Card
{
	public override bool DiscardCard => true;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new DrawManyCardAction(Value1);
		if (!Battle.BattleShouldEnd)
		{
			if (Battle.HandZone.Count > Value1)
			{
				SelectHandInteraction interaction = new SelectHandInteraction(Value1, Value1, Battle.HandZone)
				{
					Source = this
				};
				yield return new InteractionAction(interaction);
				yield return new DiscardManyAction(interaction.SelectedCards);
			}
			else
			{
				yield return new DiscardManyAction(Battle.HandZone);
			}
			yield return new GainManaAction(Mana);
		}
	}
}
