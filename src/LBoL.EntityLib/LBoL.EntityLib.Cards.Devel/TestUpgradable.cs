using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Devel;

[UsedImplicitly]
public sealed class TestUpgradable : Card
{
	public override bool CanUpgrade => true;

	public override bool IsUpgraded
	{
		get
		{
			int? upgradeCounter = UpgradeCounter;
			if (upgradeCounter.HasValue)
			{
				return upgradeCounter.GetValueOrDefault() > 0;
			}
			return false;
		}
	}

	public override DamageInfo Damage => DamageInfo.Attack(2 * (UpgradeCounter.GetValueOrDefault() + 1));

	public override void Initialize()
	{
		base.Initialize();
		UpgradeCounter = 0;
	}

	public override void Upgrade()
	{
		int? upgradeCounter = UpgradeCounter + 1;
		UpgradeCounter = upgradeCounter;
		ProcessKeywordUpgrade();
		CostChangeInUpgrading();
		NotifyChanged();
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector, Damage);
	}
}
