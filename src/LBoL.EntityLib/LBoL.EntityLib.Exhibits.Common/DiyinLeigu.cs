using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class DiyinLeigu : Exhibit
{
	private string ExtraDescription => LocalizeProperty("ExtraDescription", decorated: true);

	[UsedImplicitly]
	public ManaGroup LastColor { get; set; }

	protected override string GetBaseDescription()
	{
		if (!(LastColor != ManaGroup.Empty))
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription;
	}

	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.CardUsed, OnCardUsed);
		HandleBattleEvent(Battle.Player.TurnEnding, OnPlayerTurnEnding);
	}

	protected override void OnLeaveBattle()
	{
		LastColor = ManaGroup.Empty;
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			IReadOnlyList<ManaColor> colors = args.Card.Config.Colors;
			ManaGroup newColor = (colors.Empty() ? ManaGroup.Single(ManaColor.Colorless) : ManaGroup.FromComponents(colors));
			if (!ManaGroup.Intersect(LastColor, newColor).IsEmpty)
			{
				NotifyActivating();
				yield return new ApplyStatusEffectAction<TempFirepower>(Battle.Player, Value1);
			}
			LastColor = newColor;
		}
	}

	private void OnPlayerTurnEnding(UnitEventArgs args)
	{
		LastColor = ManaGroup.Empty;
	}
}
