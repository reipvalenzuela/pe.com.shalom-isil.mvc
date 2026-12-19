using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ShalomIsilWEB.Models.db;
using System.Data;

namespace ShalomIsilWEB.Helpers
{
    public static class SqlSpHelper
    {
        public static async Task<int> EjecutarAsync(
            ApplicationDbContext db,
            string spName,
            params (string Name, object? Value)[] parameters)
        {
            var sqlParams = parameters.Select(p =>
                new SqlParameter(p.Name, p.Value ?? DBNull.Value)).ToArray();

            var placeholders = sqlParams.Length == 0
                ? string.Empty
                : " " + string.Join(", ", sqlParams.Select(p => p.ParameterName));

            return await db.Database.ExecuteSqlRawAsync(
                $"EXEC {spName}{placeholders}",
                sqlParams);
        }

        public static async Task<List<T>> ConsultarAsync<T>(
            ApplicationDbContext db,
            string spName,
            params (string Name, object? Value)[] parameters) where T : class
        {
            var sqlParams = parameters.Select(p =>
                new SqlParameter(p.Name, p.Value ?? DBNull.Value)).ToArray();

            var placeholders = sqlParams.Length == 0
                ? string.Empty
                : " " + string.Join(", ", sqlParams.Select(p => p.ParameterName));

            return await db.Set<T>()
                .FromSqlRaw($"EXEC {spName}{placeholders}", sqlParams)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}