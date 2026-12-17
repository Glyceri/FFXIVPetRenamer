namespace PetRenamer.PetNicknames.Hooking.ProunounResolvers.Interfaces;

internal interface IPronounResolveHandler
{
    bool Resolve(string sheetName, uint entry);
}