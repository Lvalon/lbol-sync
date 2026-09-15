using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Stations;

namespace LBoL.EntityLib.Cards.Neutral.Blue;

[UsedImplicitly]
public sealed class TewiEscape : DisposableCard
{
	public override bool CanUse
	{
		get
		{
			if (Battle != null)
			{
				return Battle.GameRun.CurrentStation.Type != StationType.Boss;
			}
			return false;
		}
	}

	public override string CantUseMessage => "ErrorChat.CantFraud".LocalizeWithChar(GameRun);

	public override ChatType CantUseChatType => ChatType.MainEnemyTalk;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new PlayerEscapeAction(Value1);
	}
}
