using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Services.Modding.Custom;
using System.Reflection;

namespace SamSWAT.FireSupport.ArysReloaded;

[Injectable]
public class CustomItemServiceExtended(
    CustomItemService items,
    ItemConfig itemConfig,
    TraderConfig traderConfig,
    RagfairConfig ragfairConfig,
    ScavCaseConfig scavCaseConfig)
{
    public void CreateItem(NewCustomItemDetails details)
    {
        // These internal entries have no trader, handbook or market listing.
        var internalItem = details with
        {
            AddToHandbook = false,
            AddToFleaPriceDb = false,
            AddToWeaponShelf = false
        };
        var result = items.CreateItem(internalItem, Assembly.GetExecutingAssembly());
        if (!result.Success)
            throw new InvalidDataException(string.Join(", ", result.Errors ?? []));

        AddToBlacklists(details.BlacklistDetails, result.ItemId);
    }

    private void AddToBlacklists(BlacklistDetails? blacklistDetails, MongoId newItemId)
    {
        if (blacklistDetails == null) return;

        if (blacklistDetails.BlacklistGlobally)
        {
            itemConfig.Blacklist.Add(newItemId);
        }

        if (blacklistDetails.BlacklistFromFence)
        {
            traderConfig.Fence.Blacklist.Add(newItemId);
        }

        if (blacklistDetails.BlacklistFromFlea)
        {
            ragfairConfig.Dynamic.Blacklist.Custom.Add(newItemId);
        }

        if (blacklistDetails.BlacklistFromScavCase)
        {
            scavCaseConfig.RewardItemParentBlacklist.Add(newItemId);
        }
    }
}
