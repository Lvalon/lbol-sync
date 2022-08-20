using UnityEngine;

namespace LBoL.Core.Dialogs;

public class DialogProgram : ScriptableObject
{
	[HideInInspector]
	[SerializeField]
	public byte[] bytes;
}
