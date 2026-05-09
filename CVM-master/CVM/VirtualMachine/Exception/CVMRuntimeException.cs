namespace CVM.VirtualMachine;

#region Using directives
using System.Runtime.Serialization;
#endregion

/// <summary>
/// Exception class used to indicate that an exceptional circumstance
/// has arisen in executing a compiled SML program
/// </summary>
[Serializable]
public class CVMRuntimeException: Exception
{
    #region Constants
    private const string msg = "An error has occurred in executing the SML program.";
    #endregion

    #region Constructors
    public CVMRuntimeException() : base(msg) { }
    public CVMRuntimeException(string message) : base($"{msg} Message: {message}") { }
    public CVMRuntimeException(string message, Exception innerException) : base($"{msg} Message: {message}", innerException) { }
    #endregion
}
