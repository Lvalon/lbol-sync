using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using LBoL.ConfigData;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;

namespace LBoL.Core.Battle.BattleActions;

public class FollowAttackAction : EventBattleAction<FollowAttackEventArgs>
{
	public FollowAttackAction(UnitSelector sourceSelector, bool randomFiller = false)
	{
		Args = new FollowAttackEventArgs
		{
			SourceSelector = sourceSelector,
			Count = 1,
			RandomFiller = randomFiller
		};
	}

	public FollowAttackAction(UnitSelector sourceSelector, int count, bool randomFiller = false)
	{
		Args = new FollowAttackEventArgs
		{
			SourceSelector = sourceSelector,
			Count = count,
			RandomFiller = randomFiller
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreateEventPhase("FollowAttacking", Args, Battle.FollowAttacking);
		int i = 0;
		while (i < Args.Count)
		{
			Card card = Battle.DrawZone.FirstOrDefault((Card card3) => card3.IsFollowCard);
			if (card != null)
			{
				PlayCardAction play = new PlayCardAction(card, Args.SourceSelector);
				yield return CreatePhase("FollowAttack", () =>
				{
					React(play);
				});
				Args.Cards.Add(play.Args.Card);
			}
			else if (Args.RandomFiller)
			{
				Card card2 = Battle.RollCardsWithoutManaLimit(new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.AllOnes, CardTypeWeightTable.CanBeLoot), 1, (CardConfig config) => (config.Keywords & Keyword.FollowCard) != 0).FirstOrDefault();
				if (card2 != null)
				{
					if (Battle.UpgradeTempCardsLevel > 0 && card2.CanUpgradeAndPositive)
					{
						card2.Upgrade();
					}
					card2.IsPlayTwiceToken = true;
					PlayCardAction play2 = new PlayCardAction(card2, Args.SourceSelector);
					yield return CreatePhase("FollowAttack", () =>
					{
						React(play2);
					});
					Args.Cards.Add(play2.Args.Card);
				}
			}
			else if (Battle.FollowAttackFillerLevel > 0)
			{
				FollowAttackFiller followAttackFiller = Library.CreateCard<FollowAttackFiller>();
				if (Battle.UpgradeTempCardsLevel > 0 && followAttackFiller.CanUpgradeAndPositive)
				{
					followAttackFiller.Upgrade();
				}
				PlayCardAction play3 = new PlayCardAction(followAttackFiller, Args.SourceSelector);
				yield return CreatePhase("FollowAttack", () =>
				{
					React(play3);
				});
				Args.Cards.Add(play3.Args.Card);
			}
			int num = i + 1;
			i = num;
		}
		if (Args.Cards.Count > 0)
		{
			yield return CreatePhase("Record", () =>
			{
				Battle.RecordCardFollowAttack(Args.Cards);
			});
		}
		yield return CreateEventPhase("FollowAttacked", Args, Battle.FollowAttacked);
	}
}
