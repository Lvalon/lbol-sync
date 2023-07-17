using System;
using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class DanmakuMBTIse : StatusEffect
{
	public ManaGroup Mana1 = ManaGroup.Empty;

	public ManaGroup Mana2 = ManaGroup.Empty;

	public ManaGroup SelectedMana
	{
		get
		{
			return SelectedMana;
		}
		set
		{
			if (!value.IsValid)
			{
				throw new ArgumentException("Value should be valid.", "value");
			}
			SelectedMana = value;
			List<ManaColor> list = SelectedMana.EnumerateColors().ToList();
			Mana1 = ManaGroup.FromColor(list[0], 1);
			Mana2 = ManaGroup.FromColor(list[1], 1);
		}
	}
}
