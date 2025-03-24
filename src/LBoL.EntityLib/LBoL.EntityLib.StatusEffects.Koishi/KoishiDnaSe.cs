using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Character.Koishi;
using UnityEngine;

namespace LBoL.EntityLib.StatusEffects.Koishi;

[UsedImplicitly]
public sealed class KoishiDnaSe : StatusEffect
{
	[UsedImplicitly]
	public ManaGroup Mana => ManaGroup.Anys(1);

	protected override void OnAdded(Unit unit)
	{
		if (!(unit is PlayerUnit))
		{
			Debug.LogError(DebugName + " should not apply to non-player unit.");
		}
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
		List<KoishiDnaAttack> list = Library.CreateCards<KoishiDnaAttack>(Level).ToList();
		foreach (KoishiDnaAttack item in list)
		{
			item.IsEthereal = true;
			item.IsExile = true;
		}
		return new AddCardsToHandAction(list);
	}
}
