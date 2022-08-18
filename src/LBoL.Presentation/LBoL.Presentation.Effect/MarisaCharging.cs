using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.StatusEffects;
using UnityEngine;

namespace LBoL.Presentation.Effect;

public class MarisaCharging : MonoBehaviour
{
	[SerializeField]
	private List<GameObject> particleList;

	[UsedImplicitly]
	public void OnPropertyChanged(StatusEffect effect)
	{
		StartType(effect.Level);
	}

	private void StartType(int type)
	{
		for (int i = 0; i < particleList.Count; i++)
		{
			particleList[i].SetActive(i < type);
		}
	}
}
