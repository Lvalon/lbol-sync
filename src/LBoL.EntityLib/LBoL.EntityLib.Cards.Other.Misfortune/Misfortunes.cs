using System;
using System.Collections.Generic;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Other.Misfortune;

public abstract class Misfortunes
{
	public static List<Type> AllMisfortunes => new List<Type>
	{
		typeof(BefuddledLife),
		typeof(BuyPeace),
		typeof(Drunk),
		typeof(Jealousy),
		typeof(MarisaForget),
		typeof(Misfortune),
		typeof(Pressure),
		typeof(Regret),
		typeof(SweetPoison),
		typeof(XiaosanJingxia),
		typeof(Yuebiao),
		typeof(YuyukoMisfortune),
		typeof(Zhukeling),
		typeof(Psychedelic),
		typeof(FanzhuanChongdong)
	};

	public static List<Type> AllRemovableMisfortunes => new List<Type>
	{
		typeof(BefuddledLife),
		typeof(BuyPeace),
		typeof(Drunk),
		typeof(Jealousy),
		typeof(MarisaForget),
		typeof(Misfortune),
		typeof(Pressure),
		typeof(Regret),
		typeof(SweetPoison),
		typeof(XiaosanJingxia),
		typeof(Yuebiao),
		typeof(YuyukoMisfortune)
	};
}
