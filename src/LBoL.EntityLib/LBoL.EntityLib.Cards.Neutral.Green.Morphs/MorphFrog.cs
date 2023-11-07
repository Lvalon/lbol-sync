using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle;

namespace LBoL.EntityLib.Cards.Neutral.Green.Morphs;

[UsedImplicitly]
public sealed class MorphFrog : OptionCard
{
	public override IEnumerable<BattleAction> TakeEffectActions()
	{
		GameRun.GainMaxHp(Value1);
		yield break;
	}
}
