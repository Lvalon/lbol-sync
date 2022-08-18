namespace LBoL.Presentation.UI;

public class TooltipPosition
{
	public TooltipDirection Direction { get; }

	public TooltipAlignment Alignment { get; }

	public TooltipPosition(TooltipDirection direction, TooltipAlignment alignment)
	{
		Direction = direction;
		Alignment = alignment;
	}
}
