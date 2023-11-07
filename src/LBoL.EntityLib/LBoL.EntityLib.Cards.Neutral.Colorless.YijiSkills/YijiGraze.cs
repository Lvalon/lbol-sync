using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Neutral.Colorless.YijiSkills;

[UsedImplicitly]
public sealed class YijiGraze : OptionCard
{
	public override IEnumerable<BattleAction> TakeEffectActions()
	{
		yield return BuffAction<Graze>(Value1);
		yield return new DrawManyCardAction(Value2);
	}
}
