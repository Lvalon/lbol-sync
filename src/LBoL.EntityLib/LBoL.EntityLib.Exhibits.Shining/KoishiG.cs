using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.EntityLib.Cards.Character.Koishi.Inspirations;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class KoishiG : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(GameEventArgs args)
	{
		if (Battle.Player.TurnCounter == 1)
		{
			NotifyActivating();
			yield return new ApplyStatusEffectAction<InspirationSe>(Battle.Player, Value1);
			yield return new AddCardsToDrawZoneAction(Library.CreateCards<InspirationCard>(Value2), DrawZoneTarget.Random);
		}
	}
}
