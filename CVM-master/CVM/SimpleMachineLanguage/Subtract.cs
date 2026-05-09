namespace CVM.SimpleMachineLanguage;

/// <summary>
/// Implements the SML Subtract instruction
/// Retrieves two integer values from the top of the stack and subtracts the first from the second, leaving the result on the stack
/// </summary>
public class Subtract : BaseInstruction
{
    #region IInstruction Members

    public override void Run()
    {
        if (VirtualMachine != null)
        {
            try
            {
                if (VirtualMachine.Stack.Count < 2)
                {
                    throw new CVMRuntimeException(String.Format(BaseInstruction.StackUnderflowMessage,
                                                    this.ToString(), VirtualMachine.ProgramCounter));
                }

                int op1 = (int)VirtualMachine.Stack.Pop()!;
                int op2 = (int)VirtualMachine.Stack.Pop()!;
                VirtualMachine.Stack.Push(op2 - op1);
            }
            catch (InvalidCastException)
            {
                throw new CVMRuntimeException(String.Format(BaseInstruction.OperandOfWrongTypeMessage,
                                                    this.ToString(), VirtualMachine.ProgramCounter));
            }
        }
        else
        {
            throw new CVMRuntimeException(String.Format(BaseInstruction.NullVirtualMachineMessage,
                                                this.ToString()));
        }
    }

    #endregion
}
