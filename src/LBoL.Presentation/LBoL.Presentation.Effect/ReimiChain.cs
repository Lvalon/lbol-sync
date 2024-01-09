using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.StatusEffects;
using UnityEngine;

namespace LBoL.Presentation.Effect;

public class ReimiChain : MonoBehaviour
{
	[SerializeField]
	private List<GameObject> particleList;

	[UsedImplicitly]
	public void OnPropertyChanged(StatusEffect effect)
	{
		for (int i = 0; i < particleList.Count; i++)
		{
			_ = effect.Limit;
			particleList[i].SetActive(i < 7 - effect.Count);
		}
	}
}
