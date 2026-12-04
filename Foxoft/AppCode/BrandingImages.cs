using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using Foxoft.Properties;

namespace Foxoft.AppCode;

internal static class BrandingImages
{
    private const string ImageDirectory = @"C:\Foxoft\Image Files";
    private const string BackgroundFile = "BackgroundImage.png";
    internal const int DefaultOpacity = 100;

    internal static string GeneralBackground => Path.Combine(ImageDirectory, BackgroundFile);
    internal static string StoreBackground(string storeCode) => Path.Combine(ImageDirectory, storeCode, BackgroundFile);
    internal static string StoreLogo(string storeCode) => Path.Combine(ImageDirectory, storeCode, "StoreLogo.png");

    internal static event EventHandler? Changed;

    internal static bool IsStoreCodeValid(string? storeCode) =>
        !string.IsNullOrWhiteSpace(storeCode) && storeCode.IndexOfAny(Path.GetInvalidFileNameChars()) < 0
        && !storeCode.EndsWith('.') && !storeCode.EndsWith(' ');

    internal static Bitmap Read(string path)
    {
        using var stream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var image = Image.FromStream(stream, useEmbeddedColorManagement: true, validateImageData: true);
        return new Bitmap(image);
    }

    internal static Bitmap? TryRead(string path)
    {
        try
        {
            return Read(path);
        }
        catch (Exception ex) when (IsImageError(ex))
        {
            return null;
        }
    }

    internal static int ReadOpacity(string path)
    {
        try
        {
            string text = File.ReadAllText(path + ".opacity");
            return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int opacity)
                ? Math.Clamp(opacity, 0, 100)
                : DefaultOpacity;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return DefaultOpacity;
        }
    }

    internal static bool IsImageError(Exception ex) =>
        ex is IOException or UnauthorizedAccessException or ArgumentException
            or System.Runtime.InteropServices.ExternalException or OutOfMemoryException;

    internal static Rectangle ScaleToFit(Size source, Rectangle bounds)
    {
        double scale = Math.Min((double)bounds.Width / source.Width, (double)bounds.Height / source.Height);
        int width = Math.Max(1, (int)(source.Width * scale));
        int height = Math.Max(1, (int)(source.Height * scale));
        return new Rectangle(bounds.X + (bounds.Width - width) / 2, bounds.Y + (bounds.Height - height) / 2, width, height);
    }

    internal static void Draw(Graphics graphics, Image image, Rectangle bounds, int opacity)
    {
        if (opacity == 0)
            return;

        using var attributes = new ImageAttributes();
        attributes.SetColorMatrix(new ColorMatrix { Matrix33 = opacity / 100f });
        attributes.SetWrapMode(WrapMode.TileFlipXY);
        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        graphics.DrawImage(image, bounds, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, attributes);
    }

    internal sealed record Edit(string Path, Bitmap? Image, int Opacity, bool ReplaceImage);

    internal static void Save(IEnumerable<Edit> edits)
    {
        using var mutex = new Mutex(false, @"Local\Foxoft.BrandingImages");
        try
        {
            if (!mutex.WaitOne(TimeSpan.FromSeconds(3)))
                throw new IOException(Resources.Form_Branding_SaveBusy);
        }
        catch (AbandonedMutexException)
        {
            // The caller owns the mutex after an abandoned wait.
        }

        try
        {
            SaveFiles(edits);
        }
        finally
        {
            mutex.ReleaseMutex();
        }
    }

    private static void SaveFiles(IEnumerable<Edit> edits)
    {
        var pending = new List<FileChange>();
        try
        {
            foreach (var edit in edits)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(edit.Path)!);
                if (edit.ReplaceImage)
                {
                    var imageChange = new FileChange(edit.Path, edit.Image is not null);
                    pending.Add(imageChange);
                    edit.Image?.Save(imageChange.StagingPath!, ImageFormat.Png);
                }
                else if (!File.Exists(edit.Path))
                    throw new FileNotFoundException(null, edit.Path);

                var opacityChange = new FileChange(edit.Path + ".opacity", edit.Image is not null);
                pending.Add(opacityChange);
                if (opacityChange.StagingPath is string stagingPath)
                    File.WriteAllText(stagingPath, edit.Opacity.ToString(CultureInfo.InvariantCulture));
            }

            foreach (var change in pending)
                change.Apply();
        }
        catch
        {
            foreach (var change in Enumerable.Reverse(pending))
                change.RollBack();
            throw;
        }
        finally
        {
            foreach (var change in pending)
                change.CleanUp();
        }
    }

    internal static void NotifyChanged() => Changed?.Invoke(null, EventArgs.Empty);

    private sealed class FileChange(string path, bool write)
    {
        private readonly string backupPath = path + "." + Guid.NewGuid().ToString("N") + ".bak";
        private bool applied;
        private bool preserveBackup;
        internal string? StagingPath { get; } = write ? path + "." + Guid.NewGuid().ToString("N") + ".tmp" : null;

        internal void Apply()
        {
            if (StagingPath is null)
            {
                if (File.Exists(path))
                    File.Move(path, backupPath);
            }
            else if (File.Exists(path))
                File.Replace(StagingPath, path, backupPath);
            else
                File.Move(StagingPath, path);

            applied = true;
        }

        internal void RollBack()
        {
            if (!applied)
                return;

            try
            {
                if (File.Exists(backupPath))
                    File.Move(backupPath, path, overwrite: true);
                else if (StagingPath is not null)
                    File.Delete(path);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                preserveBackup = true;
                System.Diagnostics.Trace.TraceWarning(ex.Message);
            }
        }

        internal void CleanUp()
        {
            if (StagingPath is not null)
                DeleteTemporaryFile(StagingPath);
            if (!preserveBackup)
                DeleteTemporaryFile(backupPath);
        }

        private static void DeleteTemporaryFile(string file)
        {
            try
            {
                File.Delete(file);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                System.Diagnostics.Trace.TraceWarning(ex.Message);
            }
        }
    }
}
