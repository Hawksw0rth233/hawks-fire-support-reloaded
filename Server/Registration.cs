using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Services.Modding.Custom;

namespace Hawks.FireSupport;

public sealed record Metadata : IModMetadata
{
    public string ModGuid { get; init; } = "team.aminus.fire-support-reloaded";
    public string Name { get; init; } = "SamSWAT's Fire Support Reloaded";
    public string Author { get; init; } = "SamSWAT";
    public List<string> Contributors { get; init; } = ["Hawks"];
    public SemanticVersioning.Version Version { get; init; } = new("0.1.0");
    public SemanticVersioning.Range SptVersion { get; init; } = new("~4.1.6");
    public List<string> Incompatibilities { get; init; } = ["com.samswat.firesupport.arysreloaded", "com.tylevo.tacticalservicescontrol"];
    public Dictionary<string, SemanticVersioning.Range> ModDependencies { get; init; }
    public string Url { get; init; } = "https://github.com/SamSWAT911/FireSupport";
    public string License { get; init; } = "CC BY-NC 3.0";
    public bool HasPrepatcher { get; init; }
}

[Injectable(TypePriority = OnLoadOrder.TraderRegistration - 1)]
public sealed class Registration(ModHelper helper, CustomItemService items, ItemConfig itemConfig,
    RagfairConfig flea, TraderConfig traders, ScavCaseConfig scav) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var folder = Path.Combine(helper.GetAbsolutePathToModFolder(assembly), "database");
        foreach (var name in new[] { "ammo.json", "vehicle.json" })
        {
            var entry = helper.GetJsonDataFromFile<NewItemDetails>(folder, name)
                ?? throw new InvalidDataException(name);
            var result = items.CreateItem(entry with
            {
                AddToHandbook = false,
                AddToWeaponShelf = false,
                AddToFleaPriceDb = false
            }, assembly);
            if (!result.Success)
                throw new InvalidDataException(string.Join(", ", result.Errors ?? []));

            itemConfig.Blacklist.Add(result.ItemId);
            traders.Fence.Blacklist.Add(result.ItemId);
            flea.Dynamic.Blacklist.Custom.Add(result.ItemId);
            scav.RewardItemParentBlacklist.Add(result.ItemId);
        }
        return Task.CompletedTask;
    }
}
