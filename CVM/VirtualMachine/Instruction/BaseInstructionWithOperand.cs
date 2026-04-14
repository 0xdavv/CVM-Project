namespace CVM.VirtualMachine;

/// <summary>
/// Abstract base type for all Instructions with operands
/// </summary>
public abstract class BaseInstructionWithOperand: BaseInstruction, IInstructionWithOperand
{
    #region Constants
    protected const string InvalidOperandMessage = "An invalid operand was supplied.";
    #endregion

    #region Fields
    private readonly List<string> operands = [];
    #endregion

    #region System.Object overrides
    /// <summary>
    /// Returns a <see cref="System.String">String</see> that represents the current <see cref="System.Object">Object</see>.
    /// </summary>
    /// <returns>The name of the current type and the operands.</returns>
    public override string ToString()
    {
        string str = this.GetType().Name;
        foreach (string operand in Operands)
        {
            str = str + " " + operand;
        }
        return str;
    }
    #endregion

    #region IInstructionWithOperand Members
        
    public string[] Operands
    {
        get
        {
            // This code uses a Spread Element to produce an array containing the values from the operands list
            return [.. operands];
        }
        set
        {
            if (null == value)
            {
                throw new CVMCompilationException(InvalidOperandMessage);
            }
            operands.AddRange(value);
        }
    }

    #endregion
}
