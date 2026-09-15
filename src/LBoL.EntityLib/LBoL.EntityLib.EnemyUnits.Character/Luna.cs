using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class Luna : LightFairy
{
	protected override IEnumerable<BattleAction> LightActions()
	{
		yield return new EnemyMoveAction(this, LightMove);
		yield return PerformAction.Animation(this, "shoot3", 0.5f);
		yield return new AddCardsToDiscardAction(Library.CreateCard<Yueguang>());
	}

	protected override IEnumerable<BattleAction> SpellActions()
	{
		yield return PerformAction.Spell(this, "寂静之月");
		yield return new EnemyMoveAction(this, SpellCard);
		bool anime = true;
		foreach (EnemyUnit enemy in AllAliveEnemies)
		{
			int? level = Count1;
			bool startAutoDecreasing = enemy.RootIndex <= RootIndex;
			yield return new ApplyStatusEffectAction<Graze>(enemy, level, null, null, null, 0f, startAutoDecreasing);
			yield return new CastBlockShieldAction(this, enemy, 0, Defend, BlockShieldType.Normal, anime);
			anime = false;
		}
		yield return PerformAction.Chat(this, "Chat.LunaSpell".LocalizeWithChar(GameRun), 2.5f, 0.2f);
	}
}
