namespace CVM.SimpleMachineLanguage;

/// <summary>
/// Implements the SML LoadInt instruction
/// Loads the supplied integer operand on to the stack
/// </summary>
public class LoadInt : BaseInstructionWithOperand
{

    #region IInstruction Members

    public override void Run()
    {
        if (VirtualMachine != null)
        {
            int opValue;
            if (!Int32.TryParse(this.Operands[0].ToString(), out opValue))
            {
                throw new CVMRuntimeException(String.Format(BaseInstruction.OperandOfWrongTypeMessage,
                                                this.ToString(), VirtualMachine.ProgramCounter));
            }

            VirtualMachine.Stack.Push(opValue);
        }
        else
        {
            throw new CVMRuntimeException(String.Format(BaseInstruction.NullVirtualMachineMessage,
                                                this.ToString()));
        }
    }
    #endregion
}
