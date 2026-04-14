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
            try
            {
                // Determine a reasonable maximum size (80% of the working area) so very large images fit the screen
                var workArea = SystemParameters.WorkArea;
                double maxW = workArea.Width * 0.8;
                double maxH = workArea.Height * 0.8;

                var window = new Window
                {
                    Title = "CVM Image",
                    SizeToContent = SizeToContent.WidthAndHeight,
                    MaxWidth = Math.Max(200, maxW),
                    MaxHeight = Math.Max(200, maxH),
                    Topmost = true,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen,
                    ShowActivated = true,
                    ResizeMode = ResizeMode.CanResize
                };

                // Ensure the window is activated and brought to front when loaded
                window.Loaded += (_, __) =>
                {
                    try
                    {
                        window.Activate();
                        // Toggling Topmost ensures it appears above other windows on some OS/window-manager setups
                        window.Topmost = true;
                        window.Topmost = false;
                    }
                    catch { }
                };

                var imgControl = new System.Windows.Controls.Image
                {
                    Source = bitmapImage,
                    Stretch = System.Windows.Media.Stretch.Uniform,
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                    VerticalAlignment = System.Windows.VerticalAlignment.Center
                };
                window.Content = imgControl;
                window.ShowDialog();
            }
            catch (Exception ex)
            {
                Console.WriteLine("DisplayImage thread error: " + ex);
            }
        });
        thread.SetApartmentState(System.Threading.ApartmentState.STA);
        thread.Start();
        thread.Join(); // Wait for window to close before continuing
    }
}