namespace CVM.SimpleMachineLanguage;

public class Notequ : BaseInstructionWithOperand
{
    public override void Run()
    {
        if (VirtualMachine == null)
            throw new CVMRuntimeException("VirtualMachine is null.");

        if (VirtualMachine.Stack.Count < 2)
            throw new CVMRuntimeException("notequ: Need at least 2 values on the stack.");

        string labelName = Operands[0];

        // Peek at both top values WITHOUT popping
        object?[] items = VirtualMachine.Stack.ToArray();
        object? top1 = items[0];
        object? top2 = items[1];

        if (!Equals(top1, top2))
        {
            VirtualMachine.JumpToLabel(labelName);
        }
    }
}
