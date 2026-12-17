using Dalamud.Game.Chat;
using Dalamud.Game.Text;
using Dalamud.Utility;
using FFXIVClientStructs.FFXIV.Component.GUI;
using Lumina.Text.Payloads;
using Lumina.Text.ReadOnly;
using PetRenamer.PetNicknames.PettableUsers.Interfaces;
using PetRenamer.PetNicknames.Services.Interface;
using PetRenamer.PetNicknames.Services.ServiceWrappers.Enums;
using PetRenamer.PetNicknames.Services.ServiceWrappers.Interfaces;
using PetRenamer.PetNicknames.Services.ServiceWrappers.LanguageBased.Values;
using PetRenamer.PetNicknames.Services.ServiceWrappers.Statics;
using PetRenamer.PetNicknames.Services.ServiceWrappers.Structs;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;
using System.Text;

namespace PetRenamer.PetNicknames.Services.ServiceWrappers;

internal class StringHelperWrapper : IStringHelper
{
    /// <summary>
    /// Basically, if Pet Nicknames has touched a string it will get these macro's planted in front.
    /// They sort of kind of do nothing if left empty.
    /// </summary>
    private static readonly MacroCode[] IdentifierLayout =
    [
        MacroCode.Caps,
        MacroCode.Fixed,
        MacroCode.Caps,
        MacroCode.Fixed,
        MacroCode.Caps,
        MacroCode.Fixed,
    ];

    private static readonly EmptySpaceValue ReplaceEmptySpaceFor = new EmptySpaceValue()
    {
        EnglishValue = true,
        GermanValue  = true,
        FrenchValue  = true,
    };
    
    private readonly IPetServices    PetServices;
    private readonly IUserList       UserList;
    private readonly DalamudServices DalamudServices;
    
    public StringHelperWrapper(IPetServices petServices, DalamudServices dalamudServices, IUserList userList) 
    { 
        PetServices     = petServices;
        UserList        = userList;
        DalamudServices = dalamudServices;
    }
    
    private bool GetFloat(string? stringValue, [NotNullWhen(true)] out float value)
        => float.TryParse(stringValue, NumberStyles.Float, CultureInfo.InvariantCulture, out value);

    public Vector3? ParseVector3(string? line)
    {
        if (line.IsNullOrWhitespace())
        {
            return null;
        }

        if (line == "null")
        {
            return null;
        }

        if (!line.StartsWith('<') && !line.EndsWith('>'))
        {
            return null;
        }

        line = line.CleanString(["<", ">"]);

        string[] numbers = line.Split(',');

        if (numbers.Length != 3)
        {
            return null;
        }

        if (!GetFloat(numbers[0], out float x) || !GetFloat(numbers[1], out float y) || !GetFloat(numbers[2], out float z))
        {
            return null;
        }
        
        return new Vector3(x, y, z);
    }

    public ReadOnlySeString WrapInColor(string text, Vector3? edgeColor = null, Vector3? textColor = null)
    {
        using RentedSeStringBuilder seStringBuilder = new RentedSeStringBuilder();

        if (textColor != null)
        {
            _ = seStringBuilder.PushColorRgba(new Vector4(textColor.Value, 1f));
        }

        if (edgeColor != null)
        {
            _ = seStringBuilder.PushEdgeColorRgba(new Vector4(edgeColor.Value, 1f));
        }

        _ = seStringBuilder.Append(text);

        if (edgeColor != null)
        {
            _ = seStringBuilder.PopEdgeColor();
        }

        if (textColor != null)
        {
            _ = seStringBuilder.PopColor();
        }

        return seStringBuilder.ToReadOnlySeString();
    }
    
    public bool ReplaceChat(Configuration.ColourConfig colourConfig, IHandleableChatMessage chatMessage, IPettablePet? pettablePet, NameType nameType) 
    { 
        ReadOnlySeString seString        = chatMessage.Message; 
        bool             madeReplacement = ReplaceSeString(colourConfig, ref seString, pettablePet, nameType, StringReplaceFlags.None); 
         
        chatMessage.Message              = seString; 
         
        return madeReplacement; 
    } 
     
    public bool ReplaceChat(Configuration.ColourConfig colourConfig, IHandleableChatMessage chatMessage, IPetSheetData? petData, NameType nameType, IPettableUser? user = null) 
    { 
        ReadOnlySeString seString        = chatMessage.Message; 
        bool             madeReplacement = ReplaceSeString(colourConfig, ref seString, petData, nameType, user, StringReplaceFlags.None); 
        
        chatMessage.Message              = seString; 
         
        return madeReplacement; 
    } 
    
