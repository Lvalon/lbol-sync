using JetBrains.Annotations;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Green;

[UsedImplicitly]
public sealed class YuyukoSing : Card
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

	protected override int AdditionalDamage
	{
		get
		{
			int? upgradeCounter = UpgradeCounter;
			if (!upgradeCounter.HasValue || upgradeCounter.GetValueOrDefault() <= 0)
			{
				return 0;
			}
			return UpgradeCounter.Value * (UpgradeCounter.Value + 5);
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
}
