namespace CVM.VirtualMachine;

/// <summary>
/// Defines the interface contract for all Custom 
/// Virtual Machine instructions that have an operand
/// </summary>
public interface IInstructionWithOperand : IInstruction
{
    /// <summary>
    /// A collection of the operands associated with the instruction instance
    /// </summary>
    string[] Operands { get; set; }
}
