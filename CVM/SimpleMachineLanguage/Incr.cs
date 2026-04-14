namespace CVM.SimpleMachineLanguage;

/// <summary>
/// Implements the SML Incr instruction
/// Increments the integer value stored on top of the stack by one
/// </summary>
public class Incr : BaseInstruction
{
    public override void Run()
    {
        if (VirtualMachine != null)
        {
            try
            {
                // Check there's something on the stack
                if (VirtualMachine.Stack.Count < 1)
                {
                    throw new CVMRuntimeException(String.Format(
                        BaseInstruction.StackUnderflowMessage,
                        this.ToString(), VirtualMachine.ProgramCounter));
                }

                // Pop the top value and check it's an integer
                int value = (int)VirtualMachine.Stack.Pop()!;

                // Push value + 1 back onto the stack
                VirtualMachine.Stack.Push(value + 1);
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
