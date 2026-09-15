using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class PassionAttackToDraw : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		CardGuns = new Guns(GunName, Value1);
		foreach (GunPair gunPair in CardGuns.GunPairs)
		{
			yield return AttackAction(selector, gunPair);
		}
		if (!Battle.BattleShouldEnd)
		{
			yield return BuffAction<MoodPassion>();
		}
	}

	public override IEnumerable<BattleAction> AfterUseAction()
	{
		yield return EchoCloneAction();
		if (IsExile)
		{
			yield return new ExileCardAction(this);
		}
		if (Zone == CardZone.PlayArea)
		{
			yield return new MoveCardToDrawZoneAction(this, DrawZoneTarget.Random);
		}
		int playCount = PlayCount + 1;
		PlayCount = playCount;
	}

	public override IEnumerable<BattleAction> AfterFollowPlayAction()
	{
		yield return EchoCloneAction();
		if (IsExile)
		{
			yield return new ExileCardAction(this);
		}
		if (Zone == CardZone.FollowArea)
		{
			yield return new MoveCardToDrawZoneAction(this, DrawZoneTarget.Random);
		}
		int playCount = PlayCount + 1;
		PlayCount = playCount;
	}
}
