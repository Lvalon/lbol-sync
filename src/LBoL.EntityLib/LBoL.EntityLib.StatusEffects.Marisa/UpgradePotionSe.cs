using System.Collections.Generic;
using System.Linq;
using LBoL.Core;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Character.Marisa;

namespace LBoL.EntityLib.StatusEffects.Marisa;

public sealed class UpgradePotionSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.Player.TurnEnding, OnPlayerTurnEnding);
	}

	private void OnPlayerTurnEnding(UnitEventArgs args)
	{
		List<Potion> list = Battle.DrawZone.OfType<Potion>().ToList();
		list.AddRange(Battle.DiscardZone.OfType<Potion>());
		if (list.Count <= 0)
		{
			return;
		}
		NotifyActivating();
		foreach (Potion item in list)
		{
			item.DeltaDamage += Level;
		}
	}
}
