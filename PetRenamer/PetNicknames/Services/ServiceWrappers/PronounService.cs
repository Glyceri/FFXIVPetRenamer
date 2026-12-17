using Lumina.Text.ReadOnly;
using PetRenamer.PetNicknames.Services.ServiceWrappers.Interfaces;

namespace PetRenamer.PetNicknames.Services.ServiceWrappers;

internal class PronounService : IPronounService
{
    public ReadOnlySeString? LastGottenPronoun         { get; private set; } = null;
    public ReadOnlySeString? PreviousLastGottenPronoun { get; private set; } = null;
    
    public void SetPronoun(ReadOnlySeString? pronoun)
        => LastGottenPronoun = pronoun;

    public void PropegatePronoun()
        => PreviousLastGottenPronoun = LastGottenPronoun;
}