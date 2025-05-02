using LBoL.Presentation.UI.Panels;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LBoL.Presentation.UI.Widgets;

public abstract class TooltipSource : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	protected int _id;

	private bool _visible;

	public abstract RectTransform TargetRectTransform { get; }

	public abstract TooltipPosition[] TooltipPositions { get; }

	public abstract string Title { get; }

	public abstract string Description { get; }

	public virtual float Gap { get; } = 10f;

	public void OnPointerEnter(PointerEventData eventData)
	{
		Show();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		Hide();
	}

	private void OnDisable()
	{
		Hide();
	}

	public void Refresh()
	{
		if (_visible)
		{
			Hide();
			Show();
		}
	}

	protected virtual void Show()
	{
		_visible = true;
		_id = TooltipsLayer.ShowNormal(this);
	}

	protected virtual void Hide()
	{
		_visible = false;
		if (_id != 0)
		{
			TooltipsLayer.Hide(_id);
			_id = 0;
		}
	}

	public void OnGamepadSelectedChanged(bool value)
	{
		if (value && enabled && gameObject.activeSelf)
		{
			Show();
		}
		else
		{
			Hide();
		}
	}
}
