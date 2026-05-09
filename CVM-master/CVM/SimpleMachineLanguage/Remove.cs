namespace CVM.SimpleMachineLanguage;

/// <summary>
/// Implements the SML Remove instruction
/// Removes the item from the top of the stack
/// </summary>
public class Remove : BaseInstruction
{
    #region IInstruction Members

    public override void Run()
    {
        if (VirtualMachine != null)
        {
            if (VirtualMachine.Stack.Count == 0)
            {
                throw new CVMRuntimeException(String.Format(BaseInstruction.StackUnderflowMessage,
                                                this.ToString(), VirtualMachine.ProgramCounter));
            }
            VirtualMachine.Stack.Pop();
        }
        else
        {
            throw new CVMRuntimeException(String.Format(BaseInstruction.NullVirtualMachineMessage,
                                                this.ToString()));
        }
    }

    #endregion
}
