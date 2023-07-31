using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using UnityEngine;

namespace LBoL.Presentation.Effect;

public class LoveGirlEffectManager : MonoBehaviour
{
	[SerializeField]
	private LoveGirlEffectView template;

	private readonly List<LoveGirlEffectView> list = new List<LoveGirlEffectView>();

	private float time;

	[UsedImplicitly]
	public void Add(int amount)
	{
		for (int i = 0; i < amount; i++)
		{
			LoveGirlEffectView item = Object.Instantiate(template, transform);
			list.Add(item);
		}
		Refresh();
	}

	[UsedImplicitly]
	public void Remove(int amount)
	{
		if (this.list.Count == 0)
		{
			return;
		}
		if (amount >= this.list.Count)
		{
			foreach (LoveGirlEffectView v in this.list)
			{
				v.transform.DOScale(0f, 0.2f).OnComplete(() =>
				{
					Object.Destroy(v.gameObject);
				});
			}
			this.list.Clear();
		}
		else
		{
			List<LoveGirlEffectView> list = this.list.Take(amount).ToList();
			foreach (LoveGirlEffectView v2 in list)
			{
				v2.transform.DOScale(0f, 0.2f).OnComplete(() =>
				{
					Object.Destroy(v2.gameObject);
				});
			}
			foreach (LoveGirlEffectView item in list)
			{
				this.list.Remove(item);
			}
		}
		Refresh();
	}

	private void Refresh()
	{
		if (list.Count <= 0)
		{
			return;
		}
		foreach (var item3 in list.WithIndices())
		{
			int item = item3.index;
			LoveGirlEffectView item2 = item3.elem;
			item2.orbitAngleOffset = item * 360 / list.Count;
			item2.phase = item * 30;
			item2.InTargetPosition = false;
			item2.EnterTargetSpeed = 0.5f;
		}
	}

	private void Update()
	{
		time += Time.unscaledDeltaTime;
		foreach (LoveGirlEffectView item in list)
		{
			item.Calculation(time, Time.unscaledDeltaTime);
		}
	}
}
