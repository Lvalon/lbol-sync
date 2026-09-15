using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Opponent;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class Siji : EnemyUnit
{
	private int _reason;

	private int _gunIndex;

	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		_reason = 0;
		_gunIndex = 0;
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		string spellcard = "净颇梨审判";
		Type type = typeof(Reimu);
		switch (GameRun.Player.Id)
		{
		case "Reimu":
			spellcard += " -博丽灵梦-";
			break;
		case "Marisa":
			spellcard += " -雾雨魔理沙-";
			type = typeof(Marisa);
			break;
		case "Sakuya":
			spellcard += " -十六夜咲夜-";
			type = typeof(Sakuya);
			break;
		case "Cirno":
			spellcard += " -琪露诺-";
			type = typeof(Cirno);
			break;
		case "Koishi":
			spellcard += " -古明地恋-";
			type = typeof(Koishi);
			break;
		case "Alice":
			spellcard += " -爱丽丝-";
			type = typeof(Alice);
			break;
		default:
			spellcard += " -博丽灵梦-";
			break;
		}
		yield return PerformAction.Chat(this, "Chat.Siji1".LocalizeWithChar(GameRun), 3f, 0f, 3.2f);
		string str = "Chat.Siji2".LocalizeFormatWithChar(GameRun, Battle.Player.GetName());
		yield return PerformAction.Animation(this, "shoot2");
		yield return PerformAction.Chat(this, str, 3f, 0f, 3.2f);
		yield return PerformAction.Animation(this, "spell");
		yield return PerformAction.Spell(this, spellcard);
		yield return new SpawnEnemyAction(this, type, 2, 0f, 0.3f, isServant: false);
		int count = Battle.Player.Exhibits.Count;
		int value = 1;
		if (count >= 20)
		{
			value = 3;
		}
		else if (count >= 10)
		{
			value = 2;
		}
		yield return new ApplyStatusEffectAction<SijiZui>(this, value);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		int level = GetStatusEffect<SijiZui>().Level;
		yield return AttackMove(GetMove(_gunIndex), "十王审判" + _gunIndex, Damage1 + Damage2 * (level - 1) + _gunIndex, 1, _gunIndex >= 3, "Instant", withSpell: true);
		if (TurnCounter % 3 == 2)
		{
			_reason++;
			if (_reason >= 4)
			{
				_reason = 1;
			}
			yield return new SimpleEnemyMove(Intention.PositiveEffect(), BuffActions());
		}
		if (_gunIndex < 9)
		{
			_gunIndex++;
		}
	}

	private IEnumerable<BattleAction> BuffActions()
	{
		yield return new ApplyStatusEffectAction<SijiZui>(this, (_reason != 3) ? 1 : 2);
		yield return PerformAction.Animation(this, "shoot2");
		string key = ((!GameRun.ExtraFlags.Contains("MystiaSin") || TurnCounter >= 7 || _reason != 1) ? ("Chat.SijiTurn" + _reason) : "Chat.SijiMystia");
		yield return PerformAction.Chat(this, key.LocalizeWithChar(GameRun), 3f);
	}
}
