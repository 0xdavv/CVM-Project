namespace CVM.SimpleMachineLanguage;

/// <summary>
/// Implements the SML Decr instruction
/// Decrements the integer value stored on top of the stack by one
/// </summary>
public class Decr : BaseInstruction
{
    public override void Run()
    {
        if (VirtualMachine != null)
        {
            try
            {
                if (VirtualMachine.Stack.Count < 1)
                {
                    throw new CVMRuntimeException(String.Format(
                        BaseInstruction.StackUnderflowMessage,
                        this.ToString(), VirtualMachine.ProgramCounter));
                }

                int value = (int)VirtualMachine.Stack.Pop()!;
                VirtualMachine.Stack.Push(value - 1);
            }
            catch (InvalidCastException)
            {
                throw new CVMRuntimeException(String.Format(
                    BaseInstruction.OperandOfWrongTypeMessage,
                    this.ToString(), VirtualMachine.ProgramCounter));
            }
        }
        else
        {
            throw new CVMRuntimeException(String.Format(
                BaseInstruction.NullVirtualMachineMessage,
                this.ToString()));
        }
    }
}
