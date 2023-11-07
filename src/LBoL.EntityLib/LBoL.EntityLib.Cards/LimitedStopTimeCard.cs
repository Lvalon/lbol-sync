using System;
using System.Collections.Generic;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Character.Cirno;
using LBoL.EntityLib.Cards.Character.Marisa;
using LBoL.EntityLib.Cards.Character.Reimu;
using LBoL.EntityLib.Cards.Neutral.TwoColor;
using LBoL.EntityLib.Cards.Neutral.White;

namespace LBoL.EntityLib.Cards;

public abstract class LimitedStopTimeCard : Card
{
	public static readonly List<Type> All = new List<Type>
	{
		typeof(ReimuInstant),
		typeof(BlazingStar),
		typeof(InstantFreeze),
		typeof(HuiyinRetain),
		typeof(AyaExtraTurn)
	};

	public bool Limited { get; set; } = true;

	private string ExtraDescription1 => LocalizeProperty("ExtraDescription1", decorated: true);

	protected override string GetBaseDescription()
	{
		if (!Limited)
		{
			return ExtraDescription1;
		}
		return base.GetBaseDescription();
	}
}
