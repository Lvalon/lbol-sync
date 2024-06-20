using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class IceLaser : Card
{
	private List<Unit> _coldingEnemies;

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.Player.DamageDealt, OnPlayerDamageDealt);
		_coldingEnemies = new List<Unit>();
	}

	private void OnPlayerDamageDealt(DamageEventArgs args)
	{
		if (args.ActionSource == this && !args.DamageInfo.IsGrazed)
		{
			Unit target = args.Target;
			_coldingEnemies.Add(target);
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		if (_coldingEnemies.Count > 0)
		{
			foreach (Unit coldingEnemy in _coldingEnemies)
			{
				if (coldingEnemy.IsAlive)
				{
					yield return DebuffAction<Cold>(coldingEnemy, 0, 0, 0, 0, startAutoDecreasing: true, 0.03f);
				}
			}
			_coldingEnemies.Clear();
		}
		EnemyUnit target = Battle.AllAliveEnemies.Where((EnemyUnit enemy) => enemy != selector.SelectedEnemy).SampleOrDefault(GameRun.BattleRng);
		if (target == null)
		{
			yield break;
		}
		Card card = Battle.DrawZone.LastOrDefault();
		if (card == null)
		{
			yield break;
		}
		yield return PerformAction.ViewCard(card);
		if (!card.Config.Colors.Contains(ManaColor.Blue))
		{
			yield break;
		}
		yield return AttackAction(target);
		if (Battle.BattleShouldEnd || _coldingEnemies.Count <= 0)
		{
			yield break;
		}
		foreach (Unit coldingEnemy2 in _coldingEnemies)
		{
			if (coldingEnemy2.IsAlive)
			{
				yield return DebuffAction<Cold>(coldingEnemy2, 0, 0, 0, 0, startAutoDecreasing: true, 0.03f);
			}
		}
		_coldingEnemies.Clear();
	}
}
