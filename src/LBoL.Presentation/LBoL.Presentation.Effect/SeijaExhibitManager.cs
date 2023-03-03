using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core.StatusEffects;
using UnityEngine;

namespace LBoL.Presentation.Effect;

public class SeijaExhibitManager : MonoBehaviour
{
	[SerializeField]
	private List<SeijaExhibitView> templates;

	private readonly Dictionary<string, SeijaExhibitView> dictionary = new Dictionary<string, SeijaExhibitView>();

	private float time;

	[UsedImplicitly]
	public void AddExhibit(StatusEffect effect)
	{
		foreach (SeijaExhibitView template in templates)
		{
			if (!(template.name == effect.Id))
			{
				continue;
			}
			SeijaExhibitView value = Object.Instantiate(template, transform);
			dictionary.Add(effect.Id, value);
			if (dictionary.Count <= 0)
			{
				break;
			}
			{
				foreach (var item3 in dictionary.WithIndices())
				{
					KeyValuePair<string, SeijaExhibitView> item = item3.elem;
					item.Deconstruct(out var _, out var value2);
					int item2 = item3.index;
					SeijaExhibitView seijaExhibitView = value2;
					seijaExhibitView.orbitAngleOffset = item2 * 360 / dictionary.Count;
					seijaExhibitView.phase = item2 * 30;
					seijaExhibitView.InTargetPosition = false;
					seijaExhibitView.EnterTargetSpeed = 0.5f;
				}
				break;
			}
		}
	}

	private void Update()
	{
		time += Time.unscaledDeltaTime;
		foreach (KeyValuePair<string, SeijaExhibitView> item in dictionary)
		{
			item.Deconstruct(out var _, out var value);
			value.Calculation(time, Time.unscaledDeltaTime);
		}
	}

	public Transform GetExhibitTransform(string id)
	{
		foreach (var (text2, seijaExhibitView2) in dictionary)
		{
			if (text2 == id)
			{
				return seijaExhibitView2.transform;
			}
		}
		return null;
	}
}
