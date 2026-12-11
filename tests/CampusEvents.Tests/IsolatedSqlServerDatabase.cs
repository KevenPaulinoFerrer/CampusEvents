using CampusEvents.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Tests;

public sealed class IsolatedSqlServerDatabase : IAsyncDisposable
{
	private const string Prefix = "CemsLessonTest_";
	private const string DefaultMasterConnection =
		@"Server=(localdb)\MSSQLLocalDB;Database=master;Integrated Security=True;TrustServerCertificate=True";

	private readonly string _masterConnection;
	private readonly string _databaseName;
	private bool _migrationAttempted;

	private IsolatedSqlServerDatabase(string masterConnection, string databaseName, string eventConnection)
	{
		_masterConnection = masterConnection;
		_databaseName = databaseName;
		ConnectionString = eventConnection;
	}

	public string ConnectionString { get; }

	public ApplicationDbContext CreateContext()
	{
		var options = new DbContextOptionsBuilder<ApplicationDbContext>()
			.UseSqlServer(ConnectionString)
			.Options;
		return new ApplicationDbContext(options);
	}

	public static async Task<IsolatedSqlServerDatabase> CreateAsync()
	{
		var raw = Environment.GetEnvironmentVariable("CEMS_TEST_SQLSERVER") ?? DefaultMasterConnection;
		var master = new SqlConnectionStringBuilder(raw);
		// Never allow a disposable test fixture to target a cloud SQL server.
		// Use a dedicated local/CI SQL Server instance with CREATE/DROP DATABASE rights.
		if (master.DataSource.Contains(".database.windows.net", StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidOperationException("CEMS tests must not create or drop Azure SQL databases.");
		}
		if (!string.Equals(master.InitialCatalog, "master", StringComparison.OrdinalIgnoreCase) ||
			!string.IsNullOrEmpty(master.AttachDBFilename))
		{
			throw new InvalidOperationException(
				"CEMS_TEST_SQLSERVER must target master and must not use AttachDBFilename.");
		}

		var name = Prefix + Guid.NewGuid().ToString("N");
		var target = new SqlConnectionStringBuilder(master.ConnectionString)
		{
			InitialCatalog = name
		};
		var database = new IsolatedSqlServerDatabase(
			master.ConnectionString,
			name,
			target.ConnectionString);

		try
		{
			database._migrationAttempted = true;
			await using var context = database.CreateContext();
			await context.Database.MigrateAsync();
			return database;
		}
		catch
		{
			await database.DisposeAsync();
			throw;
		}
	}

	public async ValueTask DisposeAsync()
	{
		if (!_migrationAttempted)
		{
			return;
		}

		await using (var targetConnection = new SqlConnection(ConnectionString))
		{
			SqlConnection.ClearPool(targetConnection);
		}

		await using var connection = new SqlConnection(_masterConnection);
		await connection.OpenAsync();

		await using var exists = new SqlCommand("SELECT DB_ID(@name)", connection);
		exists.Parameters.AddWithValue("@name", _databaseName);
		var databaseId = await exists.ExecuteScalarAsync();
		if (databaseId is not null && databaseId is not DBNull)
		{
			var identifier = "[" + _databaseName.Replace("]", "]]") + "]";
			await using var drop = new SqlCommand(
				"ALTER DATABASE " + identifier + " SET SINGLE_USER WITH ROLLBACK IMMEDIATE; " +
				"DROP DATABASE " + identifier + ";",
				connection);
			await drop.ExecuteNonQueryAsync();
		}

		_migrationAttempted = false;
	}
}
