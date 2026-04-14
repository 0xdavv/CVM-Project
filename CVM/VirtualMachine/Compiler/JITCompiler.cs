namespace CVM.VirtualMachine;

#region Using directives
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
#endregion

/// <summary>
/// Utility class which generates compiles a textual representation
/// of an SML instruction into an executable instruction instance
/// </summary>
internal static class JITCompiler
{
    #region Non-public methods
    /// <summary>
    /// Performs JIT compilation by matching the given opcode to an IInstruction in the service collection managed by the provided IServiceProvider
    /// </summary>
    /// <param name="opcode">The string used to search for a matching instruction.</param>
    /// <param name="hostServiceProvider">The service provided that resolves and provides instances of the registered services.</param>
    /// <returns>An instruction that implements <c>IInstruction</c>.</returns>
    /// <remarks>May return <c>null</c> if no instruction is found matching the opcode.</remarks>
    internal static IInstruction? CompileInstruction(string opcode, IServiceProvider hostServiceProvider)
    {
        return hostServiceProvider.GetKeyedService<IInstruction>(opcode.ToLower());
    }

    /// <summary>
    /// Performs JIT compilation by matching the given opcode to an IInstructionWithOperand in the service collection managed by the provided IServiceProvider
    /// </summary>
    /// <param name="opcode">The string used to search for a matching instruction.</param>
    /// <param name="hostServiceProvider">The service provided that resolves and provides instances of the registered services.</param>
    /// <param name="operands">Array of instruction operands relevant to the instruction</param>
    /// <returns>An instruction that implements <c>IInstructionWithOperand</c>.</returns>
    /// <remarks>May return <c>null</c> if no instruction is found matching the opcode.</remarks>
    internal static IInstructionWithOperand? CompileInstruction(string opcode, IServiceProvider hostServiceProvider, params string[] operands)
    {
        // Step 1: Get the instruction from the container (same as the first overload)
        IInstruction? instruction = hostServiceProvider.GetKeyedService<IInstruction>(opcode.ToLower());

        // Step 2: Check we found something
        if (instruction == null)
        {
            throw new CVMCompilationException($"No instruction found matching opcode: {opcode}");
        }

        // Step 3: Check it implements IInstructionWithOperand
        if (instruction is not IInstructionWithOperand instructionWithOperand)
        {
            throw new CVMCompilationException($"Instruction '{opcode}' does not support operands.");
        }

        // Step 4: Set the operands
        instructionWithOperand.Operands = operands;

        // Step 5: Return it
        return instructionWithOperand;
    }
    #endregion
}