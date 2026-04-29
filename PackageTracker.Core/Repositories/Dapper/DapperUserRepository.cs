using Dapper;
using Microsoft.Extensions.Configuration;
using PackageTracker.Core.Entities;
using PackageTracker.Core.Interfaces.Repositories;

namespace PackageTracker.Core.Repositories.Dapper;

public class DapperUserRepository(IConfiguration configuration) 
    : DapperRepository(configuration), IUserRepository
{
    public async Task<IEnumerable<User>> GetAllAsync()
    {
        const string sql = "SELECT * FROM Users";
        using var connection = CreateConnection();
        return await connection.QueryAsync<User>(sql);
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        const string sql = "SELECT * FROM Users WHERE Id = @Id";
        using var connection = CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<User>(sql, new { Id = id });
    }

    public async Task<User> AddAsync(User entity)
    {
        const string sql = @"
            INSERT INTO Users (Username, Email, PasswordHash, FirstName, LastName, Address, CreatedAt)
            VALUES (@Username, @Email, @PasswordHash, @FirstName, @LastName, @Address, @CreatedAt);
            SELECT CAST(SCOPE_IDENTITY() as int);";
        
        using var connection = CreateConnection();
        var id = await connection.QuerySingleAsync<int>(sql, entity);
        entity.Id = id;
        return entity;
    }

    public async Task UpdateAsync(User entity)
    {
        const string sql = @"
            UPDATE Users 
            SET Username = @Username, Email = @Email, FirstName = @FirstName, LastName = @LastName, Address = @Address 
            WHERE Id = @Id";
        using var connection = CreateConnection();
        await connection.ExecuteAsync(sql, entity);
    }

    public async Task DeleteAsync(int id)
    {
        const string sql = "DELETE FROM Users WHERE Id = @Id";
        using var connection = CreateConnection();
        await connection.ExecuteAsync(sql, new { Id = id });
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        const string sql = "SELECT * FROM Users WHERE Email = @Email";
        using var connection = CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<User>(sql, new { Email = email });
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        const string sql = "SELECT * FROM Users WHERE Username = @Username";
        using var connection = CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<User>(sql, new { Username = username });
    }
}