using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

public sealed class StopTimeSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.ManaLosing, OnManaLosing);
	}

	private void OnManaLosing(ManaEventArgs args)
	{
		if (args.Cause == ActionCause.TurnEnd)
		{
			ManaColor[] array = args.Value.EnumerateComponents().SampleManyOrAll(Level, GameRun.BattleRng);
			if (!array.Empty())
			{
				NotifyActivating();
				args.Value -= ManaGroup.FromComponents(array);
				args.AddModifier(this);
			}
		}
	}
}
