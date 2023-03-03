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
		if (sprite != null)
		{
			GameObject gameObject = Object.Instantiate(particleTemplate, root);
			ParticleSystemRenderer componentInChildren = gameObject.GetComponentInChildren<ParticleSystemRenderer>();
			Material material = new Material(particleMaterial)
			{
				mainTexture = sprite.texture
			};
			componentInChildren.material = material;
			gameObject.SetActive(value: true);
		}
	}
}
