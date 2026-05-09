namespace CVM.VirtualMachine;

/// <summary>
/// Abstract base type for all Instructions
/// </summary>
public abstract class BaseInstruction: IInstruction
{
    #region Constants
    protected const string StackUnderflowMessage = "A stack underflow error has occurred. ( at [line {0}] {1})";
    protected const string OperandOfWrongTypeMessage = "The operand on the stack is of the wrong type. (at [line {0}] {1} )";
    protected const string NullVirtualMachineMessage = "The instruction ({0}) has a null VirtualMachine parameter. Set the VirtualMachine property before calling this instruction.";
    protected const string VirtualMachineErrorMessage = "A virtual machine error has occurred.";
    #endregion

    #region System.Object overrides
    /// <summary>
    /// Returns a <see cref="System.String">String</see> that represents the current <see cref="System.Object">Object</see>.
    /// </summary>
    /// <returns>The name of the current type.</returns>
    public override string ToString()
    {
        return this.GetType().Name;
    }
    #endregion

    #region IInstruction Members
    public abstract void Run();

    /// <inheritdoc />
    /// <remarks>
    /// This property may return <c>null</c> if a Virtual Machine instance has not been set.
    /// </remarks>
    public CustomVirtualMachine? VirtualMachine { get; set; }
    #endregion
}
