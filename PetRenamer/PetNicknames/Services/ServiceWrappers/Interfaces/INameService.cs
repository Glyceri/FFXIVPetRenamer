using PetRenamer.PetNicknames.Services.ServiceWrappers.Enums;

namespace PetRenamer.PetNicknames.Services.ServiceWrappers.Interfaces;

internal interface INameService
{
    string? GetName(NameType nameType, IPetSheetData petData);
}