using LBoL.Core;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Character.Koishi;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class ChaowoAbilitySe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.Player.StatusEffectRemoved, OnStatusEffectRemoved);
	}

	private void OnStatusEffectRemoved(StatusEffectEventArgs args)
	{
		if (!(args.Effect is ChaowoAbilitySe))
		{
			return;
		}
		for (int i = 0; i < Level; i++)
		{
			if (Battle.GameRun.BattleRng.NextInt(0, 1) == 0)
			{
				React(new AddCardsToHandAction(Library.CreateCards<BecomeBenwo>(1)));
			}
			else
			{
				React(new AddCardsToHandAction(Library.CreateCards<BecomeDunwu>(1)));
			}
		}
	}
}
