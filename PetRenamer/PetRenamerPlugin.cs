using Dalamud.IoC;
using Dalamud.Plugin;
using PetRenamer.PetNicknames.Hooking;
using PetRenamer.PetNicknames.Services;
using PetRenamer.PetNicknames.Services.Interface;
using PetRenamer.PetNicknames.Update;
using PetRenamer.PetNicknames.Windowing;
using PetRenamer.PetNicknames.Chat;
using PetRenamer.PetNicknames.Chat.Interfaces;
using PetRenamer.PetNicknames.Commands;
using PetRenamer.PetNicknames.Windowing.Interfaces;
using PetRenamer.PetNicknames.TranslatorSystem;
using PetRenamer.PetNicknames.ImageDatabase.Interfaces;
using PetRenamer.PetNicknames.ImageDatabase;
using PetRenamer.PetNicknames.Lodestone;
using PetRenamer.PetNicknames.WritingAndParsing.Interfaces;
using PetRenamer.PetNicknames.WritingAndParsing;
using PetRenamer.PetNicknames.ContextMenus;
using PetRenamer.PetNicknames.Hooking.ProunounResolvers;
using PetRenamer.PetNicknames.Hooking.ProunounResolvers.Interfaces;
using PetRenamer.PetNicknames.Serialization;
using PetRenamer.PetNicknames.IPC.Interfaces;
using PetRenamer.PetNicknames.IPC;
using System.Threading;
using System.Threading.Tasks;

namespace PetRenamer;

// ReSharper disable once UnusedType.Global
public sealed class PetRenamerPlugin : IAsyncDalamudPlugin
{
    [PluginService] internal static IDalamudPluginInterface PluginInterface { get; set; } = null!;
    
    private DalamudServices        DalamudServices       = null!;
    private IPetServices           PetServices           = null!;
    private ISharingDictionary     SharingDictionary     = null!;
    private IImageDatabase         ImageDatabase         = null!;
    private IWindowHandler         WindowHandler         = null!;
    private IDataParser            DataParser            = null!;
    private IDataWriter            DataWriter            = null!;
    private IDataChecker           DataChecker           = null!;
    private IpcProvider            IpcProvider           = null!;
    private IPenumbraIPC           PenumbraIPC           = null!;
    private ContextMenuHandler     ContextMenuHandler    = null!;
    private UpdateHandler          UpdateHandler         = null!;
    private HookHandler            HookHandler           = null!;
    private CommandHandler         CommandHandler        = null!;
    private LodestoneNetworker     LodestoneNetworker    = null!;
    private SaveHandler            SaveHandler           = null!;
    private IChatHandler           ChatHandler           = null!;
    private IPronounResolveHandler PronounResolveHandler = null!;
    
    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        DalamudServices         = DalamudServices.Create(PluginInterface);

        PetServices             = new PetServices(DalamudServices);

        SharingDictionary       = new SharingDictionary(DalamudServices);

        Translator.Initialise(DalamudServices, PetServices);

        LodestoneNetworker      = new LodestoneNetworker(PetServices);

        ImageDatabase           = new ImageDatabase(DalamudServices, PetServices, LodestoneNetworker);

        DataWriter              = new DataWriter();
        DataParser              = new DataParser(DalamudServices, PetServices);
        DataChecker             = new DataChecker(PetServices);
        
        IpcProvider             = new IpcProvider(DalamudServices, PetServices, DataParser, DataWriter, DataChecker);
        PenumbraIPC             = new PenumbraIPC(PetServices, DalamudServices.DalamudPlugin, DataWriter, DataParser);
        
        PronounResolveHandler   = new PronounResolverHandler(PetServices);
        
        HookHandler             = new HookHandler(DalamudServices, PetServices, SharingDictionary, IpcProvider, PronounResolveHandler);

        ChatHandler             = new ChatHandler(DalamudServices, PetServices);
        
        SaveHandler             = new SaveHandler(PetServices, IpcProvider);

        UpdateHandler           = new UpdateHandler(DalamudServices, PetServices, LodestoneNetworker, IpcProvider, ImageDatabase, SaveHandler);

        WindowHandler           = new WindowHandler(DalamudServices, PetServices, ImageDatabase, DataParser, DataWriter, SharingDictionary);

        CommandHandler          = new CommandHandler(DalamudServices, PetServices, WindowHandler);
        ContextMenuHandler      = new ContextMenuHandler(DalamudServices, PetServices, WindowHandler);

        PetServices.Configuration.Initialise(DalamudServices.DalamudPlugin, PetServices);
    }
    
    public async ValueTask DisposeAsync()
    {
        SharingDictionary.Dispose();
        ContextMenuHandler.Dispose();
        IpcProvider.Dispose();
        PenumbraIPC.Dispose();
        LodestoneNetworker.Dispose();
        ImageDatabase.Dispose();
        UpdateHandler.Dispose();
        ChatHandler.Dispose();
        HookHandler.Dispose();
        CommandHandler.Dispose();
        WindowHandler.Dispose();
        SaveHandler.Dispose();
        PetServices.Dispose();
    }
}
