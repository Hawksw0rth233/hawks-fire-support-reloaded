using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Spt.Mod;
using System.Reflection;
using Path = System.IO.Path;
using Range = SemanticVersioning.Range;
using Version = SemanticVersioning.Version;

namespace SamSWAT.FireSupport.ArysReloaded;

public record ServerModMetadata : IModMetadata
{
	public string ModGuid { get; init; } = "com.samswat.firesupport.arysreloaded";
	public string Name { get; init; } = "SamSWAT's Fire Support Reloaded";
	public string Author { get; init; } = "SamSWAT, Arys";
	public List<string>? Contributors { get; init; } = ["Hawks"];
	public Version Version { get; init; } = new(ModMetadata.VERSION);
	public Range SptVersion { get; init; } = new($"~{ModMetadata.TARGET_SPT_VERSION}");
	public List<string>? Incompatibilities { get; init; } = ["com.tylevo.tacticalservicescontrol"];
	public Dictionary<string, Range>? ModDependencies { get; init; }
	public string? Url { get; init; } = "https://github.com/Hawksw0rth233/hawks-fire-support-reloaded";
	public bool HasPrepatcher { get; init; }
	public string License { get; init; } = "CC BY-NC 4.0 (Arys), CC BY-NC 3.0 (SamSWAT)";
}

[Injectable(TypePriority = OnLoadOrder.TraderRegistration - 1)]
public class ServerMod(CustomItemServiceExtended customItemService, ModHelper modHelper) : IOnLoad
{
	public Task OnLoadAsync(CancellationToken cancellationToken)
	{
		AddCustomItems();

		return Task.CompletedTask;
	}

	private void AddCustomItems()
	{
		string pathToMod = modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly());
		string pathToModDatabase = Path.Combine(pathToMod, "database");
		string[] databaseFiles = Directory.GetFiles(pathToModDatabase, "*.json");

		foreach (string databaseFile in databaseFiles)
		{
			var newItemDetails = modHelper.GetJsonDataFromFile<NewCustomItemDetails>(pathToModDatabase, Path.GetFileName(databaseFile));
			customItemService.CreateItem(newItemDetails ?? throw new InvalidDataException(databaseFile));
		}
	}
}
