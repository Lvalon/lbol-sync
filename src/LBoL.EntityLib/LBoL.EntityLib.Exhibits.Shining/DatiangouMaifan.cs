using JetBrains.Annotations;
using LBoL.Core;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class DatiangouMaifan : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		HandleBattleEvent(Battle.BattleEnded, OnBattleEnded);
	}

	private void OnBattleEnded(GameEventArgs args)
	{
		Counter = (Counter + 1) % Value1;
		if (Counter == 0)
		{
			NotifyActivating();
			GameRun.GainPower(Value2, triggerVisual: true);
		}
	}
}
