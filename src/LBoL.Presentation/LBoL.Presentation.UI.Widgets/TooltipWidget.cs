using DG.Tweening;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core.Helpers;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.UI.Widgets;

public class TooltipWidget : MonoBehaviour
{
	[SerializeField]
	private RectTransform root;

	[SerializeField]
	private CanvasGroup canvasGroup;

	[SerializeField]
	private TextMeshProUGUI titleText;

	[SerializeField]
	private TextMeshProUGUI descriptionText;

	private const float FadeInDuration = 0.1f;

	private const float FadeInDelay = 0.1f;

	private const float MaxWidthNormal = 500f;

	private const float MaxWidthWide = 720f;

	public TooltipSource Source { get; private set; }

	private static float MaxWidth
	{
		get
		{
			if (!GameMaster.PreferWideTooltips)
			{
				return 500f;
			}
			return 720f;
		}
	}

	public Vector2 Size => root.sizeDelta * root.localScale;

	private void OnEnable()
	{
		canvasGroup.DOFade(1f, 0.1f).From(0f).SetDelay(0.1f)
			.SetUpdate(isIndependentUpdate: true);
	}

	private void OnDestroy()
	{
		canvasGroup.DOKill();
	}

	private void SetContent(bool fixedWidth, string title, [CanBeNull] string description)
	{
		Vector2 sizeDelta = new Vector2(0f, titleText.rectTransform.rect.height);
		float x;
		float y;
		if (fixedWidth)
		{
			sizeDelta.x = MaxWidth;
			titleText.text = title;
			UiUtils.GetPreferredSize(titleText, MaxWidth, float.MaxValue).Deconstruct(out x, out y);
			float num = x;
			if (num > MaxWidth)
			{
				Debug.LogWarning($"Tooltips title '{title}' is too long ({num}) for tooltip widget");
			}
			if (description != null)
			{
				descriptionText.gameObject.SetActive(value: true);
				descriptionText.text = description;
				UiUtils.GetPreferredSize(descriptionText, MaxWidth, float.MaxValue).Deconstruct(out y, out x);
				float num2 = x;
				sizeDelta.y += num2;
			}
			else
			{
				descriptionText.gameObject.SetActive(value: false);
				descriptionText.text = string.Empty;
			}
		}
		else
		{
			titleText.text = title;
			UiUtils.GetPreferredSize(titleText, MaxWidth, float.MaxValue).Deconstruct(out x, out y);
			float num3 = x;
			if (num3 > MaxWidth)
			{
				Debug.LogWarning($"Tooltips title '{title}' is too long ({num3}) for tooltip widget");
				sizeDelta.x = MaxWidth;
			}
			else
			{
				sizeDelta.x = num3;
			}
			if (description != null)
			{
				descriptionText.gameObject.SetActive(value: true);
				descriptionText.text = description;
				UiUtils.GetPreferredSize(descriptionText, MaxWidth, float.MaxValue).Deconstruct(out y, out x);
				float a = y;
				float num4 = x;
				float a2 = Mathf.Min(a, MaxWidth);
				sizeDelta.x = Mathf.Max(a2, sizeDelta.x);
				sizeDelta.y += num4;
			}
			else
			{
				descriptionText.gameObject.SetActive(value: false);
				descriptionText.text = string.Empty;
			}
		}
		root.sizeDelta = sizeDelta;
	}

	public void Set(TooltipSource source)
	{
		Source = source;
		if (source.Title == null)
		{
			Debug.LogError("Empty tooltip source on " + source.gameObject.name);
			return;
		}
		SetContent(fixedWidth: false, source.Title, source.Description);
		float num = (GameMaster.IsLargeTooltips ? 1.5f : 1f);
		root.localScale = new Vector3(num, num, 1f);
	}
}
