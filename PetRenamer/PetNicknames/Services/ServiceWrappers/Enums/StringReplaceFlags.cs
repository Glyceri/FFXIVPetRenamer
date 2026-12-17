using System;

namespace PetRenamer.PetNicknames.Services.ServiceWrappers.Enums;

[Flags]
internal enum StringReplaceFlags
{
    None                 = 0,
    AllowOriginalPointer = 1,
    AllowIdentifier      = 2,
}