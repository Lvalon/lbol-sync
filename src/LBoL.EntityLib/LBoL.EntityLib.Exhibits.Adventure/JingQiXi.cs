using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Attributes;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Adventure;

[UsedImplicitly]
public sealed class JingQiXi : Exhibit
{
	[UsedImplicitly]
	[LocalizeProperty(IsDecorated = true)]
	internal string ExtraDescription { get; set; }

	private ManaGroup ManaLost { get; set; }

	[UsedImplicitly]
	public ManaGroup ManaGain => ManaLost * 2;

	private ManaColor LostManaColor { get; set; }

	protected override void OnEnterBattle()
	{
		ManaLost = ManaGroup.Empty;
		ReactBattleEvent(Owner.TurnStarted, OnOwnerTurnStarted);
	}

	protected override string GetBaseDescription()
	{
		if (ManaLost.Amount <= 0)
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription;
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		if (Owner.TurnCounter % 2 == 1)
		{
			NotifyActivating();
			if (Battle.BattleMana.Amount > 0)
			{
				LostManaColor = Battle.BattleMana.EnumerateComponents().Sample(GameRun.BattleRng);
				ManaLost = ManaGroup.Single(LostManaColor);
				yield return new LoseManaAction(ManaLost);
				NotifyChanged();
			}
		}
		else if (ManaLost.Amount > 0)
		{
			NotifyActivating();
			yield return new GainManaAction(ManaGain);
			ManaLost = ManaGroup.Empty;
			NotifyChanged();
		}
	}
}
