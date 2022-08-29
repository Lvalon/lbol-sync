using JetBrains.Annotations;
using LBoL.Core;
using UnityEngine;

namespace LBoL.Presentation.Effect;

public class ExhibitActivating : MonoBehaviour
{
	[SerializeField]
	private GameObject particleTemplate;

	[SerializeField]
	private Transform root;

	[SerializeField]
	private Material particleMaterial;

	private void Start()
	{
		particleTemplate.SetActive(value: false);
	}

	[UsedImplicitly]
	public void OnPropertyChanged(Exhibit exhibit)
	{
		Sprite sprite = ResourcesHelper.TryGetSprite<Exhibit>(exhibit.Id);
		if ((object)sprite != null)
		{
			Sprite sprite2 = sprite;
			GameObject gameObject = Object.Instantiate(particleTemplate, root);
			gameObject.GetComponentInChildren<ParticleSystemRenderer>().material = new Material(particleMaterial)
			{
				mainTexture = sprite2.texture
			};
			gameObject.SetActive(value: true);
		}
	}
}
