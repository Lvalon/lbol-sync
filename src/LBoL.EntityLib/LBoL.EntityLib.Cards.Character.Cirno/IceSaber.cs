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
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class IceSaber : Card
{
	public override bool DiscardCard => true;

	public override Interaction Precondition()
	{
		List<Card> list = (from c in Battle.HandZone
			where c != this
			where c.Config.Colors.Contains(ManaColor.Blue)
			select c).ToList();
		if (!list.Empty())
		{
			return new SelectHandInteraction(0, list.Count, list);
		}
		return null;
	}

	protected override void SetGuns()
	{
		CardGuns = new Guns(GunName, Value1);
		DeltaValue1 = 0;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		SelectHandInteraction selectHandInteraction = (SelectHandInteraction)precondition;
		if (selectHandInteraction != null)
		{
			DeltaValue1 = selectHandInteraction.SelectedCards.Count;
			yield return new DiscardManyAction(selectHandInteraction.SelectedCards);
		}
		CardGuns = new Guns(GunName, Value1);
		foreach (GunPair gunPair in CardGuns.GunPairs)
		{
			yield return AttackAction(selector, gunPair);
		}
		DeltaValue1 = 0;
		if (!Battle.BattleShouldEnd)
		{
			EnemyUnit selectedEnemy = selector.SelectedEnemy;
			if (selectedEnemy.IsAlive)
			{
				yield return DebuffAction<Cold>(selectedEnemy, 0, 0, 0, 0, startAutoDecreasing: true, 0.1f);
			}
		}
	}
}
