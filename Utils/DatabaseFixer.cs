using Microsoft.EntityFrameworkCore;
using ChildApp_BRD.Data;

namespace ChildApp_BRD.Utils
{
    public static class DatabaseFixer
    {
        public static async Task AddMissingColumnsAsync(ApplicationDbContext context)
        {
            try
            {
                await context.Database.OpenConnectionAsync();

                // Check and add stateid column to locationblocksml if missing
                if (!await ColumnExistsAsync(context, "locationblocksml", "stateid"))
                {
                    await context.Database.ExecuteSqlRawAsync("ALTER TABLE locationblocksml ADD COLUMN stateid INTEGER");
                    Console.WriteLine("Added stateid column to locationblocksml");
                }

                // Check and add districtid column to locationblocksml if missing
                if (!await ColumnExistsAsync(context, "locationblocksml", "districtid"))
                {
                    await context.Database.ExecuteSqlRawAsync("ALTER TABLE locationblocksml ADD COLUMN districtid INTEGER");
                    Console.WriteLine("Added districtid column to locationblocksml");
                }

                // Check and add stateid column to locationgpml if missing
                if (!await ColumnExistsAsync(context, "locationgpml", "stateid"))
                {
                    await context.Database.ExecuteSqlRawAsync("ALTER TABLE locationgpml ADD COLUMN stateid INTEGER");
                    Console.WriteLine("Added stateid column to locationgpml");
                }

                // Check and add districtid column to locationgpml if missing
                if (!await ColumnExistsAsync(context, "locationgpml", "districtid"))
                {
                    await context.Database.ExecuteSqlRawAsync("ALTER TABLE locationgpml ADD COLUMN districtid INTEGER");
                    Console.WriteLine("Added districtid column to locationgpml");
                }

                // Check and add blockid column to locationgpml if missing
                if (!await ColumnExistsAsync(context, "locationgpml", "blockid"))
                {
                    await context.Database.ExecuteSqlRawAsync("ALTER TABLE locationgpml ADD COLUMN blockid INTEGER");
                    Console.WriteLine("Added blockid column to locationgpml");
                }

                Console.WriteLine("Database schema fix completed successfully");
                await context.Database.CloseConnectionAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fixing database: {ex.Message}");
                throw;
            }
        }

        private static async Task<bool> ColumnExistsAsync(ApplicationDbContext context, string tableName, string columnName)
        {
            using var command = context.Database.GetDbConnection().CreateCommand();
            command.CommandText = $@"
                SELECT COUNT(*) 
                FROM information_schema.columns 
                WHERE table_name = '{tableName}' AND column_name = '{columnName}'";

            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result) > 0;
        }
    }
}