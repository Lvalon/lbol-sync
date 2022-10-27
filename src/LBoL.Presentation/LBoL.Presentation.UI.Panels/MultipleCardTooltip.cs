using System.Collections.Generic;
using LBoL.Core.Cards;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LBoL.Presentation.UI.Panels;

[DisallowMultipleComponent]
public sealed class MultipleCardTooltip : MonoBehaviour, IMultiCardTooltipSource, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	private static readonly TooltipPosition[] DefaultTooltipPositions = new TooltipPosition[5]
	{
		new TooltipPosition(TooltipDirection.Left, TooltipAlignment.Max),
		new TooltipPosition(TooltipDirection.Left, TooltipAlignment.Min),
		new TooltipPosition(TooltipDirection.Right, TooltipAlignment.Max),
		new TooltipPosition(TooltipDirection.Top, TooltipAlignment.Center),
		new TooltipPosition(TooltipDirection.Bottom, TooltipAlignment.Center)
	};

	private int _num;

	private int _tooltipId;

	public RectTransform RectTransform => GetComponent<RectTransform>();

	public TooltipPosition[] TooltipPositions => DefaultTooltipPositions;

	public IEnumerable<Card> Cards { get; set; }

	private void OnDisable()
	{
		TooltipsLayer.Hide(_tooltipId);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		_tooltipId = TooltipsLayer.ShowCardMultiple(this);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		TooltipsLayer.Hide(_tooltipId);
	}
}
