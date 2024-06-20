using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public sealed class FastAttack : StatusEffect
{
	private bool _active;

	private string ExtraDescription => LocalizeProperty("ExtraDescription", decorated: true);

	protected override string GetBaseDescription()
	{
		if (!_active)
		{
			return ExtraDescription;
		}
		return base.GetBaseDescription();
	}

	protected override void OnAdded(Unit unit)
	{
		_active = true;
		HandleOwnerEvent(Owner.TurnEnded, (UnitEventArgs _) =>
		{
			_active = true;
		});
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (!Battle.BattleShouldEnd && Battle.Player.IsInTurn && _active)
		{
			_active = false;
			NotifyActivating();
			string gunName = ((Level >= 15) ? "鸦天狗触发B" : "鸦天狗触发");
			DamageAction damageaction = new DamageAction(Owner, Battle.Player, DamageInfo.Attack(Level), gunName);
			yield return damageaction;
			yield return new StatisticalTotalDamageAction(new DamageAction[1] { damageaction });
		}
	}
}
