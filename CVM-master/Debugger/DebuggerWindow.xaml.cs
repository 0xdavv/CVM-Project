using CVM.VirtualMachine.Debug;
using System;
using System.Collections;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Debugger
{
    /// <summary>
    /// Interaction logic for DebuggerWindow.xaml
    /// </summary>
    public partial class DebuggerWindow : Window
    {
        public DebuggerWindow()
        {
            InitializeComponent();
        }

        public void Populate(IDebugFrame debugFrame, Stack stack)
        {
            // ToDo: Populate the codeListBox and stackListBox from the debugFrame and stack.
            // Highlight the CurrentInstruction in the codeListBox.
        }

        private void continueButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            e.Cancel = true;  // cancels the window close    
            this.Hide();      // Programmatically hides the window
        }
    }
}
