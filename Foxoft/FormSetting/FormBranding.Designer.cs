using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using DevExpress.XtraTab;
using Foxoft.Properties;

#nullable enable

namespace Foxoft;

partial class FormBranding
{
    private XtraTabControl imageTabs = null!;
    private ImagePage backgroundPage = null!;
    private ImagePage logoPage = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && !IsDisposed)
            DisposeImages();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        SuspendLayout();
        var layout = CreateLayout(new RowDefinition { Height = 100, SizeType = SizeType.Percent },
            new RowDefinition { Height = 40, SizeType = SizeType.Absolute });
        imageTabs = new XtraTabControl();
        backgroundPage = new ImagePage(Resources.Form_Branding_Background);
        logoPage = new ImagePage(Resources.Form_Branding_Logo);
        imageTabs.TabPages.AddRange(new XtraTabPage[] { backgroundPage, logoPage });

        foreach (var page in new[] { backgroundPage, logoPage })
        {
            page.Browse.Click += (_, _) => SelectImage(page);
            page.Clear.Click += (_, _) => ClearImage(page);
            page.Opacity.EditValueChanged += (_, _) => ChangeOpacity(page);
        }

        var save = new SimpleButton { Text = Resources.Common_Save };
        var cancel = new SimpleButton { Text = Resources.Common_Cancel, DialogResult = DialogResult.Cancel };
        save.Click += SaveImages;

        AddItem(layout, imageTabs, row: 0, columnSpan: 3);
        AddItem(layout, save, row: 1, column: 1);
        AddItem(layout, cancel, row: 1, column: 2);

        Controls.Add(layout);
        AcceptButton = save;
        CancelButton = cancel;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(740, 500);
        MinimumSize = new Size(540, 390);
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Name = nameof(FormBranding);
        ResumeLayout(false);
    }

    private static LayoutControl CreateLayout(params RowDefinition[] rows)
    {
        var root = new LayoutControlGroup { GroupBordersVisible = false, LayoutMode = LayoutMode.Table };
        root.OptionsTableLayoutGroup.RowDefinitions.Clear();
        root.OptionsTableLayoutGroup.ColumnDefinitions.Clear();
        root.OptionsTableLayoutGroup.RowDefinitions.AddRange(rows);
        root.OptionsTableLayoutGroup.ColumnDefinitions.AddRange(new[]
        {
            new ColumnDefinition { Width = 100, SizeType = SizeType.Percent },
            new ColumnDefinition { Width = 116, SizeType = SizeType.Absolute },
            new ColumnDefinition { Width = 116, SizeType = SizeType.Absolute }
        });
        return new LayoutControl { Dock = DockStyle.Fill, Root = root };
    }

    private static void AddItem(LayoutControl layout, Control control, int row, int column = 0,
        int columnSpan = 1, string? caption = null)
    {
        layout.Controls.Add(control);
        var item = new LayoutControlItem
        {
            Control = control,
            Text = caption ?? string.Empty,
            TextVisible = caption is not null
        };
        item.OptionsTableLayoutItem.RowIndex = row;
        item.OptionsTableLayoutItem.ColumnIndex = column;
        item.OptionsTableLayoutItem.ColumnSpan = columnSpan;
        layout.Root.Items.AddRange(new BaseLayoutItem[] { item });
    }

    private sealed class ImagePage : XtraTabPage
    {
        internal PictureEdit Preview { get; } = new();
        internal TextEdit FilePath { get; } = new();
        internal SpinEdit Opacity { get; } = new();
        internal SimpleButton Browse { get; } = new() { Text = Resources.Form_Branding_SelectImage };
        internal SimpleButton Clear { get; } = new() { Text = Resources.Common_Clear };

        internal ImagePage(string caption)
        {
            Text = caption;
            var layout = CreateLayout(new RowDefinition { Height = 30, SizeType = SizeType.Absolute },
                new RowDefinition { Height = 100, SizeType = SizeType.Percent },
                new RowDefinition { Height = 36, SizeType = SizeType.Absolute });
            Preview.Properties.SizeMode = PictureSizeMode.Zoom;
            Preview.Properties.ReadOnly = true;
            Preview.Properties.ShowMenu = false;
            Preview.Properties.NullText = Resources.Form_Branding_NoImage;
            Preview.TabStop = false;
            FilePath.Properties.ReadOnly = true;
            Opacity.Properties.IsFloatValue = false;
            Opacity.Properties.MinValue = 0;
            Opacity.Properties.MaxValue = 100;

            AddItem(layout, FilePath, row: 0, columnSpan: 3, caption: Resources.Form_Branding_File);
            AddItem(layout, Preview, row: 1, columnSpan: 3);
            AddItem(layout, Opacity, row: 2, caption: Resources.Form_Branding_Opacity);
            AddItem(layout, Browse, row: 2, column: 1);
            AddItem(layout, Clear, row: 2, column: 2);
            Controls.Add(layout);
        }
    }
}
