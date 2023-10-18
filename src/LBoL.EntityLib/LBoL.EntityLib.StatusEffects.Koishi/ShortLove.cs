using LBoL.Core;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class ShortLove : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		GameRun.BasicCardIncrease += Level;
		HandleOwnerEvent(Battle.CardUsed, OnCardUsed);
	}

	public override bool Stack(StatusEffect other)
	{
		GameRun.BasicCardIncrease += other.Level;
		return base.Stack(other);
	}

	protected override void OnRemoved(Unit unit)
	{
		GameRun.BasicCardIncrease -= Level;
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		if (args.Card.IsBasic)
		{
			React(new RemoveStatusEffectAction(this));
		}
	}
}
