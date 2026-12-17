using Dalamud.Game.Chat;
using Dalamud.Utility;
using PetRenamer.PetNicknames.Chat.Interfaces;
using PetRenamer.PetNicknames.Services.Interface;

namespace PetRenamer.PetNicknames.Chat.ChatElements;

internal class DebugChatCode : IChatElement
{
    private readonly IPetServices PetServices;

    public DebugChatCode(IPetServices petServices) 
        => PetServices = petServices;

    public void OnChatMessage(IHandleableChatMessage chatMessage)
    {
        if (!PetServices.Configuration.debugShowChatCode || !PetServices.Configuration.debugModeActive)
        {
            return;
        }
        
        using RentedSeStringBuilder seStringBuilder = new RentedSeStringBuilder();
        
        seStringBuilder.Append(($"[{chatMessage.LogKind} {(int)chatMessage.LogKind}]: ").ToString());
        seStringBuilder.Append(chatMessage.Message);
        
        chatMessage.Message = seStringBuilder.ToReadOnlySeString();
    }
}
