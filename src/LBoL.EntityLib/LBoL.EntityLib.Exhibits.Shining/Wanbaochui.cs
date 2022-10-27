using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class Wanbaochui : ShiningExhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		GameRunController gameRun = GameRun;
		int wanbaochuiFlag = gameRun.WanbaochuiFlag + 1;
		gameRun.WanbaochuiFlag = wanbaochuiFlag;
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRunController gameRun = GameRun;
		int wanbaochuiFlag = gameRun.WanbaochuiFlag - 1;
		gameRun.WanbaochuiFlag = wanbaochuiFlag;
	}

	protected override void OnEnterBattle()
	{
		HandleBattleEvent(Battle.CardUsing, OnCardUsing);
	}

	private void OnCardUsing(CardUsingEventArgs args)
	{
		if (args.Card.IsBasic && args.ConsumingMana.Colorless > 0)
		{
			NotifyActivating();
		}
	}
}
