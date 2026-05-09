namespace CVM.SimpleMachineLanguage;

/// <summary>
/// Implements the SML WriteString instruction
/// Retrieves the value from the top of the stack and writes it out to the console as a string
/// </summary>
public class WriteString : BaseInstruction
{
    #region IInstruction Members

    public override void Run()
    {
        if (VirtualMachine != null)
        {
            if (VirtualMachine.Stack.Count < 1)
            {
                throw new CVMRuntimeException(String.Format(BaseInstruction.StackUnderflowMessage,
                                                this.ToString(), VirtualMachine.ProgramCounter));
            }

            Console.WriteLine(VirtualMachine.Stack.Pop()!.ToString());
        }
        else
        {
            throw new CVMRuntimeException(String.Format(BaseInstruction.NullVirtualMachineMessage,
                                                this.ToString()));
        }
    }

    #endregion
}
