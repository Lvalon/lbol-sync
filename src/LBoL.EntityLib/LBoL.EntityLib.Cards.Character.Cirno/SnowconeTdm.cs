using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class SnowconeTdm : Card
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
		EnemyUnit customer = selector.SelectedEnemy;
		bool paid = customer.HasStatusEffect<PaidTdm>();
		yield return AttackAction(selector);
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
		if (!paid)
		{
			yield return new GainMoneyAction(Value1);
			if (customer.IsAlive)
			{
				yield return DebuffAction<PaidTdm>(customer);
			}
		}
	}
}
