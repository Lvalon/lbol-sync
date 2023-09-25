using LBoL.Core;
using LBoL.Presentation.UI.Panels;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;

namespace LBoL.Presentation.UI.ExtraWidgets;

[RequireComponent(typeof(AchievementWidget))]
public class AchievementTooltipSource : TooltipSource
{
	private AchievementWidget _widget;

	private static readonly TooltipPosition[] DefaultTooltipPositions = new TooltipPosition[4]
	{
		new TooltipPosition(TooltipDirection.Right, TooltipAlignment.Max),
		new TooltipPosition(TooltipDirection.Left, TooltipAlignment.Max),
		new TooltipPosition(TooltipDirection.Bottom, TooltipAlignment.Center),
		new TooltipPosition(TooltipDirection.Top, TooltipAlignment.Center)
	};

	public string Id => _widget.Id;

	public override RectTransform TargetRectTransform => (RectTransform)_widget.transform;

	public override TooltipPosition[] TooltipPositions => DefaultTooltipPositions;

	public override string Title
	{
		get
		{
			if (!_widget.Hidden)
			{
				return _widget.DisplayWord.Name;
			}
			return "Museum.Hidden".Localize();
		}
	}

	public override string Description
	{
		get
		{
			if (!_widget.Hidden)
			{
				return _widget.DisplayWord.Description;
			}
			return "Museum.HiddenDescription".Localize();
		}
	}

	private void Awake()
	{
		_widget = GetComponent<AchievementWidget>();
	}

	protected override void Show()
	{
		_id = TooltipsLayer.ShowAchievement(this);
	}
}
