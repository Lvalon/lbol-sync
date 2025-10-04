using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.EntityLib.Cards.Others;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class QicaiLianhua : ShiningExhibit
{
	[UsedImplicitly]
	public ManaGroup ColorRecord;

	protected override string GetBaseDescription()
	{
		if (!(ColorRecord != ManaGroup.Empty))
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription;
	}

	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Owner.TurnStarted, OnOwnerTurnStarted);
		ReactBattleEvent(Battle.ManaGained, OnManaGained);
		ReactBattleEvent(Battle.ManaConverted, OnManaConverted);
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		NotifyActivating();
		ManaGroup value = ManaGroup.Single(ManaColors.Colors.Sample(GameRun.BattleRng));
		yield return new GainManaAction(value);
	}

	private IEnumerable<BattleAction> OnManaGained(ManaEventArgs args)
	{
		return InternalGainMana(args.Value);
	}

	private IEnumerable<BattleAction> OnManaConverted(ManaConvertingEventArgs args)
	{
		return InternalGainMana(args.Output);
	}

	private IEnumerable<BattleAction> InternalGainMana(ManaGroup mana)
	{
		if (ColorRecord.Amount >= 7)
		{
			yield break;
		}
		foreach (ManaColor item in ManaColors.WUBRGCP)
		{
			if (ColorRecord[item] == 0 && mana.GetValue(item) > 0)
			{
				ColorRecord[item] = 1;
			}
		}
		if (Counter != ColorRecord.Amount)
		{
			Counter = ColorRecord.Amount;
		}
		if (ColorRecord.Amount >= 7)
		{
			NotifyActivating();
			if (Battle.HandIsFull)
			{
				yield return new AddCardsToDrawZoneAction(Library.CreateCards<MeilingLianhua>(1), DrawZoneTarget.Top);
				yield break;
			}
			yield return new AddCardsToHandAction(Library.CreateCard<MeilingLianhua>());
		}
	}

	protected override void OnLeaveBattle()
	{
		ColorRecord = ManaGroup.Empty;
	}
}
