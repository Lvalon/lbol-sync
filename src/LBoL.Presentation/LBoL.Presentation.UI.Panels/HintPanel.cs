using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Presentation.InputSystemExtend;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace LBoL.Presentation.UI.Panels;

public sealed class HintPanel : UiPanel<HintPayload>, IInputActionHandler
{
	private sealed class Entry
	{
		public string Title
		{
			get;
			[UsedImplicitly]
			set;
		}

		public string Content
		{
			get;
			[UsedImplicitly]
			set;
		}
	}

	private static readonly TooltipPosition[] DefaultPositions = new TooltipPosition[4]
	{
		new TooltipPosition(TooltipDirection.Bottom, TooltipAlignment.Center),
		new TooltipPosition(TooltipDirection.Right, TooltipAlignment.Max),
		new TooltipPosition(TooltipDirection.Top, TooltipAlignment.Center),
		new TooltipPosition(TooltipDirection.Left, TooltipAlignment.Max)
	};

	[SerializeField]
	private RectTransform hintRootTrans;

	[SerializeField]
	private TextMeshProUGUI hintTitle;

	[SerializeField]
	private TextMeshProUGUI hintContent;

	[SerializeField]
	private RawImage hintBackground;

	[SerializeField]
	private RawImage hintLeftBg;

	[SerializeField]
	private RawImage hintRightBg;

	[SerializeField]
	private RawImage hintTopBg;

	[SerializeField]
	private RawImage hintBottomBg;

	private IDictionary<string, Entry> _l10nTable;

	private RectTransform _copyedGameObject;

	private CanvasGroup _canvasGroup;

	private const float FadeInDuration = 0.3f;

	private const float BgFinalAlpha = 0.95f;

	private Rect _hintBgRect;

	public override PanelLayer Layer => PanelLayer.Top;

	private RectTransform RectTransform => (RectTransform)transform;

	public Rect HintBgRect
	{
		get
		{
			return _hintBgRect;
		}
		set
		{
			_hintBgRect = value;
			RectTransform.rect.Deconstruct(out var x, out var y, out var width, out var height);
			float num = x;
			float num2 = y;
			float num3 = width;
			float num4 = height;
			height = num + num3;
			float num5 = num2 + num4;
			float num6 = height;
			float num7 = num5;
			value.Deconstruct(out height, out width, out y, out x);
			float num8 = height;
			float num9 = width;
			float num10 = y;
			float num11 = x;
			x = num8 + num10;
			float num12 = num9 + num11;
			float num13 = x;
			float num14 = num12;
			hintLeftBg.rectTransform.localPosition = new Vector3((num + num8) / 2f, 0f);
			hintLeftBg.rectTransform.sizeDelta = new Vector3(num8 - num, num4);
			hintRightBg.rectTransform.localPosition = new Vector3((num6 + num13) / 2f, 0f);
			hintRightBg.rectTransform.sizeDelta = new Vector2(num6 - num13, num4);
			float x2 = value.center.x;
			hintBottomBg.rectTransform.localPosition = new Vector3(x2, (num2 + num9) / 2f);
			hintBottomBg.rectTransform.sizeDelta = new Vector2(num10, num9 - num2);
			hintTopBg.rectTransform.localPosition = new Vector3(x2, (num14 + num7) / 2f);
			hintTopBg.rectTransform.sizeDelta = new Vector2(num10, num7 - num14);
		}
	}

	private void Awake()
	{
		if ((bool)hintLeftBg)
		{
			hintLeftBg.color = Color.black.WithA(0.95f);
		}
		if ((bool)hintRightBg)
		{
			hintRightBg.color = Color.black.WithA(0.95f);
		}
		if ((bool)hintTopBg)
		{
			hintTopBg.color = Color.black.WithA(0.95f);
		}
		if ((bool)hintBottomBg)
		{
			hintBottomBg.color = Color.black.WithA(0.95f);
		}
		_canvasGroup = GetComponent<CanvasGroup>();
	}

	public override async UniTask CustomLocalizationAsync()
	{
		try
		{
			_l10nTable = await Localization.LoadFileAsync<Entry>("Hint");
		}
		catch (Exception ex)
		{
			Debug.LogError("[HintPanel] localization failed: " + ex.Message);
		}
	}

