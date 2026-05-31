using System.Data;
using Microsoft.Data.Sqlite;

namespace PharmacyApp;

public sealed class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService()
    {
        var databasePath = Path.Combine(AppContext.BaseDirectory, "pharmacy_ua.db");
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath
        }.ToString();
    }

    public void EnsureCreated()
    {
        using var connection = CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS medicines (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL,
                manufacturer TEXT NOT NULL,
                category TEXT NOT NULL,
                price REAL NOT NULL CHECK(price >= 0),
                quantity INTEGER NOT NULL CHECK(quantity >= 0)
            );

            CREATE TABLE IF NOT EXISTS sales (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                medicine_id INTEGER NOT NULL,
                medicine_name TEXT NOT NULL,
                quantity INTEGER NOT NULL CHECK(quantity > 0),
                unit_price REAL NOT NULL,
                total_price REAL NOT NULL,
                sale_date TEXT NOT NULL
            );
            """;
        command.ExecuteNonQuery();

        SeedMedicines(connection);
    }

    public DataTable GetMedicines(string search)
    {
        using var connection = CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT
                id AS "ID",
                name AS "Назва",
                manufacturer AS "Виробник",
                category AS "Категорія",
                price AS "Ціна",
                quantity AS "Залишок"
            FROM medicines
            WHERE @search = ''
               OR name LIKE @pattern
               OR manufacturer LIKE @pattern
               OR category LIKE @pattern
            ORDER BY name;
            """;
        command.Parameters.AddWithValue("@search", search);
        command.Parameters.AddWithValue("@pattern", $"%{search}%");

        return LoadTable(command);
    }

    public DataTable GetSales()
    {
        using var connection = CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT
                id AS "ID",
                medicine_name AS "Ліки",
                quantity AS "Кількість",
                unit_price AS "Ціна",
                total_price AS "Сума",
                strftime('%d.%m.%Y %H:%M', sale_date) AS "Дата продажу"
            FROM sales
            ORDER BY id DESC;
            """;

        return LoadTable(command);
    }

    public PharmacyStats GetStats()
    {
        using var connection = CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT
                (SELECT COUNT(*) FROM medicines) AS medicine_count,
                (SELECT IFNULL(SUM(quantity), 0) FROM medicines) AS stock_total,
                (SELECT IFNULL(SUM(total_price), 0) FROM sales) AS revenue;
            """;

        using var reader = command.ExecuteReader();
        reader.Read();

        return new PharmacyStats(
            Convert.ToInt32(reader["medicine_count"]),
            Convert.ToInt32(reader["stock_total"]),
            Convert.ToDecimal(reader["revenue"]));
    }

    public void AddMedicine(string name, string manufacturer, string category, decimal price, int quantity)
    {
        using var connection = CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO medicines (name, manufacturer, category, price, quantity)
            VALUES (@name, @manufacturer, @category, @price, @quantity);
            """;
        AddMedicineParameters(command, name, manufacturer, category, price, quantity);
        command.ExecuteNonQuery();
    }

    public void UpdateMedicine(int id, string name, string manufacturer, string category, decimal price, int quantity)
    {
        using var connection = CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE medicines
            SET name = @name,
                manufacturer = @manufacturer,
                category = @category,
                price = @price,
                quantity = @quantity
            WHERE id = @id;
            """;
        command.Parameters.AddWithValue("@id", id);
        AddMedicineParameters(command, name, manufacturer, category, price, quantity);
        command.ExecuteNonQuery();
    }

    public void DeleteMedicine(int id)
    {
        using var connection = CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM medicines WHERE id = @id;";
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
    }

    public decimal SellMedicine(int id, int saleQuantity)
    {
        using var connection = CreateConnection();
        connection.Open();

        using var transaction = connection.BeginTransaction();

        using var selectCommand = connection.CreateCommand();
        selectCommand.Transaction = transaction;
        selectCommand.CommandText = "SELECT name, price, quantity FROM medicines WHERE id = @id;";
        selectCommand.Parameters.AddWithValue("@id", id);

        string name;
        decimal price;
        int currentQuantity;

        using (var reader = selectCommand.ExecuteReader())
        {
            if (!reader.Read())
            {
                throw new InvalidOperationException("Ліки не знайдено.");
            }

            name = Convert.ToString(reader["name"]) ?? string.Empty;
            price = Convert.ToDecimal(reader["price"]);
            currentQuantity = Convert.ToInt32(reader["quantity"]);
        }

        if (saleQuantity > currentQuantity)
        {
            throw new InvalidOperationException("Недостатньо товару на складі.");
        }

        var total = price * saleQuantity;

        using var updateCommand = connection.CreateCommand();
        updateCommand.Transaction = transaction;
        updateCommand.CommandText = """
            UPDATE medicines
            SET quantity = quantity - @saleQuantity
            WHERE id = @id;
            """;
        updateCommand.Parameters.AddWithValue("@saleQuantity", saleQuantity);
        updateCommand.Parameters.AddWithValue("@id", id);
        updateCommand.ExecuteNonQuery();

        using var saleCommand = connection.CreateCommand();
        saleCommand.Transaction = transaction;
        saleCommand.CommandText = """
            INSERT INTO sales (medicine_id, medicine_name, quantity, unit_price, total_price, sale_date)
            VALUES (@medicineId, @medicineName, @quantity, @unitPrice, @totalPrice, @saleDate);
            """;
        saleCommand.Parameters.AddWithValue("@medicineId", id);
        saleCommand.Parameters.AddWithValue("@medicineName", name);
        saleCommand.Parameters.AddWithValue("@quantity", saleQuantity);
        saleCommand.Parameters.AddWithValue("@unitPrice", (double)price);
        saleCommand.Parameters.AddWithValue("@totalPrice", (double)total);
        saleCommand.Parameters.AddWithValue("@saleDate", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        saleCommand.ExecuteNonQuery();

        transaction.Commit();
        return total;
    }

    private SqliteConnection CreateConnection()
    {
        return new SqliteConnection(_connectionString);
    }

    private static DataTable LoadTable(SqliteCommand command)
    {
        using var reader = command.ExecuteReader();
        var table = new DataTable();
        table.Load(reader);
        return table;
    }

    private static void AddMedicineParameters(
        SqliteCommand command,
        string name,
        string manufacturer,
        string category,
        decimal price,
        int quantity)
    {
        command.Parameters.AddWithValue("@name", name);
        command.Parameters.AddWithValue("@manufacturer", manufacturer);
        command.Parameters.AddWithValue("@category", category);
        command.Parameters.AddWithValue("@price", (double)price);
        command.Parameters.AddWithValue("@quantity", quantity);
    }

    private static void SeedMedicines(SqliteConnection connection)
    {
        using var countCommand = connection.CreateCommand();
        countCommand.CommandText = "SELECT COUNT(*) FROM medicines;";
        var count = Convert.ToInt32(countCommand.ExecuteScalar());

        if (count > 0)
        {
            return;
        }

        using var insertCommand = connection.CreateCommand();
        insertCommand.CommandText = """
            INSERT INTO medicines (name, manufacturer, category, price, quantity)
            VALUES
                ('Парацетамол', 'Фармстандарт', 'Жарознижувальне', 85.50, 40),
                ('Ібупрофен', 'Озон', 'Знеболювальне', 120.00, 35),
                ('Цитрамон', 'Татхімфарм', 'Знеболювальне', 65.00, 50),
                ('Но-шпа', 'Chinoin', 'Спазмолітик', 210.00, 24),
                ('Активоване вугілля', 'Оновлення', 'Сорбент', 45.00, 80);
            """;
        insertCommand.ExecuteNonQuery();
    }
}

public sealed record PharmacyStats(int MedicineCount, int StockTotal, decimal Revenue);
