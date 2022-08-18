using System.Collections.Generic;
using DG.Tweening;
using LBoL.ConfigData;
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

	public override PanelLayer Layer => PanelLayer.Topmost;

	private void ShowBgmHint(BgmConfig config)
	{
		bgmHint.ShowHint(config);
	}

	private void Awake()
	{
		_messageHeight = messageTemplate.rect.height;
		messageTemplate.gameObject.SetActive(value: false);
		AudioManager.BgmChanged += ShowBgmHint;
	}

	private void OnDestroy()
	{
		AudioManager.BgmChanged -= ShowBgmHint;
	}

	public void ShowMessage(string content)
	{
		RectTransform message = Object.Instantiate(messageTemplate, root);
		message.gameObject.SetActive(value: true);
		message.GetComponentInChildren<TextMeshProUGUI>().text = content;
		foreach (RectTransform message2 in _messages)
		{
			message2.DOLocalMoveY(_messageHeight, 0.2f).SetRelative();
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
}
