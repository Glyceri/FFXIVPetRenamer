using Dalamud.Utility;
using Lumina.Excel;
using PetRenamer.PetNicknames.Hooking.ProunounResolvers.Interfaces;
using PetRenamer.PetNicknames.Services.ServiceWrappers.Interfaces;
using System.Reflection;

namespace PetRenamer.PetNicknames.Hooking.ProunounResolvers;

internal abstract class PronounResolver<T> : IPronounResolver
    where T : struct, IExcelRow<T>
{
    protected PronounResolver()
    {
        SheetAttribute? sheetAttribute = typeof(T)
            .GetCustomAttribute<SheetAttribute>();
        
        if (sheetAttribute == null)
        {
            return;
        }
        
        if (sheetAttribute.Name.IsNullOrWhitespace())
        {
            return;
        }
        
        SheetName = sheetAttribute.Name;
    }
    
    public string SheetName 
        { get; } = string.Empty;
    
    public abstract bool Resolve(IPetSheets petSheets, uint rowId);
}