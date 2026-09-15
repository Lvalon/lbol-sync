using LBoL.Core.Stations;
using YamlDotNet.Serialization;

namespace LBoL.Core.SaveData;

public sealed class StationRecord
{
	public StationType Type;

	[YamlMember(DefaultValuesHandling = DefaultValuesHandling.OmitNull)]
	public string EnemyGroup;

	[YamlMember(DefaultValuesHandling = DefaultValuesHandling.OmitNull)]
	public string Adventure;

	public int? RewardsReplaceWithMoney;

	public int Hp;

	public int MaxHp;

	public int Money;

	public int EnemyDamage;

	public int EnemyTurn;

	public string[] CardGettings;

	public string[] CardAbandons;

	public string[] CardUpgraded;

	public string[] CardRemoving;

	public string[] ExhibitGettings;

	public string[] ExhibitAbandons;

	public string gapOptionId;

	public StationRecord Clone()
	{
		return new StationRecord
		{
			Type = Type,
			EnemyGroup = EnemyGroup,
			Adventure = Adventure,
			RewardsReplaceWithMoney = RewardsReplaceWithMoney
		};
	}
}
