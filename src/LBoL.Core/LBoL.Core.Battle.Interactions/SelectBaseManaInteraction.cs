using System;
using LBoL.Base;

namespace LBoL.Core.Battle.Interactions;

public class SelectBaseManaInteraction : Interaction
{
	private ManaGroup _selectMana;

	public int Min { get; }

	public int Max { get; }

	public ManaGroup PendingMana { get; }

	public ManaGroup SelectedMana
	{
		get
		{
			return _selectMana;
		}
		set
		{
			int amount = value.Amount;
			if (amount < Min || amount > Max)
			{
				throw new InvalidOperationException(string.Format("Invalid {0} count = {1} for {2}", "value", amount, "SelectBaseManaInteraction"));
			}
			_selectMana = value;
		}
	}

	public SelectBaseManaInteraction(int min, int max, ManaGroup pendingMana)
	{
		Min = min;
		Max = max;
		PendingMana = pendingMana;
	}
}
