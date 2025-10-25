
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Principal;
using System.Text;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using U_Collection.BusinessLogicLayer.DataLogic;
using U_Collection.Properties;

namespace U_Collection.BusinessLogicLayer.Util
{
    public class mBase
    {


        public static void LogAudit(Page p, string action, int userId, eStatus s)
        {
            try
            {

                string module = p.Request.RawUrl;
                var ip = RemoteMachine(p);
                var dm = new U_Collection.BusinessLogicLayer.DataLogic.DataMap();

                string winuser = "";
                try
                {
                    winuser = WindowsIdentity.GetCurrent().Name;
                }
                catch (Exception ex)
                {
                    winuser = mSession.Username;
                    string fx, caller;
                    ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                    LogError(string.Format("Failed to get current login username for {0}", mSession.Username), fx, caller);
                }
                  
                

                var a = new DataAccessLayer.Models.AUDITTRAIL
                {
                    AUDITACTION = action,
                    AUDITDATE = DateTime.UtcNow,
                    HASHCODE = ComputeHash(string.Format("{0}||{1}||{2}||", module, action, userId)),// + ip[0] + "||" + ip[1]),
                    IPADDRESS = ip[0],
                    MODULENAME = module,
                    STATUSID = (int)s,
                    USERID = userId,
                    WINDOWSUSER = winuser,
                    WORKSTATION = ip[1]
                };
                dm.addAudit(a);
            }
            catch (Exception ex)
            {
                string fx, caller;
                ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                LogError(string.Format("{0} {1} {2}", ex.Message, mSession.UserId, ex.InnerException), fx, caller);
            }
        }
        public static void LogError(string msg, string fx, string caller, string moreDetails = "")
        {
            try
            {
                if (!msg.Contains("Thread was being aborted."))
                {
                    string sPath = Settings.Default.ErrorLogs;
                    ClearOldLogs(sPath, 10);
                    if (!Directory.Exists(sPath)) Directory.CreateDirectory(sPath);
                    sPath = Path.Combine(sPath, DateTime.Now.ToString("yyyyMMdd") + ".log");
                    var errMsg = string.Format("{0:dd-MMM-yyy HH:mm:ss}: Function: {1}: Being Called By: {2}: Error: {3}{4}", DateTime.Now, fx, caller, msg, moreDetails.Length == 0 ? "" : ": More Details: " + moreDetails);
                    if (!string.IsNullOrWhiteSpace(mSession.Username))
                        errMsg = string.Format("User: {0} {1}", mSession.Username, errMsg);

                    //Get the file for exclusive read/write access
                    using (FileStream fs = new FileStream(sPath, FileMode.OpenOrCreate, FileAccess.ReadWrite))
                    {
                        using (StreamWriter sw = new StreamWriter(fs)) { }
                    }

                    //Error Logging Starts
                    using (FileStream fs = new FileStream(sPath, FileMode.Append, FileAccess.Write))
                    {
                        using (StreamWriter sw = new StreamWriter(fs))
                            sw.WriteLine(errMsg);
                    }
                    ClearOldLogs(sPath, 3);
                }
            }
            catch
            {
            }
        }

        public static void ClearOldLogs(string path, int days)
        {
            try
            {
                var di = new DirectoryInfo(path);
                var itms = di.GetFiles().Where(p => p.LastWriteTime.AddDays(days) < DateTime.Now);
                foreach (var itm in itms)
                    File.Delete(itm.FullName);
            }
            catch
            {
            }
        }

        public static void ErrorFunctions(StackTrace stackTrace, StackFrame stackFrame, out string fx, out string caller)
        {
            fx = stackFrame.GetMethod().Name;
            caller = stackTrace.GetFrame(1).GetMethod().Name;
        }


        public static void ShowMsgBox(Page p, string content, MsgBoxType msgBoxType = MsgBoxType.Info)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine("msgBoxImagePath = 'img/';");
            stringBuilder.AppendLine(string.Format("$.msgBox({{title: '{0}',content: '{1}',type: '{2}', opacity: 0.7}});", (object)"XpressPay", (object)content, (object)msgBoxType.ToString().ToLower()));
            ScriptManager.RegisterClientScriptBlock(p, typeof(Page), Guid.NewGuid().ToString(), stringBuilder.ToString(), true);
        }

