using JetBrains.Annotations;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class PassionDefense : Card
{
	public override bool Triggered
	{
		get
		{
			if (Battle != null)
			{
				return Battle.Player.HasStatusEffect<MoodPassion>();
			}
			return false;
		}
	}

	protected override int AdditionalBlock
	{
		get
		{
			if (Battle == null || !Battle.Player.HasStatusEffect<MoodPassion>())
			{
				return 0;
			}
			return Value1;
		}
	}
}
