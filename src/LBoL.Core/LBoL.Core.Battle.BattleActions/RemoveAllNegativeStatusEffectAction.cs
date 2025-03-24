using System.Linq;
using LBoL.Base;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public class RemoveAllNegativeStatusEffectAction : SimpleAction
{
	private readonly Unit _target;

	private readonly float _waitTime;

	public override bool IsCanceled => false;

	public RemoveAllNegativeStatusEffectAction(Unit target, float waitTime = 0.2f)
	{
		_target = target;
		_waitTime = waitTime;
	}

	protected override void ResolvePhase()
	{
		React(PerformAction.Sfx("JingHua"));
		React(PerformAction.Effect(_target, "JingHua"));
		foreach (StatusEffect item in _target.StatusEffects.Where((StatusEffect se) => se.Type == StatusEffectType.Negative).ToList())
		{
			React(new RemoveStatusEffectAction(item));
		}
		React(PerformAction.Wait(_waitTime));
	}
}
