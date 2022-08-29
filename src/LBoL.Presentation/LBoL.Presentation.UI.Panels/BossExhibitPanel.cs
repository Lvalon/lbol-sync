using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class BossExhibitPanel : UiPanel<Exhibit[]>
{
	[SerializeField]
	private List<Transform> contentList;

	[SerializeField]
	private ExhibitWidget exhibitPrefab;

	[SerializeField]
	private CanvasGroup tips;

	private readonly List<ExhibitWidget> _exhibitList = new List<ExhibitWidget>();

	public override PanelLayer Layer => PanelLayer.Bottom;

	protected override void OnShowing(Exhibit[] exhibits)
	{
		foreach (Transform content in contentList)
		{
			content.gameObject.SetActive(value: false);
		}
		foreach (var item in exhibits.WithIndices())
		{
			int i = item.index;
			Exhibit exhibit = item.elem;
			ExhibitWidget exhibitWidget = Object.Instantiate(exhibitPrefab, contentList[i]);
			exhibitWidget.transform.localScale = Vector3.one * 1.5f;
			exhibitWidget.Exhibit = exhibit;
			exhibitWidget.ShowCounter = false;
			_exhibitList.Add(exhibitWidget);
			contentList[i].GetComponent<CanvasGroup>().alpha = 0f;
			exhibitWidget.gameObject.AddComponent<Button>().onClick.AddListener(() =>
			{
				OnClickExhibit(exhibit, i);
			});
		}
		tips.alpha = 0f;
	}

	protected override void OnShown()
	{
		foreach (Transform content in contentList)
		{
			GameObject gameObject = content.gameObject;
			gameObject.SetActive(value: true);
			content.GetComponent<CanvasGroup>().DOFade(1f, 0.6f).From(0f)
				.SetUpdate(isIndependentUpdate: true)
				.SetLink(gameObject);
			content.GetComponentInChildren<Image>().transform.DORotate(new Vector3(0f, 0f, 360f), 5f, RotateMode.FastBeyond360).SetLoops(-1, LoopType.Incremental).SetEase(Ease.Linear)
				.SetUpdate(isIndependentUpdate: true)
				.SetLink(gameObject);
		}
	}

	protected override void OnHided()
	{
		_exhibitList.Clear();
		foreach (Transform content in contentList)
		{
			Object.Destroy(content.GetComponentInChildren<ExhibitWidget>().gameObject);
			content.gameObject.SetActive(value: false);
		}
	}

	private void OnClickExhibit(Exhibit exhibit, int index)
	{
		Debug.Log("Clicked: " + exhibit.DebugName);
		if (exhibit.Config.IsSentinel)
		{
			return;
		}
		foreach (Transform content in contentList)
		{
			content.GetComponentInChildren<Button>().enabled = false;
		}
		foreach (ExhibitWidget exhibit2 in _exhibitList)
		{
			exhibit2.GetComponent<ExhibitTooltipSource>().enabled = false;
		}
		StartCoroutine(CoGainExhibit(exhibit, index));
	}

	private IEnumerator CoGainExhibit(Exhibit exhibit, int index)
	{
		yield return Singleton<GameMaster>.Instance.CurrentGameRun.GainExhibitRunner(exhibit, triggerVisual: true, new VisualSourceData
		{
			SourceType = VisualSourceType.BossReward,
			Index = index
		});
		Hide();
	}

	public Vector3 GetRewardWorldPosition(int index)
	{
		return contentList[index].position;
	}

	public void OnPointerEnterTips()
	{
		tips.DOKill();
		tips.DOFade(1f, 0.2f).From(0f);
	}

	public void OnPointerExitTips()
	{
		tips.DOKill();
		tips.DOFade(0f, 0.2f).From(1f);
	}
}
