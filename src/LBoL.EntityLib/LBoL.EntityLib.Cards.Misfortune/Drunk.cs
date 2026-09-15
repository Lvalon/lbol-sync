using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Misfortune;

[UsedImplicitly]
public sealed class Drunk : Card
{
	[UsedImplicitly]
	public int Count;

	public override string PreventCardUsageMessage => "ErrorChat.CardDrunk".LocalizeWithChar(GameRun);

	public override ChatType PreventCardUsageChatType => ChatType.PlayerTalk;

	protected override void OnEnterBattle(BattleController battle)
	{
		Count = Battle.TurnCardUsageHistory.Count;
		NotifyChanged();
		HandleBattleEvent(Battle.CardUsed, OnCardUsed);
		HandleBattleEvent(Battle.Player.TurnEnded, OnTurnEnded);
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		Count = Battle.TurnCardUsageHistory.Count;
		NotifyChanged();
	}

	private void OnTurnEnded(UnitEventArgs args)
	{
		Count = 0;
		NotifyChanged();
	}

	public override bool ShouldPreventOtherCardUsage(Card card)
	{
		return Count >= Value1;
	}
}
