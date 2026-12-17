using Lumina.Excel;
using Dalamud.Excel.Sheets;
using PetRenamer.PetNicknames.PettableUsers.Interfaces;
using PetRenamer.PetNicknames.PettableUsers.Structs;
using PetRenamer.PetNicknames.Services.ServiceWrappers.Enums;
using PetRenamer.PetNicknames.Services.ServiceWrappers.Factory;
using PetRenamer.PetNicknames.Services.ServiceWrappers.Interfaces;
using PetRenamer.PetNicknames.Services.ServiceWrappers.Sheets;
using PetRenamer.PetNicknames.Services.ServiceWrappers.Structs;
using System;
using System.Collections.Generic;
using System.Linq;
using Action = Dalamud.Excel.Sheets.Action;

namespace PetRenamer.PetNicknames.Services.ServiceWrappers;

internal class SheetsWrapper : IPetSheets
{
    private readonly DalamudServices         DalamudServices;
    private readonly List<IPetSheetData>     PetSheetCache = [];
    private readonly ExcelSheet<Companion>   PetSheet;
    private readonly ExcelSheet<Pet>         BattlePetSheet;
    private readonly ExcelSheet<World>       WorldSheet;
    private readonly ExcelSheet<Action>      ActionSheet;
    private readonly ExcelSheet<BNpcName>    BNpcNameSheet;
    private readonly ExcelSheet<PetMirage>   PetMirageSheet;
    private readonly ExcelSheet<LogMessage>  LogMessageSheet;
    private readonly ExcelSheet<XBMPetButActuallyWorkingSinceForSomeReasonWePutInUnsusedSheetsAndNowEverythingIsABreakingChangeBecauseWhyWouldntItBeLikeWhatAreWeGenuinelyDoingHere>      XBMPetSheet;
    private readonly ExcelSheet<XBMElement>  XBMElements;
    private readonly ExcelSheet<Addon>       AddonSheet;
    
    public SheetsWrapper(DalamudServices dalamudServices)
    {
        DalamudServices  = dalamudServices;
        PetSheet         = dalamudServices.DataManager.GetExcelSheet<Companion>();
        WorldSheet       = dalamudServices.DataManager.GetExcelSheet<World>();
        BattlePetSheet   = dalamudServices.DataManager.GetExcelSheet<Pet>();
        ActionSheet      = dalamudServices.DataManager.GetExcelSheet<Action>();
        BNpcNameSheet    = dalamudServices.DataManager.GetExcelSheet<BNpcName>();
        PetMirageSheet   = dalamudServices.DataManager.GetExcelSheet<PetMirage>();
        LogMessageSheet  = dalamudServices.DataManager.GetExcelSheet<LogMessage>();
        XBMPetSheet      = dalamudServices.DataManager.GetExcelSheet<XBMPetButActuallyWorkingSinceForSomeReasonWePutInUnsusedSheetsAndNowEverythingIsABreakingChangeBecauseWhyWouldntItBeLikeWhatAreWeGenuinelyDoingHere>();
        XBMElements      = dalamudServices.DataManager.GetExcelSheet<XBMElement>();
        AddonSheet       = dalamudServices.DataManager.GetExcelSheet<Addon>();
        
        SetupSheetDataCache();
    }

    private void SetupSheetDataCache()
    {
        SetupCompanionSheet();
        SetupBattlePetSheet();
        SetupBeastMasterSheet();
    }
    
    private void SetupCompanionSheet()
    {
        foreach (Companion companion in PetSheet)
        {
            IPetSheetData? petSheetData = PetSheetDataFactory.CreatePetSheetData(this, DalamudServices, companion);
            
            if (petSheetData == null)
            {
                continue;
            }
            
            PetSheetCache.Add(petSheetData);
        }
    }

    private void SetupBattlePetSheet()
    {
        foreach (PetRegistration petRegistration in PluginConstants.BattlePetRegistrations)
        {
            IPetSheetData? petSheetData = PetSheetDataFactory.CreatePetSheetData(this, petRegistration);
            
            if (petSheetData == null)
            {
                continue;
            }
            
            PetSheetCache.Add(petSheetData);
        }
    }
    
    private void SetupBeastMasterSheet()
    {
        foreach (PetRegistration petRegistration in PluginConstants.BeastMasterPetRegistrations)
        {
            IPetSheetData? petSheetData = PetSheetDataFactory.CreatePetSheetDataBeastMaster(this, petRegistration);
            
            if (petSheetData == null)
            {
                continue;
            }
            
            PetSheetCache.Add(petSheetData);
        }
    }
    
    public Action? GetAction(uint actionId) 
        => ActionSheet.GetRowOrDefault(actionId);

    public BNpcName? GetBNpcName(uint bnpcId) 
        => BNpcNameSheet.GetRowOrDefault(bnpcId);

    public PetMirage? GetPetMirage(uint petMirageId)
        => petMirageId != 0 ? PetMirageSheet.GetRowOrDefault(petMirageId) : null;

    public string GetWorldName(ushort worldId)
    {
        if (WorldSheet.TryGetRow(worldId, out World world))
        {
            return world.InternalName.ExtractText();
        }
        
        return string.Empty;
    }
    
    public LogMessage? GetLogMessage(uint logMessageId)
        => LogMessageSheet.GetRowOrDefault(logMessageId);
    
