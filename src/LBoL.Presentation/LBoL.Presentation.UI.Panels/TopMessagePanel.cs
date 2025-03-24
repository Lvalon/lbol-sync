using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI.Extensions;

namespace LBoL.Presentation.UI.Panels;

public sealed class TopMessagePanel : UiPanel
{
	[SerializeField]
	private BgmHint bgmHint;

	[SerializeField]
	private RectTransform root;

	[SerializeField]
	private RectTransform messageTemplate;

	[SerializeField]
	private RectTransform achievementHintWidget;

	private float _messageHeight;

	private readonly Queue<string> _achievementQueue = new Queue<string>();

	private readonly List<RectTransform> _messages = new List<RectTransform>();

	private float hintDelay = 0.3f;

	private int maxHints = 5;

	private bool _isShowingHints;

	private Coroutine _showHintsCoroutine;

	private int currentHint;

	[Header("JadeBox")]
	public RectTransform jadeBoxPanel;

	[SerializeField]
	private Transform jadeBoxContent;

	[SerializeField]
	private JadeBoxWidget jadeBoxTemplate;

	private readonly List<JadeBoxWidget> _jadeBoxWidgets = new List<JadeBoxWidget>();

	private const float JadeBoxSpacing = 220f;

	private bool _showJadeBoxPanel;

	public override PanelLayer Layer => PanelLayer.Topmost;

	private RectTransform JadeBoxHint => UiManager.GetPanel<SystemBoard>().jadeBoxHint;

	private Vector2 JadeBoxDefaultPosition { get; set; }

	private Vector2 JadeBoxDefaultSize { get; set; }

	public bool ShowJadeBoxPanel
	{
		get
		{
			return _showJadeBoxPanel;
		}
		set
		{
			_showJadeBoxPanel = value;
			jadeBoxPanel.gameObject.SetActive(value);
		}
	}

	private void ShowBgmHint(BgmConfig config)
	{
		bgmHint.ShowHint(config);
	}

	private void Awake()
	{
		_messageHeight = messageTemplate.rect.height;
		messageTemplate.gameObject.SetActive(value: false);
		achievementHintWidget.gameObject.SetActive(value: false);
		JadeBoxDefaultPosition = jadeBoxPanel.anchoredPosition;
		JadeBoxDefaultSize = jadeBoxPanel.sizeDelta;
		jadeBoxTemplate.gameObject.SetActive(value: false);
		ShowJadeBoxPanel = false;
	}

	private void OnEnable()
	{
		AudioManager.BgmChanged += ShowBgmHint;
	}

	private void OnDisable()
	{
		AudioManager.BgmChanged -= ShowBgmHint;
	}

	public void ShowMessage(string content)
	{
		RectTransform message = UnityEngine.Object.Instantiate(messageTemplate, root);
		message.gameObject.SetActive(value: true);
		message.GetComponentInChildren<TextMeshProUGUI>().text = content;
		foreach (var item in _messages.WithIndices())
		{
			var (num, _) = item;
			item.elem.DOLocalMoveY(_messageHeight * (float)num, 0.2f);
		}
		_messages.Add(message);
		CanvasGroup orAddComponent = message.gameObject.GetOrAddComponent<CanvasGroup>();
		DOTween.Sequence().Join(message.DOLocalMoveX(0f, 0.4f).From(1000f)).Join(orAddComponent.DOFade(1f, 0.4f).From(0.5f))
			.AppendInterval(3f)
			.Append(orAddComponent.DOFade(0f, 1f))
			.OnComplete(() =>
			{
				_messages.Remove(message);
			});
	}

	public void UnlockAchievement(string key)
	{
		_achievementQueue.Enqueue(key);
		if (!_isShowingHints)
		{
			_isShowingHints = true;
			_showHintsCoroutine = StartCoroutine(ShowAchievementHints());
		}
	}

