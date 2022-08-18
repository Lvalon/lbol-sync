using System.Collections.Generic;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.Core.Dialogs;

public class DialogOptionData
{
	public bool IsActive { get; set; } = true;

	public Keyword Keywords { get; private set; }

	public List<Card> Cards { get; } = new List<Card>();

	public List<Exhibit> Exhibits { get; } = new List<Exhibit>();

	public List<StatusEffect> StatusEffects { get; } = new List<StatusEffect>();

	public string Title { get; private set; }

	public string Content { get; private set; }

	public bool IsEmpty
	{
		get
		{
			if (Keywords == Keyword.None && Cards.Empty() && Exhibits.Empty())
			{
				return StatusEffects.Empty();
			}
			return false;
		}
	}

	public void AddKeyword(Keyword keyword)
	{
		Keywords |= keyword;
	}

	public void AddCard(Card card)
	{
		Cards.Add(card);
	}

	public void AddExhibit(Exhibit exhibit)
	{
		Exhibits.Add(exhibit);
	}

	public void AddStatusEffect(StatusEffect effect)
	{
		StatusEffects.Add(effect);
	}

	public void AddTooltip(string title, string content)
	{
		Title = title;
		Content = content;
	}

	public string AttachmentToDebugString()
	{
		List<string> list = new List<string>();
		foreach (Card card in Cards)
		{
			list.Add("C: " + card.Name);
		}
		foreach (Exhibit exhibit in Exhibits)
		{
			list.Add("E: " + exhibit.Name);
		}
		return ", ".Join(list);
	}
}
