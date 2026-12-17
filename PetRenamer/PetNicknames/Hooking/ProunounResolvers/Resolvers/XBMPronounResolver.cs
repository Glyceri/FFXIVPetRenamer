using PetRenamer.PetNicknames.Services.ServiceWrappers.Interfaces;
using XBMPet = PetRenamer.PetNicknames.Services.ServiceWrappers.Sheets.XBMPetButActuallyWorkingSinceForSomeReasonWePutInUnsusedSheetsAndNowEverythingIsABreakingChangeBecauseWhyWouldntItBeLikeWhatAreWeGenuinelyDoingHere;

namespace PetRenamer.PetNicknames.Hooking.ProunounResolvers;

internal class XBMPronounResolver : PronounResolver<XBMPet>
{
    public override bool Resolve(IPetSheets petSheets, uint rowId)
    {
        XBMPet? pet = petSheets.GetSheetXBMPet(rowId);
        
        if (pet == null)
        {
            return false;
        }
        
        IPetSheetData? petSheetData = petSheets.GetPetFromIcon(pet.Value.Icon);
        
        return petSheetData != null;
    }
}