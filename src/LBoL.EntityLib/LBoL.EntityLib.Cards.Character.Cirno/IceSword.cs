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

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class IceSword : Card
{
	public override Interaction Precondition()
	{
		List<Card> list = (from c in Battle.HandZone
			where c != this
			where c.IsRetain
			select c).ToList();
		if (!list.Empty())
		{
			return new SelectHandInteraction(0, list.Count, list);
		}
		return null;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		IReadOnlyList<Card> readOnlyList = ((SelectHandInteraction)precondition)?.SelectedCards;
		if (readOnlyList != null)
		{
			int count = readOnlyList.Count;
			DeltaDamage += count * Value1;
			yield return new DiscardManyAction(readOnlyList);
		}
		yield return AttackAction(selector);
	}
}
