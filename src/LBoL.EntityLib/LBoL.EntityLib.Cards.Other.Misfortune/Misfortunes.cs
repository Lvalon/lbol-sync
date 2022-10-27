using System;
using System.Collections.Generic;

namespace LBoL.EntityLib.Cards.Other.Misfortune;

public class Misfortunes
{
	public static List<Type> AllMisfortunes => new List<Type>
	{
		typeof(BefuddledLife),
		typeof(BuyPeace),
		typeof(Drunk),
		typeof(FanzhuanChongdong),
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
