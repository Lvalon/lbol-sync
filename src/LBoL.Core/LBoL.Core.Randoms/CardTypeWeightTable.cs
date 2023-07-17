using System;
using LBoL.Base;

namespace LBoL.Core.Randoms;

public sealed class CardTypeWeightTable
{
	public static readonly CardTypeWeightTable AllOnes = new CardTypeWeightTable(1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f);

	public static readonly CardTypeWeightTable CanBeLoot = new CardTypeWeightTable(1f, 1f, 1f, 1f, 1f, 0f, 0f, 0f);

	public static readonly CardTypeWeightTable OnlyAttack = new CardTypeWeightTable(1f, 0f, 0f, 0f, 0f, 0f, 0f, 0f);

	public static readonly CardTypeWeightTable OnlyDefense = new CardTypeWeightTable(0f, 1f, 0f, 0f, 0f, 0f, 0f, 0f);

	public static readonly CardTypeWeightTable OnlySkill = new CardTypeWeightTable(0f, 0f, 1f, 0f, 0f, 0f, 0f, 0f);

	public static readonly CardTypeWeightTable OnlyAbility = new CardTypeWeightTable(0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f);

	public static readonly CardTypeWeightTable OnlyFriend = new CardTypeWeightTable(0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f);

	public static readonly CardTypeWeightTable ShopSkillAndFriend = new CardTypeWeightTable(0f, 0f, 1f, 0f, 5f, 0f, 0f, 0f);

	public static readonly CardTypeWeightTable OnlyTool = new CardTypeWeightTable(0f, 0f, 0f, 0f, 0f, 0f, 0f, 1f);

	public float Attack { get; }

	public float Defense { get; }

	public float Skill { get; }

	public float Ability { get; }

	public float Status { get; }

	public float Misfortune { get; }

	public float Tool { get; }

	public float Friend { get; }

	public CardTypeWeightTable(float attack, float defense, float skill, float ability, float friend, float status, float misfortune, float tool)
	{
		Attack = attack;
		Defense = defense;
		Skill = skill;
		Ability = ability;
		Friend = friend;
		Status = status;
		Misfortune = misfortune;
		Tool = tool;
	}

	public float WeightFor(CardType cardInfoType)
	{
		return cardInfoType switch
		{
			CardType.Unknown => throw new InvalidOperationException("Try get weight for unknown typed card"), 
			CardType.Attack => Attack, 
			CardType.Defense => Defense, 
			CardType.Skill => Skill, 
			CardType.Ability => Ability, 
			CardType.Status => Status, 
			CardType.Misfortune => Misfortune, 
			CardType.Tool => Tool, 
			CardType.Friend => Friend, 
			_ => throw new ArgumentOutOfRangeException("cardInfoType", cardInfoType, null), 
		};
	}
}
