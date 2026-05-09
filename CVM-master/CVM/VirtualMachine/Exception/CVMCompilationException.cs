namespace CVM.VirtualMachine;

#region Using directives
using System.Runtime.Serialization;
#endregion

/// <summary>
/// Exception class used to indicate that an exceptional circumstance
/// has arisen in compiling an SML program
/// </summary>
[Serializable]
public class CVMCompilationException : Exception
{
    #region Constants
    private const string msg = "The SML program could not be compiled.";
    #endregion

    #region Constructors
    public CVMCompilationException() : base(msg) { }
    public CVMCompilationException(string message) : base($"{msg} Message: {message}") { }
    public CVMCompilationException(string message, Exception innerException) : base($"{msg} Message: {message}", innerException) { }
    #endregion
}
