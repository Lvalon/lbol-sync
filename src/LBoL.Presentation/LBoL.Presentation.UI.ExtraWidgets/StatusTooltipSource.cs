using LBoL.Core.StatusEffects;
using LBoL.Presentation.UI.Panels;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;

namespace LBoL.Presentation.UI.ExtraWidgets;

[RequireComponent(typeof(StatusEffectWidget))]
public class StatusTooltipSource : TooltipSource
{
	private StatusEffectWidget _widget;

	private static readonly TooltipPosition[] DefaultTooltipPositions = new TooltipPosition[4]
	{
		new TooltipPosition(TooltipDirection.Bottom, TooltipAlignment.Center),
		new TooltipPosition(TooltipDirection.Right, TooltipAlignment.Max),
		new TooltipPosition(TooltipDirection.Top, TooltipAlignment.Center),
		new TooltipPosition(TooltipDirection.Left, TooltipAlignment.Max)
	};

	public StatusEffect StatusEffect => _widget.StatusEffect;

	public override RectTransform TargetRectTransform => (RectTransform)_widget.transform;

	public override TooltipPosition[] TooltipPositions => DefaultTooltipPositions;

	public override string Title => _widget.StatusEffect.Name;

	public override string Description => _widget.StatusEffect.Description;

	private void Awake()
	{
		_widget = GetComponent<StatusEffectWidget>();
	}

	protected override void Show()
	{
		_visible = true;
		_id = TooltipsLayer.ShowStatus(this);
	}
}
