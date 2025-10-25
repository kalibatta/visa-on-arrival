using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Data;
using U_Collection.DataAccessLayer.Models;
using System.Data.SqlClient;
using System.Data.Entity.Core.Objects;
using System.Data.Common;

namespace U_Collection.DataAccessLayer
{
    public class DataAccess : IDataAccess
    {
        public void Delete<T>(Expression<Func<T, bool>> predicate) where T : class
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
            {
                foreach (T entity in (IEnumerable<T>)epaymentEntities.Set<T>().Where<T>(predicate))
                {
                    epaymentEntities.Entry<T>(entity).State = EntityState.Deleted;
                    epaymentEntities.SaveChanges();
                }
            }
        }

        public void Delete<T>(params T[] entities) where T : class
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
            {
                foreach (T entity in entities)
                {
                    epaymentEntities.Entry<T>(entity).State = EntityState.Deleted;
                    epaymentEntities.SaveChanges();
                }
            }
        }

        public void Exec(string sQuery)
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
                epaymentEntities.Database.ExecuteSqlCommand(sQuery);
        }

        public List<T> Exec<T>(string sQuery) where T : class
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
                return epaymentEntities.Set<T>().SqlQuery(sQuery).ToList<T>();
        }

        public bool Exists<T>(Expression<Func<T, bool>> predicate) where T : class
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
                return Queryable.Count<T>(epaymentEntities.Set<T>().AsNoTracking().Where<T>(predicate)) > 0;
        }

        public List<T> Fetch<T>() where T : class
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
                return epaymentEntities.Set<T>().AsNoTracking().ToList<T>();
        }

        public List<T> Fetch<T>(
          params Expression<Func<T, object>>[] navigationProperties)
          where T : class
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
            {
                IQueryable<T> source = (IQueryable<T>)epaymentEntities.Set<T>().AsNoTracking();
                foreach (Expression<Func<T, object>> navigationProperty in navigationProperties)
                    source = source.Include<T, object>(navigationProperty);
                return source.ToList<T>();
            }
        }

        public T First<T>(
          Expression<Func<T, bool>> predicate,
          params Expression<Func<T, object>>[] navigationProperties)
          where T : class
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
            {
                IQueryable<T> source = (IQueryable<T>)epaymentEntities.Set<T>().AsNoTracking();
                foreach (Expression<Func<T, object>> navigationProperty in navigationProperties)
                    source = source.Include<T, object>(navigationProperty);
                return Queryable.FirstOrDefault<T>(source.Where<T>(predicate));
            }
        }

        public void Insert<T>(params T[] entities) where T : class
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
            {
                foreach (T entity in entities)
                {
                    epaymentEntities.Entry<T>(entity).State = EntityState.Added;
                    epaymentEntities.SaveChanges();
                }
            }
        }

        public void Update<T>(params T[] entities) where T : class
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
            {
                foreach (T entity in entities)
                {
                    epaymentEntities.Entry<T>(entity).State = EntityState.Modified;
                    epaymentEntities.SaveChanges();
                }
            }
        }

        public List<T> Search<T>(Expression<Func<T, bool>> predicate) where T : class
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
                return epaymentEntities.Set<T>().AsNoTracking().Where<T>(predicate).ToList<T>();
        }

        public List<T> Search<T>(
          Expression<Func<T, bool>> predicate,
          params Expression<Func<T, object>>[] navigationProperties)
          where T : class
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
            {
                IQueryable<T> source = (IQueryable<T>)epaymentEntities.Set<T>().AsNoTracking();
                foreach (Expression<Func<T, object>> navigationProperty in navigationProperties)
                    source = source.Include<T, object>(navigationProperty);
                return source.Where<T>(predicate).ToList<T>();
            }
        }

        public List<T> Search<T>(
          Expression<Func<T, bool>> predicate,
          int page,
          int pageSise,
          Func<T, object> orderby)
          where T : class
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
            {
                List<T> objList = new List<T>();
                return orderby == null ? epaymentEntities.Set<T>().AsNoTracking().Where<T>(predicate).OrderByDescending<T, object>(orderby).Skip<T>(page * pageSise).Take<T>(pageSise).ToList<T>() : epaymentEntities.Set<T>().AsNoTracking().Where<T>(predicate).OrderByDescending<T, object>(orderby).Skip<T>(page * pageSise).Take<T>(pageSise).ToList<T>();
            }
        }

        public List<T> Search<T>(
          Expression<Func<T, bool>> predicate,
          int page,
          int pageSise,
          Func<T, object> orderby,
          params Expression<Func<T, object>>[] navigationProperties)
          where T : class
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
            {
                IQueryable<T> source = (IQueryable<T>)epaymentEntities.Set<T>().AsNoTracking();
                foreach (Expression<Func<T, object>> navigationProperty in navigationProperties)
                    source = source.Include<T, object>(navigationProperty);
                return source.Where<T>(predicate).OrderByDescending<T, object>(orderby).Skip<T>(page * pageSise).Take<T>(pageSise).ToList<T>();
            }
        }

        public List<T> Fetch<T>(
          int page,
          int pageSise,
          Func<T, object> orderby,
          params Expression<Func<T, object>>[] navigationProperties)
          where T : class
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
            {
                IQueryable<T> source = (IQueryable<T>)epaymentEntities.Set<T>();
                foreach (Expression<Func<T, object>> navigationProperty in navigationProperties)
                    source = source.Include<T, object>(navigationProperty);
                return source.AsNoTracking<T>().OrderByDescending<T, object>(orderby).Skip<T>(page * pageSise).Take<T>(pageSise).ToList<T>();
            }
        }

        public T Single<T>(Expression<Func<T, bool>> predicate) where T : class
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
                return Queryable.FirstOrDefault<T>(epaymentEntities.Set<T>().AsNoTracking().Where<T>(predicate));
        }

        public void Insert<T>(List<T> entities) where T : class
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
            {
                foreach (T entity in entities)
                {
                    epaymentEntities.Entry<T>(entity).State = EntityState.Added;
                    epaymentEntities.SaveChanges();
                }
            }
        }

        public void Update<T>(List<T> entities) where T : class
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
            {
                foreach (T entity in entities)
                {
                    epaymentEntities.Entry<T>(entity).State = EntityState.Modified;
                    epaymentEntities.SaveChanges();
                }
            }
        }

        public void Delete<T>(List<T> entities) where T : class
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
            {
                foreach (T entity in entities)
                {
                    epaymentEntities.Entry<T>(entity).State = EntityState.Deleted;
                    epaymentEntities.SaveChanges();
                }
            }
        }

        public Decimal Count<T>(Expression<Func<T, bool>> predicate) where T : class
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
                return (Decimal)Queryable.Count<T>(epaymentEntities.Set<T>().AsNoTracking().Where<T>(predicate));
        }

        public DataTable ExecuteQuery(string sQuery)
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
            {
                DataTable dataTable = new DataTable();
                DbConnection connection = epaymentEntities.Database.Connection;
                ConnectionState state = connection.State;
                try
                {
                    if (state != ConnectionState.Open)
                        connection.Open();
                    using (DbCommand command = connection.CreateCommand())
                    {
                        command.CommandText = sQuery;
                        using (DbDataReader dbDataReader = command.ExecuteReader())
                            dataTable.Load((IDataReader)dbDataReader);
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    if (state != ConnectionState.Open)
                        connection.Close();
                }
                return dataTable;
            }
        }

        public DataTable ExecuteStoredProcedure(
          string storedProcedureName,
          List<SqlParameter> parameters)
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
            {
                DataTable dataTable = new DataTable();
                DbConnection connection = epaymentEntities.Database.Connection;
                ConnectionState state = connection.State;
                try
                {
                    if (state != ConnectionState.Open)
                        connection.Open();
                    using (DbCommand command = connection.CreateCommand())
                    {
                        command.CommandText = storedProcedureName;
                        command.CommandType = CommandType.StoredProcedure;
                        foreach (SqlParameter parameter in parameters)
                            command.Parameters.Add((object)parameter);
                        using (DbDataReader dbDataReader = command.ExecuteReader())
                            dataTable.Load((IDataReader)dbDataReader);
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    if (state != ConnectionState.Open)
                        connection.Close();
                }
                return dataTable;
            }
        }

        public string Random()
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
            {
                ObjectParameter gENERATED = new ObjectParameter("GENERATED", typeof(string));
                epaymentEntities.RANDOM(gENERATED);
                return gENERATED.Value.ToString();
            }
        }

        public string ChangePassword(int userid, string encPassword, string decPassword)
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
                return epaymentEntities.SP_CHANGEUSERPASS(new int?(userid), encPassword, decPassword).FirstOrDefault<string>();
        }

        public string checkTellerLimit(int userid, Decimal amount, string currencyid)
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
                return epaymentEntities.checkTellerLimit(new int?(userid), new Decimal?(amount), currencyid).FirstOrDefault<string>();
        }

        public string validatePRN(Decimal amount, string prn)
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
                return epaymentEntities.validatePRN(new Decimal?(amount), prn).FirstOrDefault<string>();
        }

        public DateTime getValueDate(int tranType)
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
                return epaymentEntities.getValueDate(new int?(tranType)).FirstOrDefault<DateTime?>().Value;
        }

        public string getReference(int tranType)
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
                return epaymentEntities.getReference(new int?(tranType)).FirstOrDefault<string>();
        }

        public List<UPLOADDATA> postTransaction(
          string reference,
          string prn,
          int userid,
          int Type)
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
                return epaymentEntities.postURATransaction(reference, prn, new int?(userid), new int?(Type)).ToList<UPLOADDATA>();
        }

        public List<UPLOADDATA> postClearingTransaction(
          string reference,
          string prn,
          int reversal,
          int Type)
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
                return epaymentEntities.postClearingTransaction(reference, prn, new int?(reversal), new int?(Type)).ToList<UPLOADDATA>();
        }

        public string GetNextDate(DateTime today)
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
            {
                ObjectParameter nEXT = new ObjectParameter("NEXT", typeof(DateTime));
                epaymentEntities.SP_NEXTPROCESSINGDAY(new DateTime?(today), nEXT);
                return nEXT.Value.ToString();
            }
        }

        public List<UPLOADSUMMARY> PostTransactions(Decimal TransactionId, int userId)
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
                return epaymentEntities.POST_TRANSACTIONS(new Decimal?(TransactionId), new Decimal?((Decimal)userId)).ToList<UPLOADSUMMARY>();
        }

        public void AccessRights(int profile, int user)
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
                epaymentEntities.SP_ACCESSRIGHTS(new int?(profile), new int?(user));
        }

        public List<EODSUMMARY> RunEOD()
        {
            using (EPAYMENTEntities epaymentEntities = new EPAYMENTEntities())
                return epaymentEntities.SP_RUNEOD().ToList<EODSUMMARY>();
        }
    }
}