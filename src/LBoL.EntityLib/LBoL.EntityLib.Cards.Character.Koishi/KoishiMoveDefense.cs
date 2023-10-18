using JetBrains.Annotations;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class KoishiMoveDefense : Card
{
	public int MindType { get; set; }

	private string ExtraDescription1 => LocalizeProperty("ExtraDescription1", decorated: true);

	private string ExtraDescription2 => LocalizeProperty("ExtraDescription2", decorated: true);

	protected override string GetBaseDescription()
	{
		return MindType switch
		{
			0 => BaseDescription, 
			1 => ExtraDescription1, 
			2 => ExtraDescription2, 
			_ => "", 
		};
	}
}
