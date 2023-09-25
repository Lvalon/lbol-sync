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
	private int reason;

	private int gunIndex;

	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		reason = 0;
		gunIndex = 0;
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
		yield return PerformAction.Chat(this, "Chat.Siji1".Localize(), 3f, 0f, 3.2f);
		string str = "Chat.Siji2".LocalizeFormat(Battle.Player.GetName());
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
		yield return AttackMove(GetMove(gunIndex), "十王审判" + gunIndex, Damage1 + Damage2 * (level - 1) + gunIndex, 1, gunIndex >= 3, multiGun: false, withSpell: true);
		if (TurnCounter % 3 == 2)
		{
			reason++;
			if (reason >= 4)
			{
				reason = 1;
			}
			yield return new SimpleEnemyMove(Intention.PositiveEffect(), BuffActions());
		}
		if (gunIndex < 9)
		{
			gunIndex++;
		}
	}

	private IEnumerable<BattleAction> BuffActions()
	{
		yield return new ApplyStatusEffectAction<SijiZui>(this, (reason != 3) ? 1 : 2);
		yield return PerformAction.Animation(this, "shoot2");
		string key = ((!GameRun.ExtraFlags.Contains("MystiaSin") || TurnCounter >= 7 || reason != 1) ? ("Chat.SijiTurn" + reason) : "Chat.SijiMystia");
		yield return PerformAction.Chat(this, key.Localize(), 3f);
	}
}
