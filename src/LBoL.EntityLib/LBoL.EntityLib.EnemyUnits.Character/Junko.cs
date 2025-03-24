using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Enemy;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class Junko : EnemyUnit
{
	private enum MoveType
	{
		Start,
		MultiShoot,
		Lunatic,
		Defend,
		Lily
	}

	private bool _spelled;

	private int _junkoColorLevel;

	private MoveType Next { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return new ApplyStatusEffectAction<JunkoPurify>(this, 1);
		_junkoColorLevel = 1;
		PlayerUnit player = Battle.Player;
		int? level = 1;
		int? count = 0;
		yield return new ApplyStatusEffectAction<JunkoColor>(player, level, null, count);
		foreach (BattleAction item in StartActions())
		{
			yield return item;
		}
		Next = MoveType.MultiShoot;
		CountDown = 2;
	}

	private IEnumerable<BattleAction> StartActions()
	{
		yield return PerformAction.Spell(this, "掌上的纯光");
		yield return PerformAction.Animation(this, "spell");
		yield return PerformAction.Gun(this, Battle.Player, "Junko3", 1f);
		yield return new AddCardsToDiscardAction(Library.CreateCards<Chunguang>(Count1), AddCardsType.OneByOne);
	}

	private IEnumerable<BattleAction> DefendFirst()
	{
		yield return new EnemyMoveAction(this, GetSpellCardName(null, 3));
		yield return new CastBlockShieldAction(this, 0, Defend);
	}

	private IEnumerable<BattleAction> NegativeSecond()
	{
		yield return PerformAction.Gun(this, Battle.Player, "Junko3B", 0.5f);
		int junkoColorLevel = _junkoColorLevel;
		if (junkoColorLevel < 3)
		{
			switch (junkoColorLevel)
			{
			case 1:
			{
				Type typeFromHandle3 = typeof(Weak);
				PlayerUnit player3 = Battle.Player;
				int? duration = 2;
				yield return new ApplyStatusEffectAction(typeFromHandle3, player3, null, duration, null, null, 0f, startAutoDecreasing: false);
				yield return PerformAction.Animation(Battle.Player, "Hit", 0.3f);
				break;
			}
			case 2:
			{
				Type typeFromHandle = typeof(Weak);
				PlayerUnit player = Battle.Player;
				int? duration = 2;
				yield return new ApplyStatusEffectAction(typeFromHandle, player, null, duration, null, null, 0f, startAutoDecreasing: false);
				yield return PerformAction.Animation(Battle.Player, "Hit", 0.3f);
				Type typeFromHandle2 = typeof(Fragil);
				PlayerUnit player2 = Battle.Player;
				duration = 2;
				yield return new ApplyStatusEffectAction(typeFromHandle2, player2, null, duration, null, null, 0.3f, startAutoDecreasing: false);
				yield return PerformAction.Animation(Battle.Player, "Hit", 0.3f);
				break;
			}
			}
		}
		else
		{
			Type typeFromHandle4 = typeof(Weak);
			PlayerUnit player4 = Battle.Player;
			int? duration = 2;
			yield return new ApplyStatusEffectAction(typeFromHandle4, player4, null, duration, null, null, 0f, startAutoDecreasing: false);
			yield return PerformAction.Animation(Battle.Player, "Hit", 0.3f);
			Type typeFromHandle5 = typeof(Fragil);
			PlayerUnit player5 = Battle.Player;
			duration = 2;
			yield return new ApplyStatusEffectAction(typeFromHandle5, player5, null, duration, null, null, 0.3f, startAutoDecreasing: false);
			yield return PerformAction.Animation(Battle.Player, "Hit", 0.3f);
			Type typeFromHandle6 = typeof(Vulnerable);
			PlayerUnit player6 = Battle.Player;
			duration = 2;
			yield return new ApplyStatusEffectAction(typeFromHandle6, player6, null, duration, null, null, 0.3f, startAutoDecreasing: false);
			yield return PerformAction.Animation(Battle.Player, "Hit", 0.3f);
		}
	}

	private IEnumerable<BattleAction> LilyActions()
	{
		yield return new EnemyMoveAction(this, GetSpellCardName(null, 2));
		foreach (BattleAction item in AttackActions(null, Gun3, Damage3, 2, isAccuracy: true, "InstantSpeed.3"))
		{
			yield return item;
		}
		yield return new ApplyStatusEffectAction<JunkoLily>(this, Count2);
		CountDown = 4;
		_spelled = true;
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.Start:
			yield return new SimpleEnemyMove(Intention.SpellCard(GetSpellCardName(null, 0)), StartActions());
			break;
		case MoveType.MultiShoot:
			yield return AttackMove(GetSpellCardName(null, 1), Gun1, Damage1, 6, isAccuracy: false, "Instant", withSpell: true);
			break;
		case MoveType.Lunatic:
			yield return AttackMove(GetSpellCardName(null, 4), Gun2, Damage2, 3, isAccuracy: false, "Instant", withSpell: true);
			yield return AddCardMove(null, Library.CreateCards<LBoL.EntityLib.Cards.Enemy.Lunatic>(2), AddCardZone.Hand);
			break;
		case MoveType.Defend:
			yield return new SimpleEnemyMove(Intention.Defend().WithMoveName(GetSpellCardName(null, 3)), DefendFirst());
			yield return ClearMove(0.3f);
			yield return new SimpleEnemyMove(Intention.NegativeEffect(), NegativeSecond());
			break;
		case MoveType.Lily:
			yield return new SimpleEnemyMove(Intention.SpellCard(GetSpellCardName(null, 2), Damage3, 2, isAccuracy: true), LilyActions());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		if (CountDown == 1)
		{
			yield return new SimpleEnemyMove(Intention.CountDown(CountDown));
		}
	}

	protected override void UpdateMoveCounters()
	{
		int countDown = CountDown - 1;
		CountDown = countDown;
		countDown = CountDown;
		MoveType next;
		if (countDown <= 0)
		{
			next = MoveType.Lily;
		}
		else
		{
			next = ((countDown == 1) ? MoveType.Lunatic : ((countDown != 2 || !_spelled) ? MoveType.MultiShoot : MoveType.Defend));
		}
		Next = next;
	}

	public IEnumerable<BattleAction> JunkoColorActions(int level)
	{
		yield return new ApplyStatusEffectAction<Firepower>(this, (level - _junkoColorLevel) * Power);
		_junkoColorLevel = level;
	}
}
