//using U_Collection.DataAccessLayer.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace U_Collection.DataAccessLayer
//{
//    using DataAccessLayerayer;
//    public partial class DataManager : EPAYMENTEntities
//    {
//        /// <summary>
//        /// creates a new instance of the Data Manager using
//        ///     the connection string from the configuration service
//        /// </summary>
//        public DataManager()
//            : base(ConfigurationService.ConnectionString)
//        {

//        }

//        /// <summary>
//        /// creates a new instance of the Data Manager using
//        ///     a provided connection string
//        /// </summary>
//        /// <param name="ConnectionString"></param>
//        //public DataManager(string ConnectionString)
//        //    : base(ConnectionString)
//        //{

//        //}

//        /// <summary>
//        /// close method, calls the dispose
//        ///     methods. Not important, just easy to remeber
//        ///     to 'close' all connections
//        /// </summary>
//        public void Close()
//        {
//            this.Dispose();
//        }
//    }
//} 