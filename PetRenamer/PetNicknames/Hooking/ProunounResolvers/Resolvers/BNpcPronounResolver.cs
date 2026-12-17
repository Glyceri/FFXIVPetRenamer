using Dalamud.Excel.Sheets;
using PetRenamer.PetNicknames.Services.ServiceWrappers.Interfaces;

namespace PetRenamer.PetNicknames.Hooking.ProunounResolvers;

internal class BNpcPronounResolver : PronounResolver<BNpcName>
{
    public override bool Resolve(IPetSheets petSheets, uint rowId)
        => petSheets.GetPetFromBnpcName(rowId) != null;
}