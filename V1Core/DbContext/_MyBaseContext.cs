
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

public class _MyBaseContext : DbContext
{
    private SqlConnection _connection;

    public SqlConnection Connection
    {
        get
        {
            if (_connection == null)
            {
                _connection = new SqlConnection(
                    Database.GetDbConnection().ConnectionString
                );
            }

            return _connection;
        }
    }

    public _MyBaseContext(DbContextOptions options)
        : base(options)
    {
    }

    public async Task ExecuteNonQueryAsync(string sql)
    {
        this.Database.SetCommandTimeout(300);

        try
        {
            await this.Database.ExecuteSqlRawAsync(sql);
        }
        finally
        {
            this.Database.SetCommandTimeout(120);
        }
    }

    public int ExecuteNonQuery(string sql)
    {
        return this.Database.ExecuteSqlRaw(sql);
    }

    public override void Dispose()
    {
        base.Dispose();

        if (_connection != null)
        {
            _connection.Dispose();
            _connection = null;
        }
    }
}
