namespace Fruit_Inventory_System
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lblFruitName = new SiticoneNetCoreUI.SiticoneLabel();
            lblPrice = new SiticoneNetCoreUI.SiticoneLabel();
            lblQuantity = new SiticoneNetCoreUI.SiticoneLabel();
            txtFruitName = new SiticoneNetCoreUI.SiticoneTextBox();
            txtPrice = new SiticoneNetCoreUI.SiticoneTextBox();
            txtQuantity = new SiticoneNetCoreUI.SiticoneTextBox();
            btnAdd = new SiticoneNetCoreUI.SiticoneActivityButton();
            btnUpdate = new SiticoneNetCoreUI.SiticoneActivityButton();
            btnDelete = new SiticoneNetCoreUI.SiticoneActivityButton();
            btnClear = new SiticoneNetCoreUI.SiticoneActivityButton();
            lblFruitID = new SiticoneNetCoreUI.SiticoneLabel();
            txtFruitSearch = new SiticoneNetCoreUI.SiticoneTextBox();
            dgvFruits = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvFruits).BeginInit();
            SuspendLayout();
            // 
            // lblFruitName
            // 
            lblFruitName.BackColor = Color.Transparent;
            lblFruitName.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFruitName.Location = new Point(28, 138);
            lblFruitName.Name = "lblFruitName";
            lblFruitName.Size = new Size(308, 34);
            lblFruitName.TabIndex = 0;
            lblFruitName.Text = "Fruit Name:";
            // 
            // lblPrice
            // 
            lblPrice.BackColor = Color.Transparent;
            lblPrice.Font = new Font("Verdana", 12F);
            lblPrice.Location = new Point(100, 235);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(87, 34);
            lblPrice.TabIndex = 1;
            lblPrice.Text = "Price:";
            // 
            // lblQuantity
            // 
            lblQuantity.BackColor = Color.Transparent;
            lblQuantity.Font = new Font("Verdana", 12F);
            lblQuantity.Location = new Point(57, 335);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(130, 34);
            lblQuantity.TabIndex = 2;
            lblQuantity.Text = "Quantity:";
            // 
            // txtFruitName
            // 
            txtFruitName.AccessibleDescription = "A customizable text input field.";
            txtFruitName.AccessibleName = "Text Box";
            txtFruitName.AccessibleRole = AccessibleRole.Text;
            txtFruitName.BackColor = Color.Transparent;
            txtFruitName.BlinkCount = 3;
            txtFruitName.BlinkShadow = false;
            txtFruitName.BorderColor1 = Color.LightSlateGray;
            txtFruitName.BorderColor2 = Color.LightSlateGray;
            txtFruitName.BorderFocusColor1 = Color.FromArgb(77, 77, 255);
            txtFruitName.BorderFocusColor2 = Color.FromArgb(77, 77, 255);
            txtFruitName.CanShake = true;
            txtFruitName.ContinuousBlink = false;
            txtFruitName.CornerRadiusBottomLeft = 12;
            txtFruitName.CornerRadiusBottomRight = 12;
            txtFruitName.CornerRadiusTopLeft = 12;
            txtFruitName.CornerRadiusTopRight = 12;
            txtFruitName.CursorBlinkRate = 500;
            txtFruitName.CursorColor = Color.Black;
            txtFruitName.CursorHeight = 26;
            txtFruitName.CursorOffset = 0;
            txtFruitName.CursorStyle = SiticoneNetCoreUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid;
            txtFruitName.CursorWidth = 1;
            txtFruitName.DisabledBackColor = Color.WhiteSmoke;
            txtFruitName.DisabledBorderColor = Color.LightGray;
            txtFruitName.DisabledTextColor = Color.Gray;
            txtFruitName.EnableDropShadow = false;
            txtFruitName.FillColor1 = Color.White;
            txtFruitName.FillColor2 = Color.White;
            txtFruitName.Font = new Font("Verdana", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFruitName.ForeColor = Color.DimGray;
            txtFruitName.HoverBorderColor1 = Color.Gray;
            txtFruitName.HoverBorderColor2 = Color.Gray;
            txtFruitName.IsEnabled = true;
            txtFruitName.Location = new Point(188, 127);
            txtFruitName.Name = "txtFruitName";
            txtFruitName.PlaceholderColor = Color.Gray;
            txtFruitName.PlaceholderText = "      ";
            txtFruitName.ReadOnlyBorderColor1 = Color.LightGray;
            txtFruitName.ReadOnlyBorderColor2 = Color.LightGray;
            txtFruitName.ReadOnlyFillColor1 = Color.WhiteSmoke;
            txtFruitName.ReadOnlyFillColor2 = Color.WhiteSmoke;
            txtFruitName.ReadOnlyPlaceholderColor = Color.DarkGray;
            txtFruitName.SelectionBackColor = Color.FromArgb(77, 77, 255);
            txtFruitName.ShadowAnimationDuration = 1;
            txtFruitName.ShadowBlur = 10;
            txtFruitName.ShadowColor = Color.FromArgb(15, 0, 0, 0);
            txtFruitName.Size = new Size(260, 57);
            txtFruitName.SolidBorderColor = Color.LightSlateGray;
            txtFruitName.SolidBorderFocusColor = Color.FromArgb(77, 77, 255);
            txtFruitName.SolidBorderHoverColor = Color.Gray;
            txtFruitName.SolidFillColor = Color.White;
            txtFruitName.TabIndex = 3;
            txtFruitName.TextPadding = new Padding(13, 1, 13, 1);
            txtFruitName.ValidationErrorMessage = "Invalid input.";
            txtFruitName.ValidationFunction = null;
            txtFruitName.Click += txtFruitName_Click;
            // 
            // txtPrice
            // 
            txtPrice.AccessibleDescription = "A customizable text input field.";
            txtPrice.AccessibleName = "Text Box";
            txtPrice.AccessibleRole = AccessibleRole.Text;
            txtPrice.BackColor = Color.Transparent;
            txtPrice.BlinkCount = 3;
            txtPrice.BlinkShadow = false;
            txtPrice.BorderColor1 = Color.LightSlateGray;
            txtPrice.BorderColor2 = Color.LightSlateGray;
            txtPrice.BorderFocusColor1 = Color.FromArgb(77, 77, 255);
            txtPrice.BorderFocusColor2 = Color.FromArgb(77, 77, 255);
            txtPrice.CanShake = true;
            txtPrice.ContinuousBlink = false;
            txtPrice.CornerRadiusBottomLeft = 12;
            txtPrice.CornerRadiusBottomRight = 12;
            txtPrice.CornerRadiusTopLeft = 12;
            txtPrice.CornerRadiusTopRight = 12;
            txtPrice.CursorBlinkRate = 500;
            txtPrice.CursorColor = Color.Black;
            txtPrice.CursorHeight = 26;
            txtPrice.CursorOffset = 0;
            txtPrice.CursorStyle = SiticoneNetCoreUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid;
            txtPrice.CursorWidth = 1;
            txtPrice.DisabledBackColor = Color.WhiteSmoke;
            txtPrice.DisabledBorderColor = Color.LightGray;
            txtPrice.DisabledTextColor = Color.Gray;
            txtPrice.EnableDropShadow = false;
            txtPrice.FillColor1 = Color.White;
            txtPrice.FillColor2 = Color.White;
            txtPrice.Font = new Font("Verdana", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPrice.ForeColor = Color.DimGray;
            txtPrice.HoverBorderColor1 = Color.Gray;
            txtPrice.HoverBorderColor2 = Color.Gray;
            txtPrice.IsEnabled = true;
            txtPrice.Location = new Point(188, 226);
            txtPrice.Name = "txtPrice";
            txtPrice.PlaceholderColor = Color.Gray;
            txtPrice.PlaceholderText = "          ";
            txtPrice.ReadOnlyBorderColor1 = Color.LightGray;
            txtPrice.ReadOnlyBorderColor2 = Color.LightGray;
            txtPrice.ReadOnlyFillColor1 = Color.WhiteSmoke;
            txtPrice.ReadOnlyFillColor2 = Color.WhiteSmoke;
            txtPrice.ReadOnlyPlaceholderColor = Color.DarkGray;
            txtPrice.SelectionBackColor = Color.FromArgb(77, 77, 255);
            txtPrice.ShadowAnimationDuration = 1;
            txtPrice.ShadowBlur = 10;
            txtPrice.ShadowColor = Color.FromArgb(15, 0, 0, 0);
            txtPrice.Size = new Size(134, 57);
            txtPrice.SolidBorderColor = Color.LightSlateGray;
            txtPrice.SolidBorderFocusColor = Color.FromArgb(77, 77, 255);
            txtPrice.SolidBorderHoverColor = Color.Gray;
            txtPrice.SolidFillColor = Color.White;
            txtPrice.TabIndex = 4;
            txtPrice.TextPadding = new Padding(13, 1, 13, 1);
            txtPrice.ValidationErrorMessage = "Invalid input.";
            txtPrice.ValidationFunction = null;
            txtPrice.Click += txtPrice_Click;
            // 
            // txtQuantity
            // 
            txtQuantity.AccessibleDescription = "A customizable text input field.";
            txtQuantity.AccessibleName = "Text Box";
            txtQuantity.AccessibleRole = AccessibleRole.Text;
            txtQuantity.BackColor = Color.Transparent;
            txtQuantity.BlinkCount = 3;
            txtQuantity.BlinkShadow = false;
            txtQuantity.BorderColor1 = Color.LightSlateGray;
            txtQuantity.BorderColor2 = Color.LightSlateGray;
            txtQuantity.BorderFocusColor1 = Color.FromArgb(77, 77, 255);
            txtQuantity.BorderFocusColor2 = Color.FromArgb(77, 77, 255);
            txtQuantity.CanShake = true;
            txtQuantity.ContinuousBlink = false;
            txtQuantity.CornerRadiusBottomLeft = 12;
            txtQuantity.CornerRadiusBottomRight = 12;
            txtQuantity.CornerRadiusTopLeft = 12;
            txtQuantity.CornerRadiusTopRight = 12;
            txtQuantity.CursorBlinkRate = 500;
            txtQuantity.CursorColor = Color.Black;
            txtQuantity.CursorHeight = 26;
            txtQuantity.CursorOffset = 0;
            txtQuantity.CursorStyle = SiticoneNetCoreUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid;
            txtQuantity.CursorWidth = 1;
            txtQuantity.DisabledBackColor = Color.WhiteSmoke;
            txtQuantity.DisabledBorderColor = Color.LightGray;
            txtQuantity.DisabledTextColor = Color.Gray;
            txtQuantity.EnableDropShadow = false;
            txtQuantity.FillColor1 = Color.White;
            txtQuantity.FillColor2 = Color.White;
            txtQuantity.Font = new Font("Verdana", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtQuantity.ForeColor = Color.DimGray;
            txtQuantity.HoverBorderColor1 = Color.Gray;
            txtQuantity.HoverBorderColor2 = Color.Gray;
            txtQuantity.IsEnabled = true;
            txtQuantity.Location = new Point(188, 325);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.PlaceholderColor = Color.Gray;
            txtQuantity.PlaceholderText = "        ";
            txtQuantity.ReadOnlyBorderColor1 = Color.LightGray;
            txtQuantity.ReadOnlyBorderColor2 = Color.LightGray;
            txtQuantity.ReadOnlyFillColor1 = Color.WhiteSmoke;
            txtQuantity.ReadOnlyFillColor2 = Color.WhiteSmoke;
            txtQuantity.ReadOnlyPlaceholderColor = Color.DarkGray;
            txtQuantity.SelectionBackColor = Color.FromArgb(77, 77, 255);
            txtQuantity.ShadowAnimationDuration = 1;
            txtQuantity.ShadowBlur = 10;
            txtQuantity.ShadowColor = Color.FromArgb(15, 0, 0, 0);
            txtQuantity.Size = new Size(68, 57);
            txtQuantity.SolidBorderColor = Color.LightSlateGray;
            txtQuantity.SolidBorderFocusColor = Color.FromArgb(77, 77, 255);
            txtQuantity.SolidBorderHoverColor = Color.Gray;
            txtQuantity.SolidFillColor = Color.White;
            txtQuantity.TabIndex = 6;
            txtQuantity.TextPadding = new Padding(13, 1, 13, 1);
            txtQuantity.ValidationErrorMessage = "Invalid input.";
            txtQuantity.ValidationFunction = null;
            txtQuantity.Click += txtQuantity_Click;
            // 
            // btnAdd
            // 
            btnAdd.ActivityDuration = 2000;
            btnAdd.ActivityIndicatorColor = Color.White;
            btnAdd.ActivityIndicatorSize = 0;
            btnAdd.ActivityIndicatorSpeed = 1;
            btnAdd.ActivityIndicatorStyle = SiticoneNetCoreUI.SiticoneActivityButton.ActivityIndicatorStyleFx.None;
            btnAdd.ActivityText = "";
            btnAdd.AnimationEasing = SiticoneNetCoreUI.SiticoneActivityButton.AnimationEasingType.EaseOutQuad;
            btnAdd.BackColor = Color.Transparent;
            btnAdd.BaseColor = Color.Green;
            btnAdd.BorderColor = Color.FromArgb(10, 10, 10, 50);
            btnAdd.BorderWidth = 2;
            btnAdd.CornerRadiusBottomLeft = 5;
            btnAdd.CornerRadiusBottomRight = 5;
            btnAdd.CornerRadiusTopLeft = 5;
            btnAdd.CornerRadiusTopRight = 5;
            btnAdd.DisabledColor = Color.FromArgb(160, 160, 160);
            btnAdd.Elevation = 2F;
            btnAdd.Font = new Font("Verdana", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdd.HoverAnimationDuration = 200;
            btnAdd.HoverColor = Color.FromArgb(66, 165, 245);
            btnAdd.Location = new Point(74, 439);
            btnAdd.Name = "btnAdd";
            btnAdd.PressAnimationDuration = 150;
            btnAdd.PressedColor = Color.FromArgb(21, 101, 192);
            btnAdd.PressedElevation = 1F;
            btnAdd.RippleColor = Color.FromArgb(128, 255, 255, 255);
            btnAdd.RippleDuration = 1800;
            btnAdd.RippleSize = 5;
            btnAdd.ShowActivityText = false;
            btnAdd.Size = new Size(111, 67);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "Add";
            btnAdd.TextColor = Color.White;
            btnAdd.UseAnimation = true;
            btnAdd.UseElevation = false;
            btnAdd.UseRippleEffect = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.ActivityDuration = 2000;
            btnUpdate.ActivityIndicatorColor = Color.White;
            btnUpdate.ActivityIndicatorSize = 4;
            btnUpdate.ActivityIndicatorSpeed = 100;
            btnUpdate.ActivityIndicatorStyle = SiticoneNetCoreUI.SiticoneActivityButton.ActivityIndicatorStyleFx.None;
            btnUpdate.ActivityText = "Processing...";
            btnUpdate.AnimationEasing = SiticoneNetCoreUI.SiticoneActivityButton.AnimationEasingType.EaseOutQuad;
            btnUpdate.BackColor = Color.Transparent;
            btnUpdate.BorderColor = Color.FromArgb(10, 10, 10, 50);
            btnUpdate.BorderWidth = 2;
            btnUpdate.CornerRadiusBottomLeft = 5;
            btnUpdate.CornerRadiusBottomRight = 5;
            btnUpdate.CornerRadiusTopLeft = 5;
            btnUpdate.CornerRadiusTopRight = 5;
            btnUpdate.DisabledColor = Color.FromArgb(160, 160, 160);
            btnUpdate.Elevation = 2F;
            btnUpdate.Font = new Font("Verdana", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.HoverAnimationDuration = 200;
            btnUpdate.HoverColor = Color.FromArgb(66, 165, 245);
            btnUpdate.Location = new Point(260, 439);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.PressAnimationDuration = 150;
            btnUpdate.PressedColor = Color.FromArgb(21, 101, 192);
            btnUpdate.PressedElevation = 1F;
            btnUpdate.RippleColor = Color.FromArgb(128, 255, 255, 255);
            btnUpdate.RippleDuration = 1800;
            btnUpdate.RippleSize = 5;
            btnUpdate.ShowActivityText = false;
            btnUpdate.Size = new Size(111, 67);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Update";
            btnUpdate.TextColor = Color.White;
            btnUpdate.UseAnimation = true;
            btnUpdate.UseElevation = false;
            btnUpdate.UseRippleEffect = true;
            // 
            // btnDelete
            // 
            btnDelete.ActivityDuration = 2000;
            btnDelete.ActivityIndicatorColor = Color.White;
            btnDelete.ActivityIndicatorSize = 0;
            btnDelete.ActivityIndicatorSpeed = 100;
            btnDelete.ActivityIndicatorStyle = SiticoneNetCoreUI.SiticoneActivityButton.ActivityIndicatorStyleFx.None;
            btnDelete.ActivityText = "Processing...";
            btnDelete.AnimationEasing = SiticoneNetCoreUI.SiticoneActivityButton.AnimationEasingType.EaseOutQuad;
            btnDelete.BackColor = Color.Transparent;
            btnDelete.BaseColor = Color.Red;
            btnDelete.BorderColor = Color.FromArgb(10, 10, 10, 50);
            btnDelete.BorderWidth = 2;
            btnDelete.CornerRadiusBottomLeft = 5;
            btnDelete.CornerRadiusBottomRight = 5;
            btnDelete.CornerRadiusTopLeft = 5;
            btnDelete.CornerRadiusTopRight = 5;
            btnDelete.DisabledColor = Color.FromArgb(160, 160, 160);
            btnDelete.Elevation = 2F;
            btnDelete.Font = new Font("Verdana", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.HoverAnimationDuration = 200;
            btnDelete.HoverColor = Color.FromArgb(66, 165, 245);
            btnDelete.Location = new Point(74, 542);
            btnDelete.Name = "btnDelete";
            btnDelete.PressAnimationDuration = 150;
            btnDelete.PressedColor = Color.FromArgb(21, 101, 192);
            btnDelete.PressedElevation = 1F;
            btnDelete.RippleColor = Color.FromArgb(128, 255, 255, 255);
            btnDelete.RippleDuration = 1800;
            btnDelete.RippleSize = 5;
            btnDelete.ShowActivityText = false;
            btnDelete.Size = new Size(111, 67);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete";
            btnDelete.TextColor = Color.White;
            btnDelete.UseAnimation = true;
            btnDelete.UseElevation = false;
            btnDelete.UseRippleEffect = true;
            // 
            // btnClear
            // 
            btnClear.ActivityDuration = 2000;
            btnClear.ActivityIndicatorColor = Color.White;
            btnClear.ActivityIndicatorSize = 4;
            btnClear.ActivityIndicatorSpeed = 100;
            btnClear.ActivityIndicatorStyle = SiticoneNetCoreUI.SiticoneActivityButton.ActivityIndicatorStyleFx.None;
            btnClear.ActivityText = "Processing...";
            btnClear.AnimationEasing = SiticoneNetCoreUI.SiticoneActivityButton.AnimationEasingType.EaseOutQuad;
            btnClear.BackColor = Color.Transparent;
            btnClear.BaseColor = Color.Orange;
            btnClear.BorderColor = Color.FromArgb(10, 10, 10, 50);
            btnClear.BorderWidth = 2;
            btnClear.CornerRadiusBottomLeft = 5;
            btnClear.CornerRadiusBottomRight = 5;
            btnClear.CornerRadiusTopLeft = 5;
            btnClear.CornerRadiusTopRight = 5;
            btnClear.DisabledColor = Color.FromArgb(160, 160, 160);
            btnClear.Elevation = 2F;
            btnClear.Font = new Font("Verdana", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.HoverAnimationDuration = 200;
            btnClear.HoverColor = Color.FromArgb(66, 165, 245);
            btnClear.Location = new Point(260, 542);
            btnClear.Name = "btnClear";
            btnClear.PressAnimationDuration = 150;
            btnClear.PressedColor = Color.FromArgb(21, 101, 192);
            btnClear.PressedElevation = 1F;
            btnClear.RippleColor = Color.FromArgb(128, 255, 255, 255);
            btnClear.RippleDuration = 1800;
            btnClear.RippleSize = 5;
            btnClear.ShowActivityText = false;
            btnClear.Size = new Size(111, 67);
            btnClear.TabIndex = 10;
            btnClear.Text = "Clear";
            btnClear.TextColor = Color.White;
            btnClear.UseAnimation = true;
            btnClear.UseElevation = false;
            btnClear.UseRippleEffect = true;
            // 
            // lblFruitID
            // 
            lblFruitID.BackColor = Color.Transparent;
            lblFruitID.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFruitID.Location = new Point(12, 701);
            lblFruitID.Name = "lblFruitID";
            lblFruitID.Size = new Size(12, 34);
            lblFruitID.TabIndex = 12;
            lblFruitID.Text = "lblFruitID";
            lblFruitID.Visible = false;
            // 
            // txtFruitSearch
            // 
            txtFruitSearch.AccessibleDescription = "A customizable text input field.";
            txtFruitSearch.AccessibleName = "Text Box";
            txtFruitSearch.AccessibleRole = AccessibleRole.Text;
            txtFruitSearch.BackColor = Color.Transparent;
            txtFruitSearch.BackgroundImageLayout = ImageLayout.Zoom;
            txtFruitSearch.BlinkCount = 3;
            txtFruitSearch.BlinkShadow = false;
            txtFruitSearch.BorderColor1 = Color.LightSlateGray;
            txtFruitSearch.BorderColor2 = Color.LightSlateGray;
            txtFruitSearch.BorderFocusColor1 = Color.FromArgb(77, 77, 255);
            txtFruitSearch.BorderFocusColor2 = Color.FromArgb(77, 77, 255);
            txtFruitSearch.CanShake = true;
            txtFruitSearch.ContinuousBlink = false;
            txtFruitSearch.CornerRadiusBottomLeft = 12;
            txtFruitSearch.CornerRadiusBottomRight = 12;
            txtFruitSearch.CornerRadiusTopLeft = 12;
            txtFruitSearch.CornerRadiusTopRight = 12;
            txtFruitSearch.CursorBlinkRate = 500;
            txtFruitSearch.CursorColor = Color.Black;
            txtFruitSearch.CursorHeight = 26;
            txtFruitSearch.CursorOffset = 0;
            txtFruitSearch.CursorStyle = SiticoneNetCoreUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid;
            txtFruitSearch.CursorWidth = 1;
            txtFruitSearch.DisabledBackColor = Color.WhiteSmoke;
            txtFruitSearch.DisabledBorderColor = Color.LightGray;
            txtFruitSearch.DisabledTextColor = Color.Gray;
            txtFruitSearch.EnableDropShadow = false;
            txtFruitSearch.FillColor1 = Color.White;
            txtFruitSearch.FillColor2 = Color.White;
            txtFruitSearch.Font = new Font("Verdana", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFruitSearch.ForeColor = Color.DimGray;
            txtFruitSearch.HoverBorderColor1 = Color.Gray;
            txtFruitSearch.HoverBorderColor2 = Color.Gray;
            txtFruitSearch.IsEnabled = true;
            txtFruitSearch.Location = new Point(500, 55);
            txtFruitSearch.Name = "txtFruitSearch";
            txtFruitSearch.PlaceholderColor = Color.Gray;
            txtFruitSearch.PlaceholderText = "Search here...";
            txtFruitSearch.ReadOnlyBorderColor1 = Color.LightGray;
            txtFruitSearch.ReadOnlyBorderColor2 = Color.LightGray;
            txtFruitSearch.ReadOnlyFillColor1 = Color.WhiteSmoke;
            txtFruitSearch.ReadOnlyFillColor2 = Color.WhiteSmoke;
            txtFruitSearch.ReadOnlyPlaceholderColor = Color.DarkGray;
            txtFruitSearch.SelectionBackColor = Color.FromArgb(77, 77, 255);
            txtFruitSearch.ShadowAnimationDuration = 1;
            txtFruitSearch.ShadowBlur = 10;
            txtFruitSearch.ShadowColor = Color.FromArgb(15, 0, 0, 0);
            txtFruitSearch.Size = new Size(640, 57);
            txtFruitSearch.SolidBorderColor = Color.LightSlateGray;
            txtFruitSearch.SolidBorderFocusColor = Color.FromArgb(77, 77, 255);
            txtFruitSearch.SolidBorderHoverColor = Color.Gray;
            txtFruitSearch.SolidFillColor = Color.White;
            txtFruitSearch.TabIndex = 13;
            txtFruitSearch.TextPadding = new Padding(13, 1, 13, 1);
            txtFruitSearch.ValidationErrorMessage = "Invalid input.";
            txtFruitSearch.ValidationFunction = null;
            txtFruitSearch.Click += txtSearchFruit_Click;
            // 
            // dgvFruits
            // 
            dgvFruits.AllowUserToAddRows = false;
            dgvFruits.AllowUserToDeleteRows = false;
            dgvFruits.BackgroundColor = Color.LavenderBlush;
            dgvFruits.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFruits.Location = new Point(500, 127);
            dgvFruits.Name = "dgvFruits";
            dgvFruits.ReadOnly = true;
            dgvFruits.RowHeadersWidth = 62;
            dgvFruits.Size = new Size(640, 550);
            dgvFruits.TabIndex = 14;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            ClientSize = new Size(1178, 744);
            Controls.Add(dgvFruits);
            Controls.Add(txtFruitSearch);
            Controls.Add(lblFruitID);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtQuantity);
            Controls.Add(txtPrice);
            Controls.Add(txtFruitName);
            Controls.Add(lblQuantity);
            Controls.Add(lblPrice);
            Controls.Add(lblFruitName);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Fruit Inventory System";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFruits).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SiticoneNetCoreUI.SiticoneLabel lblFruitName;
        private SiticoneNetCoreUI.SiticoneLabel lblPrice;
        private SiticoneNetCoreUI.SiticoneLabel lblQuantity;
        private SiticoneNetCoreUI.SiticoneTextBox txtFruitName;
        private SiticoneNetCoreUI.SiticoneTextBox txtPrice;
        private SiticoneNetCoreUI.SiticoneTextBox txtQuantity;
        private SiticoneNetCoreUI.SiticoneActivityButton btnAdd;
        private SiticoneNetCoreUI.SiticoneActivityButton btnUpdate;
        private SiticoneNetCoreUI.SiticoneActivityButton btnDelete;
        private SiticoneNetCoreUI.SiticoneActivityButton btnClear;
        private SiticoneNetCoreUI.SiticoneLabel lblFruitID;
        private SiticoneNetCoreUI.SiticoneTextBox txtFruitSearch;
        private DataGridView dgvFruits;
    }
}
