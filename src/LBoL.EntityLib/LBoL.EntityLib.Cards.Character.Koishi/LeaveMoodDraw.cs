using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class LeaveMoodDraw : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new DrawManyCardAction(Value1);
		Mood mood = (Mood)Battle.Player.StatusEffects.FirstOrDefault((StatusEffect se) => se is Mood);
		if (mood != null)
		{
			yield return new RemoveStatusEffectAction(mood);
			yield return new MoodChangeAction(Battle.Player, mood, null);
		}
	}
}
