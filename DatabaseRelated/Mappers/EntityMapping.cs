using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using MySql.Data.MySqlClient;

namespace DatabaseRelated.Mappers
{
    public static class EntityMapping
    {
        public static T MapEntity<T>(MySqlDataReader reader) where T : new()
        {
            T entity = new T();
            Type type = typeof(T);

            foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (!reader.HasColumn(prop.Name))
                    continue;

                object value = reader[prop.Name];
                if (value == DBNull.Value)
                    continue;

                try
                {
                    prop.SetValue(entity, Convert.ChangeType(value, prop.PropertyType));
                }
                catch
                {
                    // In case type conversion fails (e.g., TimeSpan from string)
                    // You can log or skip safely.
                    continue;
                }
            }

            return entity;
        }

        // Helper extension to check if a column exists
        private static bool HasColumn(this MySqlDataReader reader, string columnName)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (reader.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }
    }
}
