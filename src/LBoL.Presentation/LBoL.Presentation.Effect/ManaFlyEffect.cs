using LBoL.Base;
using UnityEngine;

namespace LBoL.Presentation.Effect;

public class ManaFlyEffect : MonoBehaviour
{
	[SerializeField]
	private ParticleSystem[] particleSystems;

	[SerializeField]
	private AssociationList<ManaColor, Color> colorTable;

	private ParticleSystem.MinMaxGradient _pColor;

	private void Awake()
	{
		Gradient gradient = new Gradient();
		gradient.colorKeys = new GradientColorKey[6]
		{
			new GradientColorKey(colorTable[ManaColor.Red], 0f),
			new GradientColorKey(colorTable[ManaColor.Black], 0.2f),
			new GradientColorKey(colorTable[ManaColor.Blue], 0.4f),
			new GradientColorKey(colorTable[ManaColor.Green], 0.6f),
			new GradientColorKey(colorTable[ManaColor.White], 0.8f),
			new GradientColorKey(colorTable[ManaColor.Red], 1f)
		};
		Gradient gradient2 = gradient;
		_pColor = new ParticleSystem.MinMaxGradient(gradient2);
	}

	public void SetColor(ManaColor manaColor)
	{
		ParticleSystem[] array = particleSystems;
		for (int i = 0; i < array.Length; i++)
		{
			ParticleSystem.MainModule main = array[i].main;
			if (manaColor == ManaColor.Philosophy)
			{
				main.startColor = _pColor;
				continue;
			}
			Color color = (colorTable.TryGetValue(manaColor, out var value) ? value : Color.white);
			main.startColor = new ParticleSystem.MinMaxGradient(color);
		}
	}
}
