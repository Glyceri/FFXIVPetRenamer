using Dalamud.Excel.Sheets;
using PetRenamer.PetNicknames.Services.ServiceWrappers.Interfaces;

namespace PetRenamer.PetNicknames.Hooking.ProunounResolvers.Interfaces;

internal class PetPronounResolver : PronounResolver<Pet>
{
    public override bool Resolve(IPetSheets petSheets, uint rowId)
        => petSheets.GetPetFromBnpcName(rowId) != null;
}