using Lumina.Text.ReadOnly;

namespace PetRenamer.PetNicknames.Services.ServiceWrappers.Interfaces;

internal interface IPronounService
{
    ReadOnlySeString? LastGottenPronoun         { get; }
    ReadOnlySeString? PreviousLastGottenPronoun { get; }
    
    void SetPronoun(ReadOnlySeString? pronoun);
    void PropegatePronoun();
}