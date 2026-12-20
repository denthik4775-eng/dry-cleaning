using System;
using System.Data;
using System.Data.SqlClient;

namespace DryCleaningSystem.Data
{
    /// <summary>
    /// Информация об авторизованном пользователе.
    /// </summary>
    internal sealed class UserInfo
    {
        public int UserId { get; set; }

        public string Login { get; set; }

        public string Role { get; set; }

        public string FullName { get; set; }

        public int? BranchId { get; set; }

        public string BranchName { get; set; }
    }

    /// <summary>
    /// Данные для сохранения нового заказа.
    /// </summary>
    internal sealed class OrderInput
    {
        public int ClientId { get; set; }

        public int ServiceTypeId { get; set; }

        public int BranchId { get; set; }

        public int ComplexityRateId { get; set; }

        public int UrgencyRateId { get; set; }

        public DateTime AcceptedAt { get; set; }

        public DateTime PlannedReturnAt { get; set; }

        public string ItemDescription { get; set; }

        public decimal ComplexityPercent { get; set; }

        public decimal UrgencyPercent { get; set; }

        public decimal DiscountPercent { get; set; }

        public decimal BasePrice { get; set; }

        public decimal TotalPrice { get; set; }

        public int CreatedByUserId { get; set; }
    }

    /// <summary>
    /// Доступ к данным информационной системы: загрузка таблиц,
    /// добавление и изменение записей, смена статусов заказов.
    /// </summary>
    internal sealed class Repository
    {
        public UserInfo Authenticate(string login, string password)
        {
            const string sql = @"
SELECT  u.UserId, u.Login, u.Role, u.FullName, u.BranchId, b.Name AS BranchName
FROM    dbo.Users u
LEFT JOIN dbo.Branches b ON b.BranchId = u.BranchId
WHERE   u.Login = @login AND u.PasswordHash = @hash AND u.IsActive = 1;";

            using (var connection = Db.OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@login", SqlDbType.NVarChar, 50).Value = login;
                command.Parameters.Add("@hash", SqlDbType.NVarChar, 64).Value = PasswordHasher.ComputeHash(password);

                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return new UserInfo
                    {
                        UserId = reader.GetInt32(0),
                        Login = reader.GetString(1),
                        Role = reader.GetString(2),
                        FullName = reader.GetString(3),
                        BranchId = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4),
                        BranchName = reader.IsDBNull(5) ? null : reader.GetString(5)
                    };
                }
            }
        }

        public DryCleaningDataSet LoadAll()
        {
            var dataSet = new DryCleaningDataSet();

            using (var connection = Db.OpenConnection())
            {
                Fill(connection, dataSet.Branches,
                    "SELECT BranchId, Name, Address, Phone FROM dbo.Branches ORDER BY Name;");
                Fill(connection, dataSet.Clients,
                    "SELECT ClientId, LastName, FirstName, MiddleName, Phone, IsRegular, CreatedAt FROM dbo.Clients ORDER BY LastName, FirstName;");
                Fill(connection, dataSet.ServiceTypes,
                    "SELECT ServiceTypeId, Name, ServiceKind, BasePrice FROM dbo.ServiceTypes ORDER BY ServiceKind, Name;");
                Fill(connection, dataSet.ComplexityRates,
                    "SELECT ComplexityRateId, Name, RatePercent FROM dbo.ComplexityRates ORDER BY ComplexityRateId;");
                Fill(connection, dataSet.UrgencyRates,
                    "SELECT UrgencyRateId, Name, RatePercent FROM dbo.UrgencyRates ORDER BY UrgencyRateId;");
                Fill(connection, dataSet.Users,
                    "SELECT UserId, Login, PasswordHash, Role, FullName, BranchId, IsActive FROM dbo.Users ORDER BY Login;");
                Fill(connection, dataSet.vw_OrderDetails, @"
SELECT  OrderId, ClientId, ClientFIO, Phone, IsRegular, ServiceTypeId, ServiceName, ServiceKind,
        BranchId, BranchName, AcceptedAt, PlannedReturnAt, ReturnedAt, Status, ItemDescription,
        BasePrice, ComplexityPercent, UrgencyPercent, DiscountPercent, TotalPrice,
        ComplexityName, UrgencyName, CreatedByUserId
FROM    dbo.vw_OrderDetails
ORDER BY AcceptedAt DESC, OrderId DESC;");
                Fill(connection, dataSet.vw_BranchStatistics,
                    "SELECT BranchId, BranchName, OrdersCount, IssuedCount, Revenue, AverageCheck, RegularClients FROM dbo.vw_BranchStatistics ORDER BY BranchId;");
            }
            return dataSet;
        }

        private static void Fill(SqlConnection connection, DataTable table, string sql)
        {
            using (var adapter = new SqlDataAdapter(sql, connection))
            {
                adapter.Fill(table);
            }
        }

        // ------------------------------------------------------------------
        // Клиенты
        // ------------------------------------------------------------------

        public int InsertClient(string lastName, string firstName, string middleName, string phone)
        {
            const string sql = @"
INSERT INTO dbo.Clients (LastName, FirstName, MiddleName, Phone)
VALUES (@lastName, @firstName, @middleName, @phone);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (var connection = Db.OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                AddClientParameters(command, lastName, firstName, middleName, phone);
                return (int)command.ExecuteScalar();
            }
        }

        public void UpdateClient(int clientId, string lastName, string firstName, string middleName, string phone)
        {
            const string sql = @"
UPDATE dbo.Clients
SET    LastName = @lastName, FirstName = @firstName,
       MiddleName = @middleName, Phone = @phone
WHERE  ClientId = @clientId;";

            using (var connection = Db.OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                AddClientParameters(command, lastName, firstName, middleName, phone);
                command.Parameters.Add("@clientId", SqlDbType.Int).Value = clientId;
                command.ExecuteNonQuery();
            }
        }

        public void DeleteClient(int clientId)
        {
            const string sql = @"
IF EXISTS (SELECT 1 FROM dbo.Orders WHERE ClientId = @clientId)
BEGIN
    RAISERROR(N'Нельзя удалить клиента: по нему есть заказы.', 16, 1);
    RETURN;
END;

DELETE FROM dbo.Clients WHERE ClientId = @clientId;";

            using (var connection = Db.OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@clientId", SqlDbType.Int).Value = clientId;
                command.ExecuteNonQuery();
            }
        }

        private static void AddClientParameters(SqlCommand command, string lastName, string firstName,
            string middleName, string phone)
        {
            command.Parameters.Add("@lastName", SqlDbType.NVarChar, 50).Value = lastName;
            command.Parameters.Add("@firstName", SqlDbType.NVarChar, 50).Value = firstName;
            command.Parameters.Add("@middleName", SqlDbType.NVarChar, 50).Value =
                string.IsNullOrWhiteSpace(middleName) ? (object)DBNull.Value : middleName;
            command.Parameters.Add("@phone", SqlDbType.NVarChar, 20).Value =
                string.IsNullOrWhiteSpace(phone) ? (object)DBNull.Value : phone;
        }

        // ------------------------------------------------------------------
        // Виды услуг
        // ------------------------------------------------------------------

        public int InsertServiceType(string name, string kind, decimal basePrice)
        {
            const string sql = @"
INSERT INTO dbo.ServiceTypes (Name, ServiceKind, BasePrice)
VALUES (@name, @kind, @price);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (var connection = Db.OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                AddServiceTypeParameters(command, name, kind, basePrice);
                return (int)command.ExecuteScalar();
            }
        }

        public void UpdateServiceType(int serviceTypeId, string name, string kind, decimal basePrice)
        {
            const string sql = @"
UPDATE dbo.ServiceTypes
SET    Name = @name, ServiceKind = @kind, BasePrice = @price
WHERE  ServiceTypeId = @serviceTypeId;";

            using (var connection = Db.OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                AddServiceTypeParameters(command, name, kind, basePrice);
                command.Parameters.Add("@serviceTypeId", SqlDbType.Int).Value = serviceTypeId;
                command.ExecuteNonQuery();
            }
        }

        public void DeleteServiceType(int serviceTypeId)
        {
            const string sql = @"
IF EXISTS (SELECT 1 FROM dbo.Orders WHERE ServiceTypeId = @serviceTypeId)
BEGIN
    RAISERROR(N'Нельзя удалить вид услуги: он используется в заказах.', 16, 1);
    RETURN;
END;

DELETE FROM dbo.ServiceTypes WHERE ServiceTypeId = @serviceTypeId;";

            using (var connection = Db.OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@serviceTypeId", SqlDbType.Int).Value = serviceTypeId;
                command.ExecuteNonQuery();
            }
        }

        private static void AddServiceTypeParameters(SqlCommand command, string name, string kind, decimal basePrice)
        {
            command.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name;
            command.Parameters.Add("@kind", SqlDbType.NVarChar, 50).Value = kind;
            command.Parameters.Add("@price", SqlDbType.Decimal).Value = basePrice;
            command.Parameters["@price"].Precision = 10;
            command.Parameters["@price"].Scale = 2;
        }

        // ------------------------------------------------------------------
        // Заказы
        // ------------------------------------------------------------------

        public int InsertOrder(OrderInput input)
        {
            const string sql = @"
INSERT INTO dbo.Orders
    (ClientId, ServiceTypeId, BranchId, ComplexityRateId, UrgencyRateId,
     AcceptedAt, PlannedReturnAt, ItemDescription, ComplexityPercent, UrgencyPercent,
     DiscountPercent, BasePrice, TotalPrice, Status, CreatedByUserId)
VALUES
    (@clientId, @serviceTypeId, @branchId, @complexityRateId, @urgencyRateId,
     @acceptedAt, @plannedReturnAt, @item, @complexityPercent, @urgencyPercent,
     @discountPercent, @basePrice, @totalPrice, N'Принят', @userId);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (var connection = Db.OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@clientId", SqlDbType.Int).Value = input.ClientId;
                command.Parameters.Add("@serviceTypeId", SqlDbType.Int).Value = input.ServiceTypeId;
                command.Parameters.Add("@branchId", SqlDbType.Int).Value = input.BranchId;
                command.Parameters.Add("@complexityRateId", SqlDbType.TinyInt).Value = input.ComplexityRateId;
                command.Parameters.Add("@urgencyRateId", SqlDbType.TinyInt).Value = input.UrgencyRateId;
                command.Parameters.Add("@acceptedAt", SqlDbType.DateTime2).Value = input.AcceptedAt;
                command.Parameters.Add("@plannedReturnAt", SqlDbType.DateTime2).Value = input.PlannedReturnAt;
                command.Parameters.Add("@item", SqlDbType.NVarChar, 200).Value = input.ItemDescription;
                AddMoney(command, "@complexityPercent", input.ComplexityPercent);
                AddMoney(command, "@urgencyPercent", input.UrgencyPercent);
                AddMoney(command, "@discountPercent", input.DiscountPercent);
                AddMoney(command, "@basePrice", input.BasePrice);
                AddMoney(command, "@totalPrice", input.TotalPrice);
                command.Parameters.Add("@userId", SqlDbType.Int).Value = input.CreatedByUserId;

                return (int)command.ExecuteScalar();
            }
        }

        public void UpdateOrderStatus(int orderId, string status)
        {
            const string sql = @"
UPDATE dbo.Orders
SET    Status = @status,
       ReturnedAt = CASE WHEN @status = N'Выдан' THEN SYSDATETIME() ELSE NULL END
WHERE  OrderId = @orderId;";

            using (var connection = Db.OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@status", SqlDbType.NVarChar, 20).Value = status;
                command.Parameters.Add("@orderId", SqlDbType.Int).Value = orderId;
                command.ExecuteNonQuery();
            }
        }

        public void SetClientRegular(int clientId)
        {
            const string sql = "UPDATE dbo.Clients SET IsRegular = 1 WHERE ClientId = @clientId;";

            using (var connection = Db.OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@clientId", SqlDbType.Int).Value = clientId;
                command.ExecuteNonQuery();
            }
        }

        private static void AddMoney(SqlCommand command, string name, decimal value)
        {
            command.Parameters.Add(name, SqlDbType.Decimal).Value = value;
            command.Parameters[name].Precision = 10;
            command.Parameters[name].Scale = 2;
        }

        // ------------------------------------------------------------------
        // Пользователи (администратор)
        // ------------------------------------------------------------------

        public int InsertUser(string login, string passwordHash, string role, string fullName,
            int? branchId, bool isActive)
        {
            const string sql = @"
INSERT INTO dbo.Users (Login, PasswordHash, Role, FullName, BranchId, IsActive)
VALUES (@login, @hash, @role, @fullName, @branchId, @isActive);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (var connection = Db.OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@login", SqlDbType.NVarChar, 50).Value = login;
                command.Parameters.Add("@hash", SqlDbType.NVarChar, 64).Value = passwordHash;
                command.Parameters.Add("@role", SqlDbType.NVarChar, 20).Value = role;
                command.Parameters.Add("@fullName", SqlDbType.NVarChar, 100).Value = fullName;
                command.Parameters.Add("@branchId", SqlDbType.Int).Value = (object)branchId ?? DBNull.Value;
                command.Parameters.Add("@isActive", SqlDbType.Bit).Value = isActive;
                return (int)command.ExecuteScalar();
            }
        }

        public void UpdateUser(int userId, string login, string passwordHash, string role, string fullName,
            int? branchId, bool isActive)
        {
            const string sql = @"
UPDATE dbo.Users
SET    Login = @login,
       PasswordHash = CASE WHEN @hash IS NULL OR @hash = N'' THEN PasswordHash ELSE @hash END,
       Role = @role,
       FullName = @fullName,
       BranchId = @branchId,
       IsActive = @isActive
WHERE  UserId = @userId;";

            using (var connection = Db.OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@login", SqlDbType.NVarChar, 50).Value = login;
                command.Parameters.Add("@hash", SqlDbType.NVarChar, 64).Value =
                    string.IsNullOrEmpty(passwordHash) ? (object)DBNull.Value : passwordHash;
                command.Parameters.Add("@role", SqlDbType.NVarChar, 20).Value = role;
                command.Parameters.Add("@fullName", SqlDbType.NVarChar, 100).Value = fullName;
                command.Parameters.Add("@branchId", SqlDbType.Int).Value = (object)branchId ?? DBNull.Value;
                command.Parameters.Add("@isActive", SqlDbType.Bit).Value = isActive;
                command.Parameters.Add("@userId", SqlDbType.Int).Value = userId;
                command.ExecuteNonQuery();
            }
        }

        public void DeleteUser(int userId)
        {
            const string sql = @"
IF (SELECT COUNT(*) FROM dbo.Users WHERE Role = N'Администратор' AND UserId <> @userId) = 0
BEGIN
    RAISERROR(N'Нельзя удалить последнего администратора.', 16, 1);
    RETURN;
END;

DELETE FROM dbo.Users WHERE UserId = @userId;";

            using (var connection = Db.OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@userId", SqlDbType.Int).Value = userId;
                command.ExecuteNonQuery();
            }
        }
    }
}
