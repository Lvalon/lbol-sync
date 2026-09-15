using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Enemy;
using LBoL.EntityLib.Exhibits.Adventure;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class Youmu : EnemyUnit
{
	private enum MoveType
	{
		MultiAttack,
		AttackAndAddCard,
		Spell
	}

	private MoveType Next { get; set; }

	private string Move0 => GetSpellCardName(null, 0);

	private string Move1 => GetSpellCardName(1, 2);

	private string SpellCard => GetSpellCardName(3, 4);

	private int AttackCount { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.MultiAttack;
		CountDown = 4;
		AttackCount = 1;
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		if (GameRun.ExtraFlags.Contains("YoumuMooncake"))
		{
			SadinYuebing sadinYuebing = Library.CreateExhibit<SadinYuebing>();
			string content = "Chat.YoumuMooncake".LocalizeFormatWithChar(GameRun, sadinYuebing.GetName());
			yield return PerformAction.Chat(this, content, 3f, 1f);
		}
		else if (GameRun.ExtraFlags.Contains("YoumuTuanzi"))
		{
			yield return PerformAction.Chat(this, "Chat.YoumuTuanzi".LocalizeWithChar(GameRun), 3f, 1f);
		}
		else
		{
			yield return PerformAction.Chat(this, "Chat.Youmu1".LocalizeWithChar(GameRun), 3f, 1f);
		}
		yield return new ApplyStatusEffectAction<LouguanJianSe>(this, 1);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.MultiAttack:
			yield return AttackMove(Move0, Gun1, Damage1, Count1, isAccuracy: false, Gun1, withSpell: true);
			yield return DefendMove(this, null, 0, 0, Defend, cast: false);
			break;
		case MoveType.AttackAndAddCard:
			yield return AttackMove(Move1, Gun2, Damage2, 1, isAccuracy: false, "Instant", withSpell: true);
			yield return AddCardMove(null, Library.CreateCards<Wushuai>(Count2), AddCardZone.Draw);
			break;
		case MoveType.Spell:
			yield return new SimpleEnemyMove(Intention.SpellCard(SpellCard, Damage3, 3, isAccuracy: true), AttackActions(SpellCard, Gun3, Damage3, 3, isAccuracy: true));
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
		if (CountDown <= 0)
		{
			Next = MoveType.Spell;
			CountDown = EnemyMoveRng.NextInt(4, 5);
		}
		else if (AttackCount <= 0)
		{
			Next = MoveType.AttackAndAddCard;
			AttackCount = EnemyMoveRng.NextInt(1, 2);
		}
		else
		{
			Next = MoveType.MultiAttack;
			countDown = AttackCount - 1;
			AttackCount = countDown;
		}
	}
}
