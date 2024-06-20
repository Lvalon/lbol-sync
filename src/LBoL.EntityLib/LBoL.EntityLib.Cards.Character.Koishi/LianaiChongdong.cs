using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class LianaiChongdong : Card
{
	private string ExtraDescription1 => LocalizeProperty("ExtraDescription1", decorated: true);

	private string ExtraDescription2 => LocalizeProperty("ExtraDescription2", decorated: true);

	protected override string GetBaseDescription()
	{
		if (Battle == null)
		{
			return base.GetBaseDescription();
		}
		if (!Battle.Player.HasStatusEffect<MoodPeace>())
		{
			return ExtraDescription2;
		}
		return ExtraDescription1;
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.Player.StatusEffectAdded, OnStatusEffectAdded);
		HandleBattleEvent(Battle.Player.StatusEffectRemoved, OnStatusEffectRemoved);
	}

	private void OnStatusEffectRemoved(StatusEffectEventArgs args)
	{
		if (args.Effect is MoodPeace)
		{
			NotifyActivating();
			NotifyChanged();
		}
	}

	private void OnStatusEffectAdded(StatusEffectApplyEventArgs args)
	{
		if (args.Effect is MoodPeace)
		{
			NotifyActivating();
			NotifyChanged();
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (Battle.Player.HasStatusEffect<MoodPeace>())
		{
			yield return BuffAction<LongLove>(Value2);
		}
		else
		{
			yield return BuffAction<ShortLove>(Value1);
		}
	}
}
