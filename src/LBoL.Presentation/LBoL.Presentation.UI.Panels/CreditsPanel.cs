using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Presentation.InputSystemExtend;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class CreditsPanel : UiPanel, IInputActionHandler
{
	[SerializeField]
	private RectTransform content;

	[SerializeField]
	private Button returnButton;

	[SerializeField]
	private RectTransform sideTip;

	[SerializeField]
	private RawImage scrollBg;

	[SerializeField]
	private RawImage bg1;

	[SerializeField]
	private RawImage bg2;

	[SerializeField]
	private float totalDuration = 40f;

	[SerializeField]
	private float totalLength;

	[SerializeField]
	private RectTransform illuLayout;

	[SerializeField]
	private TextMeshProUGUI illuName;

	private Sequence _mainSequence;

	private Coroutine _tipCoroutine;

	private bool _canShowTip;

	private void Awake()
	{
		SetSideTipActive(active: false);
		GenerateIllustratorList();
		returnButton.onClick.AddListener(Hide);
	}

	public void GenerateIllustratorList()
	{
		for (int num = illuLayout.childCount - 1; num >= 0; num--)
		{
			Transform child = illuLayout.GetChild(num);
			if (child != illuName.rectTransform)
			{
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(child.gameObject);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(child.gameObject);
				}
			}
		}
		illuName.text = "";
		IEnumerable<(Type cardType, CardConfig config)> enumerable = from c in Library.EnumerateCardTypes()
			where c.config.DebugLevel == 0
			select c;
		List<string> list = enumerable.Select(((Type cardType, CardConfig config) c) => c.config.Illustrator).ToList();
		foreach (var item in enumerable)
		{
			if (item.config.SubIllustrator == null)
			{
				continue;
			}
			foreach (string item2 in item.config.SubIllustrator)
			{
				list.Add(item2);
			}
		}
		List<string> list2 = (from x in list
			group x by x into x
			orderby x.Count() descending
			select x.Key).ToList();
		bool flag = false;
		foreach (string item3 in list2)
		{
			if (item3 != null && !item3.EndsWith("(Sketch)") && !item3.EndsWith("(Community)") && item3 != "乌鸦" && item3 != "Ferdy (IFC)" && item3 != "射命丸文" && item3 != "AliothStudio")
			{
				if (flag)
				{
					UnityEngine.Object.Instantiate(illuName, illuLayout).text = item3;
					continue;
				}
				illuName.text = item3;
				flag = true;
			}
		}
	}

	protected override void OnShowing()
	{
		UiManager.PushActionHandler(this);
		_canShowTip = false;
		SetSideTipActive(active: false);
		if (_tipCoroutine != null)
		{
			StopCoroutine(_tipCoroutine);
			_tipCoroutine = null;
		}
	}

	public override void OnInputDeviceChanged(InputDeviceType inputDevice)
	{
		TryShowSideTip(inputDevice);
	}

	private void TryShowSideTip(InputDeviceType inputDevice)
	{
		if (_canShowTip)
		{
			SetSideTipActive(inputDevice != InputDeviceType.None);
		}
	}

	private void SetSideTipActive(bool active)
	{
		if ((bool)sideTip)
		{
			sideTip.gameObject.SetActive(active);
		}
	}

	private IEnumerator ShowTipAfterOpening()
	{
		yield return null;
		_canShowTip = true;
		TryShowSideTip(Singleton<InputDeviceManager>.Instance.CurrentInputDevice);
	}

	protected override void OnShown()
	{
		_mainSequence = DOTween.Sequence();
		_mainSequence.Join(content.DOAnchorPos(new Vector2(0f - totalLength, 0f), totalDuration).From(Vector2.zero).SetEase(Ease.Linear));
		float num = totalLength / 3840f;
		_mainSequence.Join(DOTween.To(() => scrollBg.uvRect, (Rect r) =>
		{
			scrollBg.uvRect = r;
		}, new Rect(num, 0f, 1f, 1f), totalDuration).From(new Rect(0f, 0f, 1f, 1f)).SetEase(Ease.Linear));
		_mainSequence.Join(DOTween.To(() => bg1.uvRect, (Rect r) =>
		{
			bg1.uvRect = r;
		}, new Rect(num / 3f, 0f, 1f, 1f), totalDuration).From(new Rect(0f, 0f, 1f, 1f)).SetEase(Ease.Linear));
		_mainSequence.Join(DOTween.To(() => bg2.uvRect, (Rect r) =>
		{
			bg2.uvRect = r;
		}, new Rect(num / 2f, 0f, 1f, 1f), totalDuration).From(new Rect(0f, 0f, 1f, 1f)).SetEase(Ease.Linear));
		_mainSequence.SetUpdate(isIndependentUpdate: true).SetDelay(2f).SetLink(gameObject);
		_tipCoroutine = StartCoroutine(ShowTipAfterOpening());
	}

	protected override void OnHided()
	{
		_mainSequence?.Kill();
		_mainSequence = null;
		content.anchoredPosition = Vector2.zero;
		scrollBg.uvRect = new Rect(0f, 0f, 1f, 1f);
		bg1.uvRect = new Rect(0f, 0f, 1f, 1f);
		bg2.uvRect = new Rect(0f, 0f, 1f, 1f);
		_canShowTip = false;
		SetSideTipActive(active: false);
		if (_tipCoroutine != null)
		{
			StopCoroutine(_tipCoroutine);
			_tipCoroutine = null;
		}
	}

	protected override void OnHiding()
	{
		UiManager.PopActionHandler(this);
	}

	void IInputActionHandler.OnCancel()
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			AudioManager.Button(1);
		}
		returnButton.onClick.Invoke();
	}

	void IInputActionHandler.BeginSkipDialog()
	{
		if (_mainSequence != null)
		{
			_mainSequence.timeScale = 5f;
		}
	}

	void IInputActionHandler.EndSkipDialog()
	{
		if (_mainSequence != null)
		{
			_mainSequence.timeScale = 1f;
		}
	}
}
