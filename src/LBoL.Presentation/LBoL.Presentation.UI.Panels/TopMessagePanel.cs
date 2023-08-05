using System;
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

	private float _messageHeight;

	private readonly List<RectTransform> _messages = new List<RectTransform>();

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

	public void UnlockAchievement(string key)
	{
		AudioManager.PlayUi("UnlockAchievement");
		IDisplayWord achievementDisplayWord = Achievements.GetAchievementDisplayWord(key);
		UiManager.GetPanel<TopMessagePanel>().ShowMessage("Unlock " + achievementDisplayWord.Name);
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
