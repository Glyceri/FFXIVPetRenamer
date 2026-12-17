using Dalamud.Game.Text.SeStringHandling;

namespace PetRenamer.PetNicknames.Services.ServiceWrappers.Interfaces;

internal interface IPronounService
{
    SeString? LastGottenPronoun         { get; }
    SeString? PreviousLastGottenPronoun { get; }
    
    void SetPronoun(SeString? pronoun);
    void PropegatePronoun();
}