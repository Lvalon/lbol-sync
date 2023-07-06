using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Green;

[UsedImplicitly]
public sealed class YuyukoSing : Card
{
	public override bool CanUpgrade => UpgradeCounter < 99;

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

	protected override int AdditionalDamage
	{
		get
		{
			int? upgradeCounter = UpgradeCounter;
			if (!upgradeCounter.HasValue || upgradeCounter.GetValueOrDefault() <= 0)
			{
				return 0;
			}
			return (UpgradeCounter.Value + 5) * UpgradeCounter.Value;
		}
	}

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
		int? upgradeCounter = UpgradeCounter;
		int val = ((upgradeCounter.HasValue && upgradeCounter.GetValueOrDefault() > 0) ? UpgradeCounter.Value : 0);
		string gunName = "蝶之羽风" + Math.Min(val, 4);
		yield return AttackAction(selector, gunName);
	}
}
