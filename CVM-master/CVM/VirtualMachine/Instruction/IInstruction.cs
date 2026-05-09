namespace CVM.VirtualMachine;

/// <summary>
/// Defines the interface contract for all Custom
/// Virtual Machine instructions
/// </summary>
public interface IInstruction
{
    /// <summary>
    /// Executes the instruction
    /// </summary>
    /// <exception cref="CVMRuntimeException">Runtime exception</exception>
    void Run();

    /// <summary>
    /// A reference to the virtual machine 
    /// that is executing this instruction
    /// </summary>
    CustomVirtualMachine VirtualMachine { set; }
}
