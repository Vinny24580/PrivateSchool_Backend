using Dapper;
using Microsoft.Data.SqlClient;
using PrivateSchool.Models.Response;
using System.Data;
using System.Data.Common;
using System.Threading.Tasks;
using System.Transactions;
using static Dapper.SqlMapper;
namespace PrivateSchool.Data
{
    public class DapperConnection : IDapperConnection
    {
        private IConfiguration _config;
        int timeOutSeconds = 120;

        public DapperConnection(IConfiguration config)
        {
            _config = config;
        }



        public DbConnection GetDbconnection()
        {
            return new SqlConnection(_config.GetValue<string>("ConnectionStrings:DefaultConnection"));

        }
        public int Execute(string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
        {
            using (IDbConnection db = new SqlConnection(_config.GetValue<string>("ConnectionStrings:DefaultConnection")))
            {
                return db.Execute(
                    sp,
                    parms,
                    commandType: commandType
                );
            }
        }
        public async Task<int> ExecuteAsync(string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
        {
            using (IDbConnection db = new SqlConnection(_config.GetValue<string>("ConnectionStrings:DefaultConnection")))
            {
                return await db.ExecuteAsync(
                    sp,
                    parms,
                    commandType: commandType
                );
            }
        }

        public T Get<T>(string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
        {
            using (IDbConnection db = new SqlConnection(_config.GetValue<string>("ConnectionStrings:DefaultConnection")))
            {
                return db.Query<T>(sp, parms, commandType: commandType,commandTimeout:timeOutSeconds).FirstOrDefault();
            }
        }
        public async Task<T> GetAsync<T>(string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
        {
            using (IDbConnection db = new SqlConnection(_config.GetValue<string>("ConnectionStrings:DefaultConnection")))
            {
                var result= await db.QueryAsync<T>(sp, parms, commandType: commandType);
                return result.FirstOrDefault();
            }
        }
        public T GetQuery<T>(string query, CommandType commandType = CommandType.Text)
        {
            using (IDbConnection db = new SqlConnection(_config.GetValue<string>("ConnectionStrings:DefaultConnection")))
            {
                return db.Query<T>(query).FirstOrDefault();
            }
        }

        public List<T> GetAll<T>(string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
        {
            using (IDbConnection db = new SqlConnection(_config.GetValue<string>("ConnectionStrings:DefaultConnection")))
            {
                return db.Query<T>(sp, parms, commandType: commandType).ToList();
            }
        }

        public async Task<IEnumerable<T>> GetAllAsync<T>(string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
        {
            using (var tran = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                using (IDbConnection db = new SqlConnection(_config.GetValue<string>("ConnectionStrings:DefaultConnection")))
                {
                    //using (var trans = db.BeginTransaction())
                    //{
                    try
                    {
                        var result = await db.QueryAsync<T>(sp, parms, commandType: commandType, commandTimeout: timeOutSeconds);
                        //trans.Commit();
                        tran.Complete();
                        return result.ToList();
                    }
                    catch (Exception ex)
                    {
                        //trans.Rollback();
                        tran.Dispose();
                        throw ex;
                        //}
                    }
                }
            }
        }

        public T Insert<T>(string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
        {
            T result;
            IDbConnection db = new SqlConnection(_config.GetValue<string>("ConnectionStrings:DefaultConnection"));
            try
            {
                if (db.State == ConnectionState.Closed)
                    db.Open();

                using (var trans = db.BeginTransaction())
                {
                    try
                    {
                        result = db.Query<T>(sp, parms, commandType: commandType, transaction: trans).FirstOrDefault();
                        trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        throw ex;
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (db.State == ConnectionState.Open)
                    db.Close();
            }

            return result;

        }

        public class ResultMessage<T>
        {
            public string? Result { get; set; }
            public string? Message { get; set; }
        }

        public async Task<ResultMessage<T>> InsertAsyncMes<T>(string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
        {
            string result;
            string message;

            IDbConnection db = new SqlConnection(_config.GetValue<string>("ConnectionStrings:DefaultConnection"));

            try
            {
                if (db.State == ConnectionState.Closed)
                    db.Open();

                using (var trans = db.BeginTransaction())
                {
                    try
                    {
                        var resultAsync = await db.QueryAsync<ExcuteInsertUpdateMes>(sp, parms, commandType: commandType, transaction: trans);
                        var firstResult = resultAsync.FirstOrDefault();

                        if (firstResult != null)
                        {
                            result = firstResult.Result;
                            message = firstResult.Message;
                        }
                        else
                        {
                            result = default;  // Set a default value for T if no results are returned.
                            message = null;
                        }

                        trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        throw ex;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (db.State == ConnectionState.Open)
                    db.Close();
            }

            return new ResultMessage<T> { Result = result, Message = message };
        }


        public async Task<T> InsertAsync<T>(string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
        {
            T result;
            IDbConnection db = new SqlConnection(_config.GetValue<string>("ConnectionStrings:DefaultConnection"));
            try
            {
                if (db.State == ConnectionState.Closed)
                    db.Open();

                using (var trans = db.BeginTransaction())
                {
                    try
                    {
                        var resultAsync = await db.QueryAsync<T>(sp, parms, commandType: commandType, transaction: trans, commandTimeout: timeOutSeconds);
                        result = resultAsync.FirstOrDefault();
                        trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        throw ex;
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (db.State == ConnectionState.Open)
                    db.Close();
            }

            return result;
        }

        public T Update<T>(string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
        {
            T result;
            IDbConnection db = new SqlConnection(_config.GetValue<string>("ConnectionStrings:DefaultConnection"));
            try
            {
                if (db.State == ConnectionState.Closed)
                    db.Open();

                using (var trans = db.BeginTransaction())
                {
                    try
                    {
                        result = db.Query<T>(sp, parms, commandType: commandType, transaction: trans).FirstOrDefault();
                        trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        throw ex;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (db.State == ConnectionState.Open)
                    db.Close();
            }

            return result;
        }
        public async Task<T> UpdateAsync<T>(string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
        {
            T result;
            IDbConnection db = new SqlConnection(_config.GetValue<string>("ConnectionStrings:DefaultConnection"));
            try
            {
                if (db.State == ConnectionState.Closed)
                    db.Open();

                using (var trans = db.BeginTransaction())
                {
                    try
                    {
                        var quesryResult = await db.QueryAsync<T>(sp, parms, commandType: commandType, transaction: trans);
                        result = quesryResult.FirstOrDefault();
                        trans.Commit();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        throw ex;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (db.State == ConnectionState.Open)
                    db.Close();
            }

            return result;
        }
        public GridReader QueryMultiple(string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure)
        {
            IDbConnection db = new SqlConnection(_config.GetValue<string>("ConnectionStrings:DefaultConnection"));
            return db.QueryMultiple(sp, parms, commandType: commandType);
        }
        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}
