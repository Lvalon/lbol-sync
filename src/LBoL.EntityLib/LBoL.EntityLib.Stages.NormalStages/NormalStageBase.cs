using LBoL.Core;
using LBoL.Core.Randoms;
using LBoL.EntityLib.Adventures;
using LBoL.EntityLib.Exhibits;

namespace LBoL.EntityLib.Stages.NormalStages;

public abstract class NormalStageBase : Stage
{
	protected NormalStageBase()
	{
		EnemyPoolAct1 = new UniqueRandomPool<string>(fallback: true) { "11" };
		EnemyPoolAct2 = new UniqueRandomPool<string>(fallback: true) { "14" };
		EnemyPoolAct3 = new UniqueRandomPool<string>(fallback: true) { "17" };
		EliteEnemyPool = new UniqueRandomPool<string>(fallback: true) { "Aya" };
		SentinelExhibitType = typeof(KongZhanpinhe);
		SupplyAdventureType = typeof(Supply);
		TradeAdventureType = typeof(RinnosukeTrade);
		ShopExhibitWeightTable = new ExhibitWeightTable(new RarityWeightTable(0.5f, 0.33f, 0.17f, 0f), new AppearanceWeightTable(1f, 2f, 0f, 0f));
		ShopExhibitWeightTableShopOnly = new ExhibitWeightTable(new RarityWeightTable(0.5f, 0.33f, 0.17f, 0f), AppearanceWeightTable.OnlyShopOnly);
		EliteEnemyExhibitWeightTable = new ExhibitWeightTable(new RarityWeightTable(0.5f, 0.33f, 0.17f, 0f), new AppearanceWeightTable(1f, 0f, 1f, 0f));
		SupplyExhibitWeightTable = new ExhibitWeightTable(new RarityWeightTable(0.3f, 0.5f, 0.2f, 0f), new AppearanceWeightTable(1f, 0f, 1f, 0f));
		DrinkTeaAdditionalCardWeight = (EnemyCardWeight = new CardWeightTable(RarityWeightTable.EnemyCard, OwnerWeightTable.Hierarchy, CardTypeWeightTable.NormalLoot));
		EnemyCardCharaWeight = new CardWeightTable(RarityWeightTable.EnemyCard, OwnerWeightTable.OnlyPlayer, CardTypeWeightTable.NormalLoot);
		EnemyCardFriendWeight = new CardWeightTable(RarityWeightTable.EnemyCard, OwnerWeightTable.WithFriend, CardTypeWeightTable.NormalLoot);
		EnemyCardNeutralWeight = new CardWeightTable(RarityWeightTable.EnemyCard, OwnerWeightTable.OnlyNeutral, CardTypeWeightTable.NormalLoot);
		EnemyCardWeight = new CardWeightTable(RarityWeightTable.EnemyCard, OwnerWeightTable.Hierarchy, CardTypeWeightTable.NormalLoot);
		EliteEnemyCardCharaWeight = new CardWeightTable(RarityWeightTable.EliteCard, OwnerWeightTable.OnlyPlayer, CardTypeWeightTable.NormalLoot);
		EliteEnemyCardFriendWeight = new CardWeightTable(RarityWeightTable.EliteCard, OwnerWeightTable.WithFriend, CardTypeWeightTable.NormalLoot);
		EliteEnemyCardNeutralWeight = new CardWeightTable(RarityWeightTable.EliteCard, OwnerWeightTable.OnlyNeutral, CardTypeWeightTable.NormalLoot);
		EliteEnemyCardWeight = new CardWeightTable(RarityWeightTable.EliteCard, OwnerWeightTable.Hierarchy, CardTypeWeightTable.NormalLoot);
		BossCardCharaWeight = new CardWeightTable(RarityWeightTable.OnlyRare, OwnerWeightTable.OnlyPlayer, CardTypeWeightTable.NormalLoot);
		BossCardFriendWeight = new CardWeightTable(RarityWeightTable.OnlyRare, OwnerWeightTable.WithFriend, CardTypeWeightTable.NormalLoot);
		BossCardNeutralWeight = new CardWeightTable(RarityWeightTable.OnlyRare, OwnerWeightTable.OnlyNeutral, CardTypeWeightTable.NormalLoot);
		BossCardWeight = new CardWeightTable(RarityWeightTable.OnlyRare, OwnerWeightTable.Hierarchy, CardTypeWeightTable.NormalLoot);
		ShopNormalAtkWeight = new CardWeightTable(RarityWeightTable.ShopCard, OwnerWeightTable.Hierarchy, CardTypeWeightTable.OnlyAttack);
		ShopNormalDefWeight = new CardWeightTable(RarityWeightTable.ShopCard, OwnerWeightTable.Hierarchy, CardTypeWeightTable.OnlyDefense);
		ShopNormalSklWeight = new CardWeightTable(RarityWeightTable.ShopCard, OwnerWeightTable.Hierarchy, CardTypeWeightTable.OnlySkill);
		ShopNormalAblWeight = new CardWeightTable(RarityWeightTable.ShopCard, OwnerWeightTable.Hierarchy, CardTypeWeightTable.OnlyAbility);
		ShopToolCardWeight = new CardWeightTable(RarityWeightTable.ShopTool, OwnerWeightTable.Hierarchy, CardTypeWeightTable.OnlyTool);
	}
}
