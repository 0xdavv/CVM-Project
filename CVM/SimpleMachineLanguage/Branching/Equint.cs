namespace CVM.SimpleMachineLanguage;

public class Equint : BaseInstructionWithOperand
{
    public override void Run()
    {
        if (VirtualMachine == null)
            throw new CVMRuntimeException("VirtualMachine is null.");

        if (VirtualMachine.Stack.Count < 1)
            throw new CVMRuntimeException("equint: Stack is empty.");

        int compareValue = int.Parse(Operands[0]);
        string labelName = Operands[1];

        // Peek (don't pop) the top value
        int stackValue = (int)VirtualMachine.Stack.Peek()!;

        if (stackValue == compareValue)
        {
            VirtualMachine.JumpToLabel(labelName);
        }
    }
}