	private IEnumerator ShowAchievementHints()
	{
		int slot = 0;
		while (_isShowingHints)
		{
			if (currentHint < maxHints && _achievementQueue.Count > 0)
			{
				string key = _achievementQueue.Dequeue();
				ShowAchievementHint(key, slot);
				currentHint++;
				slot = ((slot < maxHints - 1) ? (slot + 1) : 0);
			}
			yield return new WaitForSecondsRealtime(hintDelay);
		}
	}

	private void ShowAchievementHint(string key, int hintIndex)
	{
		AudioManager.PlayUi("UnlockAchievement");
		RectTransform achievementHint = UnityEngine.Object.Instantiate(achievementHintWidget, root);
		achievementHint.GetComponentInChildren<AchievementHintWidget>().SetAchievementHint(key);
		achievementHint.gameObject.SetActive(value: true);
		CanvasGroup orAddComponent = achievementHint.gameObject.GetOrAddComponent<CanvasGroup>();
		orAddComponent.alpha = 0f;
		float endValue = 1250 - hintIndex * 250;
		DOTween.Sequence().Append(achievementHint.transform.DOLocalMoveY(endValue, 0.5f).SetEase(Ease.OutCubic)).Join(orAddComponent.DOFade(1f, 0.5f).From(0f))
			.AppendInterval(3f)
			.Append(orAddComponent.DOFade(0f, 0.5f))
			.OnComplete(() =>
			{
				currentHint--;
				UnityEngine.Object.Destroy(achievementHint.gameObject);
				if (_achievementQueue.Count == 0)
				{
					_isShowingHints = false;
				}
			})
			.SetUpdate(isIndependentUpdate: true);
	}

	public void ClearAllHints()
	{
		if (_showHintsCoroutine != null)
		{
			StopCoroutine(_showHintsCoroutine);
		}
		_achievementQueue.Clear();
		_isShowingHints = false;
	}

	public void SetJadeBoxes(List<JadeBox> jadeBoxes)
	{
		ClearJadeBoxWidgets();
		int num = Math.Max(1, jadeBoxes.Count);
		if (num > 5)
		{
			Debug.LogError("玉匣太多了，UI显示会有问题。");
		}
		float num2 = (float)(num - 1) * 220f;
		jadeBoxPanel.anchoredPosition = new Vector2(JadeBoxDefaultPosition.x, JadeBoxDefaultPosition.y - num2);
		jadeBoxPanel.sizeDelta = new Vector2(JadeBoxDefaultSize.x, JadeBoxDefaultSize.y + num2);
		for (int i = 0; i < num; i++)
		{
			JadeBoxWidget jadeBoxWidget = UnityEngine.Object.Instantiate(jadeBoxTemplate, jadeBoxContent);
			jadeBoxWidget.gameObject.SetActive(value: true);
			_jadeBoxWidgets.Add(jadeBoxWidget);
		}
		SystemBoard panel = UiManager.GetPanel<SystemBoard>();
		RectTransform exhibitPanel = panel.exhibitPanel;
		Vector2 exhibitPanelShortSize = panel.ExhibitPanelShortSize;
		if (jadeBoxes.Count == 0)
		{
			JadeBoxHint.gameObject.SetActive(value: false);
			exhibitPanel.sizeDelta = new Vector2(exhibitPanelShortSize.x + 100f, exhibitPanelShortSize.y);
			_jadeBoxWidgets[0].SetJadeBox(null);
			return;
		}
		JadeBoxHint.gameObject.SetActive(value: true);
		exhibitPanel.sizeDelta = exhibitPanelShortSize;
		foreach (var (index, jadeBox) in jadeBoxes.WithIndices())
		{
			_jadeBoxWidgets[index].SetJadeBox(jadeBox);
		}
	}

	private void ClearJadeBoxWidgets()
	{
		_jadeBoxWidgets.Clear();
		foreach (Transform item in jadeBoxContent)
		{
			UnityEngine.Object.Destroy(item.gameObject);
		}
	}
}
