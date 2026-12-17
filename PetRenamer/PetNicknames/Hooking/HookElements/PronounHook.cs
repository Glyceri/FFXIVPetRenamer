using Dalamud.Hooking;
using Dalamud.Utility;
using FFXIVClientStructs.FFXIV.Client.System.String;
using FFXIVClientStructs.FFXIV.Component.Text;
using PetRenamer.PetNicknames.Hooking.ProunounResolvers.Interfaces;
using PetRenamer.PetNicknames.Services;
using PetRenamer.PetNicknames.Services.Interface;

namespace PetRenamer.PetNicknames.Hooking.HookElements;

internal unsafe class PronounHook : HookableElement
{
    private readonly IPronounResolveHandler PronounResolveHandler;
    
    private readonly Hook<Localize.Delegates.ProcessNoun> LocalizeProcessNounHook;
    
    public PronounHook(DalamudServices services, IPetServices petServices, IPronounResolveHandler pronounResolveHandler) 
        : base(services, petServices)
    {
        PronounResolveHandler   = pronounResolveHandler;
        LocalizeProcessNounHook = DalamudServices.Hooking.HookFromAddress<Localize.Delegates.ProcessNoun>((nint)Localize.MemberFunctionPointers.ProcessNoun, LocalizeProcessNounDetour);
    }

    public override void Init()
    {
        LocalizeProcessNounHook.Enable();
    }
    
    protected override void OnDispose()
    {
        LocalizeProcessNounHook.Dispose();
    }
    
    private bool LocalizeProcessNounDetour(Localize* localize, Localize.NounParams* nounParams, Utf8String* outString)
    {
        bool returner = LocalizeProcessNounHook.OriginalDisposeSafe(localize, nounParams, outString);
        
        if (nounParams == null)
        {
            return returner;
        }
        
        if (nounParams->SheetName.IsEmpty)
        {
            return returner;
        }
        
        string sheetString = nounParams->SheetName.ExtractText();
        
        if (!PronounResolveHandler.Resolve(sheetString, (uint)nounParams->RowId))
        {
            return returner;
        }
        
        PetServices.PronounService.PropegatePronoun();
        PetServices.PronounService.SetPronoun(outString->StringPtr.AsReadOnlySeString());
        
        return returner;
    }
}