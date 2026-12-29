using System;
using IntroSE.Kanban.Backend.DataAccessLayer.DTOs;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using log4net;


namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    public abstract class DalController
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(DalController));
        protected readonly string _connectionString;
        private readonly string _tableName;
        public DalController(string tableName)
        {
            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "kanban.db"));
            this._connectionString = $"Data Source={path}; Version=3;";
            this._tableName = tableName;
        }

        public bool Update(int id, string attributeName, string attributeValue)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(_connectionString))
            {
    
                SQLiteCommand command = new SQLiteCommand
                {
                    Connection = connection,
                    CommandText = $"update {_tableName} set [{attributeName}]=@{attributeName} where id={id}"
                };
                try
                {

                    command.Parameters.Add(new SQLiteParameter(attributeName, attributeValue));
                    connection.Open();
                    res = command.ExecuteNonQuery();
                    log.Info($"Update success: Table '{_tableName}', set {attributeName} = '{attributeValue}' where id = {id}");
                }
                catch (Exception ex)
                {
                    log.Warn($"Update failed on '{_tableName}' (Id={id}, Field={attributeName}): {ex.Message}");
                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }

            }
            return res > 0;
        }

        public bool Update(int id, string attributeName, int attributeValue)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand
                {
                    Connection = connection,
                    CommandText = $"update {_tableName} set [{attributeName}]=@{attributeName} where id={id}"
                };
                try
                {
                    command.Parameters.Add(new SQLiteParameter(attributeName, attributeValue));
                    connection.Open();
                    res = command.ExecuteNonQuery();
                    log.Info($"Updated {_tableName}: set {attributeName} = {attributeValue} where id = {id}");
                }
                catch (Exception ex)
                {
                    log.Warn($"Update failed in {_tableName} (id={id}, field={attributeName}): {ex.Message}");
                }
                finally
                {
                    command.Dispose();
                    connection.Close();

                }

            }
            return res > 0;
        }

        public bool Update(int id, string attributeName, DateTime attributeValue)
        {
            int res = -1;
            using (var connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand
                {
                    Connection = connection,
                    CommandText = $"update {_tableName} set [{attributeName}]=@{attributeName} where id={id}"
                };

                try
                {
                    command.Parameters.Add(new SQLiteParameter(attributeName, attributeValue.ToString("o"))); // פורמט ISO
                    connection.Open();
                    res = command.ExecuteNonQuery();
                    log.Info($"Updated {_tableName}: set {attributeName} = {attributeValue.ToString("o")} where id = {id}");
                }
                catch (Exception ex)
                {
                    log.Warn($"Update failed in {_tableName} (id={id}, field={attributeName}): {ex.Message}");
                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }
            }
            return res > 0;
        }

        protected List<DTO> Select()
        {
            List<DTO> results = new List<DTO>();
            using (var connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                command.CommandText = $"select * from {_tableName};";
                SQLiteDataReader dataReader = null;
                try
                {
                    connection.Open();
                    dataReader = command.ExecuteReader();

                    while (dataReader.Read())
                    {
                        results.Add(ConvertReaderToObject(dataReader));

                    }
                    log.Info($"Select: Retrieved {results.Count} records from {_tableName}.");
                }
                catch (Exception ex)
                {
                    log.Warn($"Select failed in {_tableName}: {ex.Message}");
                }
                finally
                {
                    if (dataReader != null)
                    {
                        dataReader.Close();
                    }

                    command.Dispose();
                    connection.Close();
                }

            }
            return results;
        }

        protected abstract DTO ConvertReaderToObject(SQLiteDataReader reader);

        public bool Delete(DTO DTOObj)
        {
            int res = -1;

            using (var connection = new SQLiteConnection(_connectionString))
            {
                var command = new SQLiteCommand
                {
                    Connection = connection,
                    CommandText = $"delete from {_tableName} where id={DTOObj.Id}"
                };
                try
                {
                    command.Parameters.AddWithValue("@id", DTOObj.Id);
                    connection.Open();
                    res = command.ExecuteNonQuery();
                    if (res > 0)
                    {
                        log.Info($"Deleted {DTOObj.GetType().Name} with Id={DTOObj.Id} from {_tableName}");
                    }
                    else
                    {
                        log.Warn($"No row deleted from {_tableName} for id = {DTOObj.Id}");
                    }
                }
                catch (Exception ex)
                {
                    log.Warn($"Delete failed in {_tableName} (Id={DTOObj.Id}): {ex.Message}");
                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }

            }
            return res > 0;
        }
        public bool Delete(int id)
        {
            int res = -1;

            using (var connection = new SQLiteConnection(_connectionString))
            {
                var command = new SQLiteCommand
                {
                    Connection = connection,
                    CommandText = $"DELETE FROM {_tableName} WHERE id = @id"
                };

                try
                {
                    command.Parameters.AddWithValue("@id", id);
                    connection.Open();
                    res = command.ExecuteNonQuery();

                    if (res > 0)
                        log.Info($"Deleted row with id = {id} from {_tableName}");
                    else
                        log.Warn($"No row deleted from {_tableName} for id = {id}");
                }
                catch (Exception ex)
                {
                    log.Warn($"Delete by id failed in {_tableName} (id={id}): {ex.Message}");
                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }
            }

            return res > 0;
        }
    }
}