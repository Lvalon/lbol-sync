using System;
using DG.Tweening;
using LBoL.Base;
using LBoL.Core.Stations;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class MapLineWidget : MonoBehaviour
{
	public enum LineStatus
	{
		NotAcrossed,
		Active,
		Acrossing,
		Acrossed,
		Passed
	}

	[SerializeField]
	private Image lineOrigin;

	[SerializeField]
	private Image crossingLineOrigin;

	[SerializeField]
	private Image linePass;

	[SerializeField]
	private AssociationList<Sprite, Sprite> lineSpritePairs;

	private readonly Color _passedColor = new Color(1f, 1f, 1f, 0.5f);

	private const float DefaultMinus = 120f;

	private const float BossMinus = 300f;

	public LineStatus Status { get; private set; }

	public MapNodeWidget SourceWidget { get; private set; }

	public MapNodeWidget TargetWidget { get; private set; }

	public int SourceX => SourceWidget.X;

	public int SourceY => SourceWidget.Y;

	public int TargetX => TargetWidget.X;

	public int TargetY => TargetWidget.Y;

	public void Initialize(MapNodeWidget sourceWidget, MapNodeWidget targetWidget, RandomGen uiRng)
	{
		SourceWidget = sourceWidget;
		TargetWidget = targetWidget;
		int index = uiRng.NextInt(0, lineSpritePairs.Keys.Count - 1);
		lineOrigin.sprite = lineSpritePairs.EntryAt(index).key;
		linePass.sprite = lineSpritePairs.EntryAt(index).value;
		Vector2 grid = sourceWidget.Grid;
		Vector2 grid2 = targetWidget.Grid;
		if (sourceWidget.MapNode.StationType == StationType.Boss)
		{
			Debug.LogWarning("现在没考虑Boss节点后面还能接其他节点的情况，UI显示是不正确的");
		}
		float num2;
		if (targetWidget.MapNode.StationType == StationType.Boss)
		{
			float num = 180f / (grid2 - grid).magnitude;
			transform.localPosition = grid * (1f + num) / 2f + grid2 * (1f - num) / 2f;
			num2 = (grid2 - grid).magnitude - 120f - 300f;
		}
		else
		{
			transform.localPosition = (grid + grid2) / 2f;
			num2 = (grid2 - grid).magnitude - 240f;
		}
		GetComponent<RectTransform>().sizeDelta = new Vector2(num2, num2 / 10f);
		transform.localRotation = Quaternion.Euler(0f, 0f, Vector2.SignedAngle(Vector2.right, grid2 - grid));
		SetLineImage(Status == LineStatus.Acrossed);
		if (Status == LineStatus.Passed)
		{
			lineOrigin.color = _passedColor;
		}
	}

	public void SetLineStatus(LineStatus status)
	{
		Status = status;
		switch (Status)
		{
		case LineStatus.Acrossing:
			StartLineTween(0.5f);
			break;
		case LineStatus.Acrossed:
			lineOrigin.fillAmount = 0f;
			linePass.fillAmount = 1f;
			break;
		case LineStatus.Passed:
			lineOrigin.color = _passedColor;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case LineStatus.NotAcrossed:
		case LineStatus.Active:
			break;
		}
	}

	private void SetLineImage(bool acrossed)
	{
		if (acrossed)
		{
			lineOrigin.fillAmount = 0f;
			linePass.fillAmount = 1f;
		}
		else
		{
			lineOrigin.fillAmount = 1f;
			linePass.fillAmount = 0f;
		}
	}

	private void StartLineTween(float time)
	{
		lineOrigin.DOFillAmount(0f, time).SetUpdate(isIndependentUpdate: true);
		crossingLineOrigin.fillAmount = 0f;
		crossingLineOrigin.DOFillAmount(1f, time).SetUpdate(isIndependentUpdate: true);
		linePass.DOFillAmount(1f, time).SetUpdate(isIndependentUpdate: true);
	}

	public void SetLineCrossing()
	{
		crossingLineOrigin.gameObject.SetActive(value: true);
		lineOrigin.gameObject.SetActive(value: false);
		linePass.gameObject.SetActive(value: false);
	}
}
