using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.EntityLib.Cards.Other.Adventure;
using LBoL.EntityLib.Cards.Other.Misfortune;
using Yarn;

namespace LBoL.EntityLib.Adventures.Stage2;

public sealed class HatateInterview : Adventure
{
	protected override void InitVariables(IVariableStorage storage)
	{
		NewsPositive newsPositive = LBoL.Core.Library.CreateCard<NewsPositive>();
		storage.SetValue("$newsPositive", newsPositive.Id);
		storage.SetValue("$newsPositiveName", newsPositive.Name);
		NewsNegative newsNegative = LBoL.Core.Library.CreateCard<NewsNegative>();
		storage.SetValue("$newsNegative", newsNegative.Id);
		storage.SetValue("$newsNegativeName", newsNegative.Name);
		BefuddledLife befuddledLife = LBoL.Core.Library.CreateCard<BefuddledLife>();
		storage.SetValue("$befuddledLife", befuddledLife.Id);
		storage.SetValue("$befuddledLifeName", befuddledLife.Name);
		NewsEntertainment newsEntertainment = LBoL.Core.Library.CreateCard<NewsEntertainment>();
		storage.SetValue("$newsEntertainment", newsEntertainment.Id);
		storage.SetValue("$newsEntertainmentName", newsEntertainment.Name);
		NewsTidbit newsTidbit = LBoL.Core.Library.CreateCard<NewsTidbit>();
		storage.SetValue("$newsTidbit", newsTidbit.Id);
		storage.SetValue("$newsTidbitName", newsTidbit.Name);
	}
}
