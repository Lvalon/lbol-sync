using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class Chaowo : StatusEffect
{
	private bool _cardUsed;

	[UsedImplicitly]
	public ManaGroup Mana { get; set; } = ManaGroup.Philosophies(3);

	public override string UnitEffectName => "ChaowoLoop";

	protected override void OnAdded(Unit unit)
	{
		Benwo statusEffect = unit.GetStatusEffect<Benwo>();
		if (statusEffect != null)
		{
			React(new RemoveStatusEffectAction(statusEffect));
		}
		Dunwu statusEffect2 = unit.GetStatusEffect<Dunwu>();
		if (statusEffect2 != null)
		{
			React(new RemoveStatusEffectAction(statusEffect2));
		}
	}

	protected override void OnRemoved(Unit unit)
	{
		if (!Battle.BattleShouldEnd)
		{
			React(new GainManaAction(Mana));
		}
	}
}
