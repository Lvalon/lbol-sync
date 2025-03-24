using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class PortalGun : Exhibit
{
	private float Multiplier => (float)(100 - Value1) / 100f;

	protected override void OnAdded(PlayerUnit player)
	{
		GameRun.ShopPriceMultiplier *= Multiplier;
		GameRunController gameRun = GameRun;
		int shopResupplyFlag = gameRun.ShopResupplyFlag + 1;
		gameRun.ShopResupplyFlag = shopResupplyFlag;
	}

	protected override void OnEnterBattle()
	{
		Blackout = true;
	}

	protected override void OnLeaveBattle()
	{
		Blackout = false;
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRun.ShopPriceMultiplier /= Multiplier;
		GameRunController gameRun = GameRun;
		int shopResupplyFlag = gameRun.ShopResupplyFlag - 1;
		gameRun.ShopResupplyFlag = shopResupplyFlag;
	}
}
