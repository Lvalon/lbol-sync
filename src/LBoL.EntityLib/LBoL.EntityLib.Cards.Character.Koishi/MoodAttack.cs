using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class MoodAttack : Card
{
	protected override void SetGuns()
	{
		string text = "移情刃";
		string text2 = "0";
		if (Battle.Player.HasStatusEffect<MoodPassion>())
		{
			text2 = "1";
		}
		if (Battle.Player.HasStatusEffect<MoodPeace>())
		{
			text2 = "2";
		}
		if (Battle.Player.HasStatusEffect<MoodEpiphany>())
		{
			text2 = "3";
		}
		text += text2;
		CardGuns = new Guns(text);
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.Player.MoodChanged, OnPlayerMoodChanged);
	}

	private IEnumerable<BattleAction> OnPlayerMoodChanged(MoodChangeEventArgs args)
	{
		if (!Battle.BattleShouldEnd && Zone == CardZone.Discard && Battle.HandZone.Count < Battle.MaxHand)
		{
			yield return new MoveCardAction(this, CardZone.Hand);
		}
	}
}
