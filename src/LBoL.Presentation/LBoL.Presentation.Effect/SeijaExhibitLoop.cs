using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core.StatusEffects;
using UnityEngine;

namespace LBoL.Presentation.Effect;

public class SeijaExhibitLoop : MonoBehaviour
{
	[SerializeField]
	private GameObject particleTemplate;

	[SerializeField]
	private Transform root;

	[SerializeField]
	private Material particleMaterial;

	private void Start()
	{
		root.DestroyChildren();
		particleTemplate.SetActive(value: false);
	}

	[UsedImplicitly]
	public void OnPropertyChanged(StatusEffect effect)
	{
		Sprite sprite = ResourcesHelper.TryGetSprite<StatusEffect>(effect.Id);
		if ((object)sprite != null)
		{
			Sprite sprite2 = sprite;
			GameObject gameObject = Object.Instantiate(particleTemplate, root);
			gameObject.transform.localEulerAngles = new Vector3(Random.Range(-180, 180), Random.Range(-180, 180), 0f);
			gameObject.GetComponentInChildren<ParticleSystemRenderer>().material = new Material(particleMaterial)
			{
				mainTexture = sprite2.texture
			};
			gameObject.SetActive(value: true);
		}
	}
}
