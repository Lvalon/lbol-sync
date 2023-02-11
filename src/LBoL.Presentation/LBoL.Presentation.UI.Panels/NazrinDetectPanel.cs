using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.EntityLib.Adventures.Shared23;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class NazrinDetectPanel : UiAdventurePanel<NazrinDetect>
{
	[SerializeField]
	private CanvasGroup panel;

	[SerializeField]
	private Transform pointer;

	[SerializeField]
	private Transform cursor;

	[SerializeField]
	private List<Image> iconList = new List<Image>();

	private int currentIndex;

	public override PanelLayer Layer => PanelLayer.Top;

	private void Update()
	{
		if (currentIndex != (int)pointer.eulerAngles.z / 60)
		{
			int index = currentIndex;
			currentIndex = (int)pointer.eulerAngles.z / 60;
			cursor.eulerAngles = new Vector3(0f, 0f, 30 + currentIndex * 60);
			iconList[currentIndex].transform.DOScale(1.1f, 0.1f).From(1f);
			iconList[index].transform.DOScale(1f, 0.1f).From(1.1f);
		}
	}

	public void StartPlate(int finalIndex)
	{
	}

	[RuntimeCommand("showWheel", "")]
	[UsedImplicitly]
	public IEnumerator ShowWheel()
	{
		pointer.transform.eulerAngles = Vector3.zero;
		Show();
		panel.DOFade(1f, 0.2f).From(0f);
		panel.transform.DOScale(1f, 0.5f).From(0.1f);
		yield return new WaitForSeconds(0.5f);
	}

	[RuntimeCommand("hideWheel", "")]
	[UsedImplicitly]
	public IEnumerator HideWheel()
	{
		panel.DOFade(0f, 0.5f).From(1f);
		yield return new WaitForSeconds(0.5f);
		Hide();
		yield return new WaitForSeconds(0.5f);
	}

	[RuntimeCommand("roll", "")]
	[UsedImplicitly]
	public IEnumerator Roll(int resultIndex)
	{
		pointer.transform.DORotate(new Vector3(0f, 0f, 3630 + resultIndex * 60), 4f, RotateMode.FastBeyond360).From(Vector3.zero);
		yield return new WaitForSeconds(5f);
	}
}
