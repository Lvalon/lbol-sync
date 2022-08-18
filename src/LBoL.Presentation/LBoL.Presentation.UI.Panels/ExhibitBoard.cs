using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class ExhibitBoard : UiPanel
{
	[SerializeField]
	private Button pageLeft;

	[SerializeField]
	private Button pageRight;

	[SerializeField]
	private ExhibitWidget exhibitTemplate;

	[SerializeField]
	private ScrollRect scrollRect;

	[SerializeField]
	private float pageRollLength;

	[SerializeField]
	private Vector2 cellSize;

	[SerializeField]
	private Vector2 spacing;

	[SerializeField]
	private Vector2 padding;

	[SerializeField]
	private RectTransform hintRect;

	private readonly List<ExhibitWidget> _exhibitWidgets = new List<ExhibitWidget>();

	private List<ExhibitWidget> _exhibitWidgetsSorted = new List<ExhibitWidget>();

	public override PanelLayer Layer => PanelLayer.Base;

	public void Awake()
	{
		pageLeft.onClick.AddListener(PageLeftClicked);
		pageRight.onClick.AddListener(PageRightClicked);
	}

	protected override void OnEnterGameRun()
	{
		ResetExhibits(GameRun.Player.Exhibits);
	}

	public void OnExhibitAdded(Exhibit exhibit, float delay)
	{
		ExhibitWidget newWidget = CreateExhibitWidget(exhibit);
		if (delay == 0f)
		{
			SortExhibits();
			GridExhibits();
			AudioManager.PlayUi("ExhibitGet");
			return;
		}
		newWidget.GetComponent<CanvasGroup>().alpha = 0f;
		SortExhibits();
		int num = _exhibitWidgetsSorted.IndexOf(newWidget);
		if (num != _exhibitWidgetsSorted.Count - 1)
		{
			for (int i = num + 1; i < _exhibitWidgetsSorted.Count; i++)
			{
				_exhibitWidgetsSorted[i].transform.DOLocalMoveX(cellSize.x + spacing.x, delay).SetRelative();
			}
		}
		newWidget.GetComponent<CanvasGroup>().DOFade(1f, 0f).SetDelay(delay)
			.OnComplete(() =>
			{
				AudioManager.PlayUi("ExhibitGet");
				newWidget.ShowObtained(instant: true);
				GridExhibits();
			});
	}

	public void OnExhibitRemoved(Exhibit exhibit)
	{
		ExhibitWidget exhibitWidget = FindExhibit(exhibit);
		if (exhibitWidget != null)
		{
			Object.Destroy(exhibitWidget.gameObject);
			_exhibitWidgets.Remove(exhibitWidget);
			SortExhibits();
			GridExhibits();
		}
	}

	private void ResetExhibits(IEnumerable<Exhibit> exhibits)
	{
		_exhibitWidgets.Clear();
		scrollRect.content.DestroyChildren();
		foreach (Exhibit exhibit in exhibits)
		{
			CreateExhibitWidget(exhibit);
		}
		SortExhibits();
		GridExhibits();
	}

	private void SortExhibits()
	{
		_exhibitWidgetsSorted.Clear();
		_exhibitWidgets.ForEach((ExhibitWidget i) =>
		{
			_exhibitWidgetsSorted.Add(i);
		});
		List<ExhibitWidget> list = new List<ExhibitWidget>();
		int num = 0;
		int num2 = 0;
		foreach (ExhibitWidget item in _exhibitWidgetsSorted)
		{
			if (item.Exhibit.Config.Rarity == Rarity.Mythic)
			{
				list.Insert(num2++, item);
				num++;
			}
			else if (item.Exhibit.Config.Rarity == Rarity.Shining)
			{
				list.Insert(num++, item);
			}
			else
			{
				list.Add(item);
			}
		}
		_exhibitWidgetsSorted = list;
	}

	private void GridExhibits()
	{
		for (int i = 0; i < _exhibitWidgetsSorted.Count; i++)
		{
			RectTransform component = _exhibitWidgetsSorted[i].GetComponent<RectTransform>();
			component.anchorMin = new Vector2(0f, 0.5f);
			component.anchorMax = new Vector2(0f, 0.5f);
			component.pivot = new Vector2(0f, 0.5f);
			component.sizeDelta = cellSize;
			component.anchoredPosition = new Vector2(padding.x + (float)i * (cellSize.x + spacing.x), 0f);
		}
		scrollRect.content.sizeDelta = new Vector2(padding.x + (float)_exhibitWidgetsSorted.Count * (cellSize.x + spacing.x), 0f);
	}

	private ExhibitWidget CreateExhibitWidget(Exhibit exhibit)
	{
		ExhibitWidget exhibitWidget = Object.Instantiate(exhibitTemplate, scrollRect.content);
		RectTransform component = exhibitWidget.GetComponent<RectTransform>();
		component.anchorMin = new Vector2(0f, 0.5f);
		component.anchorMax = new Vector2(0f, 0.5f);
		component.pivot = new Vector2(0f, 0.5f);
		component.sizeDelta = cellSize;
		exhibitWidget.gameObject.name = "Exhibit: " + exhibit.Id;
		exhibitWidget.gameObject.SetActive(value: true);
		exhibitWidget.Exhibit = exhibit;
		exhibitWidget.gameObject.AddComponent<Button>().onClick.AddListener(() =>
		{
			OnExhibitClick(exhibit);
		});
		exhibitWidget.transform.position = NewExhibitWorldPosition(exhibit);
		_exhibitWidgets.Add(exhibitWidget);
		return exhibitWidget;
	}

	public ExhibitWidget FindExhibit(Exhibit exhibit)
	{
		return _exhibitWidgets.FirstOrDefault((ExhibitWidget widget) => widget.Exhibit == exhibit);
	}

	public void OnExhibitClick(Exhibit exhibit)
	{
		UiManager.GetPanel<ExhibitInfoPanel>().Show((_exhibitWidgetsSorted.Select((ExhibitWidget e) => e.Exhibit).ToList(), exhibit));
	}

	private void PageLeftClicked()
	{
		scrollRect.content.anchoredPosition += new Vector2(pageRollLength, 0f);
	}

	private void PageRightClicked()
	{
		scrollRect.content.anchoredPosition -= new Vector2(pageRollLength, 0f);
	}

	public Vector3 NewExhibitWorldPosition(Exhibit newExhibit)
	{
		List<ExhibitWidget> exhibitWidgetsSorted = _exhibitWidgetsSorted;
		if (_exhibitWidgets.Empty() || _exhibitWidgetsSorted.Empty())
		{
			return scrollRect.content.TransformPoint(new Vector2(padding.x, 0f));
		}
		Rarity rarity = newExhibit.Config.Rarity;
		if (rarity == Rarity.Shining || rarity == Rarity.Mythic)
		{
			int num = exhibitWidgetsSorted.Count - 1;
			while (num >= 0)
			{
				if (exhibitWidgetsSorted[num].Exhibit.Config.Rarity < newExhibit.Config.Rarity)
				{
					if (num == 0)
					{
						return scrollRect.content.TransformPoint(new Vector2(padding.x, 0f));
					}
					num--;
					continue;
				}
				RectTransform component = exhibitWidgetsSorted[num].GetComponent<RectTransform>();
				return scrollRect.content.TransformPoint(component.localPosition + new Vector3(cellSize.x + spacing.x, 0f, 0f));
			}
		}
		RectTransform component2 = exhibitWidgetsSorted.Last().GetComponent<RectTransform>();
		return scrollRect.content.TransformPoint(component2.localPosition + new Vector3(cellSize.x + spacing.x, 0f, 0f));
	}

	public void CreateExhibitGainVisual(Exhibit e, Vector3 from, float duration)
	{
		AudioManager.PlayUi("ExhibitChoose");
		ExhibitWidget widget = Object.Instantiate(exhibitTemplate, UiManager.GetPanel<TooltipsLayer>().transform);
		widget.Exhibit = e;
		RectTransform component = widget.GetComponent<RectTransform>();
		component.anchorMin = new Vector2(0f, 0.5f);
		component.anchorMax = new Vector2(0f, 0.5f);
		component.pivot = new Vector2(0f, 0.5f);
		component.sizeDelta = cellSize;
		widget.transform.position = from;
		widget.ShowObtained();
		scrollRect.content.sizeDelta += new Vector2(cellSize.x + spacing.x, 0f);
		Rarity rarity = e.Config.Rarity;
		if (rarity == Rarity.Shining || rarity == Rarity.Mythic)
		{
			scrollRect.normalizedPosition = Vector2.zero;
		}
		else
		{
			scrollRect.normalizedPosition = Vector2.one;
		}
		if (duration != 0f)
		{
			Vector3 endValue = NewExhibitWorldPosition(e);
			widget.transform.DOMove(endValue, duration).SetEase(Ease.OutQuad).OnComplete(() =>
			{
				widget.gameObject.SetActive(value: false);
			});
		}
		widget.GetComponent<ExhibitTooltipSource>().enabled = false;
		Object.Destroy(widget.gameObject, duration + 0.1f);
	}

	public RectTransform GetRectForHint()
	{
		return hintRect;
	}
}
