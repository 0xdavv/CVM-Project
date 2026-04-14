using CVM.VirtualMachine;
using System.IO;

namespace SMLExtensions;

public class LoadImage : BaseInstructionWithOperand
{
    public override void Run()
    {
        if (VirtualMachine == null)
            throw new CVMRuntimeException("VirtualMachine is null in LoadImage.");

        string path = Operands[0];

        if (!File.Exists(path))
            throw new CVMRuntimeException($"LoadImage: File not found: {path}");

        try
        {
            // Load the image as a BitmapImage and fully cache it so it can be used across threads
            var bmp = new System.Windows.Media.Imaging.BitmapImage();
            bmp.BeginInit();
            bmp.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
            bmp.UriSource = new Uri(Path.GetFullPath(path));
            bmp.EndInit();
            bmp.Freeze();
            VirtualMachine.Stack.Push(bmp);
        }
        catch (Exception ex)
        {
            throw new CVMRuntimeException($"LoadImage: Not a valid image. {ex.Message}");
        }
    }
}