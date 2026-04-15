namespace CVM.SimpleMachineLanguage;

public class Ltint : BaseInstructionWithOperand
{
    public override void Run()
    {
        if (VirtualMachine == null)
            throw new CVMRuntimeException("VirtualMachine is null.");

        if (VirtualMachine.Stack.Count < 1)
            throw new CVMRuntimeException("ltint: Stack is empty.");

        int compareValue = int.Parse(Operands[0]);
        string labelName = Operands[1];

        int stackValue = (int)VirtualMachine.Stack.Peek()!;

        // Jump if compareValue < stackValue
        if (compareValue < stackValue)
        {
            VirtualMachine.JumpToLabel(labelName);
        }
    }
}
