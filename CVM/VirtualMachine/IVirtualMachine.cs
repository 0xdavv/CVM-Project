namespace CVM.VirtualMachine;

/// <summary>
/// Defines the core public behaviours of the virtual machine
/// </summary>
public interface IVirtualMachine
{
    Stack Stack { get; }
    int ProgramCounter { get; }

    void JumpToLabel(string labelName);
}