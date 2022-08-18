using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class USakuyaR1 : Card
{
	public int KnifeCount => Battle?.ExileZone.Count((Card card) => card is Knife) ?? 0;

	protected override void SetGuns()
	{
		CardGuns = new Guns(GunName, KnifeCount + 1);
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleCardsChangedEvents((GameEventArgs _) =>
		{
			NotifyChanged();
		}, hand: true);
	}
}
