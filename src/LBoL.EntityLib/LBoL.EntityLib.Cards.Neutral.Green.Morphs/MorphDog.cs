using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Neutral.Green.Morphs;

[UsedImplicitly]
public sealed class MorphDog : OptionCard
{
	public override IEnumerable<BattleAction> TakeEffectActions()
	{
		yield return BuffAction<Firepower>(Value1);
	}
}
