using PetRenamer.PetNicknames.Services.ServiceWrappers.Enums;
using PetRenamer.PetNicknames.Services.ServiceWrappers.Interfaces;

namespace PetRenamer.PetNicknames.Services.ServiceWrappers;

internal class NameService : INameService
{
    private readonly IStringHelper   StringHelper;
    private readonly IPronounService PronounService;
    
    public NameService(IStringHelper stringHelper, IPronounService pronounService)
    {
        StringHelper   = stringHelper;
        PronounService = pronounService;
    }
        
    private string GetRawName(IPetSheetData petData)
        => petData.Singular;
    
    private string? GetPronoun()
        => PronounService?.LastGottenPronoun?.ExtractText();
    
    private string GetActionName(IPetSheetData petData)
        => StringHelper.CleanupActionString(petData.ActionName);
    
    public string? GetName(NameType nameType, IPetSheetData petData)
        => nameType switch
        {
            NameType.Raw     => GetRawName(petData),
            NameType.Pronoun => GetPronoun(),
            NameType.Action  => GetActionName(petData),
            _                => null
        };
}