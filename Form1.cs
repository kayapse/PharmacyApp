namespace PharmacyApp;

public partial class Form1 : Form
{
    private readonly DatabaseService _database = new();
    private bool _isLoading;
    private int? _selectedMedicineId;

    public Form1()
    {
        InitializeComponent();
        _database.EnsureCreated();
        LoadData();
    }

    private void LoadData()
    {
        _isLoading = true;
        medicinesGrid.DataSource = _database.GetMedicines(searchBox.Text.Trim());
        salesGrid.DataSource = _database.GetSales();
        FormatMedicineGrid();
        FormatSalesGrid();
        UpdateStats();
        _isLoading = false;
    }

    private void SearchBox_TextChanged(object? sender, EventArgs e)
    {
        LoadData();
    }

    private void MedicinesGrid_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isLoading || medicinesGrid.CurrentRow is null)
        {
            return;
        }

        var row = medicinesGrid.CurrentRow;
        _selectedMedicineId = Convert.ToInt32(row.Cells["ID"].Value);
        nameBox.Text = Convert.ToString(row.Cells["Назва"].Value);
        manufacturerBox.Text = Convert.ToString(row.Cells["Виробник"].Value);
        categoryBox.Text = Convert.ToString(row.Cells["Категорія"].Value);
        priceBox.Value = Convert.ToDecimal(row.Cells["Ціна"].Value);
        quantityBox.Value = Convert.ToDecimal(row.Cells["Залишок"].Value);
    }

    private void AddButton_Click(object? sender, EventArgs e)
    {
        if (!TryReadMedicineForm(out var name, out var manufacturer, out var category, out var price, out var quantity))
        {
            return;
        }

        _database.AddMedicine(name, manufacturer, category, price, quantity);
        ClearForm();
        LoadData();
    }

    private void UpdateButton_Click(object? sender, EventArgs e)
    {
        if (_selectedMedicineId is null)
        {
            ShowWarning("Оберіть ліки в таблиці.");
            return;
        }

        if (!TryReadMedicineForm(out var name, out var manufacturer, out var category, out var price, out var quantity))
        {
            return;
        }

        _database.UpdateMedicine(_selectedMedicineId.Value, name, manufacturer, category, price, quantity);
        LoadData();
    }

    private void DeleteButton_Click(object? sender, EventArgs e)
    {
        if (_selectedMedicineId is null)
        {
            ShowWarning("Оберіть ліки в таблиці.");
            return;
        }

        var result = MessageBox.Show(
            "Видалити обрані ліки?",
            "Підтвердження",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result != DialogResult.Yes)
        {
            return;
        }

        _database.DeleteMedicine(_selectedMedicineId.Value);
        ClearForm();
        LoadData();
    }

    private void SellButton_Click(object? sender, EventArgs e)
    {
        if (_selectedMedicineId is null)
        {
            ShowWarning("Оберіть ліки для продажу.");
            return;
        }

        try
        {
            var total = _database.SellMedicine(_selectedMedicineId.Value, (int)saleQuantityBox.Value);
            LoadData();
            MessageBox.Show(
                $"Продаж оформлено. Сума: {total:N2} грн.",
                "Продаж",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (InvalidOperationException ex)
        {
            ShowWarning(ex.Message);
        }
    }

    private void ClearButton_Click(object? sender, EventArgs e)
    {
        ClearForm();
    }

    private bool TryReadMedicineForm(
        out string name,
        out string manufacturer,
        out string category,
        out decimal price,
        out int quantity)
    {
        name = nameBox.Text.Trim();
        manufacturer = manufacturerBox.Text.Trim();
        category = categoryBox.Text.Trim();
        price = priceBox.Value;
        quantity = (int)quantityBox.Value;

        if (string.IsNullOrWhiteSpace(name))
        {
            ShowWarning("Введіть назву ліків.");
            nameBox.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(manufacturer))
        {
            ShowWarning("Введіть виробника.");
            manufacturerBox.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(category))
        {
            ShowWarning("Введіть категорію.");
            categoryBox.Focus();
            return false;
        }

        if (price <= 0)
        {
            ShowWarning("Ціна має бути більшою за нуль.");
            priceBox.Focus();
            return false;
        }

        return true;
    }

    private void ClearForm()
    {
        _selectedMedicineId = null;
        nameBox.Clear();
        manufacturerBox.Clear();
        categoryBox.Clear();
        priceBox.Value = priceBox.Minimum;
        quantityBox.Value = 0;
        saleQuantityBox.Value = 1;
        medicinesGrid.ClearSelection();
        nameBox.Focus();
    }

    private void UpdateStats()
    {
        var stats = _database.GetStats();
        medicinesCountLabel.Text = stats.MedicineCount.ToString();
        stockCountLabel.Text = stats.StockTotal.ToString();
        revenueLabel.Text = $"{stats.Revenue:N2} грн.";
    }

    private void FormatMedicineGrid()
    {
        if (medicinesGrid.Columns.Count == 0)
        {
            return;
        }

        var idColumn = medicinesGrid.Columns["ID"];
        var nameColumn = medicinesGrid.Columns["Назва"];
        var manufacturerColumn = medicinesGrid.Columns["Виробник"];
        var categoryColumn = medicinesGrid.Columns["Категорія"];
        var priceColumn = medicinesGrid.Columns["Ціна"];
        var quantityColumn = medicinesGrid.Columns["Залишок"];

        if (idColumn is null || nameColumn is null || manufacturerColumn is null ||
            categoryColumn is null || priceColumn is null || quantityColumn is null)
        {
            return;
        }

        idColumn.MinimumWidth = 55;
        idColumn.FillWeight = 40;
        nameColumn.FillWeight = 150;
        manufacturerColumn.FillWeight = 140;
        categoryColumn.FillWeight = 130;
        priceColumn.FillWeight = 80;
        quantityColumn.FillWeight = 80;
        priceColumn.DefaultCellStyle.Format = "N2";
        priceColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        quantityColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
    }

    private void FormatSalesGrid()
    {
        if (salesGrid.Columns.Count == 0)
        {
            return;
        }

        var idColumn = salesGrid.Columns["ID"];
        var medicineColumn = salesGrid.Columns["Ліки"];
        var priceColumn = salesGrid.Columns["Ціна"];
        var totalColumn = salesGrid.Columns["Сума"];
        var quantityColumn = salesGrid.Columns["Кількість"];

        if (idColumn is null || medicineColumn is null || priceColumn is null ||
            totalColumn is null || quantityColumn is null)
        {
            return;
        }

        idColumn.MinimumWidth = 55;
        idColumn.FillWeight = 40;
        medicineColumn.FillWeight = 160;
        quantityColumn.FillWeight = 90;
        priceColumn.FillWeight = 90;
        totalColumn.FillWeight = 90;
        priceColumn.DefaultCellStyle.Format = "N2";
        totalColumn.DefaultCellStyle.Format = "N2";
        priceColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        totalColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        quantityColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
    }

    private static void ShowWarning(string message)
    {
        MessageBox.Show(message, "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
