using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class RSakuyaUU1 : Card
{
	private bool switchOn;

	private int retainCount;

	protected override int AdditionalDamage
	{
		get
		{
			if (Battle != null)
			{
				return retainCount * Value1;
			}
			return 0;
		}
	}

	public override BattleAction AfterUseAction()
	{
		if (switchOn)
		{
			return new ExileCardAction(this);
		}
		switchOn = false;
		NotifyChanged();
		if (IsExile)
		{
			return new ExileCardAction(this);
		}
		return new MoveCardAction(this, CardZone.Discard);
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.Player.TurnEnded, OnTurnEnded);
		ReactBattleEvent(Battle.EnemyDied, OnEnemyDied);
	}

	private void OnTurnEnded(UnitEventArgs args)
	{
		if (Zone == CardZone.Hand)
		{
			retainCount++;
			DecreaseBaseCost(ManaGroup.Anys(1));
		}
	}

	private IEnumerable<BattleAction> OnEnemyDied(DieEventArgs args)
	{
		if (!Battle.BattleShouldEnd && args.DieSource == this && !args.Unit.HasStatusEffect<Servant>())
		{
			switchOn = true;
			yield return new ApplyStatusEffectAction<Weak>(Battle.Player, 1, Value2);
			yield return new ApplyStatusEffectAction<ExtraTurn>(Battle.Player, 1);
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		EnemyUnit enemy = selector.GetEnemy(Battle);
		yield return AttackAction(enemy);
	}
}
