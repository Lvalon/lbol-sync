using LBoL.Core.Units;
using LBoL.Presentation.UI.Panels;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;

namespace LBoL.Presentation.UI.ExtraWidgets;

[RequireComponent(typeof(DollInfoWidget))]
public class DollTooltipSource : TooltipSource
{
	private DollInfoWidget _widget;

	private static readonly TooltipPosition[] DefaultTooltipPositions = new TooltipPosition[4]
	{
		new TooltipPosition(TooltipDirection.Right, TooltipAlignment.Max),
		new TooltipPosition(TooltipDirection.Bottom, TooltipAlignment.Center),
		new TooltipPosition(TooltipDirection.Top, TooltipAlignment.Center),
		new TooltipPosition(TooltipDirection.Left, TooltipAlignment.Max)
	};

	public Doll Doll => _widget.Doll;

	public override RectTransform TargetRectTransform => (RectTransform)_widget.transform;

	public override TooltipPosition[] TooltipPositions => DefaultTooltipPositions;

	public override string Title => _widget.Doll.Name;

	public override string Description => _widget.Doll.Description;

	private void Awake()
	{
		_widget = GetComponent<DollInfoWidget>();
	}

	protected override void Show()
	{
		_visible = true;
		_id = TooltipsLayer.ShowDoll(this);
	}
}