    public IPetSheetData? GetPet(PetSkeleton skeletonId)
        => PetSheetCache.FirstOrDefault(t => t.Model == skeletonId);

    public IPetSheetData[] AllPets
        => PetSheetCache.ToArray();
    
    public IPetSheetData? GetPetFromName(string name)
    {
        int sheetCount = PetSheetCache.Count;

        for (int i = 0; i < sheetCount; i++)
        {
            IPetSheetData pet = PetSheetCache[i];

            if (!pet.IsPet(name))
            {
                continue;
            }

            return pet;
        }

        return null;
    }

    private int? ToSoftIndex(PetSkeleton petSkeleton)
    {
        int? index = null;
        
        for (int i = 0; i < PluginConstants.BaseSkeletons.Length; i++)
        {
            if (petSkeleton != PluginConstants.BaseSkeletons[i])
            {
                continue;
            }
            
            index = i;
            
            break;
        }
        
        return index;
    }
    
    public int? CastToSoftIndex(uint castId)
    {
        if (castId == 0)
        {
            return null;
        }
        
        PetSkeleton? foundSkeleton = PetRegistration.GetRegistrationFromAction(castId)?.PetSkeleton;
        
        if (foundSkeleton == null)
        {
            return null;
        }
        
        return ToSoftIndex(foundSkeleton.Value);
    }

    public IPetSheetData? GetPetFromIcon(uint iconId)
    {
        int sheetCount = PetSheetCache.Count;

        for (int i = 0; i < sheetCount; i++)
        {
            IPetSheetData pet = PetSheetCache[i];

            if (pet.Icon != iconId)
            {
                continue;
            }

            return pet;
        }

        return null;
    }

    public IPetSheetData? GetPetFromAction(ActionData actionData)
    {
        if (actionData.ActionId == 0)
        {
            return null;
        }
        
        int sheetCount = PetSheetCache.Count;

        for (int i = 0; i < sheetCount; i++)
        {
            IPetSheetData pet = PetSheetCache[i];
            
            if (!pet.IsAction(actionData))
            {
                continue;
            }

            return pet;
        }

        return null;
    }

    public IPetSheetData MakeSoft(IPettableUser user, IPetSheetData oldData)
    {
        if (oldData.Model.SkeletonType != SkeletonType.BattlePet)
        {
            return oldData;
        }

        int? softIndex = ToSoftIndex(oldData.Model);
        
        if (softIndex == null)
        {
            return oldData;
        }

        return GetFromSoftIndex(user, oldData, softIndex.Value);
    }

    private IPetSheetData GetFromSoftIndex(IPettableUser user, IPetSheetData oldData, int softIndex)
    {
        PetSkeleton? softSkeleton = user.DataBaseEntry.GetSoftSkeleton(softIndex);

        if (softSkeleton == null)
        {
            return oldData;
        }

        IPetSheetData? softPetData = GetPet(softSkeleton.Value);

        if (softPetData == null)
        {
            return oldData;
        }

        return oldData.MakeSoft(softPetData);
    }

    public IPetSheetData[] GetLegacyPets(int legacyModelId)
        => PetSheetCache.Where(data => data.LegacyModelId == legacyModelId).ToArray();

    public List<IPetSheetData> GetMissingBattlePets(List<PetSkeleton> battlePetSkeletons)
    {
        List<IPetSheetData> sheetData = [];

        foreach(IPetSheetData data in PetSheetCache)
        {
            PetSkeleton model = data.Model;

            if (model.SkeletonType != SkeletonType.BattlePet)
            {
                continue;
            }

            if (battlePetSkeletons.Contains(model))
            {
                continue;
            }

            sheetData.Add(data);
        }

        return sheetData;
    }

    public Pet? GetSheetPet(uint index)
        => BattlePetSheet.GetRowOrDefault(index);
    
    public XBMPetButActuallyWorkingSinceForSomeReasonWePutInUnsusedSheetsAndNowEverythingIsABreakingChangeBecauseWhyWouldntItBeLikeWhatAreWeGenuinelyDoingHere? GetSheetXBMPet(uint index)
        => XBMPetSheet.GetRowOrDefault(index);
    
    public XBMElement? GetXBMElement(uint index)
        => XBMElements.GetRowOrDefault(index);
    
    public string GetAddonString(uint index)
        => AddonSheet.GetRowOrDefault(index)?.Text.ExtractText() ?? string.Empty;

    public Companion? GetSheetCompanion(uint index)
        => PetSheet.GetRowOrDefault(index);
    
    public IPetSheetData? GetPetFromBnpcName(uint bNpcId)
        => PetSheetCache.FirstOrDefault(p => string.Equals(p.Singular, GetBNpcName(bNpcId)?.Singular.ExtractText(), StringComparison.InvariantCultureIgnoreCase));
            
    [Obsolete]
    public PetSkeleton[] GetObsoleteIDsFromClass(LegacySkeletonType classJob)
    {
        PetRegistration[] registrations = PetRegistration.GetRegistrationsFromClass(classJob);
        PetSkeleton[]     skeletons     = new PetSkeleton[registrations.Length];
        
        for (int i = 0; i < registrations.Length; i++)
        {
            skeletons[i] = registrations[i].PetSkeleton;
        }

        return skeletons;
    }
}
