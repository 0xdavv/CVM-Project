using CVM.VirtualMachine;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace SMLExtensions;

public class DisplayImage : BaseInstruction
{
    public override void Run()
    {
        if (VirtualMachine == null)
            throw new CVMRuntimeException("VirtualMachine is null in DisplayImage.");

        if (VirtualMachine.Stack.Count < 1)
            throw new CVMRuntimeException("DisplayImage: Stack is empty.");

        object? top = VirtualMachine.Stack.Pop();

        if (top is not BitmapImage bitmapImage)
            throw new CVMRuntimeException("DisplayImage: Top of stack is not an image.");

        // Show the image in a WPF window
        var thread = new System.Threading.Thread(() =>
        {
            var window = new Window
            {
                Title = "CVM Image",
                Width = bitmapImage.PixelWidth,
                Height = bitmapImage.PixelHeight + 30
            };
            var imgControl = new System.Windows.Controls.Image { Source = bitmapImage };
            window.Content = imgControl;
            window.ShowDialog();
        });
        thread.SetApartmentState(System.Threading.ApartmentState.STA);
        thread.Start();
        thread.Join(); // Wait for window to close before continuing
    }
}