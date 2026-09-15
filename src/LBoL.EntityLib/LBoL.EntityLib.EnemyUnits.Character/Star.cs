using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.Cards.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class Star : LightFairy
{
	protected override int AttackTimes => 2;

	protected override IEnumerable<BattleAction> LightActions()
	{
		yield return new EnemyMoveAction(this, LightMove);
		yield return PerformAction.Animation(this, "shoot3");
		yield return new AddCardsToDiscardAction(Library.CreateCards<Xingguang>(2));
	}

	protected override IEnumerable<BattleAction> SpellActions()
	{
		yield return PerformAction.Spell(this, "定位之星");
		yield return new EnemyMoveAction(this, SpellCard);
		yield return PerformAction.Animation(this, "shoot3", 0.3f);
		yield return new ApplyStatusEffectAction<LockedOn>(Battle.Player, Count1, null, null, null, 0f, startAutoDecreasing: false);
		yield return PerformAction.Animation(Battle.Player, "Hit", 0.3f);
		yield return PerformAction.Chat(this, "Chat.StarSpell".LocalizeWithChar(GameRun), 2.5f, 0.2f);
	}
}
