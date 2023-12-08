using System.Linq;
using LBoL.Base;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public class RemoveAllNegativeStatusEffectAction : SimpleAction
{
	private readonly Unit _target;

	private float _occupationTime;

	public override bool IsCanceled => false;

	public RemoveAllNegativeStatusEffectAction(Unit target, float occupationTime = 0.2f)
	{
		_target = target;
		_occupationTime = occupationTime;
	}

	protected override void ResolvePhase()
	{
		React(PerformAction.Sfx("JingHua"));
		React(PerformAction.Effect(_target, "JingHua"));
		foreach (StatusEffect item in _target.StatusEffects.Where((StatusEffect se) => se.Type == StatusEffectType.Negative).ToList())
		{
			React(new RemoveStatusEffectAction(item));
		}
		React(PerformAction.Wait(_occupationTime));
	}
}
