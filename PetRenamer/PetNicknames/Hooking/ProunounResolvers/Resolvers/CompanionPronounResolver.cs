using Dalamud.Excel.Sheets;
using PetRenamer.PetNicknames.Services.ServiceWrappers.Enums;
using PetRenamer.PetNicknames.Services.ServiceWrappers.Interfaces;
using PetRenamer.PetNicknames.Services.ServiceWrappers.Structs;

namespace PetRenamer.PetNicknames.Hooking.ProunounResolvers;

internal class CompanionPronounResolver : PronounResolver<Companion>
{
    public override bool Resolve(IPetSheets petSheets, uint rowId)
    {
        Companion? companion = petSheets.GetSheetCompanion(rowId);
        
        if (companion == null)
        {
            return false;
        }
        
        IPetSheetData? petSheetData = petSheets.GetPet(new PetSkeleton(SkeletonType.Minion, companion.Value.Model.RowId));
        
        return petSheetData != null;
    }
}