using JetBrains.Annotations;

namespace LBoL.Core.StatusEffects;

[UsedImplicitly]
public sealed class MirrorImage : StatusEffect
{
	public const float LootRate = 0.25f;

	public override string UnitEffectName => "MirrorImage";
}
