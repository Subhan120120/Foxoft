
using DevExpress.XtraEditors.Controls;
using Foxoft.Models;
using Foxoft.Properties;

namespace Foxoft
{
    partial class FormAppSetting
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAppSetting));
            tabControl1 = new DevExpress.XtraTab.XtraTabControl();
            tabPageSettings = new DevExpress.XtraTab.XtraTabPage();
            dataLayoutControl1 = new DevExpress.XtraDataLayout.DataLayoutControl();
            btn_OptimizeDatabaseIndexes = new DevExpress.XtraEditors.SimpleButton();
            btn_Save = new DevExpress.XtraEditors.SimpleButton();
            btn_GeneralBackground = new DevExpress.XtraEditors.SimpleButton();
            ItemForGeneralBackground = new DevExpress.XtraLayout.LayoutControlItem();
            GridViewLayoutTextEdit = new DevExpress.XtraEditors.TextEdit();
            appSettingBindingSource = new BindingSource(components);
            AutoPrintCheckEdit = new DevExpress.XtraEditors.CheckEdit();
            PrintCountSpinEdit = new DevExpress.XtraEditors.SpinEdit();
            PrintDesignPathButtonEdit = new DevExpress.XtraEditors.ButtonEdit();
            LocalCurrencyCodeButtonEdit = new DevExpress.XtraEditors.ButtonEdit();
            UsePriceListCheckEdit = new DevExpress.XtraEditors.CheckEdit();
            AutoSaveCheckEdit = new DevExpress.XtraEditors.CheckEdit();
            InvoiceEditGraceDaysSpinEdit = new DevExpress.XtraEditors.SpinEdit();
            PaymentEditGraceDaysSpinEdit = new DevExpress.XtraEditors.SpinEdit();
            AppFontSizeSpinEdit = new DevExpress.XtraEditors.SpinEdit();
            btn_ClearMemory = new DevExpress.XtraEditors.SimpleButton();
            POSShowQuantityDialogCheckEdit = new DevExpress.XtraEditors.CheckEdit();
            POSShowSalesmanCodeDialogCheckEdit = new DevExpress.XtraEditors.CheckEdit();
            POSFindProductByCheckedComboBoxEdit = new DevExpress.XtraEditors.CheckedComboBoxEdit();
            POSMergeSameProductsCheckEdit = new DevExpress.XtraEditors.CheckEdit();
            ProductsFormKeepActiveCheckEdit = new DevExpress.XtraEditors.CheckEdit();
            OverpaymentModeImageComboBoxEdit = new DevExpress.XtraEditors.ImageComboBoxEdit();
            UseBarcodeCheckEdit = new DevExpress.XtraEditors.CheckEdit();
            UseScalesCheckEdit = new DevExpress.XtraEditors.CheckEdit();
            UseCampaignCheckEdit = new DevExpress.XtraEditors.CheckEdit();
            UseLoyaltyCheckEdit = new DevExpress.XtraEditors.CheckEdit();
            UseInvoiceExpensesCheckEdit = new DevExpress.XtraEditors.CheckEdit();
            ShowInvoiceLineNumbersCheckEdit = new DevExpress.XtraEditors.CheckEdit();
            AutoCreateGoogleContactCheckEdit = new DevExpress.XtraEditors.CheckEdit();
            ItemForAutoCreateGoogleContact = new DevExpress.XtraLayout.LayoutControlItem();
            NotifyBalanceWarningLevelCheckEdit = new DevExpress.XtraEditors.CheckEdit();
            LockReturnDocumentCheckEdit = new DevExpress.XtraEditors.CheckEdit();
                        TransferAutoApproveCheckEdit = new DevExpress.XtraEditors.CheckEdit();
            layoutControlGroupOpenAi = new DevExpress.XtraLayout.LayoutControlGroup();
            ItemForOpenAIApiKey = new DevExpress.XtraLayout.LayoutControlItem();
            txtOpenAIApiKey = new DevExpress.XtraEditors.TextEdit();
            ItemForOpenAIModel = new DevExpress.XtraLayout.LayoutControlItem();
            cbeOpenAIModel = new DevExpress.XtraEditors.ComboBoxEdit();
            ItemForTestOpenAI = new DevExpress.XtraLayout.LayoutControlItem();
            btn_TestOpenAI = new DevExpress.XtraEditors.SimpleButton();
            btn_ProductMatchSettings = new DevExpress.XtraEditors.SimpleButton();
            ItemForProductMatchSettings = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlGroupNumberFormat = new DevExpress.XtraLayout.LayoutControlGroup();
            ItemForNumberDecimalSeparator = new DevExpress.XtraLayout.LayoutControlItem();
            cbeNumberDecimalSeparator = new DevExpress.XtraEditors.ComboBoxEdit();
            ItemForNumberGroupSeparator = new DevExpress.XtraLayout.LayoutControlItem();
            cbeNumberGroupSeparator = new DevExpress.XtraEditors.ComboBoxEdit();
            ItemForNumberDecimalDigits = new DevExpress.XtraLayout.LayoutControlItem();
            cbeNumberDecimalDigits = new DevExpress.XtraEditors.ComboBoxEdit();
            ItemForQuantityDecimalDigits = new DevExpress.XtraLayout.LayoutControlItem();
            cbeQuantityDecimalDigits = new DevExpress.XtraEditors.ComboBoxEdit();
            ItemForNumberFormatPreview = new DevExpress.XtraLayout.LayoutControlItem();
            lblNumberFormatPreview = new DevExpress.XtraEditors.LabelControl();
            emptySpaceItemLeft = new DevExpress.XtraLayout.EmptySpaceItem();
            Root = new DevExpress.XtraLayout.LayoutControlGroup();
            layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            layoutControlGroupGeneral = new DevExpress.XtraLayout.LayoutControlGroup();
            ItemForGetPrint = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForPrintCount = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForPrintDesignPath = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForLocalCurrencyCode = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForUsePriceList = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForAutoSave = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForInvoiceEditGraceDays = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForPaymentEditGraceDays = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForAppFontSize = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForUseInvoiceExpenses = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForShowInvoiceLineNumbers = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlGroupPos = new DevExpress.XtraLayout.LayoutControlGroup();
            ItemForPOSShowQuantityDialog = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForPOSShowSalesmanCodeDialog = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForPOSMergeSameProducts = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForProductsFormKeepActive = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForUseBarcode = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForUseScales = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForUseCampaign = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForUseLoyalty = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForPOSFindProductBy = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForOverpaymentMode = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlGroupSystem = new DevExpress.XtraLayout.LayoutControlGroup();
            ItemForNotifyBalanceWarningLevel = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForLockReturnDocument = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForTransferAutoApprove = new DevExpress.XtraLayout.LayoutControlItem();
            ItemForGridViewLayout = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            LCI_ClearMemory = new DevExpress.XtraLayout.LayoutControlItem();
            layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            emptySpaceItem1 = new DevExpress.XtraLayout.EmptySpaceItem();
            tabPageShortcuts = new DevExpress.XtraTab.XtraTabPage();
            ucShortcutSetting1 = new UcShortcutSetting();
            tabPageMessaging = new DevExpress.XtraTab.XtraTabPage();
            ucMessagingSetting1 = new UcMessagingSetting();
            tabPagePosButtons = new DevExpress.XtraTab.XtraTabPage();
            ucPosButtonSetting1 = new UcPosButtonSetting();
            tabPageBackup = new DevExpress.XtraTab.XtraTabPage();
            ucBackupSetting1 = new UcBackupSetting();
            ((System.ComponentModel.ISupportInitialize)tabControl1).BeginInit();
            tabControl1.SuspendLayout();
            tabPageSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataLayoutControl1).BeginInit();
            dataLayoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)GridViewLayoutTextEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)appSettingBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)AutoPrintCheckEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PrintCountSpinEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PrintDesignPathButtonEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LocalCurrencyCodeButtonEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)UsePriceListCheckEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)AutoSaveCheckEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)InvoiceEditGraceDaysSpinEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PaymentEditGraceDaysSpinEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)AppFontSizeSpinEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)POSShowQuantityDialogCheckEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)POSShowSalesmanCodeDialogCheckEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)POSFindProductByCheckedComboBoxEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)POSMergeSameProductsCheckEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ProductsFormKeepActiveCheckEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)OverpaymentModeImageComboBoxEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)UseBarcodeCheckEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)UseScalesCheckEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)UseCampaignCheckEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)UseLoyaltyCheckEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)UseInvoiceExpensesCheckEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ShowInvoiceLineNumbersCheckEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)AutoCreateGoogleContactCheckEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForAutoCreateGoogleContact).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NotifyBalanceWarningLevelCheckEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LockReturnDocumentCheckEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TransferAutoApproveCheckEdit.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Root).BeginInit();
                        ((System.ComponentModel.ISupportInitialize)layoutControlGroupOpenAi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForOpenAIApiKey).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtOpenAIApiKey.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForOpenAIModel).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cbeOpenAIModel.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForTestOpenAI).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForProductMatchSettings).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlGroupNumberFormat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForNumberDecimalSeparator).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cbeNumberDecimalSeparator.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForNumberGroupSeparator).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cbeNumberGroupSeparator.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForNumberDecimalDigits).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cbeNumberDecimalDigits.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForQuantityDecimalDigits).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cbeQuantityDecimalDigits.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForNumberFormatPreview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItemLeft).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlGroup1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlGroupGeneral).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForGetPrint).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForPrintCount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForPrintDesignPath).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForLocalCurrencyCode).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForUsePriceList).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForAutoSave).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForInvoiceEditGraceDays).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForPaymentEditGraceDays).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForAppFontSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForUseInvoiceExpenses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForShowInvoiceLineNumbers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlGroupPos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForPOSShowQuantityDialog).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForPOSShowSalesmanCodeDialog).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForPOSMergeSameProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForProductsFormKeepActive).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForUseBarcode).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForUseScales).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForUseCampaign).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForUseLoyalty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForPOSFindProductBy).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForOverpaymentMode).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlGroupSystem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForNotifyBalanceWarningLevel).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForLockReturnDocument).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForTransferAutoApprove).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ItemForGridViewLayout).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_ClearMemory).BeginInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).BeginInit();
            tabPageShortcuts.SuspendLayout();
            tabPageMessaging.SuspendLayout();
            tabPagePosButtons.SuspendLayout();
            tabPageBackup.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedTabPage = tabPageSettings;
            tabControl1.Size = new Size(800, 720);
            tabControl1.TabIndex = 1;
            tabControl1.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] { tabPageSettings, tabPageShortcuts, tabPageMessaging, tabPagePosButtons, tabPageBackup });
            // 
            // tabPageSettings
            // 
            tabPageSettings.Controls.Add(dataLayoutControl1);
            tabPageSettings.Name = "tabPageSettings";
            tabPageSettings.Size = new Size(798, 695);
            tabPageSettings.Text = "Application Settings";
            // 
            // dataLayoutControl1
            // 
            dataLayoutControl1.Controls.Add(btn_OptimizeDatabaseIndexes);
            dataLayoutControl1.Controls.Add(btn_Save);
            dataLayoutControl1.Controls.Add(btn_GeneralBackground);
            dataLayoutControl1.Controls.Add(GridViewLayoutTextEdit);
            dataLayoutControl1.Controls.Add(AutoPrintCheckEdit);
            dataLayoutControl1.Controls.Add(PrintCountSpinEdit);
            dataLayoutControl1.Controls.Add(PrintDesignPathButtonEdit);
            dataLayoutControl1.Controls.Add(LocalCurrencyCodeButtonEdit);
            dataLayoutControl1.Controls.Add(UsePriceListCheckEdit);
            dataLayoutControl1.Controls.Add(AutoSaveCheckEdit);
            dataLayoutControl1.Controls.Add(InvoiceEditGraceDaysSpinEdit);
            dataLayoutControl1.Controls.Add(PaymentEditGraceDaysSpinEdit);
            dataLayoutControl1.Controls.Add(AppFontSizeSpinEdit);
            dataLayoutControl1.Controls.Add(btn_ClearMemory);
            dataLayoutControl1.Controls.Add(POSShowQuantityDialogCheckEdit);
            dataLayoutControl1.Controls.Add(POSShowSalesmanCodeDialogCheckEdit);
            dataLayoutControl1.Controls.Add(POSFindProductByCheckedComboBoxEdit);
            dataLayoutControl1.Controls.Add(POSMergeSameProductsCheckEdit);
            dataLayoutControl1.Controls.Add(ProductsFormKeepActiveCheckEdit);
            dataLayoutControl1.Controls.Add(OverpaymentModeImageComboBoxEdit);
            dataLayoutControl1.Controls.Add(UseBarcodeCheckEdit);
            dataLayoutControl1.Controls.Add(UseScalesCheckEdit);
            dataLayoutControl1.Controls.Add(UseCampaignCheckEdit);
            dataLayoutControl1.Controls.Add(UseLoyaltyCheckEdit);
            dataLayoutControl1.Controls.Add(UseInvoiceExpensesCheckEdit);
            dataLayoutControl1.Controls.Add(ShowInvoiceLineNumbersCheckEdit);
            dataLayoutControl1.Controls.Add(NotifyBalanceWarningLevelCheckEdit);
            dataLayoutControl1.Controls.Add(LockReturnDocumentCheckEdit);
            dataLayoutControl1.Controls.Add(TransferAutoApproveCheckEdit);
                        dataLayoutControl1.Controls.Add(AutoCreateGoogleContactCheckEdit);
            dataLayoutControl1.Controls.Add(txtOpenAIApiKey);
            dataLayoutControl1.Controls.Add(cbeOpenAIModel);
            dataLayoutControl1.Controls.Add(btn_TestOpenAI);
            dataLayoutControl1.Controls.Add(btn_ProductMatchSettings);
            dataLayoutControl1.Controls.Add(cbeNumberDecimalSeparator);
            dataLayoutControl1.Controls.Add(cbeNumberGroupSeparator);
            dataLayoutControl1.Controls.Add(cbeNumberDecimalDigits);
            dataLayoutControl1.Controls.Add(cbeQuantityDecimalDigits);
            dataLayoutControl1.Controls.Add(lblNumberFormatPreview);
            dataLayoutControl1.DataSource = appSettingBindingSource;
            dataLayoutControl1.Dock = DockStyle.Fill;
            dataLayoutControl1.Location = new Point(0, 0);
            dataLayoutControl1.Name = "dataLayoutControl1";
            dataLayoutControl1.Root = Root;
            dataLayoutControl1.Size = new Size(798, 695);
            dataLayoutControl1.TabIndex = 0;
            dataLayoutControl1.Text = "dataLayoutControl1";
            // 
            // btn_OptimizeDatabaseIndexes
            // 
            btn_OptimizeDatabaseIndexes.Location = new Point(413, 402);
            btn_OptimizeDatabaseIndexes.Name = "btn_OptimizeDatabaseIndexes";
            btn_OptimizeDatabaseIndexes.Size = new Size(361, 22);
            btn_OptimizeDatabaseIndexes.StyleController = dataLayoutControl1;
            btn_OptimizeDatabaseIndexes.TabIndex = 23;
            btn_OptimizeDatabaseIndexes.Text = "Optimize Database Indexes";
            btn_OptimizeDatabaseIndexes.Click += Btn_OptimizeDatabaseIndexes_Click;
            // 
            // btn_Save
            // 
            btn_Save.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
            btn_Save.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btn_Save.ImageOptions.SvgImage");
            btn_Save.Location = new Point(401, 615);
            btn_Save.Name = "btn_Save";
            btn_Save.Size = new Size(385, 68);
            btn_Save.StyleController = dataLayoutControl1;
            btn_Save.TabIndex = 25;
            btn_Save.Text = "Save";
            btn_Save.Click += Btn_Save_Click;
            // 
            // GridViewLayoutTextEdit
            // 
            GridViewLayoutTextEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "GridViewLayout", true));
            GridViewLayoutTextEdit.Location = new Point(577, 378);
            GridViewLayoutTextEdit.Name = "GridViewLayoutTextEdit";
            GridViewLayoutTextEdit.Size = new Size(197, 20);
            GridViewLayoutTextEdit.StyleController = dataLayoutControl1;
            GridViewLayoutTextEdit.TabIndex = 21;
            // 
            // appSettingBindingSource
            // 
            appSettingBindingSource.DataSource = typeof(AppSetting);
            // 
            // AutoPrintCheckEdit
            // 
            AutoPrintCheckEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "AutoPrint", true));
            AutoPrintCheckEdit.Location = new Point(24, 45);
            AutoPrintCheckEdit.Name = "AutoPrintCheckEdit";
            AutoPrintCheckEdit.Properties.Caption = Resources.Entity_AppSetting_AutoPrint;
            AutoPrintCheckEdit.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Default;
            AutoPrintCheckEdit.Size = new Size(361, 20);
            AutoPrintCheckEdit.StyleController = dataLayoutControl1;
            AutoPrintCheckEdit.TabIndex = 5;
            // 
            // PrintCountSpinEdit
            // 
            PrintCountSpinEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "PrintCount", true));
            PrintCountSpinEdit.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            PrintCountSpinEdit.Location = new Point(188, 69);
            PrintCountSpinEdit.Name = "PrintCountSpinEdit";
            PrintCountSpinEdit.Properties.Appearance.Options.UseTextOptions = true;
            PrintCountSpinEdit.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            PrintCountSpinEdit.Properties.Buttons.AddRange(new EditorButton[] { new EditorButton(ButtonPredefines.Combo) });
            PrintCountSpinEdit.Properties.Mask.EditMask = "N0";
            PrintCountSpinEdit.Properties.Mask.UseMaskAsDisplayFormat = true;
            PrintCountSpinEdit.Size = new Size(197, 20);
            PrintCountSpinEdit.StyleController = dataLayoutControl1;
            PrintCountSpinEdit.TabIndex = 6;
            // 
            // PrintDesignPathButtonEdit
            // 
            PrintDesignPathButtonEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "PrintDesignPath", true));
            PrintDesignPathButtonEdit.Location = new Point(188, 93);
            PrintDesignPathButtonEdit.Name = "PrintDesignPathButtonEdit";
            PrintDesignPathButtonEdit.Properties.Buttons.AddRange(new EditorButton[] { new EditorButton() });
            PrintDesignPathButtonEdit.Size = new Size(197, 20);
            PrintDesignPathButtonEdit.StyleController = dataLayoutControl1;
            PrintDesignPathButtonEdit.TabIndex = 7;
            // 
            // LocalCurrencyCodeButtonEdit
            // 
            LocalCurrencyCodeButtonEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "LocalCurrencyCode", true));
            LocalCurrencyCodeButtonEdit.Location = new Point(188, 117);
            LocalCurrencyCodeButtonEdit.Name = "LocalCurrencyCodeButtonEdit";
            LocalCurrencyCodeButtonEdit.Properties.Buttons.AddRange(new EditorButton[] { new EditorButton() });
            LocalCurrencyCodeButtonEdit.Size = new Size(197, 20);
            LocalCurrencyCodeButtonEdit.StyleController = dataLayoutControl1;
            LocalCurrencyCodeButtonEdit.TabIndex = 8;
            // 
            // 
            // UsePriceListCheckEdit
            // 
            UsePriceListCheckEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "UsePriceList", true));
            UsePriceListCheckEdit.Location = new Point(24, 141);
            UsePriceListCheckEdit.Name = "UsePriceListCheckEdit";
            UsePriceListCheckEdit.Properties.Caption = Resources.Entity_AppSetting_UsePriceList;
            UsePriceListCheckEdit.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Default;
            UsePriceListCheckEdit.Size = new Size(361, 20);
            UsePriceListCheckEdit.StyleController = dataLayoutControl1;
            UsePriceListCheckEdit.TabIndex = 10;
            // 
            // AutoSaveCheckEdit
            // 
            AutoSaveCheckEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "AutoSave", true));
            AutoSaveCheckEdit.Location = new Point(24, 165);
            AutoSaveCheckEdit.Name = "AutoSaveCheckEdit";
            AutoSaveCheckEdit.Properties.Caption = Resources.Entity_AppSetting_AutoSave;
            AutoSaveCheckEdit.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Default;
            AutoSaveCheckEdit.Size = new Size(361, 20);
            AutoSaveCheckEdit.StyleController = dataLayoutControl1;
            AutoSaveCheckEdit.TabIndex = 11;
            // 
            // InvoiceEditGraceDaysSpinEdit
            // 
            InvoiceEditGraceDaysSpinEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "InvoiceEditGraceDays", true));
            InvoiceEditGraceDaysSpinEdit.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            InvoiceEditGraceDaysSpinEdit.Location = new Point(188, 189);
            InvoiceEditGraceDaysSpinEdit.Name = "InvoiceEditGraceDaysSpinEdit";
            InvoiceEditGraceDaysSpinEdit.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            InvoiceEditGraceDaysSpinEdit.Properties.Appearance.Options.UseTextOptions = true;
            InvoiceEditGraceDaysSpinEdit.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            InvoiceEditGraceDaysSpinEdit.Properties.Buttons.AddRange(new EditorButton[] { new EditorButton(ButtonPredefines.Combo) });
            InvoiceEditGraceDaysSpinEdit.Properties.Mask.EditMask = "N0";
            InvoiceEditGraceDaysSpinEdit.Properties.Mask.UseMaskAsDisplayFormat = true;
            InvoiceEditGraceDaysSpinEdit.Size = new Size(197, 20);
            InvoiceEditGraceDaysSpinEdit.StyleController = dataLayoutControl1;
            InvoiceEditGraceDaysSpinEdit.TabIndex = 12;
            // 
            // PaymentEditGraceDaysSpinEdit
            // 
            PaymentEditGraceDaysSpinEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "PaymentEditGraceDays", true));
            PaymentEditGraceDaysSpinEdit.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            PaymentEditGraceDaysSpinEdit.Location = new Point(188, 213);
            PaymentEditGraceDaysSpinEdit.Name = "PaymentEditGraceDaysSpinEdit";
            PaymentEditGraceDaysSpinEdit.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;
            PaymentEditGraceDaysSpinEdit.Properties.Appearance.Options.UseTextOptions = true;
            PaymentEditGraceDaysSpinEdit.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            PaymentEditGraceDaysSpinEdit.Properties.Buttons.AddRange(new EditorButton[] { new EditorButton(ButtonPredefines.Combo) });
            PaymentEditGraceDaysSpinEdit.Properties.Mask.EditMask = "N0";
            PaymentEditGraceDaysSpinEdit.Properties.Mask.UseMaskAsDisplayFormat = true;
            PaymentEditGraceDaysSpinEdit.Size = new Size(197, 20);
            PaymentEditGraceDaysSpinEdit.StyleController = dataLayoutControl1;
            PaymentEditGraceDaysSpinEdit.TabIndex = 13;
            // 
            // AppFontSizeSpinEdit
            // 
            AppFontSizeSpinEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "AppFontSize", true, DataSourceUpdateMode.OnPropertyChanged));
            AppFontSizeSpinEdit.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            AppFontSizeSpinEdit.Location = new Point(188, 237);
            AppFontSizeSpinEdit.Name = "AppFontSizeSpinEdit";
            AppFontSizeSpinEdit.Properties.Appearance.Options.UseTextOptions = true;
            AppFontSizeSpinEdit.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            AppFontSizeSpinEdit.Properties.Buttons.AddRange(new EditorButton[] { new EditorButton(ButtonPredefines.Combo) });
            AppFontSizeSpinEdit.Properties.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            AppFontSizeSpinEdit.Properties.Mask.EditMask = "N1";
            AppFontSizeSpinEdit.Properties.Mask.UseMaskAsDisplayFormat = true;
            AppFontSizeSpinEdit.Properties.MaxValue = new decimal(new int[] { 24, 0, 0, 0 });
            AppFontSizeSpinEdit.Properties.MinValue = new decimal(new int[] { 8, 0, 0, 0 });
            AppFontSizeSpinEdit.Size = new Size(197, 20);
            AppFontSizeSpinEdit.StyleController = dataLayoutControl1;
            AppFontSizeSpinEdit.TabIndex = 14;
            // 
            // btn_ClearMemory
            // 
            btn_ClearMemory.Location = new Point(413, 428);
            btn_ClearMemory.Name = "btn_ClearMemory";
            btn_ClearMemory.Size = new Size(361, 22);
            btn_ClearMemory.StyleController = dataLayoutControl1;
            btn_ClearMemory.TabIndex = 24;
            btn_ClearMemory.Text = "Clear RAM";
            btn_ClearMemory.Click += Btn_ClearMemory_Click;
            // 
            // POSShowQuantityDialogCheckEdit
            // 
            POSShowQuantityDialogCheckEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "POSShowQuantityDialog", true));
            POSShowQuantityDialogCheckEdit.Location = new Point(413, 45);
            POSShowQuantityDialogCheckEdit.Name = "POSShowQuantityDialogCheckEdit";
            POSShowQuantityDialogCheckEdit.Properties.Caption = Resources.Entity_AppSetting_POSShowQuantityDialog;
            POSShowQuantityDialogCheckEdit.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Default;
            POSShowQuantityDialogCheckEdit.Size = new Size(361, 20);
            POSShowQuantityDialogCheckEdit.StyleController = dataLayoutControl1;
            POSShowQuantityDialogCheckEdit.TabIndex = 14;
            // 
            // POSShowSalesmanCodeDialogCheckEdit
            // 
            POSShowSalesmanCodeDialogCheckEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "POSShowSalesmanCodeDialog", true));
            POSShowSalesmanCodeDialogCheckEdit.Location = new Point(413, 69);
            POSShowSalesmanCodeDialogCheckEdit.Name = "POSShowSalesmanCodeDialogCheckEdit";
            POSShowSalesmanCodeDialogCheckEdit.Properties.Caption = Resources.Entity_AppSetting_POSShowSalesmanDialog;
            POSShowSalesmanCodeDialogCheckEdit.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Default;
            POSShowSalesmanCodeDialogCheckEdit.Size = new Size(361, 20);
            POSShowSalesmanCodeDialogCheckEdit.StyleController = dataLayoutControl1;
            POSShowSalesmanCodeDialogCheckEdit.TabIndex = 15;
            // 
            // POSFindProductByCheckedComboBoxEdit
            // 
            POSFindProductByCheckedComboBoxEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "POSFindProductBy", true));
            POSFindProductByCheckedComboBoxEdit.Location = new Point(577, 213);
            POSFindProductByCheckedComboBoxEdit.Name = "POSFindProductByCheckedComboBoxEdit";
            POSFindProductByCheckedComboBoxEdit.Properties.Buttons.AddRange(new EditorButton[] { new EditorButton(ButtonPredefines.Combo) });
            POSFindProductByCheckedComboBoxEdit.Size = new Size(197, 20);
            POSFindProductByCheckedComboBoxEdit.StyleController = dataLayoutControl1;
            POSFindProductByCheckedComboBoxEdit.TabIndex = 20;
            // 
            // POSMergeSameProductsCheckEdit
            // 
            POSMergeSameProductsCheckEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "POSMergeSameProducts", true));
            POSMergeSameProductsCheckEdit.Location = new Point(413, 93);
            POSMergeSameProductsCheckEdit.Name = "POSMergeSameProductsCheckEdit";
            POSMergeSameProductsCheckEdit.Properties.Caption = Resources.Entity_AppSetting_POSMergeSameProducts;
            POSMergeSameProductsCheckEdit.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Default;
            POSMergeSameProductsCheckEdit.Size = new Size(361, 20);
            POSMergeSameProductsCheckEdit.StyleController = dataLayoutControl1;
            POSMergeSameProductsCheckEdit.TabIndex = 16;
            // 
            // ProductsFormKeepActiveCheckEdit
            // 
            ProductsFormKeepActiveCheckEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "ProductsFormKeepActive", true));
            ProductsFormKeepActiveCheckEdit.Location = new Point(413, 117);
            ProductsFormKeepActiveCheckEdit.Name = "ProductsFormKeepActiveCheckEdit";
            ProductsFormKeepActiveCheckEdit.Properties.Caption = Resources.Entity_AppSetting_ProductsFormKeepActive;
            ProductsFormKeepActiveCheckEdit.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Default;
            ProductsFormKeepActiveCheckEdit.Size = new Size(361, 20);
            ProductsFormKeepActiveCheckEdit.StyleController = dataLayoutControl1;
            ProductsFormKeepActiveCheckEdit.TabIndex = 17;
            // 
            // OverpaymentModeImageComboBoxEdit
            // 
            OverpaymentModeImageComboBoxEdit.Location = new Point(577, 237);
            OverpaymentModeImageComboBoxEdit.Name = "OverpaymentModeImageComboBoxEdit";
            OverpaymentModeImageComboBoxEdit.Properties.Appearance.Options.UseTextOptions = true;
            OverpaymentModeImageComboBoxEdit.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            OverpaymentModeImageComboBoxEdit.Properties.Buttons.AddRange(new EditorButton[] { new EditorButton(ButtonPredefines.Combo) });
            OverpaymentModeImageComboBoxEdit.Properties.Items.AddRange(new ImageComboBoxItem[] { new ImageComboBoxItem(Resources.Entity_AppSetting_OverpaymentMode_AskEachTime, 0, -1), new ImageComboBoxItem(Resources.Entity_AppSetting_OverpaymentMode_AcceptExactAndReturnChange, 1, -1), new ImageComboBoxItem(Resources.Entity_AppSetting_OverpaymentMode_AcceptAllAsAdvance, 2, -1) });
            OverpaymentModeImageComboBoxEdit.Properties.UseCtrlScroll = true;
            OverpaymentModeImageComboBoxEdit.Size = new Size(197, 20);
            OverpaymentModeImageComboBoxEdit.StyleController = dataLayoutControl1;
            OverpaymentModeImageComboBoxEdit.TabIndex = 22;
            // 
            // UseBarcodeCheckEdit
            // 
            UseBarcodeCheckEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "UseBarcode", true));
            UseBarcodeCheckEdit.Location = new Point(413, 141);
            UseBarcodeCheckEdit.Name = "UseBarcodeCheckEdit";
            UseBarcodeCheckEdit.Properties.Caption = Resources.Entity_AppSetting_UseBarcode;
            UseBarcodeCheckEdit.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Default;
            UseBarcodeCheckEdit.Size = new Size(361, 20);
            UseBarcodeCheckEdit.StyleController = dataLayoutControl1;
            UseBarcodeCheckEdit.TabIndex = 18;
            // 
            // UseScalesCheckEdit
            // 
            UseScalesCheckEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "UseScales", true));
            UseScalesCheckEdit.Location = new Point(413, 165);
            UseScalesCheckEdit.Name = "UseScalesCheckEdit";
            UseScalesCheckEdit.Properties.Caption = Resources.Entity_AppSetting_UseScales;
            UseScalesCheckEdit.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Default;
            UseScalesCheckEdit.Size = new Size(361, 20);
            UseScalesCheckEdit.StyleController = dataLayoutControl1;
            UseScalesCheckEdit.TabIndex = 19;
            // 
            // UseCampaignCheckEdit
            // 
            UseCampaignCheckEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "UseCampaign", true));
            UseCampaignCheckEdit.Location = new Point(413, 189);
            UseCampaignCheckEdit.Name = "UseCampaignCheckEdit";
            UseCampaignCheckEdit.Properties.Caption = Resources.Entity_AppSetting_UseCampaign;
            UseCampaignCheckEdit.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Default;
            UseCampaignCheckEdit.Size = new Size(361, 20);
            UseCampaignCheckEdit.StyleController = dataLayoutControl1;
            UseCampaignCheckEdit.TabIndex = 20;
            // 
            // 
            // UseLoyaltyCheckEdit
            // 
            UseLoyaltyCheckEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "UseLoyalty", true));
            UseLoyaltyCheckEdit.Location = new Point(413, 213);
            UseLoyaltyCheckEdit.Name = "UseLoyaltyCheckEdit";
            UseLoyaltyCheckEdit.Properties.Caption = Resources.Entity_AppSetting_UseLoyalty;
            UseLoyaltyCheckEdit.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Default;
            UseLoyaltyCheckEdit.Size = new Size(361, 20);
            UseLoyaltyCheckEdit.StyleController = dataLayoutControl1;
            UseLoyaltyCheckEdit.TabIndex = 36;
            // 
            // UseInvoiceExpensesCheckEdit
            // 
            UseInvoiceExpensesCheckEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "UseInvoiceExpenses", true));
            UseInvoiceExpensesCheckEdit.Location = new Point(24, 216);
            UseInvoiceExpensesCheckEdit.Name = "UseInvoiceExpensesCheckEdit";
            UseInvoiceExpensesCheckEdit.Properties.Caption = Resources.Entity_AppSetting_UseInvoiceExpenses;
            UseInvoiceExpensesCheckEdit.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Default;
            UseInvoiceExpensesCheckEdit.Size = new Size(361, 20);
            UseInvoiceExpensesCheckEdit.StyleController = dataLayoutControl1;
            UseInvoiceExpensesCheckEdit.TabIndex = 37;
            //
            // ShowInvoiceLineNumbersCheckEdit
            //
            ShowInvoiceLineNumbersCheckEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "ShowInvoiceLineNumbers", true, DataSourceUpdateMode.OnPropertyChanged));
            ShowInvoiceLineNumbersCheckEdit.Location = new Point(24, 285);
            ShowInvoiceLineNumbersCheckEdit.Name = "ShowInvoiceLineNumbersCheckEdit";
            ShowInvoiceLineNumbersCheckEdit.Properties.Caption = Resources.Entity_AppSetting_ShowInvoiceLineNumbers;
            ShowInvoiceLineNumbersCheckEdit.Size = new Size(361, 20);
            ShowInvoiceLineNumbersCheckEdit.StyleController = dataLayoutControl1;
            ShowInvoiceLineNumbersCheckEdit.TabIndex = 38;
            // 
            // AutoCreateGoogleContactCheckEdit
            // 
            AutoCreateGoogleContactCheckEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "AutoCreateGoogleContact", true));
            AutoCreateGoogleContactCheckEdit.Location = new Point(24, 309);
            AutoCreateGoogleContactCheckEdit.Name = "AutoCreateGoogleContactCheckEdit";
            AutoCreateGoogleContactCheckEdit.Properties.Caption = Resources.Entity_AppSetting_AutoCreateGoogleContact;
            AutoCreateGoogleContactCheckEdit.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Default;
            AutoCreateGoogleContactCheckEdit.Size = new Size(361, 20);
            AutoCreateGoogleContactCheckEdit.StyleController = dataLayoutControl1;
            AutoCreateGoogleContactCheckEdit.TabIndex = 39;
            // 
            // NotifyBalanceWarningLevelCheckEdit
            // 
            NotifyBalanceWarningLevelCheckEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "NotifyBalanceWarningLevel", true));
            NotifyBalanceWarningLevelCheckEdit.Location = new Point(413, 306);
            NotifyBalanceWarningLevelCheckEdit.Name = "NotifyBalanceWarningLevelCheckEdit";
            NotifyBalanceWarningLevelCheckEdit.Properties.Caption = Resources.Entity_AppSetting_NotifyBalanceWarningLevel;
            NotifyBalanceWarningLevelCheckEdit.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Default;
            NotifyBalanceWarningLevelCheckEdit.Size = new Size(361, 20);
            NotifyBalanceWarningLevelCheckEdit.StyleController = dataLayoutControl1;
            NotifyBalanceWarningLevelCheckEdit.TabIndex = 26;
            // 
            // LockReturnDocumentCheckEdit
            // 
            LockReturnDocumentCheckEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "LockReturnDocument", true));
            LockReturnDocumentCheckEdit.Location = new Point(413, 330);
            LockReturnDocumentCheckEdit.Name = "LockReturnDocumentCheckEdit";
            LockReturnDocumentCheckEdit.Properties.Caption = Resources.Entity_AppSetting_LockReturnDocument;
            LockReturnDocumentCheckEdit.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Default;
            LockReturnDocumentCheckEdit.Size = new Size(361, 20);
            LockReturnDocumentCheckEdit.StyleController = dataLayoutControl1;
            LockReturnDocumentCheckEdit.TabIndex = 27;
            // 
            // TransferAutoApproveCheckEdit
            // 
            TransferAutoApproveCheckEdit.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "TransferAutoApprove", true));
            TransferAutoApproveCheckEdit.Location = new Point(413, 354);
            TransferAutoApproveCheckEdit.Name = "TransferAutoApproveCheckEdit";
            TransferAutoApproveCheckEdit.Properties.Caption = Resources.Entity_AppSetting_TransferAutoApprove;
            TransferAutoApproveCheckEdit.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Default;
            TransferAutoApproveCheckEdit.Size = new Size(361, 20);
            TransferAutoApproveCheckEdit.StyleController = dataLayoutControl1;
            TransferAutoApproveCheckEdit.TabIndex = 28;
            // 
            // Root
            // 
            Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            Root.GroupBordersVisible = false;
            Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { layoutControlGroup1 });
            Root.Name = "Root";
            Root.Size = new Size(798, 695);
            Root.TextVisible = false;
            // 
            // layoutControlGroup1
            // 
            layoutControlGroup1.AllowDrawBackground = false;
            layoutControlGroup1.GroupBordersVisible = false;
            layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { layoutControlGroupGeneral, layoutControlGroupPos, layoutControlGroupSystem, layoutControlGroupOpenAi, layoutControlGroupNumberFormat, ItemForGeneralBackground, emptySpaceItem1, emptySpaceItemLeft, layoutControlItem1 });
            layoutControlGroup1.Location = new Point(0, 0);
            layoutControlGroup1.Name = "autoGeneratedGroup0";
            layoutControlGroup1.Size = new Size(778, 675);
            // 
            // layoutControlGroupGeneral
            // 
            layoutControlGroupGeneral.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { ItemForGetPrint, ItemForPrintCount, ItemForPrintDesignPath, ItemForLocalCurrencyCode, ItemForUsePriceList, ItemForAutoSave, ItemForInvoiceEditGraceDays, ItemForPaymentEditGraceDays, ItemForAppFontSize, ItemForUseInvoiceExpenses, ItemForShowInvoiceLineNumbers, ItemForAutoCreateGoogleContact });
            layoutControlGroupGeneral.Location = new Point(0, 0);
            layoutControlGroupGeneral.Name = "layoutControlGroupGeneral";
            layoutControlGroupGeneral.Size = new Size(389, 309);
            layoutControlGroupGeneral.Text = Resources.Form_AppSetting_Group_General;
            // 
            // ItemForGetPrint
            // 
            ItemForGetPrint.Control = AutoPrintCheckEdit;
            ItemForGetPrint.Location = new Point(0, 0);
            ItemForGetPrint.Name = "ItemForGetPrint";
            ItemForGetPrint.Size = new Size(365, 24);
            ItemForGetPrint.TextVisible = false;
            // 
            // ItemForPrintCount
            // 
            ItemForPrintCount.Control = PrintCountSpinEdit;
            ItemForPrintCount.Location = new Point(0, 24);
            ItemForPrintCount.Name = "ItemForPrintCount";
            ItemForPrintCount.Size = new Size(365, 24);
            ItemForPrintCount.Text = Resources.Entity_AppSetting_PrintCount;
            ItemForPrintCount.TextSize = new Size(152, 13);
            // 
            // ItemForPrintDesignPath
            // 
            ItemForPrintDesignPath.Control = PrintDesignPathButtonEdit;
            ItemForPrintDesignPath.Location = new Point(0, 48);
            ItemForPrintDesignPath.Name = "ItemForPrintDesignPath";
            ItemForPrintDesignPath.Size = new Size(365, 24);
            ItemForPrintDesignPath.Text = Resources.Entity_AppSetting_PrintDesignPath;
            ItemForPrintDesignPath.TextSize = new Size(152, 13);
            // 
            // ItemForLocalCurrencyCode
            // 
            ItemForLocalCurrencyCode.Control = LocalCurrencyCodeButtonEdit;
            ItemForLocalCurrencyCode.Location = new Point(0, 72);
            ItemForLocalCurrencyCode.Name = "ItemForLocalCurrencyCode";
            ItemForLocalCurrencyCode.Size = new Size(365, 24);
            ItemForLocalCurrencyCode.Text = Resources.Entity_AppSetting_LocalCurrencyCode;
            ItemForLocalCurrencyCode.TextSize = new Size(152, 13);
            // 
            // ItemForUsePriceList
            // 
            ItemForUsePriceList.Control = UsePriceListCheckEdit;
            ItemForUsePriceList.Location = new Point(0, 96);
            ItemForUsePriceList.Name = "ItemForUsePriceList";
            ItemForUsePriceList.Size = new Size(365, 24);
            ItemForUsePriceList.TextVisible = false;
            // 
            // ItemForAutoSave
            // 
            ItemForAutoSave.Control = AutoSaveCheckEdit;
            ItemForAutoSave.Location = new Point(0, 120);
            ItemForAutoSave.Name = "ItemForAutoSave";
            ItemForAutoSave.Size = new Size(365, 24);
            ItemForAutoSave.TextVisible = false;
            // 
            // ItemForInvoiceEditGraceDays
            // 
            ItemForInvoiceEditGraceDays.Control = InvoiceEditGraceDaysSpinEdit;
            ItemForInvoiceEditGraceDays.Location = new Point(0, 144);
            ItemForInvoiceEditGraceDays.Name = "ItemForInvoiceEditGraceDays";
            ItemForInvoiceEditGraceDays.Size = new Size(365, 24);
            ItemForInvoiceEditGraceDays.Text = Resources.Entity_AppSetting_InvoiceEditGraceDays;
            ItemForInvoiceEditGraceDays.TextSize = new Size(152, 13);
            // 
            // ItemForPaymentEditGraceDays
            // 
            ItemForPaymentEditGraceDays.Control = PaymentEditGraceDaysSpinEdit;
            ItemForPaymentEditGraceDays.Location = new Point(0, 168);
            ItemForPaymentEditGraceDays.Name = "ItemForPaymentEditGraceDays";
            ItemForPaymentEditGraceDays.Size = new Size(365, 24);
            ItemForPaymentEditGraceDays.Text = Resources.Entity_AppSetting_PaymentEditGraceDays;
            ItemForPaymentEditGraceDays.TextSize = new Size(152, 13);
            // 
            // ItemForAppFontSize
            // 
            ItemForAppFontSize.Control = AppFontSizeSpinEdit;
            ItemForAppFontSize.Location = new Point(0, 192);
            ItemForAppFontSize.Name = "ItemForAppFontSize";
            ItemForAppFontSize.Size = new Size(365, 24);
            ItemForAppFontSize.Text = Resources.Entity_AppSetting_AppFontSize;
            ItemForAppFontSize.TextSize = new Size(152, 13);
            // 
            // ItemForUseInvoiceExpenses
            // 
            ItemForUseInvoiceExpenses.Control = UseInvoiceExpensesCheckEdit;
            ItemForUseInvoiceExpenses.Location = new Point(0, 216);
            ItemForUseInvoiceExpenses.Name = "ItemForUseInvoiceExpenses";
            ItemForUseInvoiceExpenses.Size = new Size(365, 24);
            ItemForUseInvoiceExpenses.TextVisible = false;
            //
            // ItemForShowInvoiceLineNumbers
            //
            ItemForShowInvoiceLineNumbers.Control = ShowInvoiceLineNumbersCheckEdit;
            ItemForShowInvoiceLineNumbers.Location = new Point(0, 240);
            ItemForShowInvoiceLineNumbers.Name = "ItemForShowInvoiceLineNumbers";
            ItemForShowInvoiceLineNumbers.Size = new Size(365, 24);
            ItemForShowInvoiceLineNumbers.TextVisible = false;
            // 
            // ItemForAutoCreateGoogleContact
            // 
            ItemForAutoCreateGoogleContact.Control = AutoCreateGoogleContactCheckEdit;
            ItemForAutoCreateGoogleContact.Location = new Point(0, 264);
            ItemForAutoCreateGoogleContact.Name = "ItemForAutoCreateGoogleContact";
            ItemForAutoCreateGoogleContact.Size = new Size(365, 24);
            ItemForAutoCreateGoogleContact.TextVisible = false;
            // 
                        // 
            // txtOpenAIApiKey
            // 
            txtOpenAIApiKey.Location = new Point(164, 310);
            txtOpenAIApiKey.Name = "txtOpenAIApiKey";
            txtOpenAIApiKey.Properties.PasswordChar = '*';
            txtOpenAIApiKey.Size = new Size(209, 20);
            txtOpenAIApiKey.StyleController = dataLayoutControl1;
            txtOpenAIApiKey.TabIndex = 28;
            // 
            // cbeOpenAIModel
            // 
            cbeOpenAIModel.EditValue = "gpt-4o";
            cbeOpenAIModel.DataBindings.Add(new Binding("EditValue", appSettingBindingSource, "OpenAIModel", true));
            cbeOpenAIModel.Location = new Point(164, 334);
            cbeOpenAIModel.Name = "cbeOpenAIModel";
            cbeOpenAIModel.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            cbeOpenAIModel.Properties.Items.AddRange(new object[] {
            "gpt-4o",
            "gpt-4o-mini",
            "gpt-4o-2024-08-06"});
            cbeOpenAIModel.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cbeOpenAIModel.Size = new Size(209, 20);
            cbeOpenAIModel.StyleController = dataLayoutControl1;
            cbeOpenAIModel.TabIndex = 29;
            // 
            // btn_TestOpenAI
            // 
            btn_TestOpenAI.Location = new Point(12, 358);
            btn_TestOpenAI.Name = "btn_TestOpenAI";
            btn_TestOpenAI.Size = new Size(365, 22);
            btn_TestOpenAI.StyleController = dataLayoutControl1;
            btn_TestOpenAI.TabIndex = 30;
            btn_TestOpenAI.Text = Resources.Form_InvoiceWizard_TestConnection;
            btn_TestOpenAI.Click += btn_TestOpenAI_Click;
            // 
            // layoutControlGroupOpenAi
            // 
            layoutControlGroupOpenAi.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            ItemForOpenAIApiKey,
            ItemForOpenAIModel,
            ItemForTestOpenAI,
            ItemForProductMatchSettings});
            layoutControlGroupOpenAi.Location = new Point(0, 309);
            layoutControlGroupOpenAi.Name = "layoutControlGroupOpenAi";
            layoutControlGroupOpenAi.Size = new Size(389, 146);
            layoutControlGroupOpenAi.Text = Resources.Form_AppSetting_Group_OpenAI;
            // 
            // ItemForOpenAIApiKey
            // 
            ItemForOpenAIApiKey.Control = txtOpenAIApiKey;
            ItemForOpenAIApiKey.Location = new Point(0, 0);
            ItemForOpenAIApiKey.Name = "ItemForOpenAIApiKey";
            ItemForOpenAIApiKey.Size = new Size(365, 24);
            ItemForOpenAIApiKey.Text = Resources.Form_InvoiceWizard_ApiKey;
            ItemForOpenAIApiKey.TextSize = new Size(152, 13);
            // 
            // ItemForOpenAIModel
            // 
            ItemForOpenAIModel.Control = cbeOpenAIModel;
            ItemForOpenAIModel.Location = new Point(0, 24);
            ItemForOpenAIModel.Name = "ItemForOpenAIModel";
            ItemForOpenAIModel.Size = new Size(365, 24);
            ItemForOpenAIModel.Text = Resources.Form_InvoiceWizard_Model;
            ItemForOpenAIModel.TextSize = new Size(152, 13);
            // 
            // ItemForTestOpenAI
            // 
            ItemForTestOpenAI.Control = btn_TestOpenAI;
            ItemForTestOpenAI.Location = new Point(0, 48);
            ItemForTestOpenAI.Name = "ItemForTestOpenAI";
            ItemForTestOpenAI.Size = new Size(365, 26);
            ItemForTestOpenAI.TextVisible = false;
            // 
            // btn_ProductMatchSettings
            // 
            btn_ProductMatchSettings.Location = new Point(12, 384);
            btn_ProductMatchSettings.Name = "btn_ProductMatchSettings";
            btn_ProductMatchSettings.Size = new Size(365, 22);
            btn_ProductMatchSettings.StyleController = dataLayoutControl1;
            btn_ProductMatchSettings.TabIndex = 31;
            btn_ProductMatchSettings.Text = Resources.Form_InvoiceWizard_MatchSettings;
            btn_ProductMatchSettings.Click += btn_ProductMatchSettings_Click;
            // 
            // ItemForProductMatchSettings
            // 
            ItemForProductMatchSettings.Control = btn_ProductMatchSettings;
            ItemForProductMatchSettings.Location = new Point(0, 74);
            ItemForProductMatchSettings.Name = "ItemForProductMatchSettings";
            ItemForProductMatchSettings.Size = new Size(365, 26);
            ItemForProductMatchSettings.TextVisible = false;
            // 
            // cbeNumberDecimalSeparator
            // 
            cbeNumberDecimalSeparator.Location = new Point(164, 455);
            cbeNumberDecimalSeparator.Name = "cbeNumberDecimalSeparator";
            cbeNumberDecimalSeparator.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            cbeNumberDecimalSeparator.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cbeNumberDecimalSeparator.Size = new Size(209, 20);
            cbeNumberDecimalSeparator.StyleController = dataLayoutControl1;
            cbeNumberDecimalSeparator.TabIndex = 32;
            // 
            // cbeNumberGroupSeparator
            // 
            cbeNumberGroupSeparator.Location = new Point(164, 479);
            cbeNumberGroupSeparator.Name = "cbeNumberGroupSeparator";
            cbeNumberGroupSeparator.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            cbeNumberGroupSeparator.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cbeNumberGroupSeparator.Size = new Size(209, 20);
            cbeNumberGroupSeparator.StyleController = dataLayoutControl1;
            cbeNumberGroupSeparator.TabIndex = 33;
            // 
            // cbeNumberDecimalDigits
            // 
            cbeNumberDecimalDigits.Location = new Point(164, 503);
            cbeNumberDecimalDigits.Name = "cbeNumberDecimalDigits";
            cbeNumberDecimalDigits.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            cbeNumberDecimalDigits.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cbeNumberDecimalDigits.Size = new Size(209, 20);
            cbeNumberDecimalDigits.StyleController = dataLayoutControl1;
            cbeNumberDecimalDigits.TabIndex = 34;
            // 
            // cbeQuantityDecimalDigits
            // 
            cbeQuantityDecimalDigits.Location = new Point(164, 527);
            cbeQuantityDecimalDigits.Name = "cbeQuantityDecimalDigits";
            cbeQuantityDecimalDigits.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            cbeQuantityDecimalDigits.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cbeQuantityDecimalDigits.Size = new Size(209, 20);
            cbeQuantityDecimalDigits.StyleController = dataLayoutControl1;
            cbeQuantityDecimalDigits.TabIndex = 35;
            // 
            // lblNumberFormatPreview
            // 
            lblNumberFormatPreview.Location = new Point(164, 551);
            lblNumberFormatPreview.Name = "lblNumberFormatPreview";
            lblNumberFormatPreview.Size = new Size(209, 20);
            lblNumberFormatPreview.StyleController = dataLayoutControl1;
            lblNumberFormatPreview.TabIndex = 36;
            lblNumberFormatPreview.Text = "1 234.50 | 15 / 15.5";
            // 
            // layoutControlGroupNumberFormat
            // 
            layoutControlGroupNumberFormat.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            ItemForNumberDecimalSeparator,
            ItemForNumberGroupSeparator,
            ItemForNumberDecimalDigits,
            ItemForQuantityDecimalDigits,
            ItemForNumberFormatPreview});
            layoutControlGroupNumberFormat.Location = new Point(0, 455);
            layoutControlGroupNumberFormat.Name = "layoutControlGroupNumberFormat";
            layoutControlGroupNumberFormat.Size = new Size(389, 170);
            layoutControlGroupNumberFormat.Text = Resources.Form_AppSetting_Group_NumberFormat;
            // 
            // ItemForNumberDecimalSeparator
            // 
            ItemForNumberDecimalSeparator.Control = cbeNumberDecimalSeparator;
            ItemForNumberDecimalSeparator.Location = new Point(0, 0);
            ItemForNumberDecimalSeparator.Name = "ItemForNumberDecimalSeparator";
            ItemForNumberDecimalSeparator.Size = new Size(365, 24);
            ItemForNumberDecimalSeparator.Text = Resources.Entity_AppSetting_NumberDecimalSeparator;
            ItemForNumberDecimalSeparator.TextSize = new Size(152, 13);
            // 
            // ItemForNumberGroupSeparator
            // 
            ItemForNumberGroupSeparator.Control = cbeNumberGroupSeparator;
            ItemForNumberGroupSeparator.Location = new Point(0, 24);
            ItemForNumberGroupSeparator.Name = "ItemForNumberGroupSeparator";
            ItemForNumberGroupSeparator.Size = new Size(365, 24);
            ItemForNumberGroupSeparator.Text = Resources.Entity_AppSetting_NumberGroupSeparator;
            ItemForNumberGroupSeparator.TextSize = new Size(152, 13);
            // 
            // ItemForNumberDecimalDigits
            // 
            ItemForNumberDecimalDigits.Control = cbeNumberDecimalDigits;
            ItemForNumberDecimalDigits.Location = new Point(0, 48);
            ItemForNumberDecimalDigits.Name = "ItemForNumberDecimalDigits";
            ItemForNumberDecimalDigits.Size = new Size(365, 24);
            ItemForNumberDecimalDigits.Text = Resources.Entity_AppSetting_AmountDecimalDigits;
            ItemForNumberDecimalDigits.TextSize = new Size(152, 13);
            // 
            // ItemForQuantityDecimalDigits
            // 
            ItemForQuantityDecimalDigits.Control = cbeQuantityDecimalDigits;
            ItemForQuantityDecimalDigits.Location = new Point(0, 72);
            ItemForQuantityDecimalDigits.Name = "ItemForQuantityDecimalDigits";
            ItemForQuantityDecimalDigits.Size = new Size(365, 24);
            ItemForQuantityDecimalDigits.Text = Resources.Entity_AppSetting_QuantityDecimalDigits;
            ItemForQuantityDecimalDigits.TextSize = new Size(152, 13);
            // 
            // ItemForNumberFormatPreview
            // 
            ItemForNumberFormatPreview.Control = lblNumberFormatPreview;
            ItemForNumberFormatPreview.Location = new Point(0, 96);
            ItemForNumberFormatPreview.Name = "ItemForNumberFormatPreview";
            ItemForNumberFormatPreview.Size = new Size(365, 24);
            ItemForNumberFormatPreview.Text = Resources.Common_Preview;
            ItemForNumberFormatPreview.TextSize = new Size(152, 13);
            // 
            // emptySpaceItemLeft
            // 
            btn_GeneralBackground.Name = "btn_GeneralBackground";
            btn_GeneralBackground.StyleController = dataLayoutControl1;
            btn_GeneralBackground.Text = Resources.Form_Branding_GeneralBackground;
            btn_GeneralBackground.Click += btn_GeneralBackground_Click;
            ItemForGeneralBackground.Control = btn_GeneralBackground;
            ItemForGeneralBackground.Location = new Point(0, 625);
            ItemForGeneralBackground.Name = "ItemForGeneralBackground";
            ItemForGeneralBackground.Size = new Size(389, 34);
            ItemForGeneralBackground.TextVisible = false;
            emptySpaceItemLeft.Location = new Point(0, 659);
            emptySpaceItemLeft.Name = "emptySpaceItemLeft";
            emptySpaceItemLeft.Size = new Size(389, 16);
            // layoutControlGroupPos
            // 
            layoutControlGroupPos.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { ItemForPOSShowQuantityDialog, ItemForPOSShowSalesmanCodeDialog, ItemForPOSMergeSameProducts, ItemForProductsFormKeepActive, ItemForUseBarcode, ItemForUseScales, ItemForUseCampaign, ItemForUseLoyalty, ItemForPOSFindProductBy, ItemForOverpaymentMode });
            layoutControlGroupPos.Location = new Point(389, 0);
            layoutControlGroupPos.Name = "layoutControlGroupPos";
            layoutControlGroupPos.Size = new Size(389, 261);
            layoutControlGroupPos.Text = Resources.Form_AppSetting_Group_POS;
            // 
            // ItemForPOSShowQuantityDialog
            // 
            ItemForPOSShowQuantityDialog.Control = POSShowQuantityDialogCheckEdit;
            ItemForPOSShowQuantityDialog.Location = new Point(0, 0);
            ItemForPOSShowQuantityDialog.Name = "ItemForPOSShowQuantityDialog";
            ItemForPOSShowQuantityDialog.Size = new Size(365, 24);
            ItemForPOSShowQuantityDialog.TextVisible = false;
            // 
            // ItemForPOSShowSalesmanCodeDialog
            // 
            ItemForPOSShowSalesmanCodeDialog.Control = POSShowSalesmanCodeDialogCheckEdit;
            ItemForPOSShowSalesmanCodeDialog.Location = new Point(0, 24);
            ItemForPOSShowSalesmanCodeDialog.Name = "ItemForPOSShowSalesmanCodeDialog";
            ItemForPOSShowSalesmanCodeDialog.Size = new Size(365, 24);
            ItemForPOSShowSalesmanCodeDialog.TextVisible = false;
            // 
            // ItemForPOSMergeSameProducts
            // 
            ItemForPOSMergeSameProducts.Control = POSMergeSameProductsCheckEdit;
            ItemForPOSMergeSameProducts.Location = new Point(0, 48);
            ItemForPOSMergeSameProducts.Name = "ItemForPOSMergeSameProducts";
            ItemForPOSMergeSameProducts.Size = new Size(365, 24);
            ItemForPOSMergeSameProducts.TextVisible = false;
            // 
            // ItemForProductsFormKeepActive
            // 
            ItemForProductsFormKeepActive.Control = ProductsFormKeepActiveCheckEdit;
            ItemForProductsFormKeepActive.Location = new Point(0, 72);
            ItemForProductsFormKeepActive.Name = "ItemForProductsFormKeepActive";
            ItemForProductsFormKeepActive.Size = new Size(365, 24);
            ItemForProductsFormKeepActive.TextVisible = false;
            // 
            // ItemForUseBarcode
            // 
            ItemForUseBarcode.Control = UseBarcodeCheckEdit;
            ItemForUseBarcode.Location = new Point(0, 96);
            ItemForUseBarcode.Name = "ItemForUseBarcode";
            ItemForUseBarcode.Size = new Size(365, 24);
            ItemForUseBarcode.TextVisible = false;
            // 
            // ItemForUseScales
            // 
            ItemForUseScales.Control = UseScalesCheckEdit;
            ItemForUseScales.Location = new Point(0, 120);
            ItemForUseScales.Name = "ItemForUseScales";
            ItemForUseScales.Size = new Size(365, 24);
            ItemForUseScales.TextVisible = false;
            // 
            // ItemForUseCampaign
            // 
            ItemForUseCampaign.Control = UseCampaignCheckEdit;
            ItemForUseCampaign.Location = new Point(0, 144);
            ItemForUseCampaign.Name = "ItemForUseCampaign";
            ItemForUseCampaign.Size = new Size(365, 24);
            ItemForUseCampaign.TextVisible = false;
            // 
            // ItemForPOSFindProductBy
            // 
            ItemForPOSFindProductBy.Control = POSFindProductByCheckedComboBoxEdit;
            ItemForPOSFindProductBy.Location = new Point(0, 168);
            ItemForPOSFindProductBy.Name = "ItemForPOSFindProductBy";
            ItemForPOSFindProductBy.Size = new Size(365, 24);
            ItemForPOSFindProductBy.Text = Resources.Entity_AppSetting_POSFindProductBy;
            ItemForPOSFindProductBy.TextSize = new Size(152, 13);
            // 
            // ItemForOverpaymentMode
            // 
            ItemForOverpaymentMode.Control = OverpaymentModeImageComboBoxEdit;
            ItemForOverpaymentMode.Location = new Point(0, 192);
            ItemForOverpaymentMode.Name = "ItemForOverpaymentMode";
            ItemForOverpaymentMode.Size = new Size(365, 24);
            ItemForOverpaymentMode.Text = Resources.Entity_AppSetting_OverpaymentMode;
            ItemForOverpaymentMode.TextSize = new Size(152, 13);
            // 
            // ItemForUseLoyalty
            // 
            ItemForUseLoyalty.Control = UseLoyaltyCheckEdit;
            ItemForUseLoyalty.Location = new Point(0, 216);
            ItemForUseLoyalty.Name = "ItemForUseLoyalty";
            ItemForUseLoyalty.Size = new Size(365, 24);
            ItemForUseLoyalty.TextVisible = false;
            // 
            // layoutControlGroupSystem
            // 
            layoutControlGroupSystem.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { ItemForNotifyBalanceWarningLevel, ItemForLockReturnDocument, ItemForTransferAutoApprove, ItemForGridViewLayout, layoutControlItem2, LCI_ClearMemory });
            layoutControlGroupSystem.Location = new Point(389, 261);
            layoutControlGroupSystem.Name = "layoutControlGroupSystem";
            layoutControlGroupSystem.Size = new Size(389, 193);
            layoutControlGroupSystem.Text = Resources.Form_AppSetting_Group_System;
            // 
            // ItemForNotifyBalanceWarningLevel
            // 
            ItemForNotifyBalanceWarningLevel.Control = NotifyBalanceWarningLevelCheckEdit;
            ItemForNotifyBalanceWarningLevel.Location = new Point(0, 0);
            ItemForNotifyBalanceWarningLevel.Name = "ItemForNotifyBalanceWarningLevel";
            ItemForNotifyBalanceWarningLevel.Size = new Size(365, 24);
            ItemForNotifyBalanceWarningLevel.TextVisible = false;
            // 
            // ItemForLockReturnDocument
            // 
            ItemForLockReturnDocument.Control = LockReturnDocumentCheckEdit;
            ItemForLockReturnDocument.Location = new Point(0, 24);
            ItemForLockReturnDocument.Name = "ItemForLockReturnDocument";
            ItemForLockReturnDocument.Size = new Size(365, 24);
            ItemForLockReturnDocument.TextVisible = false;
            // 
            // ItemForTransferAutoApprove
            // 
            ItemForTransferAutoApprove.Control = TransferAutoApproveCheckEdit;
            ItemForTransferAutoApprove.Location = new Point(0, 48);
            ItemForTransferAutoApprove.Name = "ItemForTransferAutoApprove";
            ItemForTransferAutoApprove.Size = new Size(365, 24);
            ItemForTransferAutoApprove.TextVisible = false;
            // 
            // ItemForGridViewLayout
            // 
            ItemForGridViewLayout.Control = GridViewLayoutTextEdit;
            ItemForGridViewLayout.Location = new Point(0, 72);
            ItemForGridViewLayout.Name = "ItemForGridViewLayout";
            ItemForGridViewLayout.Size = new Size(365, 24);
            ItemForGridViewLayout.Text = Resources.Entity_AppSetting_GridViewLayout;
            ItemForGridViewLayout.TextSize = new Size(152, 13);
            // 
            // layoutControlItem2
            // 
            layoutControlItem2.Control = btn_OptimizeDatabaseIndexes;
            layoutControlItem2.Location = new Point(0, 96);
            layoutControlItem2.Name = "layoutControlItem2";
            layoutControlItem2.Size = new Size(365, 26);
            layoutControlItem2.TextVisible = false;
            // 
            // LCI_ClearMemory
            // 
            LCI_ClearMemory.Control = btn_ClearMemory;
            LCI_ClearMemory.Location = new Point(0, 122);
            LCI_ClearMemory.Name = "LCI_ClearMemory";
            LCI_ClearMemory.Size = new Size(365, 26);
            LCI_ClearMemory.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            layoutControlItem1.Control = btn_Save;
            layoutControlItem1.Location = new Point(389, 603);
            layoutControlItem1.MinSize = new Size(70, 26);
            layoutControlItem1.Name = "layoutControlItem1";
            layoutControlItem1.Size = new Size(389, 72);
            layoutControlItem1.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            layoutControlItem1.TextVisible = false;
            // 
            // emptySpaceItem1
            // 
            emptySpaceItem1.Location = new Point(389, 454);
            emptySpaceItem1.Name = "emptySpaceItem1";
            emptySpaceItem1.Size = new Size(389, 149);
            // 
            // tabPageShortcuts
            // 
            tabPageShortcuts.Controls.Add(ucShortcutSetting1);
            tabPageShortcuts.Name = "tabPageShortcuts";
            tabPageShortcuts.Size = new Size(798, 695);
            tabPageShortcuts.Text = "Shortcut Settings";
            // 
            // ucShortcutSetting1
            // 
            ucShortcutSetting1.Dock = DockStyle.Fill;
            ucShortcutSetting1.Location = new Point(0, 0);
            ucShortcutSetting1.Name = "ucShortcutSetting1";
            ucShortcutSetting1.Size = new Size(798, 695);
            ucShortcutSetting1.TabIndex = 0;
            // 
            // tabPageMessaging
            // 
            tabPageMessaging.Controls.Add(ucMessagingSetting1);
            tabPageMessaging.Name = "tabPageMessaging";
            tabPageMessaging.Size = new Size(798, 695);
            tabPageMessaging.Text = Resources.Form_MessagingSettings;
            // 
            // ucMessagingSetting1
            // 
            ucMessagingSetting1.Dock = DockStyle.Fill;
            ucMessagingSetting1.Location = new Point(0, 0);
            ucMessagingSetting1.Name = "ucMessagingSetting1";
            ucMessagingSetting1.Size = new Size(798, 695);
            ucMessagingSetting1.TabIndex = 0;
            // 
            // tabPagePosButtons
            // 
            tabPagePosButtons.Controls.Add(ucPosButtonSetting1);
            tabPagePosButtons.Name = "tabPagePosButtons";
            tabPagePosButtons.Size = new Size(798, 695);
            tabPagePosButtons.Text = Resources.Form_PosButtonSetting_Caption;
            // 
            // ucPosButtonSetting1
            // 
            ucPosButtonSetting1.Dock = DockStyle.Fill;
            ucPosButtonSetting1.Location = new Point(0, 0);
            ucPosButtonSetting1.Name = "ucPosButtonSetting1";
            ucPosButtonSetting1.Size = new Size(798, 695);
            ucPosButtonSetting1.TabIndex = 0;
            // 
            // tabPageBackup
            // 
            tabPageBackup.Controls.Add(ucBackupSetting1);
            tabPageBackup.Name = "tabPageBackup";
            tabPageBackup.Size = new Size(798, 695);
            tabPageBackup.Text = Resources.Form_ERP_BackupSettings;
            // 
            // ucBackupSetting1
            // 
            ucBackupSetting1.Dock = DockStyle.Fill;
            ucBackupSetting1.Location = new Point(0, 0);
            ucBackupSetting1.Name = "ucBackupSetting1";
            ucBackupSetting1.Size = new Size(798, 695);
            ucBackupSetting1.TabIndex = 0;
            // 
            // FormAppSetting
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 720);
            Controls.Add(tabControl1);
            Name = "FormAppSetting";
            Text = "Application Settings";
            Load += FormAppSetting_Load;
            ((System.ComponentModel.ISupportInitialize)tabControl1).EndInit();
            tabControl1.ResumeLayout(false);
            tabPageSettings.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataLayoutControl1).EndInit();
            dataLayoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)GridViewLayoutTextEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)appSettingBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)AutoPrintCheckEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)PrintCountSpinEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)PrintDesignPathButtonEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)LocalCurrencyCodeButtonEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)UsePriceListCheckEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)AutoSaveCheckEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)InvoiceEditGraceDaysSpinEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)PaymentEditGraceDaysSpinEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)AppFontSizeSpinEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)POSShowQuantityDialogCheckEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)POSShowSalesmanCodeDialogCheckEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)POSFindProductByCheckedComboBoxEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)POSMergeSameProductsCheckEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)ProductsFormKeepActiveCheckEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)OverpaymentModeImageComboBoxEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)UseBarcodeCheckEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)UseScalesCheckEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)UseCampaignCheckEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)UseLoyaltyCheckEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)UseInvoiceExpensesCheckEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)ShowInvoiceLineNumbersCheckEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)AutoCreateGoogleContactCheckEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForAutoCreateGoogleContact).EndInit();
            ((System.ComponentModel.ISupportInitialize)NotifyBalanceWarningLevelCheckEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)LockReturnDocumentCheckEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)TransferAutoApproveCheckEdit.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)Root).EndInit();
                        ((System.ComponentModel.ISupportInitialize)layoutControlGroupOpenAi).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForOpenAIApiKey).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtOpenAIApiKey.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForOpenAIModel).EndInit();
            ((System.ComponentModel.ISupportInitialize)cbeOpenAIModel.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForTestOpenAI).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForProductMatchSettings).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlGroupNumberFormat).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForNumberDecimalSeparator).EndInit();
            ((System.ComponentModel.ISupportInitialize)cbeNumberDecimalSeparator.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForNumberGroupSeparator).EndInit();
            ((System.ComponentModel.ISupportInitialize)cbeNumberGroupSeparator.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForNumberDecimalDigits).EndInit();
            ((System.ComponentModel.ISupportInitialize)cbeNumberDecimalDigits.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForQuantityDecimalDigits).EndInit();
            ((System.ComponentModel.ISupportInitialize)cbeQuantityDecimalDigits.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForNumberFormatPreview).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItemLeft).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlGroup1).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlGroupGeneral).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForGetPrint).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForPrintCount).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForPrintDesignPath).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForLocalCurrencyCode).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForUsePriceList).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForAutoSave).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForInvoiceEditGraceDays).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForPaymentEditGraceDays).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForAppFontSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForUseInvoiceExpenses).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForShowInvoiceLineNumbers).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlGroupPos).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForPOSShowQuantityDialog).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForPOSShowSalesmanCodeDialog).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForPOSMergeSameProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForProductsFormKeepActive).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForUseBarcode).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForUseScales).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForUseCampaign).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForUseLoyalty).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForPOSFindProductBy).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForOverpaymentMode).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlGroupSystem).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForNotifyBalanceWarningLevel).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForLockReturnDocument).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForTransferAutoApprove).EndInit();
            ((System.ComponentModel.ISupportInitialize)ItemForGridViewLayout).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem2).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_ClearMemory).EndInit();
            ((System.ComponentModel.ISupportInitialize)layoutControlItem1).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem1).EndInit();
            tabPageShortcuts.ResumeLayout(false);
            tabPageMessaging.ResumeLayout(false);
            tabPagePosButtons.ResumeLayout(false);
            tabPageBackup.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraDataLayout.DataLayoutControl dataLayoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroupGeneral;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroupPos;
                private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroupSystem;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroupOpenAi;
        private DevExpress.XtraLayout.LayoutControlItem ItemForOpenAIApiKey;
        private DevExpress.XtraEditors.TextEdit txtOpenAIApiKey;
        private DevExpress.XtraLayout.LayoutControlItem ItemForOpenAIModel;
        private DevExpress.XtraEditors.ComboBoxEdit cbeOpenAIModel;
        private DevExpress.XtraLayout.LayoutControlItem ItemForTestOpenAI;
        private DevExpress.XtraEditors.SimpleButton btn_TestOpenAI;
        private DevExpress.XtraLayout.LayoutControlItem ItemForProductMatchSettings;
        private DevExpress.XtraEditors.SimpleButton btn_ProductMatchSettings;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroupNumberFormat;
        private DevExpress.XtraLayout.LayoutControlItem ItemForNumberDecimalSeparator;
        private DevExpress.XtraEditors.ComboBoxEdit cbeNumberDecimalSeparator;
        private DevExpress.XtraLayout.LayoutControlItem ItemForNumberGroupSeparator;
        private DevExpress.XtraEditors.ComboBoxEdit cbeNumberGroupSeparator;
        private DevExpress.XtraLayout.LayoutControlItem ItemForNumberDecimalDigits;
        private DevExpress.XtraEditors.ComboBoxEdit cbeNumberDecimalDigits;
        private DevExpress.XtraLayout.LayoutControlItem ItemForQuantityDecimalDigits;
        private DevExpress.XtraEditors.ComboBoxEdit cbeQuantityDecimalDigits;
        private DevExpress.XtraLayout.LayoutControlItem ItemForNumberFormatPreview;
        private DevExpress.XtraEditors.LabelControl lblNumberFormatPreview;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItemLeft;
        private DevExpress.XtraEditors.SimpleButton btn_GeneralBackground;
        private DevExpress.XtraLayout.LayoutControlItem ItemForGeneralBackground;
        private DevExpress.XtraEditors.SimpleButton btn_Save;
        private DevExpress.XtraEditors.SimpleButton btn_OptimizeDatabaseIndexes;
        private DevExpress.XtraEditors.TextEdit GridViewLayoutTextEdit;
        private BindingSource appSettingBindingSource;
        private DevExpress.XtraEditors.CheckEdit AutoPrintCheckEdit;
        private DevExpress.XtraEditors.SpinEdit PrintCountSpinEdit;
        private DevExpress.XtraEditors.ButtonEdit PrintDesignPathButtonEdit;
        private DevExpress.XtraEditors.ButtonEdit LocalCurrencyCodeButtonEdit;
        private DevExpress.XtraEditors.CheckEdit UsePriceListCheckEdit;
        private DevExpress.XtraEditors.CheckEdit AutoSaveCheckEdit;
        private DevExpress.XtraEditors.SpinEdit InvoiceEditGraceDaysSpinEdit;
        private DevExpress.XtraEditors.SpinEdit PaymentEditGraceDaysSpinEdit;
        private DevExpress.XtraEditors.SpinEdit AppFontSizeSpinEdit;
        private DevExpress.XtraLayout.LayoutControlItem ItemForGetPrint;
        private DevExpress.XtraLayout.LayoutControlItem ItemForPrintCount;
        private DevExpress.XtraLayout.LayoutControlItem ItemForPrintDesignPath;
        private DevExpress.XtraLayout.LayoutControlItem ItemForLocalCurrencyCode;
        private DevExpress.XtraLayout.LayoutControlItem ItemForUsePriceList;
        private DevExpress.XtraLayout.LayoutControlItem ItemForAutoSave;
        private DevExpress.XtraLayout.LayoutControlItem ItemForInvoiceEditGraceDays;
        private DevExpress.XtraLayout.LayoutControlItem ItemForPaymentEditGraceDays;
        private DevExpress.XtraLayout.LayoutControlItem ItemForAppFontSize;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlItem ItemForGridViewLayout;
        private DevExpress.XtraEditors.SimpleButton btn_ClearMemory;
        private DevExpress.XtraLayout.LayoutControlItem LCI_ClearMemory;
        private DevExpress.XtraEditors.CheckEdit UseScalesCheckEdit;
        private DevExpress.XtraEditors.CheckEdit POSShowQuantityDialogCheckEdit;
        private DevExpress.XtraEditors.CheckEdit POSShowSalesmanCodeDialogCheckEdit;
        private DevExpress.XtraLayout.LayoutControlItem ItemForPOSShowQuantityDialog;
        private DevExpress.XtraLayout.LayoutControlItem ItemForPOSShowSalesmanCodeDialog;
        private DevExpress.XtraLayout.LayoutControlItem ItemForPOSFindProductBy;
        private DevExpress.XtraEditors.CheckedComboBoxEdit POSFindProductByCheckedComboBoxEdit;
        private DevExpress.XtraEditors.CheckEdit POSMergeSameProductsCheckEdit;
        private DevExpress.XtraLayout.LayoutControlItem ItemForPOSMergeSameProducts;
        private DevExpress.XtraEditors.CheckEdit ProductsFormKeepActiveCheckEdit;
        private DevExpress.XtraLayout.LayoutControlItem ItemForProductsFormKeepActive;
        private DevExpress.XtraLayout.LayoutControlItem ItemForOverpaymentMode;
        private DevExpress.XtraEditors.ImageComboBoxEdit OverpaymentModeImageComboBoxEdit;
        private DevExpress.XtraEditors.CheckEdit UseBarcodeCheckEdit;
        private DevExpress.XtraLayout.LayoutControlItem ItemForUseBarcode;
        private DevExpress.XtraLayout.LayoutControlItem ItemForUseScales;
        private DevExpress.XtraEditors.CheckEdit UseCampaignCheckEdit;
        private DevExpress.XtraLayout.LayoutControlItem ItemForUseCampaign;
        private DevExpress.XtraEditors.CheckEdit UseLoyaltyCheckEdit;
        private DevExpress.XtraEditors.CheckEdit UseInvoiceExpensesCheckEdit;
        private DevExpress.XtraEditors.CheckEdit ShowInvoiceLineNumbersCheckEdit;
        private DevExpress.XtraEditors.CheckEdit AutoCreateGoogleContactCheckEdit;
        private DevExpress.XtraLayout.LayoutControlItem ItemForAutoCreateGoogleContact;
        private DevExpress.XtraLayout.LayoutControlItem ItemForUseLoyalty;
        private DevExpress.XtraLayout.LayoutControlItem ItemForUseInvoiceExpenses;
        private DevExpress.XtraLayout.LayoutControlItem ItemForShowInvoiceLineNumbers;
        private DevExpress.XtraEditors.CheckEdit NotifyBalanceWarningLevelCheckEdit;
        private DevExpress.XtraLayout.LayoutControlItem ItemForNotifyBalanceWarningLevel;
        private DevExpress.XtraEditors.CheckEdit LockReturnDocumentCheckEdit;
        private DevExpress.XtraLayout.LayoutControlItem ItemForLockReturnDocument;
        private DevExpress.XtraEditors.CheckEdit TransferAutoApproveCheckEdit;
        private DevExpress.XtraLayout.LayoutControlItem ItemForTransferAutoApprove;
        private DevExpress.XtraTab.XtraTabControl tabControl1;
        private DevExpress.XtraTab.XtraTabPage tabPageSettings;
        private DevExpress.XtraTab.XtraTabPage tabPageShortcuts;
        private Foxoft.UcShortcutSetting ucShortcutSetting1;
        // Messaging tab
        private DevExpress.XtraTab.XtraTabPage tabPageMessaging;
        private Foxoft.UcMessagingSetting ucMessagingSetting1;
        // POS Button Settings tab
        private DevExpress.XtraTab.XtraTabPage tabPagePosButtons;
        private Foxoft.UcPosButtonSetting ucPosButtonSetting1;
        // Backup Settings tab
        private DevExpress.XtraTab.XtraTabPage tabPageBackup;
        private Foxoft.UcBackupSetting ucBackupSetting1;
    }
}
