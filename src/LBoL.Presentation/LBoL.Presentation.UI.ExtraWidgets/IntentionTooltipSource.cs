using LBoL.Core.Units;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;

namespace LBoL.Presentation.UI.ExtraWidgets;

[RequireComponent(typeof(IntentionWidget))]
public class IntentionTooltipSource : TooltipSource
{
	private static readonly TooltipPosition[] DefaultPositions = new TooltipPosition[1]
	{
		new TooltipPosition(TooltipDirection.Left, TooltipAlignment.Max)
	};

	public IntentionWidget widget;

	private Intention Intention => widget.Intention;

	public override RectTransform TargetRectTransform => (RectTransform)widget.transform;

	public override TooltipPosition[] TooltipPositions => DefaultPositions;

	public override string Title => Intention.Name;

	public override string Description => Intention.Description;
}
