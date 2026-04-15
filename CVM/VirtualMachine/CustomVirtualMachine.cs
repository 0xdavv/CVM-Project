namespace CVM;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

/// <summary>
/// Implements the Custom Virtual Machine (CVM) virtual machine 
/// </summary>
public sealed class CustomVirtualMachine : IVirtualMachine
{
    #region Constants
    private const string CompilationErrorMessage = "An CVM compilation error has occurred at line {0}.\r\n\r\n{1}\r\n";
    private const string RuntimeErrorMessage = "An CVM runtime error has occurred.\r\n\r\n{0}\r\n";
    private const string InvalidOperandsMessage = "The instruction \r\n\r\n\t{0}\r\n\r\nis invalid because there are too many operands. An instruction may have no more than one operand.";
    private const string InvalidLabelMessage = "Invalid label: the label {0} at line {1} is not associated with an instruction.";
    private const string ProgramCounterMessage = "Program counter violation; the program counter value is out of range";
    private const string InvalidHostMessage = "No IHost host was found. Ensure the ServiceHost is set";
    #endregion

    #region Public Methods
    public void JumpToLabel(string labelName)
    {
        if (labels.TryGetValue(labelName, out int index))
        {
            // Set ProgramCounter to one BEFORE the target, because Run() will increment it after
            ProgramCounter = index - 1;
        }
        else
        {
            throw new CVMRuntimeException($"Label '{labelName}' not found.");
        }
    }
    #endregion

    #region Fields
    private IDebugger? debugger = null;
    private readonly HashSet<int> breakpoints = new();
    private readonly List<IInstruction?> program = [];
    private readonly Stack stack = new();
    private readonly Dictionary<string, int> labels = new();
    #endregion

    #region Constructors
    public CustomVirtualMachine(string filepath)
    {
        // Creates the service host and asks for services matching IInstruction and IDebugger to be loaded dynamically
        ServiceHost = AssemblyLoader.Initialise(typeof(IInstruction), typeof(IDebugger));

        try
        {
            Compile(filepath);
        }
        catch
        {
            Console.WriteLine("Compilation was not successful. This may be due to errors in JIT compilation or in the SML file loaded. CVM is exiting.");
            return;
        }

        try
        {
            debugger = CreateDebugger();
        }
        catch
        {
            Console.WriteLine("Creation of the Debugger failed.");
            return;
        }

        try
        {
            Run();
        }
        catch (Exception err)
        {
            if (err is CVMRuntimeException)
            { 
                Console.WriteLine(RuntimeErrorMessage, err.Message); 
            }
            Console.WriteLine("The SML did not run successfully. This may be due to errors in the runtime, instruction or in the SML file loaded. CVM is exiting.");
            return;
        } 
    }
    #endregion

    #region Properties
    /// <summary>
    ///  Gets a reference to the virtual machine stack.
    ///  This is used by executing instructions to retrieve
    ///  operands and store results
    /// </summary>
    public Stack Stack
    {
        get
        {
            return stack;
        }
    }

    /// <summary>
    /// Accesses the virtual machine program counter.
    /// Used to manage which instruction to run from program.
    /// </summary>
    public int ProgramCounter
    {
        private set;
        get;
    }

    /// <summary>
    /// Accesses the shared Host for dependency injection purposes. 
    /// </summary>
    private IHost? ServiceHost { get; set; }
    #endregion

    #region Non-public Methods

    /// <summary>
    /// Reads the specified file and tries to compile any SML instructions it contains into an executable CVM program
    /// </summary>
    /// <param name="filepath">The path to the .SML file containing the SML program to be compiled</param>
    /// <exception cref="CVMCompilationException">If file is not a valid SML program file or the SML instructions cannot be compiled to an executable program</exception>
    private void Compile(string filepath)
    {
        if (!File.Exists(filepath))
        {
            throw new CVMCompilationException("The file " + filepath + " does not exist");
        }

        int lineNumber = 0;
        using StreamReader sourceFile = new(filepath);
        while (!sourceFile.EndOfStream)
        {
            string? instruction = sourceFile.ReadLine();
            if (!String.IsNullOrEmpty(instruction) && !String.IsNullOrWhiteSpace(instruction))
            {
                ParseInstruction(instruction, lineNumber++);
            }
        }       
    }

    /// <summary>
    /// Tries to create a debugger instance for the virtual machine by getting the IDebugger keyed service from the ServiceHost
    /// </summary>
    /// <returns> A Debugger that implements IDebugger or null if none is required.</returns>
    private IDebugger CreateDebugger()
    {
        if (breakpoints.Count > 0)
        {
            // Get the IDebugger from the service container (it was loaded automatically by AssemblyLoader)
            IDebugger? dbg = ServiceHost!.Services.GetKeyedService<IDebugger>("debugger");
            if (dbg != null)
            {
                dbg.VirtualMachine = this;
                return dbg;
            }
        }
        return null!;
    }

