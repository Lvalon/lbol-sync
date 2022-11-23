using DG.Tweening;
using LBoL.Core.Units;
using LBoL.Presentation.UI;
using LBoL.Presentation.UI.Panels;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;

namespace LBoL.Presentation.Units;

public sealed class DollView : MonoBehaviour
{
	[SerializeField]
	private SpriteRenderer spriteRenderer;

	private DollInfoWidget _infoWidget;

	private bool _changed;

	private Doll _doll;

	public Doll Doll
	{
		get
		{
			return _doll;
		}
		set
		{
			if (_doll == value)
			{
				return;
			}
			if (isActiveAndEnabled)
			{
				if (_doll != null)
				{
					_doll.PropertyChanged -= OnChanged;
				}
				if (value != null)
				{
					value.PropertyChanged += OnChanged;
					_infoWidget = UiManager.GetPanel<UnitStatusHud>().CreateDollWidget(value);
					_infoWidget.TargetTransform = transform;
				}
			}
			_doll = value;
			_changed = true;
		}
	}

	private void OnEnable()
	{
		if (_doll != null)
		{
			_doll.PropertyChanged += OnChanged;
			_infoWidget = UiManager.GetPanel<UnitStatusHud>().CreateDollWidget(_doll);
			_infoWidget.TargetTransform = transform;
		}
		else if ((bool)_infoWidget)
		{
			Object.Destroy(_infoWidget.gameObject);
		}
		_changed = true;
	}

	private void OnDisable()
	{
		if (_doll != null)
		{
			_doll.PropertyChanged -= OnChanged;
		}
		if ((bool)_infoWidget)
		{
			Object.Destroy(_infoWidget.gameObject);
		}
	}

	private void LateUpdate()
	{
		if (_changed)
		{
			_changed = false;
			_infoWidget.Refresh();
		}
	}

	private void OnChanged()
	{
		_changed = true;
	}

	public void ShowTriggerEffect()
	{
		spriteRenderer.DOFade(0f, 0.1f).SetLoops(2, LoopType.Yoyo).SetLink(gameObject);
	}
}
