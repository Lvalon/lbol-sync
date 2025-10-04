namespace LBoL.Presentation;

public class ModInfo
{
	public string Name { get; set; }

	public string Version { get; set; }

	public ModInfo(string name, string version)
	{
		Name = name;
		Version = version;
	}
}
