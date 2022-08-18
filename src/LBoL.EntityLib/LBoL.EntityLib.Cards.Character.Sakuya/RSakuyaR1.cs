using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class RSakuyaR1 : Card
{
	[UsedImplicitly]
	public int ShuffleCount { get; set; }

	protected override void SetGuns()
	{
		CardGuns = new Guns(GunName, ShuffleCount);
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		ShuffleCount = 1;
		HandleBattleEvent(Battle.Reshuffled, (GameEventArgs _) =>
		{
			if (Zone != CardZone.Hand && Zone != CardZone.Exile)
			{
				React(new MoveCardAction(this, CardZone.Hand));
				SetTurnCost(ManaGroup.Empty);
			}
		});
		HandleBattleEvent(Battle.CardUsed, OnCardUsed);
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		if (args.Card == this)
		{
			ShuffleCount++;
			NotifyChanged();
		}
	}
}