	protected override void OnShowing(HintPayload payload)
	{
		if ((bool)_copyedGameObject)
		{
			UnityEngine.Object.Destroy(_copyedGameObject.gameObject);
		}
		string hintKey = payload.HintKey;
		GameMaster.MarkHintAsShown(hintKey);
		if (!_l10nTable.TryGetValue(hintKey, out var value))
		{
			Debug.LogError("[HintPanel] Cannot get hint localization for '" + hintKey + "'");
			value = new Entry
			{
				Title = "<" + hintKey + ".Title>",
				Content = "<" + hintKey + ".Description"
			};
		}
		hintTitle.text = value.Title;
		hintContent.text = value.Content;
		DOTween.Kill(this);
		if ((bool)payload.Target)
		{
			hintBackground.gameObject.SetActive(value: false);
			hintLeftBg.gameObject.SetActive(value: true);
			hintRightBg.gameObject.SetActive(value: true);
			hintTopBg.gameObject.SetActive(value: true);
			hintBottomBg.gameObject.SetActive(value: true);
			if ((bool)payload.CopyedGameObject)
			{
				_copyedGameObject = payload.CopyedGameObject;
				_copyedGameObject.SetParent(RectTransform);
			}
			TooltipPositioner orAddComponent = hintRootTrans.gameObject.GetOrAddComponent<TooltipPositioner>();
			orAddComponent.TooltipSize = hintRootTrans.sizeDelta;
			orAddComponent.TooltipPositions = DefaultPositions;
			orAddComponent.Gap = 20f;
			orAddComponent.ForceUpdateTo(payload.Target);
			UnityEngine.Object.Destroy(orAddComponent);
			Vector3[] array = new Vector3[4];
			payload.Target.GetWorldCorners(array);
			for (int i = 0; i < 4; i++)
			{
				array[i] = RectTransform.InverseTransformPoint(array[i]);
			}
			float xmin = array.Min((Vector3 v) => v.x);
			float xmax = array.Max((Vector3 v) => v.x);
			float ymin = array.Min((Vector3 v) => v.y);
			float ymax = array.Max((Vector3 v) => v.y);
			Rect endValue = Rect.MinMaxRect(xmin, ymin, xmax, ymax);
			HintBgRect = RectTransform.rect;
			DOTween.To(() => HintBgRect, (Rect x) =>
			{
				HintBgRect = x;
			}, endValue, 0.3f).SetDelay(payload.Delay).SetUpdate(isIndependentUpdate: true)
				.SetTarget(this)
				.SetLink(gameObject);
		}
		else
		{
			hintBackground.gameObject.SetActive(value: true);
			hintLeftBg.gameObject.SetActive(value: false);
			hintRightBg.gameObject.SetActive(value: false);
			hintTopBg.gameObject.SetActive(value: false);
			hintBottomBg.gameObject.SetActive(value: false);
			hintRootTrans.localPosition = Vector3.zero;
			DOTween.Kill(this);
			hintBackground.color = Color.black.WithA(0f);
			hintBackground.DOFade(0.95f, 0.3f).SetDelay(payload.Delay).SetUpdate(isIndependentUpdate: true)
				.SetTarget(this)
				.SetLink(gameObject);
		}
		CanvasGroup orAddComponent2 = hintRootTrans.gameObject.GetOrAddComponent<CanvasGroup>();
		orAddComponent2.alpha = 0f;
		orAddComponent2.DOFade(1f, 0.3f).SetDelay(payload.Delay).SetUpdate(isIndependentUpdate: true)
			.SetTarget(this)
			.SetLink(gameObject);
		_canvasGroup.interactable = true;
		UiManager.PushActionHandler(this);
	}

	protected override void OnHiding()
	{
		_canvasGroup.interactable = false;
		UiManager.PopActionHandler(this);
	}

	protected override void OnHided()
	{
		if ((bool)_copyedGameObject)
		{
			UnityEngine.Object.Destroy(_copyedGameObject.gameObject);
		}
	}

	void IInputActionHandler.OnConfirm()
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			AudioManager.Button();
		}
		Hide();
	}

	void IInputActionHandler.OnCancel()
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			AudioManager.Button(1);
		}
		Hide();
	}

	public IEnumerator ShowAsync(HintPayload payload)
	{
		Show(payload);
		yield return new WaitWhile(() => IsVisible);
	}
}
