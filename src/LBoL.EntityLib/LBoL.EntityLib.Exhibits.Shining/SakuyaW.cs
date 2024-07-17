using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.EntityLib.Cards.Character.Sakuya;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class SakuyaW : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		ReactBattleEvent(Battle.Reshuffled, OnReshuffled);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs args)
	{
		NotifyActivating();
		yield return new AddCardsToDrawZoneAction(Library.CreateCards<Knife>(Value1), DrawZoneTarget.Random);
	}

	private IEnumerable<BattleAction> OnReshuffled(GameEventArgs args)
	{
		NotifyActivating();
		yield return new AddCardsToDrawZoneAction(Library.CreateCards<Knife>(Value1), DrawZoneTarget.Random);
	}
}
