using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Reflection;
using System.Text.Json;
using System.Collections.Generic;

namespace CVM.VirtualMachine;

/// <summary>
/// Utility class which loads assemblies from the current directory
/// </summary>
internal static class AssemblyLoader
{
    public static IHost Initialise(params Type[] interfacesToLoadDynamically)
    {
        return new HostBuilder()
        .ConfigureServices((context, serviceCollection) =>
        {
            foreach (Type interfaceToLoad in interfacesToLoadDynamically)
            {
                LoadAssemblies(interfaceToLoad, serviceCollection);
            }
        })
        .Build();
    }

    private static void LoadAssemblies(Type interfaceToLoad, IServiceCollection services)
    {
        string executingDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!;
        string configPath = Path.Combine(executingDirectory, "AssembliesToLoad.json");
        List<string> allowedNames = new();

        if (File.Exists(configPath))
        {
            string json = File.ReadAllText(configPath);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (root.TryGetProperty("Assemblies", out JsonElement assembliesElement) || root.TryGetProperty("assemblies", out assembliesElement))
            {
                foreach (var item in assembliesElement.EnumerateArray())
                {
                    if (item.TryGetProperty("Name", out var nameProp) || item.TryGetProperty("name", out nameProp))
                    {
                        var n = nameProp.GetString();
                        if (!string.IsNullOrWhiteSpace(n)) allowedNames.Add(n);
                    }
                }
            }
        }

        // Include core assembly so MetadataLoadContext can resolve it
        string coreAssemblyPath = typeof(object).Assembly.Location;
        string[] runtimeDlls = Directory.GetFiles(
            Path.GetDirectoryName(coreAssemblyPath)!, "*.dll");
        var resolver = new PathAssemblyResolver(
            Directory.GetFiles(executingDirectory, "*.dll")
            .Concat(runtimeDlls)
            .Concat(new[] { coreAssemblyPath })
            .Distinct());

        foreach (string dllFile in Directory.GetFiles(executingDirectory, "*.dll"))
        {
            bool hasRelevantType = false;

            string assemblyName = Path.GetFileNameWithoutExtension(dllFile);
            if (allowedNames.Count > 0 && !allowedNames.Contains(assemblyName, StringComparer.OrdinalIgnoreCase))
            {
                continue;
            }

            // Step 1: Inspect safely with MetadataLoadContext
            try
            {
                using var metadataContext = new MetadataLoadContext(resolver);
                Assembly metaAssembly = metadataContext.LoadFromAssemblyPath(dllFile);

                foreach (Type type in metaAssembly.GetTypes())
                {
                    if (!type.IsAbstract && !type.IsInterface)
                    {
                        foreach (Type iface in type.GetInterfaces())
                        {
                            if (iface.Name == interfaceToLoad.Name)
                            {
                                hasRelevantType = true;
                                break;
                            }
                        }
                    }
                    if (hasRelevantType) break;
                }
            }
            catch (Exception)
            {
                // Not a valid .NET assembly or cannot be inspected — skip
                hasRelevantType = false;
            }

            // Step 2: Only fully load if it has a relevant type
            if (hasRelevantType)
            {
                try
                {
                    // Verify strong name token against config
                    if (File.Exists(configPath))
                    {
                        string json2 = File.ReadAllText(configPath);
                        using var doc2 = JsonDocument.Parse(json2);
                        var root2 = doc2.RootElement;
                        JsonElement asmArr2;
                        if (root2.TryGetProperty("Assemblies", out asmArr2) || root2.TryGetProperty("assemblies", out asmArr2))
                        {
                            foreach (var item in asmArr2.EnumerateArray())
                            {
                                string? itemName = item.TryGetProperty("Name", out var np) ? np.GetString() : null;
                                if (string.Equals(itemName, assemblyName, StringComparison.OrdinalIgnoreCase))
                                {
                                    string? expectedToken = item.TryGetProperty("PublicKeyToken", out var tp) ? tp.GetString() : null;
                                    if (!string.IsNullOrWhiteSpace(expectedToken))
                                    {
                                        AssemblyName asmName = AssemblyName.GetAssemblyName(dllFile);
                                        byte[]? tokenBytes = asmName.GetPublicKeyToken();
                                        string actualToken = tokenBytes != null
                                            ? BitConverter.ToString(tokenBytes).Replace("-", "").ToLower()
                                            : "";
                                        if (!string.Equals(actualToken, expectedToken, StringComparison.OrdinalIgnoreCase))
                                        {
                                            throw new Exception($"Assembly '{assemblyName}' failed strong name verification.");
                                        }
                                    }
                                    break;
                                }
                            }
                        }
                    }

                    Assembly assembly = Assembly.LoadFrom(dllFile);
                    foreach (Type type in assembly.GetTypes())
                    {
                        if (!type.IsAbstract && !type.IsInterface && interfaceToLoad.IsAssignableFrom(type))
                        {
                            services.AddKeyedTransient(
                                interfaceToLoad,
                                type.Name.ToLower(),
                                (sp, key) => Activator.CreateInstance(type)!
                            );
                        }
                    }
                }
                catch (Exception) { }
            }
        }
    }
}