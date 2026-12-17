using PetRenamer.PetNicknames.Hooking.ProunounResolvers.Interfaces;
using PetRenamer.PetNicknames.Services.Interface;
using System;
using System.Collections.Generic;

namespace PetRenamer.PetNicknames.Hooking.ProunounResolvers;

internal class PronounResolverHandler : IPronounResolveHandler
{
    private readonly IPetServices PetServices;
    
    private readonly List<IPronounResolver> _resolvers = [];
    
    public PronounResolverHandler(IPetServices petServices)
    {
        PetServices = petServices;
        
        _Register();
    }
    
    private void _Register()
    {
        _resolvers.Add(new PetPronounResolver());
        _resolvers.Add(new CompanionPronounResolver());
        _resolvers.Add(new BNpcPronounResolver());
        _resolvers.Add(new XBMPronounResolver());
    }
    
    public bool Resolve(string sheetName, uint entry)
    {
        foreach (IPronounResolver resolver in _resolvers)
        {
            if (!string.Equals(sheetName, resolver.SheetName, StringComparison.InvariantCultureIgnoreCase))
            {
                continue;
            }
            
            return resolver.Resolve(PetServices.PetSheets, entry);
        }
        
        return false;
    }
}