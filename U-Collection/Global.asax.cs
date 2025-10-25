using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using U_Collection.BusinessLogicLayer.ThirdParties;

namespace U_Collection
{
    public class Global : System.Web.HttpApplication
    {

        public static URAInterface uraInterface;
        public static URAPRNInterface _interface;

        void Application_Start(object sender, EventArgs e)
        {
            // Code that runs on application startup
            uraInterface = new URAInterface();
            _interface = new URAPRNInterface();
        }

        void Application_End(object sender, EventArgs e)
        {
            //  Code that runs on application shutdown
            Global.uraInterface = (URAInterface)null;
            Global._interface = (URAPRNInterface)null;
        }

        void Application_Error(object sender, EventArgs e)
        {
            // Code that runs when an unhandled error occurs

        }

        void Session_Start(object sender, EventArgs e)
        {
            // Code that runs when a new session is started
            this.Session.Timeout = 30;
        }

        void Session_End(object sender, EventArgs e)
        {
            // Code that runs when a session ends. 
            // Note: The Session_End event is raised only when the sessionstate mode
            // is set to InProc in the Web.config file. If session mode is set to StateServer 
            // or SQLServer, the event is not raised.

        }

    }
}