    private unsafe bool MakeSeString(AtkTextNode* atkNode, StringReplaceFlags flags, [NotNullWhen(true)] out ReadOnlySeString? seString) 
    { 
        seString = null; 
         
        if (atkNode == null) 
        { 
            return false; 
        } 
         
        if (atkNode->OriginalTextPointer.HasValue && flags.HasFlag(StringReplaceFlags.AllowOriginalPointer)) 
        { 
            // This is so text that gets cut off like Emerald Carbu... gets a chance to replace properly still. 
            seString = atkNode->OriginalTextPointer.AsReadOnlySeString();
        } 
        else 
        { 
            seString = atkNode->NodeText.AsReadOnlySeString();
        } 
         
        return true; 
    } 
    
    public unsafe bool ReplaceAtkString(Configuration.ColourConfig colourConfig, AtkTextNode* atkNode, IPetSheetData? petData, NameType nameType, IPettableUser? user = null, StringReplaceFlags flags = StringReplaceFlags.AllowIdentifier | StringReplaceFlags.AllowOriginalPointer) 
    { 
        if (!MakeSeString(atkNode, flags, out ReadOnlySeString? seString)) 
        { 
            return false; 
        } 
        
        ReadOnlySeString valueSeString = seString.Value;
         
        bool madeReplacement = ReplaceSeString(colourConfig, ref valueSeString, petData, nameType, user, flags); 
        
        atkNode->SetText(valueSeString); 
        
        return madeReplacement; 
    } 
    
    public unsafe bool ReplaceAtkString(Configuration.ColourConfig colourConfig, AtkTextNode* atkNode, IPettablePet? pettablePet, NameType nameType, StringReplaceFlags flags = StringReplaceFlags.AllowIdentifier | StringReplaceFlags.AllowOriginalPointer)
        => ReplaceAtkString(colourConfig, atkNode, pettablePet?.PetData, nameType, pettablePet?.Owner, flags);
    
    private bool ReplaceSeString(Configuration.ColourConfig colourConfig, ref ReadOnlySeString seString, IPettablePet? pettablePet, NameType nameType, StringReplaceFlags flags = StringReplaceFlags.AllowIdentifier | StringReplaceFlags.AllowOriginalPointer) 
    { 
        if (pettablePet == null) 
        { 
            return false; 
        } 
         
        IPettableUser? owner    = pettablePet.Owner; 
        IPetSheetData? petData  = pettablePet.PetData; 
         
        return ReplaceSeString(colourConfig, ref seString, petData, nameType, owner, flags); 
    } 
    
    private bool ReplaceSeString(Configuration.ColourConfig colourConfig, ref ReadOnlySeString seString, IPetSheetData? petData, NameType nameType, IPettableUser? user = null, StringReplaceFlags flags = StringReplaceFlags.AllowIdentifier | StringReplaceFlags.AllowOriginalPointer) 
    { 
        if (petData == null) 
        { 
            return false; 
        } 
 
        string? baseName = PetServices.NameService.GetName(nameType, petData); 
         
        if (baseName.IsNullOrWhitespace()) 
        { 
            return false; 
        } 
         
        return ReplaceSeString(colourConfig, ref seString, petData.Model, baseName, user, flags); 
    } 
    
    public bool ReplaceSeString(Configuration.ColourConfig colourConfig, ref ReadOnlySeString seString, PetSkeleton petSkeleton, string baseName, IPettableUser? user = null, StringReplaceFlags flags = StringReplaceFlags.AllowIdentifier | StringReplaceFlags.AllowOriginalPointer)
    {
        if (!colourConfig.Enabled)
        {
            return false;
        }
        
        user ??= UserList.LocalPlayer;
        
        if (user == null)
        {
            return false;
        }
        
        string? customName = user.GetCustomName(petSkeleton);
        
        if (customName.IsNullOrWhitespace())
        {
            return false;
        }
        
        user.GetDrawColours(petSkeleton, colourConfig, out Vector3? edgeColour, out Vector3? textColour); 
         
        return ReplaceSeString(ref seString, baseName, customName, edgeColour, textColour, flags); 
    }
    
