using LBoL.Base;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

namespace LBoL.EntityLib.Cards.Character.Reimu;

public abstract class YinyangCardBase : Card
{
	protected override int AdditionalDamage => GetSeLevel<YinyangQueenSe>() * ConfigDamage;

	protected override int AdditionalBlock => GetSeLevel<YinyangQueenSe>() * ConfigBlock;

	protected override int AdditionalShield => GetSeLevel<YinyangQueenSe>() * ConfigShield;

	public override void Initialize()
	{
		base.Initialize();
		SetKeyword(Keyword.Yinyang, value: true);
	}
}
