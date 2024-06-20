using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Character.Koishi.Inspirations;

namespace LBoL.EntityLib.StatusEffects.Koishi;

[UsedImplicitly]
public sealed class InspirationSe : StatusEffect
{
	public override IEnumerable<BattleAction> StackAction(Unit targetOwner, int targetLevel)
	{
		yield return new AddCardsToDrawZoneAction(Library.CreateCards<InspirationCard>(TriggerLevel), DrawZoneTarget.Random);
		yield return new ApplyStatusEffectAction<MoodEnlight>(targetOwner, targetLevel);
	}
}
