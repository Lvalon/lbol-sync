using System.Collections.Generic;
using System.Linq;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Character.Cirno;

namespace LBoL.EntityLib.Cards.Neutral.Green;

public sealed class YouxiangMoonSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnStarted, OnOwnerTurnStarted);
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			yield return TakeEffect();
		}
	}

	public BattleAction TakeEffect()
	{
		NotifyActivating();
		List<SummerFlower> list = Library.CreateCards<SummerFlower>(Level).ToList();
		foreach (SummerFlower item in list)
		{
			item.IsEthereal = true;
		}
		return new AddCardsToHandAction(list);
	}
}
