using System;
using System.Collections.Generic;
using DG.Tweening;
using LBoL.Base.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class ChatWidget : MonoBehaviour
{
	public enum CloudType
	{
		LeftThink,
		RightThink,
		LeftTalk,
		RightTalk
	}

	private ScenePositionTier _scenePositionTier;

	private const float CloudFadeTime = 0.2f;

	private const float TextFadeTime = 0.1f;

	private CloudType _type;

	[SerializeField]
	private Image chatCloud;

	[SerializeField]
	private TextMeshProUGUI text;

	[SerializeField]
	private List<Sprite> cloudSprites;

	private readonly List<Vector2> _anchors = new List<Vector2>
	{
		new Vector2(0.19f, 0.03f),
		new Vector2(0.81f, 0.03f),
		new Vector2(0.17f, 0.03f),
		new Vector2(0.83f, 0.03f)
	};

	private readonly List<Vector2> _textMargins = new List<Vector2>
	{
		new Vector2(0.12f, 0.1f),
		new Vector2(0.12f, 0.1f),
		new Vector2(0.12f, 0.1f),
		new Vector2(0.12f, 0.1f)
	};

	public Transform TargetTransform
	{
		get
		{
			return _scenePositionTier.TargetTransform;
		}
		set
		{
			if (_scenePositionTier == null)
			{
				Debug.LogError("Setting TargetTransform before Awake");
				_scenePositionTier = GetComponent<ScenePositionTier>() ?? gameObject.AddComponent<ScenePositionTier>();
			}
			_scenePositionTier.TargetTransform = value;
		}
	}

	private void Awake()
	{
		SetCloud(CloudType.LeftThink, 800f, 400f);
		_scenePositionTier = GetComponent<ScenePositionTier>() ?? gameObject.AddComponent<ScenePositionTier>();
	}

	public void Chat(string content, float time, float delay = 0f, CloudType type = CloudType.LeftThink)
	{
		float num = 800f;
		float y = 400f;
		Vector2 sizeDelta = chatCloud.rectTransform.sizeDelta;
		if (type != _type || Math.Abs(num - sizeDelta.x) > 1f || Math.Abs(num - sizeDelta.y) > 1f)
		{
			SetCloud(type, num, y);
		}
		InternalChat(content, time, delay, type);
	}

	private void InternalChat(string content, float time, float delay = 0f, CloudType type = CloudType.LeftThink)
	{
		text.text = content;
		chatCloud.color = chatCloud.color.WithA(0f);
		text.alpha = 0f;
		text.ForceMeshUpdate();
		int lineCount = text.textInfo.lineCount;
		text.alignment = ((lineCount > 1) ? TextAlignmentOptions.Left : TextAlignmentOptions.Center);
		this.DOKill(complete: true);
		DOTween.Sequence().Insert(delay, chatCloud.DOFade(1f, 0.2f)).Insert(delay, text.DOFade(1f, 0.1f))
			.Insert(delay + time, chatCloud.DOFade(0f, 0.2f))
			.Insert(delay + time, text.DOFade(0f, 0.1f))
			.SetAutoKill(autoKillOnCompletion: true)
			.SetUpdate(isIndependentUpdate: true)
			.SetTarget(this)
			.SetLink(gameObject);
	}

	private void SetCloud(CloudType type, float x, float y)
	{
		_type = type;
		chatCloud.sprite = cloudSprites[(int)type];
		chatCloud.rectTransform.sizeDelta = new Vector2(x, y);
		chatCloud.transform.localPosition = new Vector2((0f - x) * _anchors[(int)type].x, (0f - y) * _anchors[(int)type].y);
		text.margin = new Vector4(_textMargins[(int)type].x * x, 0f, _textMargins[(int)type].y * x, 0f);
	}
}
