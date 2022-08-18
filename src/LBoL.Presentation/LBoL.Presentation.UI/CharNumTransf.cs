using System.Text;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.UI;

[RequireComponent(typeof(TMP_InputField))]
public class CharNumTransf : MonoBehaviour
{
	private TMP_InputField inputField;

	public int MaxLimit;

	private void Awake()
	{
		if (inputField == null)
		{
			inputField = GetComponent<TMP_InputField>();
		}
	}

	private void Start()
	{
		inputField.onValidateInput = _OnValidateInput;
	}

	private char _OnValidateInput(string text, int charIndex, char addedChar)
	{
		if (GetTransCharNum(text) + GetTransCharNum(addedChar.ToString()) > MaxLimit)
		{
			return '\0';
		}
		return addedChar;
	}

	private int GetTransCharNum(string text)
	{
		int num = 0;
		char[] array = text.ToCharArray();
		foreach (char singChar in array)
		{
			num += SingleCharTrans(singChar);
		}
		return num;
	}

	private int SingleCharTrans(char singChar)
	{
		int num = Encoding.UTF8.GetBytes(singChar.ToString()).Length;
		if (num >= 2)
		{
			num = 2;
		}
		return num;
	}
}
