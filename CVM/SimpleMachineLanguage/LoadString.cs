namespace CVM.SimpleMachineLanguage;

/// <summary>
/// Implements the SML LoadString instruction
/// Loads the supplied string operand on to the stack
/// </summary>
public class LoadString: BaseInstructionWithOperand
{
    #region IInstruction Members

    public override void Run()
    {
        if (VirtualMachine != null)
        {
            if (Operands[0].GetType() != typeof(string))
            {
                throw new CVMRuntimeException(String.Format(BaseInstruction.OperandOfWrongTypeMessage,
                                                this.ToString(), VirtualMachine.ProgramCounter));
            }

            VirtualMachine.Stack.Push(Operands[0]);
        }
        else
        {
            throw new CVMRuntimeException(String.Format(BaseInstruction.NullVirtualMachineMessage,
                                                this.ToString()));
        }
    }
    #endregion
}
