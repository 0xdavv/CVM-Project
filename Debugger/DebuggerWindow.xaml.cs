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
            // Populate the code list box
            codeListBox.Items.Clear();
            foreach (var instruction in debugFrame.CodeFrame)
            {
                var item = new ListBoxItem
                {
                    Content = instruction.ToString()
                };

                // Highlight the current instruction
                if (instruction == debugFrame.CurrentInstruction)
                {
                    item.Background = System.Windows.Media.Brushes.Yellow;
                    item.FontWeight = System.Windows.FontWeights.Bold;
                }

                codeListBox.Items.Add(item);
            }

            // Populate the stack list box (top of stack first)
            stackListBox.Items.Clear();
            foreach (var item in stack)
            {
                stackListBox.Items.Add(item?.ToString() ?? "null");
            }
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
