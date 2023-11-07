using System.Collections.Generic;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Neutral.Colorless.YijiSkills;

public sealed class YijiFirepower : OptionCard
{
	public override IEnumerable<BattleAction> TakeEffectActions()
	{
		yield return BuffAction<TempFirepower>(Value1);
		Card[] array = Battle.RollCards(new CardWeightTable(RarityWeightTable.OnlyCommon, OwnerWeightTable.Valid, CardTypeWeightTable.OnlyAttack), Value2);
		if (array.Length != 0)
		{
			Card[] array2 = array;
			foreach (Card obj in array2)
			{
				obj.IsExile = true;
				obj.IsEthereal = true;
				obj.IsPurified = true;
			}
			yield return new AddCardsToHandAction(array);
		}
	}
}