    private bool ReplaceSeString(ref ReadOnlySeString seString, string baseName, string customName, Vector3? edgeColour, Vector3? textColour, StringReplaceFlags flags = StringReplaceFlags.AllowIdentifier | StringReplaceFlags.AllowOriginalPointer)
    {
        bool usesIdentifier = flags.HasFlag(StringReplaceFlags.AllowIdentifier);
        
        if (usesIdentifier && HasIdentifier(ref seString))
        {
            return false;
        }
        
        if (baseName.IsNullOrWhitespace() || customName.IsNullOrWhitespace())
        {
            return false;
        }
        
        ReadOnlySeString baseSeString = new ReadOnlySeString(baseName);
        
        if (!ToLowerUtf8(baseSeString, out ReadOnlySeString? loweredBaseSeString))
        {
            return false;
        }
        
        RentedSeStringBuilder seStringBuilder = new RentedSeStringBuilder();

        // Luckily, most strings I even call my replace on is 1 payload
        foreach (ReadOnlySePayload payload in seString)
        {
            if (payload.Type != ReadOnlySePayloadType.Text)
            {
                seStringBuilder.Append(payload);
                
                continue;
            }
            
            ReadOnlySpan<byte> payloadSpan   = payload.Body.Span;
            ReadOnlySeString   payloadString = new ReadOnlySeString(payload.Body.Span);
            
            if (!ToLowerUtf8(payloadString, out ReadOnlySeString? loweredPayloadString))
            {
                seStringBuilder.Append(payload);
                
                continue;
            }
            
            ReadOnlySeStringSpan loweredPayloadSeStringSpan = loweredPayloadString.Value.AsSpan();
            ReadOnlySpan<byte>   loweredPayloadSpan         = loweredPayloadSeStringSpan.Data;
            int                  index                      = loweredPayloadSpan.IndexOf(loweredBaseSeString.Value);
            int                  higherIndex                = index + baseSeString.ByteLength;

            if (index < 0 || higherIndex > payloadSpan.Length)
            {
                seStringBuilder.Append(payload);
                
                continue;
            }
                
            ReadOnlySpan<byte> preSpan  = payloadSpan[..index];
            ReadOnlySpan<byte> postSpan = payloadSpan[higherIndex..];
            
            ReadOnlySeString wrappedCustomName = WrapInColor(customName, edgeColour, textColour);
            
            if (usesIdentifier)
            {
                AppendIdentifier(ref seStringBuilder);
            }
            
            seStringBuilder.Append(preSpan);
            seStringBuilder.Append(wrappedCustomName);
            seStringBuilder.Append(postSpan);
        }
        
        seString = seStringBuilder.ToReadOnlySeString();
        
        seStringBuilder.Dispose();
        
        return true;
    }
    
    
    private bool ToLowerUtf8(ReadOnlySeString input, [NotNullWhen(true)] out ReadOnlySeString? output)
    {
        output = null;
        
        int        byteSize = input.ByteLength;
        bool       smoll    = byteSize <= 256;
        byte[]?    rented   = null;
        Span<byte> buffer   = smoll ? stackalloc byte[byteSize] : rented = new byte[byteSize];
        
        int  newBufferLength = ToLowerUtf8(input.AsSpan().Data, buffer);
        bool isSameSize      = (newBufferLength == input.ByteLength);
        
        if (isSameSize)
        {
            output = new ReadOnlySeString(buffer);
        }
        
        if (rented != null)
        {
            ArrayPool<byte>.Shared.Return(rented);
        }
        
        return isSameSize;
    }
    
    /// <returns>Length</returns>
    private int ToLowerUtf8(ReadOnlySpan<byte> source, Span<byte> destination)
    {
        int        charCount = Encoding.UTF8.GetCharCount(source);
        char[]?    rented    = null;
        bool       tiny      = charCount <= 256;
        Span<char> buffer    = tiny ? stackalloc char[512] : rented = ArrayPool<char>.Shared.Rent(charCount * 2); // Either stack alloc it or heap alloc it, even on the heap its shared.
        
        try 
        {
            Span<char> decoded = buffer[..charCount];
            Span<char> lowered = buffer.Slice(charCount, charCount);
    
            Encoding.UTF8.GetChars(source, decoded);
            
            decoded.ToLowerInvariant(lowered);

            return Encoding.UTF8.TryGetBytes(lowered, destination, out int written) ? written : -1;
        }
        finally
        {
            if (rented is not null)
            {
                ArrayPool<char>.Shared.Return(rented);
            }
        }
    }
    
    private void AppendIdentifier(ref RentedSeStringBuilder seStringBuilder)
    {
        for (int i = 0; i < IdentifierLayout.Length; i++)
        {
            MacroCode curCode = IdentifierLayout[i];
            
            seStringBuilder.BeginMacro(curCode);
            seStringBuilder.EndMacro();
        }
    }
    
    private bool HasIdentifier(ref ReadOnlySeString seString)
    {
        int       counter = -1;
        MacroCode curCode = MacroCode.Caps;
        
        foreach (ReadOnlySePayload payload in seString)
        {
            counter++;
            
            if (counter >= IdentifierLayout.Length)
            {
                return true;
            }
            
            if (payload.Type != ReadOnlySePayloadType.Macro)
            {
                return false;
            }
            
            if (payload.MacroCode == IdentifierLayout[counter])
            {
                continue;
            }
            
            return false;
        }
        
        return true;
    }
    
    private void PrintStringMakeup(ref ReadOnlySeString seString)
    {
        string makeupString = "[";
        
        foreach (ReadOnlySePayload payload in seString)
        {
            makeupString += payload.Type.ToString();
            makeupString += ", ";
        }
        
        makeupString += "]";
        
        PetServices.PetLog.DevLogFatal(makeupString);
    }

    public string CleanupActionString(string str)
        => str.CleanString(PluginConstants.SummonLanguageValue.GetValue(DalamudServices));
    
    public string ToVector3String(Vector3 vector)
        => vector.ToString("G", CultureInfo.InvariantCulture) ?? "null";
}