    /// <summary>
    /// Executes a compiled SML program 
    /// </summary>
    /// <exception cref="CVMRuntimeException">If an unexpected error occurs during program execution</exception>
    private void Run()
    {
        DateTime start = DateTime.Now;

        // Reset program counter to start at instruction 0
        ProgramCounter = 0;

        while (ProgramCounter < program.Count)
        {
            IInstruction? instruction = program[ProgramCounter];

            if (instruction != null)
            {
                // Give the instruction access to this virtual machine (and its stack)
                instruction.VirtualMachine = this;

                // Check if this line has a breakpoint and we have a debugger
                if (debugger != null && breakpoints.Contains(ProgramCounter))
                {
                    // Build the CodeFrame: up to 4 before + current + up to 4 after
                    int frameStart = Math.Max(0, ProgramCounter - 4);
                    int frameEnd = Math.Min(program.Count - 1, ProgramCounter + 4);

                    var codeFrame = new List<IInstruction>();
                    for (int i = frameStart; i <= frameEnd; i++)
                    {
                        if (program[i] != null)
                            codeFrame.Add(program[i]!);
                    }

                    var frame = new DebugFrame(instruction, codeFrame);
                    debugger.Break(frame);
                }

                // Run the instruction
                instruction.Run();
            }

            // Move to the next instruction
            ProgramCounter++;
        }

        long memUsed = System.Environment.WorkingSet;
        TimeSpan elapsed = DateTime.Now - start;
        Console.WriteLine(String.Format(
            "\r\n\r\nExecution finished in {0} milliseconds. Memory used = {1} bytes. Press any key to exit.",
            elapsed.Milliseconds,
            memUsed));
        Console.ReadKey();
    }

    /// <summary>
    /// Parses a string containing a single SML instruction from a .SML file
    /// </summary>
    /// <param name="instruction">The string representation of an instruction</param>
    private void ParseInstruction(string instruction, int lineNumber)
    {

        string[]? tokens;
        if (instruction.Contains('\"'))
        {
            tokens = instruction.Split('\"', StringSplitOptions.RemoveEmptyEntries);

            // Remove any unnecessary whitespace
            for (int i = 0; i < tokens.Length; i++)
            {
                tokens[i] = tokens[i].Trim();
            }
        }
        else
        {
            // Tokenize the instruction string by separating on spaces
            tokens = instruction.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        }

        // Check if this line starts with "* " (asterisk + space)
        bool hasBreakpoint = instruction.StartsWith("* ");
        if (hasBreakpoint)
        {
            breakpoints.Add(lineNumber);
            instruction = instruction.Substring(2); // Remove the "* " prefix before parsing

            // Re-tokenise after removing the prefix
            if (instruction.Contains('"'))
            {
                tokens = instruction.Split('"', StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < tokens.Length; i++)
                    tokens[i] = tokens[i].Trim();
            }
            else
            {
                tokens = instruction.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            }
        }

        // Also support lines where the asterisk was tokenized as a separate token (e.g. "* %label% ...")
        if (tokens.Length > 0 && tokens[0].StartsWith("*"))
        {
            // Mark breakpoint
            breakpoints.Add(lineNumber);

            if (tokens[0].Length == 1)
            {
                // First token is just "*" so remove it
                tokens = tokens.Skip(1).ToArray();
            }
            else
            {
                // Token starts with '*' but has more content (e.g. "*%label%"), strip leading '*'
                tokens[0] = tokens[0].Substring(1);
            }
        }

        // Check for a label like %addOne%
        if (tokens.Length > 0 && tokens[0].StartsWith("%") && tokens[0].EndsWith("%"))
        {
            string labelName = tokens[0].Trim('%');
            // Map label → program instruction index (current program.Count)
            labels[labelName] = program.Count;

            // Remove the label token, shift remaining tokens
            tokens = tokens.Skip(1).ToArray();

            // If this line contained only a label, there is nothing more to compile for this line
            if (tokens.Length == 0)
                return;
        }


        // Validate there is a ServiceHost to get the instruction from
        if (ServiceHost == null)
        {
            throw new CVMCompilationException(message: InvalidHostMessage);
        }

        if (tokens.Length == 0)
            return;

        switch (tokens.Length)
        {
            case 1:
                program.Add(JITCompiler.CompileInstruction(tokens[0], ServiceHost.Services));
                break;
            case 2:
                program.Add(JITCompiler.CompileInstruction(tokens[0], ServiceHost.Services, tokens[1].Trim('\"')));
                break;
            case 3:
                program.Add(JITCompiler.CompileInstruction(tokens[0], ServiceHost.Services, tokens[1].Trim('\"'), tokens[2].Trim('\"')));
                break;
            default:
                throw new CVMCompilationException(string.Format(InvalidOperandsMessage, instruction)); // Ensure the correct number of operands
        }
    }
    #endregion
}