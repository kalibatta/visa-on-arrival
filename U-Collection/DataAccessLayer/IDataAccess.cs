using System;
using System.Collections.Generic;
using System.Data;
using System.Linq.Expressions;

namespace U_Collection.DataAccessLayer
{
    public interface IDataAccess
    {
        /// <summary>
        /// Fetches the entire class set as an IQueryable
        /// </summary>
        /// <typeparam name="T">The class type in context</typeparam>
        /// <returns>An IQueryable of the class</returns>
        List<T> Fetch<T>() where T : class;

        /// <summary>
        /// Used to query a result set from the class set
        /// </summary>
        /// <typeparam name="T">The class type in context</typeparam>
        /// <param name="predicate">A predicate construct containing all the filter criteria</param>
        /// <returns>An IQueryable of the class</returns>
        List<T> Search<T>(Expression<Func<T, bool>> predicate) where T : class;

        /// <summary>
        /// Returns the single object matching the criteria specified
        /// </summary>
        /// <typeparam name="T">The class type in context</typeparam>
        /// <param name="predicate">A predicate construct containing all the filter criteria</param>
        /// <returns>A single oject of the class</returns>
        T Single<T>(Expression<Func<T, bool>> predicate) where T : class;

        /// <summary>
        /// Returns the first oject matching the criteria specified
        /// </summary>
        /// <typeparam name="T">The class type in context</typeparam>
        /// <param name="predicate">A predicate construct containing all the filter criteria</param>
        /// <returns>The first oject of the class matching the criteria</returns>
        T First<T>(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] navigationProperties) where T : class;
         

        /// <summary>
        /// Add multiple new objects in the set
        /// </summary>
        /// <typeparam name="T">The class type in context</typeparam>
        /// <param name="entities">A list of objects to be saved</param>
        void Insert<T>(params T[] entities) where T : class;

        /// <summary>
        /// Add multiple new objects in the set
        /// </summary>
        /// <typeparam name="T">The class type in context</typeparam>
        /// <param name="entities">A list of objects to be saved</param>
        void Insert<T>(List<T> entities) where T : class;

        /// <summary>
        /// Updates multiple new objects in the set
        /// </summary>
        /// <typeparam name="T">The class type in context</typeparam>
        /// <param name="entities">A list of objects to be saved</param>
        void Update<T>(params T[] entities) where T : class;

        /// <summary>
        /// Updates multiple new objects in the set
        /// </summary>
        /// <typeparam name="T">The class type in context</typeparam>
        /// <param name="entities">A list of objects to be saved</param>
        void Update<T>(List<T> entities) where T : class;

        /// <summary>
        /// Checks if any object matching exists in the set
        /// </summary>
        /// <typeparam name="T">The class type in context</typeparam>
        /// <param name="predicate">A predicate construct containing criteria field(s)</param>
        /// <returns>True if an object is found, false otherwise</returns>
        bool Exists<T>(Expression<Func<T, bool>> predicate) where T : class;

        /// <summary>
        /// Checks if any object matching exists in the set
        /// </summary>
        /// <typeparam name="T">The class type in context</typeparam>
        /// <param name="predicate">A predicate construct containing criteria field(s)</param>
        /// <returns>True if an object is found, false otherwise</returns>
        decimal Count<T>(Expression<Func<T, bool>> predicate) where T : class;
        /// <summary>
        /// Deleted an object from the set
        /// </summary>
        /// <typeparam name="T">The class type in context</typeparam>
        /// <param name="entity">The object to be deleted to the database</param>
        void Delete<T>(params T[] entity) where T : class;

        /// <summary>
        /// Deleted an object from the set
        /// </summary>
        /// <typeparam name="T">The class type in context</typeparam>
        /// <param name="entity">The object to be deleted to the database</param>
        void Delete<T>(List<T> entity) where T : class;

        /// <summary>
        /// Deletes all objects that match the criteria from the set
        /// </summary>
        /// <typeparam name="T">The class type in context</typeparam>
        /// <param name="predicate">A predicate construct containing criteria field(s)</param>
        void Delete<T>(Expression<Func<T, bool>> predicate) where T : class;

        /// <summary>
        /// Used to query a result set from the class set by executing a direct SQL query
        /// </summary>
        /// <typeparam name="T">The class type in context</typeparam>
        /// <param name="sQuery">An SQL statement to be executed</param>
        /// <returns>An IQueryable of the class</returns>
        List<T> Exec<T>(string sQuery) where T : class;

        /// <summary>
        /// Executes the specified non-scalar query
        /// </summary>
        /// <param name="sQuery">An SQL statement to be executed</param>
        void Exec(string sQuery);

         
        DataTable ExecuteQuery(string sQuery);

    }
}