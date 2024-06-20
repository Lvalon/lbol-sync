using LBoL.Core;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class BenwoTouyingSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(unit.StatusEffectAdded, OnOwnerStatusEffectAdded);
	}

	private void OnOwnerStatusEffectAdded(StatusEffectApplyEventArgs args)
	{
		if (args.Effect is MoodPassion)
		{
			Card[] array = Battle.RollCardsWithoutManaLimit(new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.AllOnes, CardTypeWeightTable.CanBeLoot), Level);
			Card[] array2 = array;
			foreach (Card obj in array2)
			{
				obj.FreeCost = true;
				obj.IsExile = true;
			}
			React(new AddCardsToHandAction(array));
		}
	}
}
