using HarmonyPatchScanner.Core;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace HarmonyPatchScanner;

public class SubModule : MBSubModuleBase
{
    protected override void OnSubModuleLoad()
    {
        base.OnSubModuleLoad();
        McmBridge.Load();
    }

    protected override void OnBeforeInitialModuleScreenSetAsRoot()
    {
        base.OnBeforeInitialModuleScreenSetAsRoot();

        // Every mod has run its OnSubModuleLoad by now, so the list of loaded modules is complete.
        ModSettings.Reload();
        ModuleLoadOrderHelper.Build();
        McmBridge.Current?.RefreshModuleDropdown(ModuleLoadOrderHelper.GetCustomModules());
    }

    protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
    {
        base.OnGameStart(game, gameStarterObject);
        ModSettings.Reload();
    }
}
