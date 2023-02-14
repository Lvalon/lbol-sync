using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class Wunvyu : YinyangCardBase
{
	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.CardDrawn, OnCardDrawn);
	}

	private void OnCardDrawn(CardEventArgs args)
	{
		if (Zone == CardZone.Hand && args.Cause != ActionCause.TurnStart)
		{
			DeltaDamage += Value2;
			NotifyChanged();
		}
	}

	protected override void SetGuns()
	{
		CardGuns = new Guns(GunName, Value1);
	}
}
