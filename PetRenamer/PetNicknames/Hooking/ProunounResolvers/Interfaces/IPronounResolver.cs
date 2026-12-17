using PetRenamer.PetNicknames.Services.ServiceWrappers.Interfaces;

namespace PetRenamer.PetNicknames.Hooking.ProunounResolvers.Interfaces;

interface IPronounResolver
{
    string SheetName { get; }
    
    bool Resolve(IPetSheets petSheets, uint rowId);
}