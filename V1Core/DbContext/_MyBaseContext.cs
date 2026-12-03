using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;


public class _MyBaseContext : DbContext
{
    private string _connectionString;
    private SqlConnection _connection;

    public SqlConnection Connection
    {
        get
        {
            if (_connection == null)
            {
                _connection = new SqlConnection(_connectionString);
            }
            return _connection;
        }
    }
    public _MyBaseContext(DbContextOptions<_MyBaseContext> options, string connectionString) : base(options)
    {
        _connectionString = connectionString;
    }

    public async Task ExecuteNonQueryAsync(string sql)
    {
        this.Database.SetCommandTimeout(300);
        int noOfRowsUpdated = await this.Database.ExecuteSqlRawAsync(sql);
        this.Database.SetCommandTimeout(120);
    }
    public int ExecuteNonQuery(string sql)
    {
        return this.Database.ExecuteSqlRaw(sql);
    }
    public override void Dispose()
    {
        base.Dispose();
        if (_connection != null)
            _connection.Dispose();
    }

}

