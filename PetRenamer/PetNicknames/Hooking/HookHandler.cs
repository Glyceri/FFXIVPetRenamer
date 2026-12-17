using PetRenamer.PetNicknames.Hooking.HookElements;
using PetRenamer.PetNicknames.Hooking.Interfaces;
using PetRenamer.PetNicknames.Hooking.ProunounResolvers.Interfaces;
using PetRenamer.PetNicknames.IPC.Interfaces;
using PetRenamer.PetNicknames.Services;
using PetRenamer.PetNicknames.Services.Interface;
using System;
using System.Collections.Generic;

namespace PetRenamer.PetNicknames.Hooking;

internal class HookHandler : IDisposable
{
    private readonly DalamudServices        DalamudServices;
    private readonly IPetServices           PetServices;
    private readonly ISharingDictionary     SharingDictionary;
    private readonly IIpcProvider           IpcProvider;
    private readonly IPronounResolveHandler PronounResolveHandler;
    
    private readonly List<IHookableElement> _hookableElements = [];

    public HookHandler(DalamudServices dalamudServices, IPetServices petServices, ISharingDictionary sharingDictionary, IIpcProvider ipcProvider, IPronounResolveHandler pronounResolveHandler)
    {
        DalamudServices       = dalamudServices;
        PetServices           = petServices;
        SharingDictionary     = sharingDictionary;
        IpcProvider           = ipcProvider;
        PronounResolveHandler = pronounResolveHandler;
        
        _Register();
        _Initialize();
    }

    public void Dispose()
    {
        foreach (IHookableElement hookableElement in _hookableElements)
        {
            hookableElement.Dispose();
        }
    }
    
    private void _Register()
    {
        Register(new TextElementHook(DalamudServices, PetServices));
        Register(new MirageHook(DalamudServices, PetServices));
        Register(new HoverHook(DalamudServices, PetServices));
        Register(new MapHook(DalamudServices, PetServices));
        Register(new PronounHook(DalamudServices, PetServices, PronounResolveHandler));
        Register(new TooltipHook(DalamudServices, PetServices));
        Register(new ActionMenuHook(DalamudServices, PetServices));
        Register(new XBMMonsterNotebookHook(DalamudServices, PetServices));
        Register(new XBMActivePetHook(DalamudServices, PetServices));
        Register(new XBMPresetPreviewHook(DalamudServices, PetServices));
        Register(new XBMPetActionDetailHook(DalamudServices, PetServices));
        Register(new XBMPetPartyHook(DalamudServices, PetServices));
        Register(new MinionNoteBookHook(DalamudServices, PetServices));
        Register(new TargetHook(DalamudServices, PetServices));
        Register(new IslandHook(DalamudServices, PetServices));
        Register(new CastHook(DalamudServices, PetServices));
        Register(new NamePlateHook(DalamudServices, PetServices));
        Register(new PartyHook(DalamudServices, PetServices));
        Register(new CharacterManagerHook(DalamudServices, PetServices, SharingDictionary, IpcProvider));
    }

    private void Register(IHookableElement element)
    {
        _hookableElements.Add(element);
    }
    
    private void _Initialize()
    {
        foreach (IHookableElement hookableElement in _hookableElements)
        {
            hookableElement.Init();
        }
    }
}
