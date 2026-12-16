using Foxoft.Models;
using Foxoft.Properties;

namespace Foxoft
{
    partial class FormPayment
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

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPayment));
            DevExpress.Utils.Animation.Transition paymentTransition = new DevExpress.Utils.Animation.Transition();
            DevExpress.Utils.Animation.FadeTransition paymentFade = new DevExpress.Utils.Animation.FadeTransition();
            lC_Root = new DevExpress.XtraLayout.LayoutControl();
            ucNumberPad = new UCNumberPad();
            txt_CashlessCommission = new DevExpress.XtraEditors.TextEdit();
            LUE_PaymentPlan = new DevExpress.XtraEditors.LookUpEdit();
            lUE_CashlessCurrency = new DevExpress.XtraEditors.LookUpEdit();
            btnEdit_BankAccout = new DevExpress.XtraEditors.ButtonEdit();
            btnEdit_CashRegister = new DevExpress.XtraEditors.ButtonEdit();
            dateEdit_Date = new DevExpress.XtraEditors.DateEdit();
            txtEdit_Cash = new DevExpress.XtraEditors.TextEdit();
            txtEdit_Cashless = new DevExpress.XtraEditors.TextEdit();
            txtEdit_Bonus = new DevExpress.XtraEditors.TextEdit();
            txtEdit_LoyaltyBalance = new DevExpress.XtraEditors.TextEdit();
            lbl_Overpayment = new DevExpress.XtraEditors.LabelControl();
            btn_Cancel = new DevExpress.XtraEditors.SimpleButton();
            btn_Ok = new DevExpress.XtraEditors.SimpleButton();
            lUE_cashCurrency = new DevExpress.XtraEditors.LookUpEdit();
            lUE_PaymentMethod = new DevExpress.XtraEditors.LookUpEdit();
            TxtEdit_Description = new DevExpress.XtraEditors.TextEdit();
            lCG_Root = new DevExpress.XtraLayout.LayoutControlGroup();
            lCG_Cash = new DevExpress.XtraLayout.LayoutControlGroup();
            lCI_Cash = new DevExpress.XtraLayout.LayoutControlItem();
            lCI_CashRegister = new DevExpress.XtraLayout.LayoutControlItem();
            lCI_CashCurrency = new DevExpress.XtraLayout.LayoutControlItem();
            lCG_Cashless = new DevExpress.XtraLayout.LayoutControlGroup();
            lCI_Cashless = new DevExpress.XtraLayout.LayoutControlItem();
            lCI_BankCurrAcc = new DevExpress.XtraLayout.LayoutControlItem();
            lCI_CashlessCurrency = new DevExpress.XtraLayout.LayoutControlItem();
            lCI_PaymentMethod = new DevExpress.XtraLayout.LayoutControlItem();
            LCI_PaymentPlan = new DevExpress.XtraLayout.LayoutControlItem();
            LCI_CashlessCommission = new DevExpress.XtraLayout.LayoutControlItem();
            lCG_CustomerBonus = new DevExpress.XtraLayout.LayoutControlGroup();
            lCI_CustomerBonus = new DevExpress.XtraLayout.LayoutControlItem();
            lCI_LoyaltyBalance = new DevExpress.XtraLayout.LayoutControlItem();
            lCI_Cancel = new DevExpress.XtraLayout.LayoutControlItem();
            lCI_Ok = new DevExpress.XtraLayout.LayoutControlItem();
            lCI_Overpayment = new DevExpress.XtraLayout.LayoutControlItem();
            LCG_InputPad = new DevExpress.XtraLayout.LayoutControlGroup();
            LCI_InpudPad = new DevExpress.XtraLayout.LayoutControlItem();
            lCI_Date = new DevExpress.XtraLayout.LayoutControlItem();
            LCI_LineDescription = new DevExpress.XtraLayout.LayoutControlItem();
            emptySpaceItem2 = new DevExpress.XtraLayout.EmptySpaceItem();
            dxErrorProvider1 = new DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(components);
            paymentTransitionManager = new DevExpress.Utils.Animation.TransitionManager(components);
            ((System.ComponentModel.ISupportInitialize)lC_Root).BeginInit();
            lC_Root.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txt_CashlessCommission.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LUE_PaymentPlan.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lUE_CashlessCurrency.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnEdit_BankAccout.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnEdit_CashRegister.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dateEdit_Date.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dateEdit_Date.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtEdit_Cash.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtEdit_Cashless.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtEdit_Bonus.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtEdit_LoyaltyBalance.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lUE_cashCurrency.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lUE_PaymentMethod.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TxtEdit_Description.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lCG_Root).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lCG_Cash).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lCI_Cash).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lCI_CashRegister).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lCI_CashCurrency).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lCG_Cashless).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lCI_Cashless).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lCI_BankCurrAcc).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lCI_CashlessCurrency).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lCI_PaymentMethod).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_PaymentPlan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_CashlessCommission).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lCG_CustomerBonus).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lCI_CustomerBonus).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lCI_LoyaltyBalance).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lCI_Cancel).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lCI_Ok).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lCI_Overpayment).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCG_InputPad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InpudPad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lCI_Date).BeginInit();
            ((System.ComponentModel.ISupportInitialize)LCI_LineDescription).BeginInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dxErrorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lC_Root
            // 
            lC_Root.Controls.Add(ucNumberPad);
            lC_Root.Controls.Add(txt_CashlessCommission);
            lC_Root.Controls.Add(LUE_PaymentPlan);
            lC_Root.Controls.Add(lUE_CashlessCurrency);
            lC_Root.Controls.Add(btnEdit_BankAccout);
            lC_Root.Controls.Add(btnEdit_CashRegister);
            lC_Root.Controls.Add(dateEdit_Date);
            lC_Root.Controls.Add(txtEdit_Cash);
            lC_Root.Controls.Add(txtEdit_Cashless);
            lC_Root.Controls.Add(txtEdit_Bonus);
            lC_Root.Controls.Add(txtEdit_LoyaltyBalance);
            lC_Root.Controls.Add(lbl_Overpayment);
            lC_Root.Controls.Add(btn_Cancel);
            lC_Root.Controls.Add(btn_Ok);
            lC_Root.Controls.Add(lUE_cashCurrency);
            lC_Root.Controls.Add(lUE_PaymentMethod);
            lC_Root.Controls.Add(TxtEdit_Description);
            lC_Root.Dock = DockStyle.Fill;
            lC_Root.Location = new Point(0, 0);
            lC_Root.Name = "lC_Root";
            lC_Root.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new Rectangle(716, 203, 645, 400);
            lC_Root.Root = lCG_Root;
            lC_Root.Size = new Size(761, 512);
            lC_Root.TabIndex = 0;
            lC_Root.Text = "layoutControl1";
            // 
            // ucNumberPad
            // 
            ucNumberPad.Location = new Point(374, 93);
            ucNumberPad.Name = "ucNumberPad";
            ucNumberPad.Size = new Size(363, 314);
            ucNumberPad.TabIndex = 1;
            // 
            // txt_CashlessCommission
            // 
            txt_CashlessCommission.Location = new Point(145, 260);
            txt_CashlessCommission.Name = "txt_CashlessCommission";
            txt_CashlessCommission.Size = new Size(201, 20);
            txt_CashlessCommission.StyleController = lC_Root;
            txt_CashlessCommission.TabIndex = 11;
            txt_CashlessCommission.EditValueChanged += txt_CashlessCommission_EditValueChanged;
            // 
            // LUE_PaymentPlan
            // 
            LUE_PaymentPlan.Location = new Point(145, 236);
            LUE_PaymentPlan.Name = "LUE_PaymentPlan";
            LUE_PaymentPlan.Properties.AllowMouseWheel = false;
            LUE_PaymentPlan.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            LUE_PaymentPlan.Properties.NullText = "";
            LUE_PaymentPlan.Size = new Size(201, 20);
            LUE_PaymentPlan.StyleController = lC_Root;
            LUE_PaymentPlan.TabIndex = 10;
            LUE_PaymentPlan.EditValueChanged += LUE_PaymentPlan_EditValueChanged;
            // 
            // lUE_CashlessCurrency
            // 
            lUE_CashlessCurrency.Location = new Point(226, 150);
            lUE_CashlessCurrency.Name = "lUE_CashlessCurrency";
            lUE_CashlessCurrency.Properties.AllowMouseWheel = false;
            lUE_CashlessCurrency.Properties.Appearance.Font = new Font("Tahoma", 16F);
            lUE_CashlessCurrency.Properties.Appearance.Options.UseFont = true;
            lUE_CashlessCurrency.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lUE_CashlessCurrency.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("CurrencyCode", "CurrencyCode"), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("CurrencyDesc", "CurrencyDesc") });
            lUE_CashlessCurrency.Properties.DisplayMember = "CurrencyDesc";
            lUE_CashlessCurrency.Properties.NullText = "";
            lUE_CashlessCurrency.Properties.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.Contains;
            lUE_CashlessCurrency.Properties.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoComplete;
            lUE_CashlessCurrency.Properties.ValueMember = "CurrencyCode";
            lUE_CashlessCurrency.Size = new Size(120, 32);
            lUE_CashlessCurrency.StyleController = lC_Root;
            lUE_CashlessCurrency.TabIndex = 7;
            lUE_CashlessCurrency.EditValueChanged += lUE_CashlessCurrency_EditValueChanged;
            // 
            // btnEdit_BankAccout
            // 
            btnEdit_BankAccout.Location = new Point(145, 212);
            btnEdit_BankAccout.Name = "btnEdit_BankAccout";
            btnEdit_BankAccout.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
            btnEdit_BankAccout.Size = new Size(201, 20);
            btnEdit_BankAccout.StyleController = lC_Root;
            btnEdit_BankAccout.TabIndex = 9;
            btnEdit_BankAccout.ButtonClick += btnEdit_BankAccout_ButtonClick;
            btnEdit_BankAccout.InvalidValue += btnEdit_CashRegister_InvalidValue;
            btnEdit_BankAccout.EditValueChanged += btnEdit_BankAccout_EditValueChanged;
            btnEdit_BankAccout.Validating += btnEdit_CashRegister_Validating;
            // 
            // btnEdit_CashRegister
            // 
            btnEdit_CashRegister.Location = new Point(145, 81);
            btnEdit_CashRegister.Name = "btnEdit_CashRegister";
            btnEdit_CashRegister.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton() });
            btnEdit_CashRegister.Size = new Size(201, 20);
            btnEdit_CashRegister.StyleController = lC_Root;
            btnEdit_CashRegister.TabIndex = 5;
            btnEdit_CashRegister.ButtonClick += btnEdit_CashRegister_ButtonClick;
            btnEdit_CashRegister.InvalidValue += btnEdit_CashRegister_InvalidValue;
            btnEdit_CashRegister.EditValueChanged += btnEdit_CashRegister_EditValueChanged;
            btnEdit_CashRegister.Validating += btnEdit_CashRegister_Validating;
            // 
            // dateEdit_Date
            // 
            dateEdit_Date.EditValue = null;
            dateEdit_Date.Location = new Point(483, 12);
            dateEdit_Date.Name = "dateEdit_Date";
            dateEdit_Date.Properties.AllowMouseWheel = false;
            dateEdit_Date.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dateEdit_Date.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dateEdit_Date.Properties.DisplayFormat.FormatString = "";
            dateEdit_Date.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            dateEdit_Date.Properties.EditFormat.FormatString = "";
            dateEdit_Date.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            dateEdit_Date.Properties.MaskSettings.Set("mask", "");
            dateEdit_Date.Size = new Size(266, 20);
            dateEdit_Date.StyleController = lC_Root;
            dateEdit_Date.TabIndex = 0;
            dateEdit_Date.EditValueChanged += dateEdit_Date_EditValueChanged;
            // 
            // txtEdit_Cash
            // 
            txtEdit_Cash.Location = new Point(145, 45);
            txtEdit_Cash.Name = "txtEdit_Cash";
            txtEdit_Cash.Properties.Appearance.Font = new Font("Tahoma", 16F);
            txtEdit_Cash.Properties.Appearance.Options.UseFont = true;
            txtEdit_Cash.Properties.Appearance.Options.UseTextOptions = true;
            txtEdit_Cash.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            txtEdit_Cash.Properties.Mask.UseMaskAsDisplayFormat = true;
            txtEdit_Cash.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.NumericMaskManager));
            txtEdit_Cash.Size = new Size(77, 32);
            txtEdit_Cash.StyleController = lC_Root;
            txtEdit_Cash.TabIndex = 3;
            txtEdit_Cash.InvalidValue += textEditCash_InvalidValue;
            txtEdit_Cash.EditValueChanged += txtEdit_Cash_EditValueChanged;
            txtEdit_Cash.Validating += txtEdit_Cash_Validating;
            // 
            // txtEdit_Cashless
            // 
            txtEdit_Cashless.Location = new Point(145, 150);
            txtEdit_Cashless.Name = "txtEdit_Cashless";
            txtEdit_Cashless.Properties.Appearance.Font = new Font("Tahoma", 16F);
            txtEdit_Cashless.Properties.Appearance.Options.UseFont = true;
            txtEdit_Cashless.Properties.Appearance.Options.UseTextOptions = true;
            txtEdit_Cashless.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            txtEdit_Cashless.Properties.Mask.UseMaskAsDisplayFormat = true;
            txtEdit_Cashless.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.NumericMaskManager));
            txtEdit_Cashless.Size = new Size(77, 32);
            txtEdit_Cashless.StyleController = lC_Root;
            txtEdit_Cashless.TabIndex = 6;
            txtEdit_Cashless.InvalidValue += textEditCashless_InvalidValue;
            txtEdit_Cashless.EditValueChanged += textEditCashless_EditValueChanged;
            txtEdit_Cashless.Validating += textEditCashless_Validating;
            // 
            // txtEdit_Bonus
            // 
            txtEdit_Bonus.Location = new Point(145, 329);
            txtEdit_Bonus.Name = "txtEdit_Bonus";
            txtEdit_Bonus.Properties.Appearance.Font = new Font("Tahoma", 16F);
            txtEdit_Bonus.Properties.Appearance.Options.UseFont = true;
            txtEdit_Bonus.Properties.Appearance.Options.UseTextOptions = true;
            txtEdit_Bonus.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            txtEdit_Bonus.Properties.Mask.UseMaskAsDisplayFormat = true;
            txtEdit_Bonus.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.NumericMaskManager));
            txtEdit_Bonus.Size = new Size(201, 32);
            txtEdit_Bonus.StyleController = lC_Root;
            txtEdit_Bonus.TabIndex = 12;
            txtEdit_Bonus.InvalidValue += textEditBonus_InvalidValue;
            txtEdit_Bonus.EditValueChanged += textEditBonus_EditValueChanged;
            txtEdit_Bonus.Validating += textEditBonus_Validating;
            // 
            // txtEdit_LoyaltyBalance
            // 
            txtEdit_LoyaltyBalance.Location = new Point(145, 365);
            txtEdit_LoyaltyBalance.Name = "txtEdit_LoyaltyBalance";
            txtEdit_LoyaltyBalance.Properties.Appearance.Font = new Font("Tahoma", 16F);
            txtEdit_LoyaltyBalance.Properties.Appearance.Options.UseFont = true;
            txtEdit_LoyaltyBalance.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.NumericMaskManager));
            txtEdit_LoyaltyBalance.Size = new Size(201, 32);
            txtEdit_LoyaltyBalance.StyleController = lC_Root;
            txtEdit_LoyaltyBalance.TabIndex = 13;
            //
            // lbl_Overpayment
            //
            lbl_Overpayment.Appearance.Font = new Font("Tahoma", 16F, FontStyle.Bold);
            lbl_Overpayment.Appearance.ForeColor = DevExpress.LookAndFeel.DXSkinColors.ForeColors.Critical;
            lbl_Overpayment.Appearance.Options.UseFont = true;
            lbl_Overpayment.Appearance.Options.UseForeColor = false;
            lbl_Overpayment.Appearance.Options.UseTextOptions = true;
            lbl_Overpayment.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            lbl_Overpayment.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lbl_Overpayment.Location = new Point(145, 423);
            lbl_Overpayment.Name = "lbl_Overpayment";
            lbl_Overpayment.Size = new Size(401, 77);
            lbl_Overpayment.StyleController = lC_Root;
            lbl_Overpayment.TabStop = false;
            // 
            // btn_Cancel
            // 
            btn_Cancel.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
            btn_Cancel.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btn_Cancel.ImageOptions.SvgImage");
            btn_Cancel.Location = new Point(651, 423);
            btn_Cancel.Name = "btn_Cancel";
            btn_Cancel.Size = new Size(98, 77);
            btn_Cancel.StyleController = lC_Root;
            btn_Cancel.TabIndex = 18;
            btn_Cancel.Text = "Cancel";
            // 
            // btn_Ok
            // 
            btn_Ok.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
            btn_Ok.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("btn_Ok.ImageOptions.SvgImage");
            btn_Ok.Location = new Point(550, 423);
            btn_Ok.Name = "btn_Ok";
            btn_Ok.Size = new Size(97, 77);
            btn_Ok.StyleController = lC_Root;
            btn_Ok.TabIndex = 17;
            btn_Ok.Text = "Pay";
            btn_Ok.Click += btn_Ok_Click;
            // 
            // lUE_cashCurrency
            // 
            lUE_cashCurrency.Location = new Point(226, 45);
            lUE_cashCurrency.Name = "lUE_cashCurrency";
            lUE_cashCurrency.Properties.AllowMouseWheel = false;
            lUE_cashCurrency.Properties.Appearance.Font = new Font("Tahoma", 16F);
            lUE_cashCurrency.Properties.Appearance.Options.UseFont = true;
            lUE_cashCurrency.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lUE_cashCurrency.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("CurrencyCode", "CurrencyCode"), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("CurrencyDesc", "CurrencyDesc") });
            lUE_cashCurrency.Properties.DisplayMember = "CurrencyDesc";
            lUE_cashCurrency.Properties.Name = "lUE_cashCurrency";
            lUE_cashCurrency.Properties.NullText = "";
            lUE_cashCurrency.Properties.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.Contains;
            lUE_cashCurrency.Properties.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoComplete;
            lUE_cashCurrency.Properties.ValueMember = "CurrencyCode";
            lUE_cashCurrency.Size = new Size(120, 32);
            lUE_cashCurrency.StyleController = lC_Root;
            lUE_cashCurrency.TabIndex = 4;
            lUE_cashCurrency.EditValueChanged += lUE_cashCurrency_EditValueChanged;
            // 
            // lUE_PaymentMethod
            // 
            lUE_PaymentMethod.Location = new Point(145, 186);
            lUE_PaymentMethod.Name = "lUE_PaymentMethod";
            lUE_PaymentMethod.Properties.AllowMouseWheel = false;
            lUE_PaymentMethod.Properties.Appearance.Font = new Font("Tahoma", 10F);
            lUE_PaymentMethod.Properties.Appearance.Options.UseFont = true;
            lUE_PaymentMethod.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lUE_PaymentMethod.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] { new DevExpress.XtraEditors.Controls.LookUpColumnInfo("PaymentMethodId", "PaymentMethodId"), new DevExpress.XtraEditors.Controls.LookUpColumnInfo("PaymentMethodDesc", "PaymentMethodDesc") });
            lUE_PaymentMethod.Properties.DisplayMember = "PaymentMethodDesc";
            lUE_PaymentMethod.Properties.NullText = "";
            lUE_PaymentMethod.Properties.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.Contains;
            lUE_PaymentMethod.Properties.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoComplete;
            lUE_PaymentMethod.Properties.ValueMember = "PaymentMethodId";
            lUE_PaymentMethod.Size = new Size(201, 22);
            lUE_PaymentMethod.StyleController = lC_Root;
            lUE_PaymentMethod.TabIndex = 8;
            lUE_PaymentMethod.EditValueChanged += lUE_PaymentMethod_EditValueChanged;
            // 
            // TxtEdit_Description
            // 
            TxtEdit_Description.Location = new Point(483, 36);
            TxtEdit_Description.Name = "TxtEdit_Description";
            TxtEdit_Description.Size = new Size(266, 20);
            TxtEdit_Description.StyleController = lC_Root;
            TxtEdit_Description.TabIndex = 20;
            // 
            // lCG_Root
            // 
            lCG_Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            lCG_Root.GroupBordersVisible = false;
            lCG_Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { lCG_Cash, lCG_Cashless, lCG_CustomerBonus, lCI_Cancel, lCI_Ok, lCI_Overpayment, LCG_InputPad, lCI_Date, LCI_LineDescription, emptySpaceItem2 });
            lCG_Root.Name = "Root";
            lCG_Root.Size = new Size(761, 512);
            lCG_Root.TextVisible = false;
            // 
            // lCG_Cash
            // 
            lCG_Cash.GroupStyle = DevExpress.Utils.GroupStyle.Light;
            lCG_Cash.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { lCI_Cash, lCI_CashRegister, lCI_CashCurrency });
            lCG_Cash.Location = new Point(0, 0);
            lCG_Cash.Name = "layoutControlGroupCash";
            lCG_Cash.Size = new Size(350, 105);
            lCG_Cash.Text = Resources.Form_Payment_Group_Cash;
            // 
            // lCI_Cash
            // 
            lCI_Cash.Control = txtEdit_Cash;
            lCI_Cash.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("lCI_Cash.ImageOptions.SvgImage");
            lCI_Cash.Location = new Point(0, 0);
            lCI_Cash.Name = "layoutControlItemCash";
            lCI_Cash.Size = new Size(202, 36);
            lCI_Cash.Text = Resources.Form_Payment_Label_Cash;
            lCI_Cash.TextSize = new Size(109, 32);
            // 
            // lCI_CashRegister
            // 
            lCI_CashRegister.Control = btnEdit_CashRegister;
            lCI_CashRegister.Location = new Point(0, 36);
            lCI_CashRegister.Name = "lCI_CashRegister";
            lCI_CashRegister.Size = new Size(326, 24);
            lCI_CashRegister.Text = Resources.Form_Payment_CashRegister;
            lCI_CashRegister.TextSize = new Size(109, 13);
            // 
            // lCI_CashCurrency
            // 
            lCI_CashCurrency.Control = lUE_cashCurrency;
            lCI_CashCurrency.Location = new Point(202, 0);
            lCI_CashCurrency.Name = "lCI_CashCurrency";
            lCI_CashCurrency.Size = new Size(124, 36);
            lCI_CashCurrency.Text = Resources.Form_Payment_Currency;
            lCI_CashCurrency.TextVisible = false;
            // 
            // lCG_Cashless
            // 
            lCG_Cashless.GroupStyle = DevExpress.Utils.GroupStyle.Light;
            lCG_Cashless.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { lCI_Cashless, lCI_BankCurrAcc, lCI_CashlessCurrency, lCI_PaymentMethod, LCI_PaymentPlan, LCI_CashlessCommission });
            lCG_Cashless.Location = new Point(0, 105);
            lCG_Cashless.Name = "layoutControlGroupCashless";
            lCG_Cashless.Size = new Size(350, 179);
            lCG_Cashless.Text = Resources.Form_Payment_Group_Cashless;
            // 
            // lCI_Cashless
            // 
            lCI_Cashless.Control = txtEdit_Cashless;
            lCI_Cashless.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("lCI_Cashless.ImageOptions.SvgImage");
            lCI_Cashless.Location = new Point(0, 0);
            lCI_Cashless.Name = "layoutControlItemCashless";
            lCI_Cashless.Size = new Size(202, 36);
            lCI_Cashless.Text = Resources.Form_Payment_Group_Cashless;
            lCI_Cashless.TextSize = new Size(109, 32);
            // 
            // lCI_BankCurrAcc
            // 
            lCI_BankCurrAcc.Control = btnEdit_BankAccout;
            lCI_BankCurrAcc.Location = new Point(0, 62);
            lCI_BankCurrAcc.Name = "lCI_BankCurrAcc";
            lCI_BankCurrAcc.Size = new Size(326, 24);
            lCI_BankCurrAcc.Text = Resources.Form_Payment_BankAccount;
            lCI_BankCurrAcc.TextSize = new Size(109, 13);
            // 
            // lCI_CashlessCurrency
            // 
            lCI_CashlessCurrency.Control = lUE_CashlessCurrency;
            lCI_CashlessCurrency.Location = new Point(202, 0);
            lCI_CashlessCurrency.Name = "lCI_CashlessCurrency";
            lCI_CashlessCurrency.Size = new Size(124, 36);
            lCI_CashlessCurrency.Text = Resources.Form_Payment_Currency;
            lCI_CashlessCurrency.TextVisible = false;
            // 
            // lCI_PaymentMethod
            // 
            lCI_PaymentMethod.Control = lUE_PaymentMethod;
            lCI_PaymentMethod.Location = new Point(0, 36);
            lCI_PaymentMethod.Name = "lCI_PaymentMethod";
            lCI_PaymentMethod.Size = new Size(326, 26);
            lCI_PaymentMethod.Text = Resources.Form_Payment_PaymentMethod;
            lCI_PaymentMethod.TextSize = new Size(109, 13);
            // 
            // LCI_PaymentPlan
            // 
            LCI_PaymentPlan.Control = LUE_PaymentPlan;
            LCI_PaymentPlan.Location = new Point(0, 86);
            LCI_PaymentPlan.Name = "LCI_PaymentPlan";
            LCI_PaymentPlan.Size = new Size(326, 24);
            LCI_PaymentPlan.Text = Resources.Form_Payment_PaymentPlan;
            LCI_PaymentPlan.TextSize = new Size(109, 13);
            LCI_PaymentPlan.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // LCI_CashlessCommission
            // 
            LCI_CashlessCommission.Control = txt_CashlessCommission;
            LCI_CashlessCommission.Location = new Point(0, 110);
            LCI_CashlessCommission.Name = "LCI_CashlessCommission";
            LCI_CashlessCommission.Size = new Size(326, 24);
            LCI_CashlessCommission.Text = Resources.Form_Payment_Commission;
            LCI_CashlessCommission.TextSize = new Size(109, 13);
            LCI_CashlessCommission.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // lCG_CustomerBonus
            // 
            lCG_CustomerBonus.GroupStyle = DevExpress.Utils.GroupStyle.Light;
            lCG_CustomerBonus.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { lCI_CustomerBonus, lCI_LoyaltyBalance });
            lCG_CustomerBonus.Location = new Point(0, 284);
            lCG_CustomerBonus.Name = "layoutControlGroupCustomerBonus";
            lCG_CustomerBonus.Size = new Size(350, 117);
            lCG_CustomerBonus.Text = Resources.Form_Payment_Group_Bonus;
            // 
            // lCI_CustomerBonus
            // 
            lCI_CustomerBonus.Control = txtEdit_Bonus;
            lCI_CustomerBonus.ImageOptions.SvgImage = (DevExpress.Utils.Svg.SvgImage)resources.GetObject("lCI_CustomerBonus.ImageOptions.SvgImage");
            lCI_CustomerBonus.Location = new Point(0, 0);
            lCI_CustomerBonus.Name = "layoutControlItemCustomerBonus";
            lCI_CustomerBonus.Size = new Size(326, 36);
            lCI_CustomerBonus.Text = Resources.Form_Payment_Bonus;
            lCI_CustomerBonus.TextSize = new Size(109, 32);
            // 
            // lCI_LoyaltyBalance
            // 
            lCI_LoyaltyBalance.Control = txtEdit_LoyaltyBalance;
            lCI_LoyaltyBalance.Location = new Point(0, 36);
            lCI_LoyaltyBalance.Name = "lCI_LoyaltyBalance";
            lCI_LoyaltyBalance.Size = new Size(326, 36);
            lCI_LoyaltyBalance.Text = "Bonus Balans";
            lCI_LoyaltyBalance.TextSize = new Size(109, 13);
            // 
            // lCI_Cancel
            // 
            lCI_Cancel.Control = btn_Cancel;
            lCI_Cancel.Location = new Point(639, 411);
            lCI_Cancel.MinSize = new Size(78, 26);
            lCI_Cancel.Name = "lCI_Cancel";
            lCI_Cancel.Size = new Size(102, 81);
            lCI_Cancel.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            lCI_Cancel.TextVisible = false;
            // 
            // lCI_Ok
            // 
            lCI_Ok.Control = btn_Ok;
            lCI_Ok.Location = new Point(538, 411);
            lCI_Ok.MinSize = new Size(78, 26);
            lCI_Ok.Name = "lCI_Ok";
            lCI_Ok.Size = new Size(101, 81);
            lCI_Ok.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            lCI_Ok.TextVisible = false;
            // 
            // lCI_Overpayment
            // 
            lCI_Overpayment.AppearanceItemCaption.Font = new Font("Tahoma", 14F);
            lCI_Overpayment.AppearanceItemCaption.Options.UseFont = true;
            lCI_Overpayment.Control = lbl_Overpayment;
            lCI_Overpayment.Location = new Point(0, 411);
            lCI_Overpayment.MinSize = new Size(260, 36);
            lCI_Overpayment.Name = "lCI_Overpayment";
            lCI_Overpayment.Size = new Size(538, 81);
            lCI_Overpayment.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            lCI_Overpayment.Text = Resources.Form_Payment_Label_Overpayment;
            lCI_Overpayment.TextAlignMode = DevExpress.XtraLayout.TextAlignModeItem.AutoSize;
            lCI_Overpayment.TextToControlDistance = 12;
            // 
            // LCG_InputPad
            // 
            LCG_InputPad.GroupStyle = DevExpress.Utils.GroupStyle.Light;
            LCG_InputPad.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] { LCI_InpudPad });
            LCG_InputPad.Location = new Point(350, 48);
            LCG_InputPad.Name = "LCG_InputPad2";
            LCG_InputPad.Size = new Size(391, 363);
            LCG_InputPad.Text = Resources.Form_Payment_InputPad;
            // 
            // LCI_InpudPad
            // 
            LCI_InpudPad.Control = ucNumberPad;
            LCI_InpudPad.Location = new Point(0, 0);
            LCI_InpudPad.Name = "layoutControlItem1";
            LCI_InpudPad.Size = new Size(367, 318);
            LCI_InpudPad.TextVisible = false;
            // 
            // lCI_Date
            // 
            lCI_Date.Control = dateEdit_Date;
            lCI_Date.Location = new Point(350, 0);
            lCI_Date.Name = "lCI_Date";
            lCI_Date.Size = new Size(391, 24);
            lCI_Date.Text = Resources.Form_Payment_Date;
            lCI_Date.TextSize = new Size(109, 13);
            // 
            // LCI_LineDescription
            // 
            LCI_LineDescription.Control = TxtEdit_Description;
            LCI_LineDescription.Location = new Point(350, 24);
            LCI_LineDescription.Name = "LCI_LineDescription";
            LCI_LineDescription.Size = new Size(391, 24);
            LCI_LineDescription.Text = Resources.Entity_PaymentHeader_Description;
            LCI_LineDescription.TextSize = new Size(109, 13);
            // 
            // emptySpaceItem2
            // 
            emptySpaceItem2.Location = new Point(0, 401);
            emptySpaceItem2.Name = "emptySpaceItem2";
            emptySpaceItem2.Size = new Size(350, 10);
            // 
            // dxErrorProvider1
            // 
            dxErrorProvider1.ContainerControl = this;
            //
            // paymentTransitionManager
            //
            paymentTransitionManager.FrameCount = 160;
            paymentTransitionManager.ShowWaitingIndicator = false;
            paymentTransition.Control = lC_Root;
            paymentTransition.TransitionType = paymentFade;
            paymentTransitionManager.Transitions.Add(paymentTransition);
            paymentTransitionManager.CustomTransition += paymentTransitionManager_CustomTransition;
            // 
            // FormPayment
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(761, 512);
            Controls.Add(lC_Root);
            Name = "FormPayment";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Payment";
            Load += FormPayment_Load;
            ((System.ComponentModel.ISupportInitialize)lC_Root).EndInit();
            lC_Root.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)txt_CashlessCommission.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)LUE_PaymentPlan.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lUE_CashlessCurrency.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnEdit_BankAccout.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnEdit_CashRegister.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dateEdit_Date.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dateEdit_Date.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtEdit_Cash.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtEdit_Cashless.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtEdit_Bonus.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtEdit_LoyaltyBalance.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lUE_cashCurrency.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lUE_PaymentMethod.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)TxtEdit_Description.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lCG_Root).EndInit();
            ((System.ComponentModel.ISupportInitialize)lCG_Cash).EndInit();
            ((System.ComponentModel.ISupportInitialize)lCI_Cash).EndInit();
            ((System.ComponentModel.ISupportInitialize)lCI_CashRegister).EndInit();
            ((System.ComponentModel.ISupportInitialize)lCI_CashCurrency).EndInit();
            ((System.ComponentModel.ISupportInitialize)lCG_Cashless).EndInit();
            ((System.ComponentModel.ISupportInitialize)lCI_Cashless).EndInit();
            ((System.ComponentModel.ISupportInitialize)lCI_BankCurrAcc).EndInit();
            ((System.ComponentModel.ISupportInitialize)lCI_CashlessCurrency).EndInit();
            ((System.ComponentModel.ISupportInitialize)lCI_PaymentMethod).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_PaymentPlan).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_CashlessCommission).EndInit();
            ((System.ComponentModel.ISupportInitialize)lCG_CustomerBonus).EndInit();
            ((System.ComponentModel.ISupportInitialize)lCI_CustomerBonus).EndInit();
            ((System.ComponentModel.ISupportInitialize)lCI_LoyaltyBalance).EndInit();
            ((System.ComponentModel.ISupportInitialize)lCI_Cancel).EndInit();
            ((System.ComponentModel.ISupportInitialize)lCI_Ok).EndInit();
            ((System.ComponentModel.ISupportInitialize)lCI_Overpayment).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCG_InputPad).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_InpudPad).EndInit();
            ((System.ComponentModel.ISupportInitialize)lCI_Date).EndInit();
            ((System.ComponentModel.ISupportInitialize)LCI_LineDescription).EndInit();
            ((System.ComponentModel.ISupportInitialize)emptySpaceItem2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dxErrorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl lC_Root;
        private DevExpress.XtraLayout.LayoutControlGroup lCG_Root;
        private DevExpress.XtraEditors.TextEdit txtEdit_Cash;
        private DevExpress.XtraEditors.TextEdit txtEdit_Cashless;
        private DevExpress.XtraEditors.TextEdit txtEdit_Bonus;
        private DevExpress.XtraLayout.LayoutControlItem lCI_Cash;
        private DevExpress.XtraLayout.LayoutControlItem lCI_Cashless;
        private DevExpress.XtraLayout.LayoutControlItem lCI_CustomerBonus;
        private DevExpress.XtraEditors.LabelControl lbl_Overpayment;
        private DevExpress.XtraLayout.LayoutControlItem lCI_Overpayment;
        private DevExpress.XtraLayout.LayoutControlItem lCI_LoyaltyBalance;
        private DevExpress.XtraEditors.SimpleButton btn_Cancel;
        private DevExpress.XtraEditors.SimpleButton btn_Ok;
        private DevExpress.XtraLayout.LayoutControlItem lCI_Cancel;
        private DevExpress.XtraLayout.LayoutControlItem lCI_Ok;
        private DevExpress.XtraLayout.LayoutControlGroup lCG_Cash;
        private DevExpress.XtraLayout.LayoutControlGroup lCG_Cashless;
        private DevExpress.XtraLayout.LayoutControlGroup lCG_CustomerBonus;
        private DevExpress.XtraEditors.LookUpEdit lUE_cashCurrency;
        private DevExpress.XtraLayout.LayoutControlItem lCI_CashCurrency;
        private DevExpress.XtraEditors.DateEdit dateEdit_Date;
        private DevExpress.XtraLayout.LayoutControlItem lCI_Date;
        private DevExpress.XtraEditors.ButtonEdit btnEdit_CashRegister;
        private DevExpress.XtraLayout.LayoutControlItem lCI_CashRegister;
        private DevExpress.XtraEditors.ButtonEdit btnEdit_BankAccout;
        private DevExpress.XtraLayout.LayoutControlItem lCI_BankCurrAcc;
        private DevExpress.XtraEditors.LookUpEdit lUE_CashlessCurrency;
        private DevExpress.XtraLayout.LayoutControlItem lCI_CashlessCurrency;
        private DevExpress.XtraEditors.LookUpEdit lUE_PaymentMethod;
        private DevExpress.XtraLayout.LayoutControlItem lCI_PaymentMethod;
        private DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider dxErrorProvider1;
        private DevExpress.Utils.Animation.TransitionManager paymentTransitionManager;
        private DevExpress.XtraEditors.LookUpEdit LUE_PaymentPlan;
        private DevExpress.XtraLayout.LayoutControlItem LCI_PaymentPlan;
        private DevExpress.XtraLayout.LayoutControlItem LCI_CashlessCommission;
        private UCNumberPad ucNumberPad;
        private DevExpress.XtraLayout.LayoutControlGroup LCG_InputPad;
        private DevExpress.XtraLayout.LayoutControlItem LCI_InpudPad;
        private DevExpress.XtraEditors.TextEdit txt_CashlessCommission;
        private DevExpress.XtraEditors.TextEdit TxtEdit_Description;
        private DevExpress.XtraLayout.LayoutControlItem LCI_LineDescription;
        private DevExpress.XtraLayout.EmptySpaceItem emptySpaceItem2;
        private DevExpress.XtraEditors.TextEdit txtEdit_LoyaltyBalance;
    }
}
