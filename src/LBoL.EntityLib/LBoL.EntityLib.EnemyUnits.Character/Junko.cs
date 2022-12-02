using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Other.Enemy;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class Junko : EnemyUnit
{
	private enum MoveType
	{
		Start,
		MultiShoot,
		ShootAccuracy,
		Buff
	}

	private MoveType Next { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.Start;
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return new ApplyStatusEffectAction<JunkoPurify>(this, 1);
	}

	private IEnumerable<BattleAction> StartActions()
	{
		yield return PerformAction.Spell(this, "掌上的纯光");
		yield return PerformAction.Animation(this, "skill1");
		yield return PerformAction.Gun(this, Battle.Player, "Junko3", 1f);
		yield return new AddCardsToDiscardAction(Library.CreateCards<Chunguang>(Count1));
	}

	private IEnumerable<BattleAction> BuffAndClear()
	{
		yield return new EnemyMoveAction(this, GetSpellCardName(null, 3));
		yield return PerformAction.Animation(this, "skill1");
		yield return PerformAction.Gun(this, Battle.Player, "Junko3B", 1f);
		yield return new ApplyStatusEffectAction<Firepower>(this, 2);
		yield return PerformAction.Sfx("JingHua");
		List<StatusEffect> list = StatusEffects.Where((StatusEffect se) => se.Type == StatusEffectType.Negative).ToList();
		foreach (StatusEffect item in list)
		{
			yield return new RemoveStatusEffectAction(item);
		}
		if (Difficulty == GameDifficulty.Lunatic)
		{
			yield return new ApplyStatusEffectAction<JunkoPurify>(this, 1);
		}
		else
		{
			yield return new AddCardsToDiscardAction(Library.CreateCards<Chunguang>(1));
		}
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.Start:
			yield return new SimpleEnemyMove(Intention.SpellCard(GetSpellCardName(null, 0)), StartActions());
			break;
		case MoveType.MultiShoot:
			yield return AttackMove(GetSpellCardName(null, 1), Gun1, Damage1, 6, isAccuracy: false, multiGun: false, withSpell: true);
			break;
		case MoveType.ShootAccuracy:
			yield return AttackMove(GetSpellCardName(null, 2), Gun2, Damage2, 1, isAccuracy: true, multiGun: false, withSpell: true);
			break;
		case MoveType.Buff:
			yield return new SimpleEnemyMove(Intention.PositiveEffect().WithMoveName(GetSpellCardName(null, 3)), BuffAndClear());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	protected override void UpdateMoveCounters()
	{
		switch (TurnCounter % 3)
		{
		case 1:
			Next = MoveType.MultiShoot;
			break;
		case 2:
			Next = MoveType.ShootAccuracy;
			break;
		case 0:
			Next = MoveType.Buff;
			break;
		}
	}
}
