namespace PharmacyApp;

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
        components = new System.ComponentModel.Container();
        var headerPanel = new Panel();
        var titleLabel = new Label();
        var searchLabel = new Label();
        searchBox = new TextBox();
        var statsPanel = new FlowLayoutPanel();
        var medicinesTitleLabel = new Label();
        medicinesCountLabel = new Label();
        var stockTitleLabel = new Label();
        stockCountLabel = new Label();
        var revenueTitleLabel = new Label();
        revenueLabel = new Label();
        var mainTabs = new TabControl();
        var medicinesPage = new TabPage();
        medicinesGrid = new DataGridView();
        var salesPage = new TabPage();
        salesGrid = new DataGridView();
        var bottomPanel = new TableLayoutPanel();
        var medicineGroup = new GroupBox();
        var medicineForm = new TableLayoutPanel();
        var nameLabel = new Label();
        nameBox = new TextBox();
        var manufacturerLabel = new Label();
        manufacturerBox = new TextBox();
        var categoryLabel = new Label();
        categoryBox = new TextBox();
        var priceLabel = new Label();
        priceBox = new NumericUpDown();
        var quantityLabel = new Label();
        quantityBox = new NumericUpDown();
        var buttonsPanel = new FlowLayoutPanel();
        addButton = new Button();
        updateButton = new Button();
        deleteButton = new Button();
        clearButton = new Button();
        var saleGroup = new GroupBox();
        var saleForm = new TableLayoutPanel();
        var saleQuantityLabel = new Label();
        saleQuantityBox = new NumericUpDown();
        sellButton = new Button();
        headerPanel.SuspendLayout();
        statsPanel.SuspendLayout();
        mainTabs.SuspendLayout();
        medicinesPage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)medicinesGrid).BeginInit();
        salesPage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)salesGrid).BeginInit();
        bottomPanel.SuspendLayout();
        medicineGroup.SuspendLayout();
        medicineForm.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)priceBox).BeginInit();
        ((System.ComponentModel.ISupportInitialize)quantityBox).BeginInit();
        buttonsPanel.SuspendLayout();
        saleGroup.SuspendLayout();
        saleForm.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)saleQuantityBox).BeginInit();
        SuspendLayout();

        headerPanel.BackColor = Color.FromArgb(242, 247, 246);
        headerPanel.Controls.Add(titleLabel);
        headerPanel.Controls.Add(searchLabel);
        headerPanel.Controls.Add(searchBox);
        headerPanel.Controls.Add(statsPanel);
        headerPanel.Dock = DockStyle.Top;
        headerPanel.Location = new Point(0, 0);
        headerPanel.Name = "headerPanel";
        headerPanel.Padding = new Padding(14, 10, 14, 10);
        headerPanel.Size = new Size(1180, 86);
        headerPanel.TabIndex = 0;

        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        titleLabel.Location = new Point(14, 10);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(257, 28);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Аптека: облік ліків";

        searchLabel.AutoSize = true;
        searchLabel.Location = new Point(17, 52);
        searchLabel.Name = "searchLabel";
        searchLabel.Size = new Size(44, 15);
        searchLabel.TabIndex = 1;
        searchLabel.Text = "Пошук";

        searchBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        searchBox.Location = new Point(70, 49);
        searchBox.Name = "searchBox";
        searchBox.PlaceholderText = "Назва, виробник або категорія";
        searchBox.Size = new Size(438, 23);
        searchBox.TabIndex = 2;
        searchBox.TextChanged += SearchBox_TextChanged;

        statsPanel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        statsPanel.Controls.Add(medicinesTitleLabel);
        statsPanel.Controls.Add(medicinesCountLabel);
        statsPanel.Controls.Add(stockTitleLabel);
        statsPanel.Controls.Add(stockCountLabel);
        statsPanel.Controls.Add(revenueTitleLabel);
        statsPanel.Controls.Add(revenueLabel);
        statsPanel.Location = new Point(540, 30);
        statsPanel.Name = "statsPanel";
        statsPanel.Size = new Size(626, 42);
        statsPanel.TabIndex = 3;
        statsPanel.WrapContents = false;

        medicinesTitleLabel.AutoSize = true;
        medicinesTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        medicinesTitleLabel.Margin = new Padding(0, 10, 4, 0);
        medicinesTitleLabel.Text = "Позицій:";

        medicinesCountLabel.AutoSize = true;
        medicinesCountLabel.Margin = new Padding(0, 10, 18, 0);
        medicinesCountLabel.Text = "0";

        stockTitleLabel.AutoSize = true;
        stockTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        stockTitleLabel.Margin = new Padding(0, 10, 4, 0);
        stockTitleLabel.Text = "Залишок:";

        stockCountLabel.AutoSize = true;
        stockCountLabel.Margin = new Padding(0, 10, 18, 0);
        stockCountLabel.Text = "0";

        revenueTitleLabel.AutoSize = true;
        revenueTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        revenueTitleLabel.Margin = new Padding(0, 10, 4, 0);
        revenueTitleLabel.Text = "Виручка:";

        revenueLabel.AutoSize = true;
        revenueLabel.Margin = new Padding(0, 10, 0, 0);
        revenueLabel.Text = "0,00 грн.";

        mainTabs.Controls.Add(medicinesPage);
        mainTabs.Controls.Add(salesPage);
        mainTabs.Dock = DockStyle.Fill;
        mainTabs.Location = new Point(0, 86);
        mainTabs.Name = "mainTabs";
        mainTabs.SelectedIndex = 0;
        mainTabs.Size = new Size(1180, 448);
        mainTabs.TabIndex = 1;

        medicinesPage.Controls.Add(medicinesGrid);
        medicinesPage.Location = new Point(4, 24);
        medicinesPage.Name = "medicinesPage";
        medicinesPage.Padding = new Padding(8);
        medicinesPage.Size = new Size(1172, 420);
        medicinesPage.TabIndex = 0;
        medicinesPage.Text = "Ліки";
        medicinesPage.UseVisualStyleBackColor = true;

        medicinesGrid.AllowUserToAddRows = false;
        medicinesGrid.AllowUserToDeleteRows = false;
        medicinesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        medicinesGrid.BackgroundColor = Color.White;
        medicinesGrid.BorderStyle = BorderStyle.Fixed3D;
        medicinesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        medicinesGrid.Dock = DockStyle.Fill;
        medicinesGrid.Location = new Point(8, 8);
        medicinesGrid.MultiSelect = false;
        medicinesGrid.Name = "medicinesGrid";
        medicinesGrid.ReadOnly = true;
        medicinesGrid.RowHeadersVisible = false;
        medicinesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        medicinesGrid.Size = new Size(1156, 404);
        medicinesGrid.TabIndex = 0;
        medicinesGrid.SelectionChanged += MedicinesGrid_SelectionChanged;

        salesPage.Controls.Add(salesGrid);
        salesPage.Location = new Point(4, 24);
        salesPage.Name = "salesPage";
        salesPage.Padding = new Padding(8);
        salesPage.Size = new Size(1172, 420);
        salesPage.TabIndex = 1;
        salesPage.Text = "Продажі";
        salesPage.UseVisualStyleBackColor = true;

        salesGrid.AllowUserToAddRows = false;
        salesGrid.AllowUserToDeleteRows = false;
        salesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        salesGrid.BackgroundColor = Color.White;
        salesGrid.BorderStyle = BorderStyle.Fixed3D;
        salesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        salesGrid.Dock = DockStyle.Fill;
        salesGrid.Location = new Point(8, 8);
        salesGrid.MultiSelect = false;
        salesGrid.Name = "salesGrid";
        salesGrid.ReadOnly = true;
        salesGrid.RowHeadersVisible = false;
        salesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        salesGrid.Size = new Size(1156, 404);
        salesGrid.TabIndex = 0;

        bottomPanel.ColumnCount = 2;
        bottomPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 73F));
        bottomPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27F));
        bottomPanel.Controls.Add(medicineGroup, 0, 0);
        bottomPanel.Controls.Add(saleGroup, 1, 0);
        bottomPanel.Dock = DockStyle.Bottom;
        bottomPanel.Location = new Point(0, 534);
        bottomPanel.Name = "bottomPanel";
        bottomPanel.Padding = new Padding(10);
        bottomPanel.RowCount = 1;
        bottomPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        bottomPanel.Size = new Size(1180, 186);
        bottomPanel.TabIndex = 2;

        medicineGroup.Controls.Add(medicineForm);
        medicineGroup.Dock = DockStyle.Fill;
        medicineGroup.Location = new Point(13, 13);
        medicineGroup.Name = "medicineGroup";
        medicineGroup.Padding = new Padding(10);
        medicineGroup.Size = new Size(840, 160);
        medicineGroup.TabIndex = 0;
        medicineGroup.TabStop = false;
        medicineGroup.Text = "Картка ліків";

        medicineForm.ColumnCount = 5;
        medicineForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
        medicineForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));
        medicineForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));
        medicineForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
        medicineForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
        medicineForm.Controls.Add(nameLabel, 0, 0);
        medicineForm.Controls.Add(nameBox, 0, 1);
        medicineForm.Controls.Add(manufacturerLabel, 1, 0);
        medicineForm.Controls.Add(manufacturerBox, 1, 1);
        medicineForm.Controls.Add(categoryLabel, 2, 0);
        medicineForm.Controls.Add(categoryBox, 2, 1);
        medicineForm.Controls.Add(priceLabel, 3, 0);
        medicineForm.Controls.Add(priceBox, 3, 1);
        medicineForm.Controls.Add(quantityLabel, 4, 0);
        medicineForm.Controls.Add(quantityBox, 4, 1);
        medicineForm.Controls.Add(buttonsPanel, 0, 2);
        medicineForm.Dock = DockStyle.Fill;
        medicineForm.Location = new Point(10, 26);
        medicineForm.Name = "medicineForm";
        medicineForm.RowCount = 3;
        medicineForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        medicineForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        medicineForm.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        medicineForm.Size = new Size(820, 124);
        medicineForm.TabIndex = 0;

        nameLabel.AutoSize = true;
        nameLabel.Text = "Назва";

        nameBox.Dock = DockStyle.Fill;
        nameBox.Margin = new Padding(0, 0, 10, 0);
        nameBox.Name = "nameBox";

        manufacturerLabel.AutoSize = true;
        manufacturerLabel.Text = "Виробник";

        manufacturerBox.Dock = DockStyle.Fill;
        manufacturerBox.Margin = new Padding(0, 0, 10, 0);
        manufacturerBox.Name = "manufacturerBox";

        categoryLabel.AutoSize = true;
        categoryLabel.Text = "Категорія";

        categoryBox.Dock = DockStyle.Fill;
        categoryBox.Margin = new Padding(0, 0, 10, 0);
        categoryBox.Name = "categoryBox";

        priceLabel.AutoSize = true;
        priceLabel.Text = "Ціна";

        priceBox.DecimalPlaces = 2;
        priceBox.Dock = DockStyle.Fill;
        priceBox.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        priceBox.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        priceBox.Name = "priceBox";
        priceBox.ThousandsSeparator = true;
        priceBox.Value = new decimal(new int[] { 1, 0, 0, 0 });

        quantityLabel.AutoSize = true;
        quantityLabel.Text = "Залишок";

        quantityBox.Dock = DockStyle.Fill;
        quantityBox.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        quantityBox.Name = "quantityBox";
        quantityBox.ThousandsSeparator = true;

        medicineForm.SetColumnSpan(buttonsPanel, 5);
        buttonsPanel.Controls.Add(addButton);
        buttonsPanel.Controls.Add(updateButton);
        buttonsPanel.Controls.Add(deleteButton);
        buttonsPanel.Controls.Add(clearButton);
        buttonsPanel.Dock = DockStyle.Fill;
        buttonsPanel.Location = new Point(0, 70);
        buttonsPanel.Margin = new Padding(0, 8, 0, 0);
        buttonsPanel.Name = "buttonsPanel";
        buttonsPanel.Size = new Size(820, 54);
        buttonsPanel.TabIndex = 10;

        addButton.AutoSize = true;
        addButton.BackColor = Color.FromArgb(16, 124, 65);
        addButton.FlatStyle = FlatStyle.Flat;
        addButton.ForeColor = Color.White;
        addButton.Name = "addButton";
        addButton.Padding = new Padding(8, 4, 8, 4);
        addButton.Text = "Додати";
        addButton.UseVisualStyleBackColor = false;
        addButton.Click += AddButton_Click;

        updateButton.AutoSize = true;
        updateButton.Name = "updateButton";
        updateButton.Padding = new Padding(8, 4, 8, 4);
        updateButton.Text = "Зберегти";
        updateButton.Click += UpdateButton_Click;

        deleteButton.AutoSize = true;
        deleteButton.Name = "deleteButton";
        deleteButton.Padding = new Padding(8, 4, 8, 4);
        deleteButton.Text = "Видалити";
        deleteButton.Click += DeleteButton_Click;

        clearButton.AutoSize = true;
        clearButton.Name = "clearButton";
        clearButton.Padding = new Padding(8, 4, 8, 4);
        clearButton.Text = "Очистити";
        clearButton.Click += ClearButton_Click;

        saleGroup.Controls.Add(saleForm);
        saleGroup.Dock = DockStyle.Fill;
        saleGroup.Location = new Point(859, 13);
        saleGroup.Name = "saleGroup";
        saleGroup.Padding = new Padding(10);
        saleGroup.Size = new Size(308, 160);
        saleGroup.TabIndex = 1;
        saleGroup.TabStop = false;
        saleGroup.Text = "Продаж";

        saleForm.ColumnCount = 1;
        saleForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        saleForm.Controls.Add(saleQuantityLabel, 0, 0);
        saleForm.Controls.Add(saleQuantityBox, 0, 1);
        saleForm.Controls.Add(sellButton, 0, 2);
        saleForm.Dock = DockStyle.Fill;
        saleForm.Location = new Point(10, 26);
        saleForm.Name = "saleForm";
        saleForm.RowCount = 3;
        saleForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        saleForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        saleForm.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        saleForm.Size = new Size(288, 124);
        saleForm.TabIndex = 0;

        saleQuantityLabel.AutoSize = true;
        saleQuantityLabel.Text = "Кількість";

        saleQuantityBox.Dock = DockStyle.Top;
        saleQuantityBox.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        saleQuantityBox.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        saleQuantityBox.Name = "saleQuantityBox";
        saleQuantityBox.ThousandsSeparator = true;
        saleQuantityBox.Value = new decimal(new int[] { 1, 0, 0, 0 });

        sellButton.BackColor = Color.FromArgb(0, 120, 212);
        sellButton.Dock = DockStyle.Top;
        sellButton.FlatStyle = FlatStyle.Flat;
        sellButton.ForeColor = Color.White;
        sellButton.Height = 40;
        sellButton.Name = "sellButton";
        sellButton.Text = "Оформити продаж";
        sellButton.UseVisualStyleBackColor = false;
        sellButton.Click += SellButton_Click;

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1180, 720);
        Controls.Add(mainTabs);
        Controls.Add(bottomPanel);
        Controls.Add(headerPanel);
        MinimumSize = new Size(980, 620);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Аптека - облік ліків";
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        statsPanel.ResumeLayout(false);
        statsPanel.PerformLayout();
        mainTabs.ResumeLayout(false);
        medicinesPage.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)medicinesGrid).EndInit();
        salesPage.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)salesGrid).EndInit();
        bottomPanel.ResumeLayout(false);
        medicineGroup.ResumeLayout(false);
        medicineForm.ResumeLayout(false);
        medicineForm.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)priceBox).EndInit();
        ((System.ComponentModel.ISupportInitialize)quantityBox).EndInit();
        buttonsPanel.ResumeLayout(false);
        buttonsPanel.PerformLayout();
        saleGroup.ResumeLayout(false);
        saleForm.ResumeLayout(false);
        saleForm.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)saleQuantityBox).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private TextBox searchBox = null!;
    private Label medicinesCountLabel = null!;
    private Label stockCountLabel = null!;
    private Label revenueLabel = null!;
    private DataGridView medicinesGrid = null!;
    private DataGridView salesGrid = null!;
    private TextBox nameBox = null!;
    private TextBox manufacturerBox = null!;
    private TextBox categoryBox = null!;
    private NumericUpDown priceBox = null!;
    private NumericUpDown quantityBox = null!;
    private NumericUpDown saleQuantityBox = null!;
    private Button addButton = null!;
    private Button updateButton = null!;
    private Button deleteButton = null!;
    private Button clearButton = null!;
    private Button sellButton = null!;
}
