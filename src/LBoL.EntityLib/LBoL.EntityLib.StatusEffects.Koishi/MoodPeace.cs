using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

[UsedImplicitly]
public sealed class MoodPeace : Mood
{
	[UsedImplicitly]
	public ManaGroup Mana
	{
		get
		{
			if (Owner == null || !Owner.HasStatusEffect<UpgradePeace>())
			{
				return ManaGroup.Philosophies(3);
			}
			return ManaGroup.Philosophies(4);
		}
	}

	public override string UnitEffectName => "ChaowoLoop";

	protected override void OnRemoving(Unit unit)
	{
		BattleController battle = Battle;
		if (battle != null && !battle.BattleShouldEnd)
		{
			React(new GainManaAction(Mana));
		}
	}
}
