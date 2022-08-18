using System.Collections.Generic;
using LBoL.Core.Cards;

namespace LBoL.Presentation.UI.Panels;

public class SelectCardPayload
{
	public IEnumerable<Card> Cards { get; set; }

	public int Min { get; set; }

	public int Max { get; set; }

	public bool CanCancel { get; set; }
}
