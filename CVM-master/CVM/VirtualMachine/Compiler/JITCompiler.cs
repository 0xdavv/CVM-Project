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

        // ToDo: Get the instruction from the service provider
        // Check if the instruction implements IInstructionWithOperand
        // If it does, cast it to IInstructionWithOperand
        // Then set the operands on the instruction
        // And return the instruction
        // Otherwise, generate a useful error message

        throw new NotImplementedException(); // Remove this line when you implement the method
    }
    #endregion
}
