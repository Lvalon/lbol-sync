using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class MindPeace : StatusEffect
{
	[UsedImplicitly]
	public ManaGroup Mana { get; set; } = ManaGroup.Philosophies(2);

	public override string UnitEffectName => "ChaowoLoop";

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.AllEnemyTurnStarted, (GameEventArgs _) =>
		{
			React(new RemoveStatusEffectAction(this));
		});
		if (unit.TryGetStatusEffect<MindPassion>(out var statusEffect))
		{
			React(new RemoveStatusEffectAction(statusEffect));
		}
		if (unit.TryGetStatusEffect<MindEnlight>(out var statusEffect2))
		{
			React(new RemoveStatusEffectAction(statusEffect2));
		}
	}

	protected override void OnRemoving(Unit unit)
	{
		if (!Battle.BattleShouldEnd)
		{
			React(new GainManaAction(Mana));
		}
		base.OnRemoving(unit);
	}
}
