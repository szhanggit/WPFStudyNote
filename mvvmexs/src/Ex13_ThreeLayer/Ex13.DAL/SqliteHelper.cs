using Microsoft.Data.Sqlite;

namespace Ex13.DAL;

/// <summary>
/// A small ADO.NET helper (the tutorial's "DbHelper"/"DbUtility"):
/// open a connection, run a command with parameters, map rows.
/// Always use parameters (@name) instead of concatenating values into SQL: this prevents SQL injection.
/// </summary>
public class SqliteHelper
{
    public SqliteHelper(string databasePath)
    {
        DatabasePath = databasePath;
        ConnectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            ForeignKeys = true,
            // Pooling keeps the file open after a connection is closed; turning it off makes
            // it easy for tests to delete their temporary database files.
            Pooling = false
        }.ToString();
    }

    public string DatabasePath { get; }
    public string ConnectionString { get; }

    public SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    /// <summary>INSERT / UPDATE / DELETE / DDL. Returns the number of affected rows.</summary>
    public int ExecuteNonQuery(string sql, params SqliteParameter[] parameters)
    {
        using var connection = OpenConnection();
        using var command = CreateCommand(connection, sql, parameters);
        return command.ExecuteNonQuery();
    }

    /// <summary>Returns the first column of the first row (e.g. COUNT(*)).</summary>
    public object? ExecuteScalar(string sql, params SqliteParameter[] parameters)
    {
        using var connection = OpenConnection();
        using var command = CreateCommand(connection, sql, parameters);
        var value = command.ExecuteScalar();
        return value is DBNull ? null : value;
    }

    /// <summary>Runs a SELECT and maps every row with <paramref name="map"/>.</summary>
    public List<T> Query<T>(string sql, Func<SqliteDataReader, T> map, params SqliteParameter[] parameters)
    {
        using var connection = OpenConnection();
        using var command = CreateCommand(connection, sql, parameters);
        using var reader = command.ExecuteReader();

        var list = new List<T>();
        while (reader.Read())
        {
            list.Add(map(reader));
        }
        return list;
    }

    /// <summary>Creates a parameter, turning null into DBNull.Value as ADO.NET requires.</summary>
    public static SqliteParameter Param(string name, object? value) => new(name, value ?? DBNull.Value);

    internal static SqliteCommand CreateCommand(SqliteConnection connection, string sql, SqliteParameter[] parameters)
    {
        var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.AddRange(parameters);
        return command;
    }
}
