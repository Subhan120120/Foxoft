using DevExpress.XtraEditors;
using Foxoft.AppCode;
using Foxoft.Properties;
using System.IO;

namespace Foxoft;

public partial class FormBranding : XtraForm
{
    private sealed class ImageEdit(ImagePage page, string path)
    {
        internal ImagePage Page { get; } = page;
        internal string Path { get; } = path;
        internal Bitmap? Image { get; set; }
        internal bool ImageChanged { get; set; }
        internal int OriginalOpacity { get; set; }
    }

    private readonly List<ImageEdit> edits = new();

    internal static void ShowEditor(IWin32Window owner, string? imageFolder, string? storeCode = null, string? storeName = null)
    {
        if (string.IsNullOrWhiteSpace(imageFolder))
        {
            XtraMessageBox.Show(owner, Resources.Form_Store_SelectImageFolder);
            return;
        }

        using var form = new FormBranding(imageFolder, storeCode, storeName);
        form.ShowDialog(owner);
    }

    private FormBranding(string imageFolder, string? storeCode, string? storeName)
    {
        InitializeComponent();

        if (storeCode is null)
        {
            logoPage.PageVisible = false;
            imageTabs.ShowTabHeader = DevExpress.Utils.DefaultBoolean.False;
            Text = Resources.Form_Branding_GeneralBackground;
            backgroundPage.Text = Resources.Form_Branding_GeneralBackground;
            AddImage(backgroundPage, BrandingImages.GeneralBackground(imageFolder));
        }
        else
        {
            Text = string.Format(Resources.Form_Branding_StoreTitle, storeCode, storeName);
            backgroundPage.Preview.Properties.NullText = Resources.Form_Branding_UseGeneral;
            AddImage(backgroundPage, BrandingImages.StoreBackground(imageFolder, storeCode));
            AddImage(logoPage, BrandingImages.StoreLogo(imageFolder, storeCode));
        }
    }

    private void AddImage(ImagePage page, string path)
    {
        var edit = new ImageEdit(page, path)
        {
            Image = BrandingImages.TryRead(path),
            OriginalOpacity = BrandingImages.ReadOpacity(path)
        };
        edits.Add(edit);
        page.FilePath.Text = path;
        page.Opacity.Value = edit.OriginalOpacity;
        UpdatePreview(edit);
    }

    private void SelectImage(ImagePage page)
    {
        var edit = edits.First(item => item.Page == page);
        using var dialog = new XtraOpenFileDialog
        {
            Filter = Resources.Common_File_ImageFilter,
            Title = Resources.Form_Branding_SelectImage,
            CheckFileExists = true
        };
        string folder = Path.GetDirectoryName(edit.Path)!;
        if (Directory.Exists(folder))
            dialog.InitialDirectory = folder;

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            Bitmap image = BrandingImages.Read(dialog.FileName);
            edit.Image?.Dispose();
            edit.Image = image;
            edit.ImageChanged = true;
            UpdatePreview(edit);
        }
        catch (Exception ex) when (BrandingImages.IsImageError(ex))
        {
            ShowError(Resources.Form_Branding_ReadError, ex);
        }
    }

    private void ClearImage(ImagePage page)
    {
        var edit = edits.First(item => item.Page == page);
        edit.Image?.Dispose();
        edit.Image = null;
        edit.ImageChanged = true;
        page.Opacity.Value = BrandingImages.DefaultOpacity;
        UpdatePreview(edit);
    }

    private void ChangeOpacity(ImagePage page)
    {
        var edit = edits.FirstOrDefault(item => item.Page == page);
        if (edit is not null)
            UpdatePreview(edit);
    }

    private static void UpdatePreview(ImageEdit edit)
    {
        Bitmap? preview = null;
        if (edit.Image is Bitmap image)
        {
            var bounds = BrandingImages.ScaleToFit(image.Size, new Rectangle(0, 0, 880, 480));
            preview = new Bitmap(bounds.Width, bounds.Height);
            using var graphics = Graphics.FromImage(preview);
            BrandingImages.Draw(graphics, image, new Rectangle(Point.Empty, preview.Size), (int)edit.Page.Opacity.Value);
        }

        var previousPreview = edit.Page.Preview.Image;
        edit.Page.Preview.Image = preview;
        previousPreview?.Dispose();
        edit.Page.Opacity.Enabled = edit.Image is not null;
        edit.Page.Clear.Enabled = edit.Image is not null || (!edit.ImageChanged && File.Exists(edit.Path));
    }

    private void SaveImages(object? sender, EventArgs e)
    {
        var changes = edits.Where(edit => edit.ImageChanged || edit.Page.Opacity.Value != edit.OriginalOpacity)
            .Select(edit => new BrandingImages.Edit(edit.Path, edit.Image, (int)edit.Page.Opacity.Value, edit.ImageChanged))
            .ToArray();

        if (changes.Length != 0)
        {
            try
            {
                BrandingImages.Save(changes);
            }
            catch (Exception ex) when (BrandingImages.IsImageError(ex))
            {
                ShowError(Resources.Form_Branding_SaveError, ex);
                return;
            }

            BrandingImages.NotifyChanged();
        }

        DialogResult = DialogResult.OK;
    }

    private void ShowError(string message, Exception exception)
    {
        XtraMessageBox.Show(this, message + Environment.NewLine + exception.Message,
            Resources.Common_Error, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void DisposeImages()
    {
        foreach (var edit in edits)
        {
            var preview = edit.Page.Preview.Image;
            edit.Page.Preview.Image = null;
            preview?.Dispose();
            edit.Image?.Dispose();
        }
    }
}
