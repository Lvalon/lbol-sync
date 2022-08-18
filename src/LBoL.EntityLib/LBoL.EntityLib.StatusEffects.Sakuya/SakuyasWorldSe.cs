using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

[UsedImplicitly]
public sealed class SakuyasWorldSe : StatusEffect
{
	public ManaGroup ManaA => ManaGroup.Anys(Level);

	public ManaGroup ManaABrief => ManaGroup.Anys(1);

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.Player.TurnStarted, OnTurnStarted);
	}

	private void OnTurnStarted(UnitEventArgs args)
	{
		if (!Battle.Player.IsExtraTurn)
		{
			return;
		}
		foreach (Card item in Battle.HandZone)
		{
			item.SetBaseCost((ManaGroup.Anys(item.Cost.Amount) - ManaGroup.Anys(Level)).Corrected);
		}
	}
}
