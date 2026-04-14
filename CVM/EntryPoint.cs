#region Using directives
using Microsoft.Extensions.Hosting;
using System.Runtime.InteropServices;
using CVM;
#endregion

#region Set apartment state
// These next two lines force the current thread to be in the STA apartment state
// Which is required for the Debugger and Display Image windows to work correctly
// Another option would be to start the Debugger Window in an STA thread and use the dispatcher to update the UI
// But that is more complex and not necessary for this project
Thread.CurrentThread.SetApartmentState(ApartmentState.Unknown);
Thread.CurrentThread.SetApartmentState(ApartmentState.STA);
#endregion

#region Console allocation
// This code ensures that the application has a console window (and can also open a UI window if needed)
// kernel32.dll is an external Windows system file that contains Windows API functions
// AllocConsole is a function in kernel32.dll that creates a new console window
[DllImport("kernel32.dll", SetLastError = true)]
[return: MarshalAs(UnmanagedType.Bool)]
static extern bool AllocConsole();

AllocConsole();
#endregion

if (CommandLineIsValid(args) && FileExists(args))
{
    CustomVirtualMachine vm = new CustomVirtualMachine(args[0]);
}

#region Validate command line
/// <summary>
/// Verifies that a valid command line has been supplied
/// by the user
/// </summary>
static bool CommandLineIsValid(string[] args)
{
    bool valid = true;

    if (args.Length != 1)
    {
        DisplayUsageMessage("Wrong number of command line arguments");
        valid = false;
    }

    if (valid && !args[0].EndsWith(".SML", StringComparison.CurrentCultureIgnoreCase))
    {
        DisplayUsageMessage("SML programs must be in a file named with a .SML extension");
        valid = false;
    }

    return valid;
}

/// <summary>
/// Verifies that a valid file name has been supplied by the user
/// </summary>
static bool FileExists(string[] args)
{
    bool valid = true;

    // args[0] is the filename. Check if it exists in directory.currentdirectory

    if (!File.Exists(args[0]))
    {
        DisplayUsageMessage("File does not exist in the local directory.");
        valid = false;
    }

    return valid;
}

/// <summary>
/// Displays comamnd line usage information for the
/// CVM virtual machine 
/// </summary>
/// <param name="message">A custom message to display
/// to the user</param>
static void DisplayUsageMessage(string message)
{
    Console.WriteLine("The command line arguments are not valid. {0} \r\n", message);
    Console.WriteLine("USAGE:");
    Console.WriteLine("CVM program_name.SML");
}
#endregion

