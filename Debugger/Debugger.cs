using CVM;
using CVM.VirtualMachine;
using CVM.VirtualMachine.Debug;
using System;
using System.Collections;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Debugger;
public class Debugger : IDebugger
{
    /// <summary>
    /// A reference to the virtual machine that is being debugged.
    /// </summary>
    /// <remarks>May be <c>null</c> if not set, which will cause an error when trying to Break.</remarks>
    public IVirtualMachine? VirtualMachine { set; get; }

    private DebuggerWindow Window { get; set; }

    public Debugger()
    {
        Window = new();
    }

    public void Break(IDebugFrame debugFrame)
    {
        if(VirtualMachine == null)
        {
            throw new InvalidOperationException("VirtualMachine is not set in Debugger.");
        }

        Window.Populate(debugFrame, VirtualMachine.Stack);
        Window.ShowDialog();
    }

}