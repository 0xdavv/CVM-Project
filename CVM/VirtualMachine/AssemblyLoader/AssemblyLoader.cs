using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Reflection;
using System.Xml.Schema;
using System.Reflection;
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
    /// </summary>
    /// <param name="interfaceToLoad">The interface to search for.</param>
    /// <param name="services">The service collection to add found types to.</param>
    private static void LoadAssemblies(Type interfaceToLoad, IServiceCollection services)
    {
        // Get the folder where the CVM.exe lives
        string executingDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!;

        // Loop through every .dll file in that folder
        foreach (string dllFile in Directory.GetFiles(executingDirectory, "*.dll"))
        {
            try
            {
                // Load the assembly
                Assembly assembly = Assembly.LoadFrom(dllFile);

                // Find all types in the assembly that implement our interface
                foreach (Type type in assembly.GetTypes())
                {
                    // Check: is this type a class (not abstract, not interface) AND does it implement interfaceToLoad?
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
            catch
            {
                // Some DLLs might not be .NET assemblies — just skip them
            }
        }
    }

}