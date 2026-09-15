using LBoL.Core;
using LBoL.Presentation.UI.Panels;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;

namespace LBoL.Presentation.UI.ExtraWidgets;

[RequireComponent(typeof(ExhibitWidget))]
public class ExhibitTooltipSource : TooltipSource
{
	private static readonly TooltipPosition[] DefaultExhibitTooltipPositions = new TooltipPosition[4]
	{
		new TooltipPosition(TooltipDirection.Bottom, TooltipAlignment.Center),
		new TooltipPosition(TooltipDirection.Right, TooltipAlignment.Max),
		new TooltipPosition(TooltipDirection.Top, TooltipAlignment.Center),
		new TooltipPosition(TooltipDirection.Left, TooltipAlignment.Max)
	};

	private ExhibitWidget _widget;

	public Exhibit Exhibit => _widget.Exhibit;

	public override string Title => _widget.Exhibit.Name;

	public override string Description => _widget.Exhibit.Description;

	public override RectTransform TargetRectTransform => _widget.GetComponent<RectTransform>();

	public override TooltipPosition[] TooltipPositions => DefaultExhibitTooltipPositions;

	private void Awake()
	{
		_widget = GetComponent<ExhibitWidget>();
	}

	protected override void Show()
	{
		_visible = true;
		_id = TooltipsLayer.ShowExhibit(this);
	}
}
