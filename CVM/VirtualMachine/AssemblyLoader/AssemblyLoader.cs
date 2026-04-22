using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text.Json;
using System.Collections.Generic;

namespace CVM.VirtualMachine;

/// <summary>
/// Utility class which loads assemblies from the current directory
/// </summary>
internal static class AssemblyLoader
{
    /// <summary>
    /// Initialises the host with services required to create instances of the specified interfaces
    /// </summary>
    /// <param name="interfacesToLoadDynamically">One or more interface Types to search for and load into the ServiceCollection.</param>
    /// <returns>An IHost instance containing the populated ServiceCollection and the ServiceProvider which manages this collection.</returns>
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

    /// <summary>
    /// Loads assemblies from the current directory that implement the specified interface
    /// Uses a two-stage loading process:
    /// 1. Safe inspection with MetadataLoadContext to check for relevant types (no code execution)
    /// 2. Full loading and registration only if relevant types are found
    /// </summary>
    /// <param name="interfaceToLoad">The interface to search for.</param>
    /// <param name="services">The service collection to add found types to.</param>
    private static void LoadAssemblies(Type interfaceToLoad, IServiceCollection services)
    {
        // Get the folder where the CVM.exe lives
        string executingDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!;
        // Read allowed assemblies from config
        string configPath = Path.Combine(executingDirectory, "AssembliesToLoad.json");
        List<string> allowedNames = new();

        if (File.Exists(configPath))
        {
            string json = File.ReadAllText(configPath);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            // Support either "Assemblies" or "assemblies"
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

        // Create a resolver with all dlls in the directory
        var resolver = new PathAssemblyResolver(Directory.GetFiles(executingDirectory, "*.dll"));

        foreach (string dllFile in Directory.GetFiles(executingDirectory, "*.dll"))
        {
            bool hasRelevantType = false;

            // Validate assembly name against config (if config provided)
            string assemblyName = Path.GetFileNameWithoutExtension(dllFile);
            if (allowedNames.Count > 0 && !allowedNames.Contains(assemblyName, StringComparer.OrdinalIgnoreCase))
            {
                throw new Exception($"Assembly '{assemblyName}' is not in AssembliesToLoad.json. Update the config to permit it.");
            }

            // Step 1: Inspect safely with MetadataLoadContext (doesn't execute any code)
            using (var metadataContext = new MetadataLoadContext(resolver))
            {
                try
                {
                    Assembly metaAssembly = metadataContext.LoadFromAssemblyPath(dllFile);

                    foreach (Type type in metaAssembly.GetTypes())
                    {
                        // Check by name since we can't use IsAssignableFrom across contexts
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
                catch { } // Not a valid .NET assembly — skip
            } // MetadataLoadContext is disposed here (unloaded)

            // Step 2: Only fully load the assembly if it has a relevant type
            if (hasRelevantType)
            {
                try
                {
                    Assembly assembly = Assembly.LoadFrom(dllFile);
                    foreach (Type type in assembly.GetTypes())
                    {
                        if (!type.IsAbstract && !type.IsInterface && interfaceToLoad.IsAssignableFrom(type))
                        {
                            // Register it in the container. Key = class name in lowercase.
                            // Activator.CreateInstance creates a new instance when needed.
                            services.AddKeyedTransient(
                                interfaceToLoad,
                                type.Name.ToLower(),
                                (sp, key) => Activator.CreateInstance(type)!
                            );
                        }
                    }
                }
                catch { } // Loading failed — skip
            }
        }
    }

}