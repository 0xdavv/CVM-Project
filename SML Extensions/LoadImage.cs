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
            // Load the image as a BitmapImage
            var image = new System.Windows.Media.Imaging.BitmapImage(new Uri(Path.GetFullPath(path)));
            VirtualMachine.Stack.Push(image);
        }
        catch (Exception ex)
        {
            throw new CVMRuntimeException($"LoadImage: Not a valid image. {ex.Message}");
        }
    }
}