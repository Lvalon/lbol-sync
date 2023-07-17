using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Character.Cirno;

namespace LBoL.EntityLib.StatusEffects.Cirno;

[UsedImplicitly]
public sealed class FrozenThroneSe : StatusEffect
{
	[UsedImplicitly]
	public ManaGroup Mana => ManaGroup.Empty;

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
		return new AddCardsToHandAction(Library.CreateCards<Ice>(Level, upgraded: true));
	}
}
