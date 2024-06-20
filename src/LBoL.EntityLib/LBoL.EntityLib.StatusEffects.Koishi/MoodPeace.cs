using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

[UsedImplicitly]
public sealed class MoodPeace : Mood
{
	[UsedImplicitly]
	public ManaGroup Mana => ManaGroup.Philosophies(3);

	public override string UnitEffectName => "ChaowoLoop";

	protected override void OnRemoving(Unit unit)
	{
		React(new GainManaAction(Mana));
	}
}