        public static void ShowLightBox(Page p, string merchant, string session_id, string amount, string currency, string description, string order_id)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine("Checkout.configure({ merchant: '" + merchant + "', session: { id: '" + session_id + "' }, order: { amount: '" + amount + "', currency: '" + currency + "', description: '" + description + "', id: '" + order_id + "' } });");
            stringBuilder.AppendLine("Checkout.showLightbox();");
            ScriptManager.RegisterClientScriptBlock(p, typeof(Page), Guid.NewGuid().ToString(), stringBuilder.ToString(), true);
        }

        public static void ShowMsgBox(Page p, string content, string title = "XpressPay", MsgBoxType msgBoxType = MsgBoxType.Info)
        {
            var sb = new StringBuilder();
            sb.AppendLine("msgBoxImagePath = 'img/';");
            sb.AppendLine(string.Format("$.msgBox({{title: '{0}',content: '{1}',type: '{2}', opacity: 0.7}});", title, content, msgBoxType.ToString().ToLower()));
            ScriptManager.RegisterClientScriptBlock(p, typeof(Page), Guid.NewGuid().ToString(), sb.ToString(), true);
        }

        public static void ShowConfirm(Page p, string content, string title = "XpressPay")
        {
            var sb = new StringBuilder();
            sb.AppendLine("msgBoxImagePath = 'img/';");
            sb.AppendLine(string.Format("$.msgBox({{ title: '{0}',content: '{1}',type: 'confirm',buttons: [{{ value: 'Yes' }}, {{ value: 'No' }}],", title, content));
            sb.Append("success: function (result) {if (result == 'Yes') {return true;);}}});");
            ScriptManager.RegisterClientScriptBlock(p, typeof(Page), Guid.NewGuid().ToString(), sb.ToString(), true);
        }

        public static string[] RemoteMachine(Page p)
        {
            var d = new string[2];
            try
            {

                d[0] = GetIP4Address(p);
                d[1] = Dns.GetHostEntry(d[0]).HostName;
                
            }
            catch (Exception ex)
            {
                string fx, caller;
                ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                LogError(ex.Message, fx, caller);
                LogError(string.Format("Failed to get computer name for {0}", mSession.Username), fx, caller);
                d[0] = GetIP4Address(p);
                d[1] = mSession.Username;
            }
            return d;
        }

        public static string GetIP4Address(Page p)
        {
            try
            {
                string IP4Address = String.Empty;
                foreach (IPAddress IPA in Dns.GetHostAddresses(p.Request.ServerVariables["REMOTE_ADDR"].ToString()))
                {
                    if (IPA.AddressFamily.ToString() == "InterNetwork")
                    {
                        IP4Address = IPA.ToString();
                        break;
                    }
                }

                if (IP4Address != String.Empty)
                    return IP4Address;

                foreach (IPAddress IPA in Dns.GetHostAddresses(Dns.GetHostName()))
                {
                    if (IPA.AddressFamily.ToString() == "InterNetwork")
                    {
                        IP4Address = IPA.ToString();
                        break;
                    }
                }
                return IP4Address;
            }
            catch (Exception ex)
            {
                string fx, caller;
                ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                LogError(ex.Message, fx, caller);
                return "localhost";
            }

        }

        private static string ComputeHash(string pattern)
        {
            return U_Collection.BusinessLogicLayer.Security.DataLogic.Encrypt(pattern);
        }

        public static void Redirect(string url, string target, string windowFeatures)
        {
            var context = HttpContext.Current;
            if ((string.IsNullOrEmpty(target) || target.Equals("_self", StringComparison.OrdinalIgnoreCase)) && string.IsNullOrEmpty(windowFeatures))
                context.Response.Redirect(url);
            else
            {
                var page = (Page)context.Handler;
                if (page == null)
                    throw new InvalidOperationException("Cannot redirect to new window outside Page context.");
                url = page.ResolveClientUrl(url);
                string script = null;
                if ((!string.IsNullOrEmpty(windowFeatures)))
                    script = "window.open(\"{0}\", \"{1}\", \"{2}\");";
                else
                    script = "window.open(\"{0}\", \"{1}\");";
                script = string.Format(script, url, target, windowFeatures);
                ScriptManager.RegisterStartupScript(page, typeof(Page), "Redirect", script, true);
            }
        }

        public static bool CopyFiles(string source, string dest, ref string response, bool IsMove = false)
        {
            response = "";
            try
            {
                string fileName = "";
                string destFile = "";
                if (!System.IO.Directory.Exists(dest))
                {
                    try
                    {
                        System.IO.Directory.CreateDirectory(dest);
                    }
                    catch
                    {
                        response = "Destination path does not exist!";
                        return false;
                    }
                }
                if (System.IO.Directory.Exists(source))
                {
                    string[] files = System.IO.Directory.GetFiles(source);

                    // Copy the files and overwrite destination files if they already exist. 
                    foreach (string s in files)
                    {
                        // Use static Path methods to extract only the file name from the path.
                        fileName = System.IO.Path.GetFileName(s);
                        destFile = System.IO.Path.Combine(dest, fileName);
                        System.IO.File.Copy(s, destFile, true);
                        //---- Delete the file
                        if (IsMove)
                            System.IO.File.Delete(s);
                    }
                }
                else
                {
                    response = "Source path does not exist!";
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                response = "Error copying files! \n " + ex.Message;
                return false;
            }
        }

    }

    public enum MsgBoxType
    {
        Alert,
        Error,
        Info
    }

    public static class mSession
    {
        public static int UserId
        {
            get
            {
                HttpSessionState session = HttpContext.Current.Session;
                SessionDetail sd = (SessionDetail)session["usersession"] ?? new SessionDetail();
                return sd.UserId;
            }
        }

        public static string Username
        {
            get
            {
                HttpSessionState session = HttpContext.Current.Session;
                SessionDetail sd = (SessionDetail)session["usersession"] ?? new SessionDetail();
                return sd.Username;
            }
        }

        public static string FullNames
        {
            get
            {
                HttpSessionState session = HttpContext.Current.Session;
                SessionDetail sd = (SessionDetail)session["usersession"] ?? new SessionDetail();
                return sd.FullNames;
            }
        }

        public static int ProfileId
        {
            get
            {
                HttpSessionState session = HttpContext.Current.Session;
                SessionDetail sd = (SessionDetail)session["usersession"] ?? new SessionDetail();
                return sd.ProfileId;
            }
        }

        public static string ProfileName
        {
            get
            {
                HttpSessionState session = HttpContext.Current.Session;
                SessionDetail sd = (SessionDetail)session["usersession"] ?? new SessionDetail();
                return sd.ProfileName;
            }
        }

        public static int UserBranchId
        {
            get
            {
                HttpSessionState session = HttpContext.Current.Session;
                SessionDetail sd = (SessionDetail)session["usersession"] ?? new SessionDetail();
                return sd.UserBranchId;
            }
        }

        public static string ClearingCode
        {
            get
            {
                HttpSessionState session = HttpContext.Current.Session;
                SessionDetail sd = (SessionDetail)session["usersession"] ?? new SessionDetail();
                return sd.ClearingCode;
            }
        }
        public static string UserBranch
        {
            get
            {
                HttpSessionState session = HttpContext.Current.Session;
                SessionDetail sd = (SessionDetail)session["usersession"] ?? new SessionDetail();
                return sd.UserBranch;
            }
        }



        public static int UserBankId
        {
            get
            {
                HttpSessionState session = HttpContext.Current.Session;
                SessionDetail sd = (SessionDetail)session["usersession"] ?? new SessionDetail();
                return sd.UserBankId;
            }
        }

        public static string UserBankCode
        {
            get
            {
                HttpSessionState session = HttpContext.Current.Session;
                SessionDetail sd = (SessionDetail)session["usersession"] ?? new SessionDetail();
                return sd.UserBankCode;
            }
        }

        public static string UserBranchCode
        {
            get
            {
                HttpSessionState session = HttpContext.Current.Session;
                SessionDetail sd = (SessionDetail)session["usersession"] ?? new SessionDetail();
                return sd.UserBranchCode;
            }
        }

        public static string UserBank
        {
            get
            {
                HttpSessionState session = HttpContext.Current.Session;
                SessionDetail sd = (SessionDetail)session["usersession"] ?? new SessionDetail();
                return sd.UserBank;
            }
        }

        public static string SOLID
        {
            get
            {
                HttpSessionState session = HttpContext.Current.Session;
                SessionDetail sd = (SessionDetail)session["usersession"] ?? new SessionDetail();
                return sd.SOLID;
            }
        }


        public static DateTime LcyDate
        {
            get
            {
                HttpSessionState session = HttpContext.Current.Session;
                SessionDetail sd = (SessionDetail)session["usersession"] ?? new SessionDetail();
                return sd.LcyDate;
            }
        }


    }
}