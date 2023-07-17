using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class FruitShake : Card
{
	public override bool Triggered => FreeCost;

	public override bool FreeCost => Battle?.PlayerSummonAFriendThisTurn ?? false;

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private void OnPlayerTurnStarted(UnitEventArgs args)
	{
		if (Zone == CardZone.Hand)
		{
			NotifyChanged();
		}
	}
}
