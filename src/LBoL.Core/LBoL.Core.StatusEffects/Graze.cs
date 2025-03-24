using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.Core.StatusEffects;

[UsedImplicitly]
public sealed class Graze : StatusEffect
{
	protected override Keyword Keywords
	{
		get
		{
			if (!(Owner is EnemyUnit))
			{
				return Config.Keywords;
			}
			return Keyword.None;
		}
	}

	public override string UnitEffectName => "GrazeLoop";

	protected override string GetBaseDescription()
	{
		if (!(Owner is EnemyUnit))
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription;
	}

	public void LoseGraze()
	{
		if (IsAutoDecreasing)
		{
			int level = Level - 1;
			Level = level;
			if (Level == 0)
			{
				React(new RemoveStatusEffectAction(this));
			}
		}
		else
		{
			IsAutoDecreasing = true;
		}
	}

	public void Activate()
	{
		int level = Level - 1;
		Level = level;
		if (Level > 0)
		{
			NotifyActivating();
		}
		else
		{
			React(new RemoveStatusEffectAction(this));
		}
	}

	public void BeenAccurate()
	{
		int level = Level - 1;
		Level = level;
		if (Level == 0)
		{
			React(new RemoveStatusEffectAction(this));
		}
	}
}
