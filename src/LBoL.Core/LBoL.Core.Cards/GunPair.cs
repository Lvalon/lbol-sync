namespace LBoL.Core.Cards;

public class GunPair
{
	public string GunName { get; }

	public GunType GunType { get; set; }

	public GunPair(string gunName, GunType gunType)
	{
		GunName = gunName;
		GunType = gunType;
	}
}
