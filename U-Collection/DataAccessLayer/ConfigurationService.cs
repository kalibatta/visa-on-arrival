using System.Configuration;
using System.Xml;

namespace DataAccessLayerayer
{
    public sealed class ConfigurationService : IConfigurationSectionHandler
    {
        #region Fields
        /// <summary>
        /// name of the config section
        /// </summary>
        private const string ConfigSectionName = "MyCustomConfig";

        /// <summary>
        /// private lazy loaded connection string
        /// </summary>
        private static string _connectionString;

        /// <summary>
        /// flag denoting wether the config has been loaded.
        ///     only need once per application execution
        /// </summary>
        private static bool _init;

        #endregion

        #region Properties
        /// <summary>
        /// Internal static connection string
        ///     retrieves the value on the first execution to the
        ///     data storage schema on application load
        /// </summary>
        internal static string ConnectionString
        {
            get
            {
                if (!_init)
                    Init();
                return _connectionString;
            }
            set { _connectionString = value; }
        }

        #endregion

        #region Init
        /// <summary>
        /// Initializes the configuration section
        ///     by calling the ConfigurationManager.GetSection("section name") 
        ///     to load section properties
        /// </summary>
        private static void Init()
        {
            if (!_init)
            {
                ConfigurationManager.GetSection(ConfigSectionName);
                _init = true;
            }
        }
        #endregion

        #region IConfigurationSectionHandler Implementation
        /// <summary>
        /// exectes the configuration load
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="configContext"></param>
        /// <param name="section"></param>
        /// <returns></returns>
        object IConfigurationSectionHandler.Create(object parent, object configContext, System.Xml.XmlNode section)
        {
            if (section != null)
                if (section.Attributes["ConnectionString"] != null)
                {
                    var conString = ConfigurationManager.ConnectionStrings[section.Attributes["ConnectionString"].Value];
                    if (conString != null)
                        ConnectionString = conString.ConnectionString;
                }
            return null;
        }

        #endregion
    }
}