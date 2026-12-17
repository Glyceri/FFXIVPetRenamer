using Dalamud.Game.Text.SeStringHandling;
using PetRenamer.PetNicknames.Services.ServiceWrappers.Interfaces;

namespace PetRenamer.PetNicknames.Services.ServiceWrappers;

internal class PronounService : IPronounService
{
    public SeString? LastGottenPronoun         { get; private set; } = null;
    public SeString? PreviousLastGottenPronoun { get; private set; } = null;
    
    public void SetPronoun(SeString? pronoun)
        => LastGottenPronoun = pronoun;

    public void PropegatePronoun()
        => PreviousLastGottenPronoun = LastGottenPronoun;
}