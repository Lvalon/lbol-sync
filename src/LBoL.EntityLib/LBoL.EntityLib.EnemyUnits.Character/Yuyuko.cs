using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Normal;
using LBoL.EntityLib.Exhibits.Adventure;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class Yuyuko : EnemyUnit<IRinView>
{
	private enum MoveType
	{
		Shoot,
		DefendBuff,
		Debuff,
		Summon,
		Spell
	}

	private int _attackWithDebuffTurn;

	private int _shootIndicator;

	private MoveType Next { get; set; }

	private string SpellCard => GetSpellCardName(5, 6);

	private int Vacancy { get; set; }

	private int SummonTurn { get; set; }

	private int DebuffCount { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		if (Difficulty == GameDifficulty.Lunatic)
		{
			Next = MoveType.Shoot;
			CountDown = 1;
			_attackWithDebuffTurn = 3;
		}
		else
		{
			Next = MoveType.Summon;
			CountDown = 2;
			_attackWithDebuffTurn = 4;
		}
		DebuffCount = 2;
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		View?.SetOrb("YuyukoTrail", 0);
		View?.SetOrb("YuyukoTrail", 1);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		if (Difficulty == GameDifficulty.Lunatic)
		{
			foreach (BattleAction item in SummonActions())
			{
				yield return item;
			}
		}
		if (GameRun.ExtraFlags.Contains("YoumuMooncake"))
		{
			SadinYuebing sadinYuebing = Library.CreateExhibit<SadinYuebing>();
			string content = "Chat.YuyukoMooncake".LocalizeFormat(sadinYuebing.GetName());
			yield return PerformAction.Chat(this, content, 3f, 1f);
		}
	}

	private IEnumerable<BattleAction> DefendBuff()
	{
		yield return new EnemyMoveAction(this, GetMove(2));
		bool cast = true;
		foreach (EnemyUnit alife in Battle.EnemyGroup.Alives)
		{
			yield return new CastBlockShieldAction(alife, Defend, 0, BlockShieldType.Normal, cast);
			cast = false;
		}
	}

	private IEnumerable<BattleAction> Buff()
	{
		foreach (EnemyUnit alife in Battle.EnemyGroup.Alives)
		{
			yield return new ApplyStatusEffectAction<Firepower>(alife, Power);
		}
	}

	private IEnumerable<BattleAction> DebuffActions()
	{
		yield return new EnemyMoveAction(this, GetMove(3));
		yield return PerformAction.Animation(this, "shoot3");
		Type typeFromHandle = typeof(Weak);
		PlayerUnit player = Battle.Player;
		int? duration = 3;
		yield return new ApplyStatusEffectAction(typeFromHandle, player, null, duration, null, null, 0f, startAutoDecreasing: false);
		yield return PerformAction.Animation(Battle.Player, "Hit", 0.3f);
		Type typeFromHandle2 = typeof(Fragil);
		PlayerUnit player2 = Battle.Player;
		duration = 3;
		yield return new ApplyStatusEffectAction(typeFromHandle2, player2, null, duration, null, null, 0.3f, startAutoDecreasing: false);
		yield return PerformAction.Animation(Battle.Player, "Hit", 0.3f);
	}

	private IEnumerable<BattleAction> SummonActions()
	{
		yield return new EnemyMoveAction(this, GetMove(4));
		yield return PerformAction.Animation(this, "shoot3", 0.5f);
		int i;
		for (i = 0; i < 2; i++)
		{
			if (Battle.EnemyGroup.Alives.All((EnemyUnit enemy) => enemy.RootIndex != i))
			{
				yield return new SpawnEnemyAction<Wangling>(this, i);
			}
		}
		SummonTurn = 0;
		Vacancy = 4;
	}

	private IEnumerable<BattleAction> SpellActions()
	{
		yield return new EnemyMoveAction(this, SpellCard);
		yield return new DamageAction(this, Battle.Player, DamageInfo.Attack(Damage3), Gun3);
		yield return new ApplyStatusEffectAction(typeof(YuyukoDeath), Battle.Player, 3, null, null, null, 0.2f);
		CountDown = 4;
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.Shoot:
			if (_shootIndicator == 0)
			{
				yield return AttackMove(GetMove(0), Gun1, Damage1, 3, isAccuracy: false, multiGun: false, withSpell: true);
				_shootIndicator = 1;
			}
			else
			{
				yield return AttackMove(GetMove(1), Gun2, Damage2, 2, isAccuracy: false, multiGun: false, withSpell: true);
				_shootIndicator = 0;
			}
			if (TurnCounter > _attackWithDebuffTurn)
			{
				yield return NegativeMove(null, typeof(YuyukoDeath), 1);
			}
			break;
		case MoveType.DefendBuff:
			yield return new SimpleEnemyMove(Intention.Defend().WithMoveName(GetMove(2)), DefendBuff());
			yield return new SimpleEnemyMove(Intention.PositiveEffect(), Buff());
			break;
		case MoveType.Debuff:
			yield return new SimpleEnemyMove(Intention.NegativeEffect().WithMoveName(GetMove(3)), DebuffActions());
			DebuffCount = 5;
			break;
		case MoveType.Summon:
			yield return new SimpleEnemyMove(Intention.Spawn().WithMoveName(GetMove(4)), SummonActions());
			break;
		case MoveType.Spell:
			yield return new SimpleEnemyMove(Intention.SpellCard(SpellCard, Damage3), SpellActions());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		int countDown = CountDown;
		if (countDown == 1 || countDown == 2)
		{
			yield return new SimpleEnemyMove(Intention.CountDown(CountDown));
		}
	}

	protected override void UpdateMoveCounters()
	{
		int countDown = CountDown - 1;
		CountDown = countDown;
		countDown = DebuffCount - 1;
		DebuffCount = countDown;
		int num = Battle.EnemyGroup.Alives.Count();
		int num2 = 3 - num;
		Vacancy -= num2;
		if (CountDown <= 0)
		{
			Next = MoveType.Spell;
			return;
		}
		if (Vacancy <= 0)
		{
			Next = MoveType.Summon;
			return;
		}
		countDown = SummonTurn + 1;
		SummonTurn = countDown;
		Next = (SummonTurn % 3) switch
		{
			1 => (DebuffCount <= 0) ? MoveType.Debuff : MoveType.Shoot, 
			2 => (num >= 2) ? MoveType.DefendBuff : MoveType.Shoot, 
			_ => MoveType.Shoot, 
		};
	}
}
