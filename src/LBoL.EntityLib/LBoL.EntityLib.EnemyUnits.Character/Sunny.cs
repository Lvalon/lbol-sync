using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class Sunny : LightFairy
{
	protected override void OnEnterBattle(BattleController battle)
	{
		base.OnEnterBattle(battle);
		LightFairy item = null;
		LightFairy item2 = null;
		foreach (LightFairy allAliveEnemy in AllAliveEnemies)
		{
			if (!(allAliveEnemy is Luna))
			{
				if (allAliveEnemy is Star)
				{
					item2 = allAliveEnemy;
				}
			}
			else
			{
				item = allAliveEnemy;
			}
		}
		List<LightFairy> list = new List<LightFairy> { this, item, item2 };
		list.Shuffle(EnemyMoveRng);
		list[0].Spell();
		if (Difficulty == GameDifficulty.Lunatic)
		{
			list[1].Spell();
		}
		else
		{
			list[1].Light();
		}
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		EnemyUnit luna = null;
		EnemyUnit star = null;
		foreach (EnemyUnit allAliveEnemy in AllAliveEnemies)
		{
			if (!(allAliveEnemy is Luna))
			{
				if (allAliveEnemy is Star)
				{
					star = allAliveEnemy;
				}
			}
			else
			{
				luna = allAliveEnemy;
			}
		}
		if (GameRun.Mode != GameMode.StoryMode)
		{
			string content = ((!(Random.Range(0f, 1f) > 0.5f)) ? "Chat.Sunny2".LocalizeWithChar(GameRun) : "Chat.Sunny1".LocalizeFormatWithChar(GameRun, Battle.Player.GetName()));
			yield return PerformAction.Chat(this, content, 3.2f, 0.5f);
			yield return PerformAction.Chat(luna, "Chat.Luna".LocalizeWithChar(GameRun), 2f, 4f);
			yield return PerformAction.Chat(star, "Chat.Star".LocalizeWithChar(GameRun), 2f, 4f);
		}
	}
}
