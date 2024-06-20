using System;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;
using UnityEngine.UI.Extensions;

namespace LBoL.Presentation.UI.ExtraWidgets;

[RequireComponent(typeof(RectTransform))]
public sealed class SimpleTooltipSource : TooltipSource
{
	private interface IContentGetter
	{
		string Title { get; }

		[CanBeNull]
		string Description { get; }
	}

	private sealed class DirectContentGetter : IContentGetter
	{
		public string Title { get; }

		public string Description { get; }

		public DirectContentGetter(string title, [CanBeNull] string description)
		{
			Title = title;
			Description = description;
		}
	}

	private sealed class LocalizedContentGetter : IContentGetter
	{
		private readonly string _titleKey;

		[CanBeNull]
		private readonly string _descriptionKey;

		[CanBeNull]
		private readonly object[] _args;

		public string Title
		{
			get
			{
				if (_args != null)
				{
					return _titleKey.LocalizeFormat(_args);
				}
				return _titleKey.Localize();
			}
		}

		public string Description
		{
			get
			{
				if (_args != null)
				{
					return _descriptionKey?.LocalizeFormat(_args);
				}
				return _descriptionKey?.Localize();
			}
		}

		public LocalizedContentGetter(string titleKey, [CanBeNull] string descriptionKey, [CanBeNull] object[] args)
		{
			_titleKey = titleKey;
			_descriptionKey = descriptionKey;
			_args = args;
		}
	}

	private sealed class FuncContentGetter : IContentGetter
	{
		private readonly Func<string> _titleGetter;

		[CanBeNull]
		private readonly Func<string> _descriptionGetter;

		public string Title => _titleGetter();

		public string Description => _descriptionGetter?.Invoke();

		public FuncContentGetter(Func<string> titleGetter, [CanBeNull] Func<string> descriptionGetter)
		{
			_titleGetter = titleGetter;
			_descriptionGetter = descriptionGetter;
		}
	}

	private readonly TooltipPosition[] _positions = new TooltipPosition[1]
	{
		new TooltipPosition(TooltipDirection.Bottom, TooltipAlignment.Max)
	};

	private IContentGetter _contentGetter;

	private float _gap = 10f;

	[SerializeField]
	private string titleKey;

	[SerializeField]
	private string descriptionKey;

	[SerializeField]
	private bool isTooltip;

	[SerializeField]
	private bool manualPosition;

	[SerializeField]
	private TooltipDirection direction;

	[SerializeField]
	private TooltipAlignment alignment;

	public override RectTransform TargetRectTransform => (RectTransform)transform;

	public override TooltipPosition[] TooltipPositions => _positions;

	public override string Title => _contentGetter.Title;

	public override string Description => _contentGetter.Description;

	public override float Gap => _gap;

	public void SetDirect(string title, [CanBeNull] string description = null)
	{
		_contentGetter = new DirectContentGetter(title, description);
		Refresh();
	}

	public void SetWithGetter(Func<string> titleGetter, [CanBeNull] Func<string> descriptionGetter = null)
	{
		_contentGetter = new FuncContentGetter(titleGetter, descriptionGetter);
		Refresh();
	}

	public void SetWithGeneralKey(string titleKey, [CanBeNull] string descriptionKey = null)
	{
		_contentGetter = new LocalizedContentGetter(titleKey, descriptionKey, null);
		Refresh();
	}

	public void SetWithGeneralKeyAndArgs(string titleKey, [CanBeNull] string descriptionKey, params object[] args)
	{
		_contentGetter = new LocalizedContentGetter(titleKey, descriptionKey, args);
		Refresh();
	}

	public void SetWithGeneralKeyAndArgs(string titleKey, params object[] args)
	{
		_contentGetter = new LocalizedContentGetter(titleKey, null, args);
		Refresh();
	}

	public void SetWithTooltipKey(string tooltipKey)
	{
		_contentGetter = new LocalizedContentGetter("Tooltip." + tooltipKey + ".Name", "Tooltip." + tooltipKey + ".Description", null);
		Refresh();
	}

	public void SetWithTooltipKeyAndArgs(string tooltipKey, params object[] args)
	{
		_contentGetter = new LocalizedContentGetter("Tooltip." + tooltipKey + ".Name", "Tooltip." + tooltipKey + ".Description", args);
		Refresh();
	}

	public static SimpleTooltipSource CreateDirect(GameObject gameObject, string title, [CanBeNull] string description = null)
	{
		SimpleTooltipSource orAddComponent = gameObject.GetOrAddComponent<SimpleTooltipSource>();
		orAddComponent.SetDirect(title, description);
		return orAddComponent;
	}

	public static SimpleTooltipSource CreateWithGetter(GameObject gameObject, Func<string> titleGetter, [CanBeNull] Func<string> descriptionGetter = null)
	{
		SimpleTooltipSource orAddComponent = gameObject.GetOrAddComponent<SimpleTooltipSource>();
		orAddComponent.SetWithGetter(titleGetter, descriptionGetter);
		return orAddComponent;
	}

	public static SimpleTooltipSource CreateWithGeneralKey(GameObject gameObject, string titleKey, [CanBeNull] string descriptionKey = null)
	{
		SimpleTooltipSource orAddComponent = gameObject.GetOrAddComponent<SimpleTooltipSource>();
		orAddComponent.SetWithGeneralKey(titleKey, descriptionKey);
		return orAddComponent;
	}

	public static SimpleTooltipSource CreateWithGeneralKeyAndArgs(GameObject gameObject, string titleKey, [CanBeNull] string descriptionKey, params object[] args)
	{
		SimpleTooltipSource orAddComponent = gameObject.GetOrAddComponent<SimpleTooltipSource>();
		orAddComponent.SetWithGeneralKeyAndArgs(titleKey, descriptionKey, args);
		return orAddComponent;
	}

	public static SimpleTooltipSource CreateWithGeneralKeyAndArgs(GameObject gameObject, string titleKey, params object[] args)
	{
		SimpleTooltipSource orAddComponent = gameObject.GetOrAddComponent<SimpleTooltipSource>();
		orAddComponent.SetWithGeneralKeyAndArgs(titleKey, args);
		return orAddComponent;
	}

	public static SimpleTooltipSource CreateWithTooltipKey(GameObject gameObject, string tooltipKey)
	{
		SimpleTooltipSource orAddComponent = gameObject.GetOrAddComponent<SimpleTooltipSource>();
		orAddComponent.SetWithTooltipKey(tooltipKey);
		return orAddComponent;
	}

	public static SimpleTooltipSource CreateWithTooltipKeyAndArgs(GameObject gameObject, string tooltipKey, params object[] args)
	{
		SimpleTooltipSource orAddComponent = gameObject.GetOrAddComponent<SimpleTooltipSource>();
		orAddComponent.SetWithTooltipKeyAndArgs(tooltipKey, args);
		return orAddComponent;
	}

	public SimpleTooltipSource WithPosition(TooltipDirection direction, TooltipAlignment alignment)
	{
		_positions[0] = new TooltipPosition(direction, alignment);
		return this;
	}

	public SimpleTooltipSource WithGap(float gap)
	{
		_gap = gap;
		return this;
	}

	private void Awake()
	{
		if (!titleKey.IsNullOrEmpty())
		{
			if (isTooltip)
			{
				SetWithTooltipKey(titleKey);
			}
			else if (descriptionKey.IsNullOrEmpty())
			{
				SetWithGeneralKey(titleKey);
			}
			else
			{
				SetWithGeneralKey(titleKey, descriptionKey);
			}
			if (manualPosition)
			{
				WithPosition(direction, alignment);
			}
		}
	}
}
