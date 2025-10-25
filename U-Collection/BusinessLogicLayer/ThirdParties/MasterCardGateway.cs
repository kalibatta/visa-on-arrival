using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Web.Script.Serialization;

namespace U_Collection.BusinessLogicLayer.ThirdParties
{

    public class MasterCardConnector
    {
        private Merchant _merchant;

        public MasterCardConnector(Merchant merchant)
        {
            this._merchant = merchant;
        }

        public string CreateCheckOutSession(string JsonData)
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            string str = string.Empty;
            ServicePointManager.ServerCertificateValidationCallback += (RemoteCertificateValidationCallback)((sender, certificate, chain, sslPolicyErrors) =>
            {
                if (this._merchant.IgnoreSslErrors)
                    return true;
                return sslPolicyErrors == SslPolicyErrors.None;
            });
            if (this._merchant.UseProxy)
            {
                WebProxy webProxy = new WebProxy(this._merchant.ProxyHost, true);
                if (!string.IsNullOrEmpty(this._merchant.ProxyUser))
                    webProxy.Credentials = !string.IsNullOrEmpty(this._merchant.ProxyDomain) ? (ICredentials)new NetworkCredential(this._merchant.ProxyUser, this._merchant.ProxyPassword, this._merchant.ProxyDomain) : (ICredentials)new NetworkCredential(this._merchant.ProxyUser, this._merchant.ProxyPassword);
                WebRequest.DefaultWebProxy = (IWebProxy)webProxy;
            }
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append(this._merchant.GatewayUrl.Trim());
            stringBuilder.Append("version/");
            stringBuilder.Append(this._merchant.Version.Trim());
            stringBuilder.Append("/merchant/");
            stringBuilder.Append(this._merchant.MerchantId.Trim());
            stringBuilder.Append("/session");
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            HttpWebRequest httpWebRequest = WebRequest.Create(stringBuilder.ToString()) as HttpWebRequest;
            httpWebRequest.Method = "POST";
            httpWebRequest.ContentType = "application/json; charset=iso-8859-1";
            string base64String = Convert.ToBase64String(Encoding.ASCII.GetBytes(this._merchant.Username + ":" + this._merchant.Password));
            httpWebRequest.Headers.Add("Authorization", "Basic " + base64String);
            byte[] buffer = Encoding.Convert(Encoding.UTF8, Encoding.GetEncoding("iso-8859-1"), Encoding.UTF8.GetBytes(JsonData));
            httpWebRequest.ContentLength = (long)buffer.Length;
            httpWebRequest.ServicePoint.Expect100Continue = false;
            try
            {
                using (Stream requestStream = httpWebRequest.GetRequestStream())
                    requestStream.Write(buffer, 0, buffer.Length);
                try
                {
                    using (HttpWebResponse response = httpWebRequest.GetResponse() as HttpWebResponse)
                        str = new StreamReader(response.GetResponseStream(), Encoding.GetEncoding("iso-8859-1")).ReadToEnd();
                }
                catch (WebException ex)
                {
                    str = new StreamReader(ex.Response.GetResponseStream(), Encoding.GetEncoding("iso-8859-1")).ReadToEnd();
                }
                return str;
            }
            catch (Exception ex)
            {
                return ex.Message + "\n\naddress:\n" + httpWebRequest.Address.ToString() + "\n\nheader:\n" + httpWebRequest.Headers.ToString() + "data submitted:\n" + JsonData;
            }
        }

        public string RetriveOrder(string OrderId)
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            string str = string.Empty;
            ServicePointManager.ServerCertificateValidationCallback += (RemoteCertificateValidationCallback)((sender, certificate, chain, sslPolicyErrors) =>
            {
                if (this._merchant.IgnoreSslErrors)
                    return true;
                return sslPolicyErrors == SslPolicyErrors.None;
            });
            if (this._merchant.UseProxy)
            {
                WebProxy webProxy = new WebProxy(this._merchant.ProxyHost, true);
                if (!string.IsNullOrEmpty(this._merchant.ProxyUser))
                    webProxy.Credentials = !string.IsNullOrEmpty(this._merchant.ProxyDomain) ? (ICredentials)new NetworkCredential(this._merchant.ProxyUser, this._merchant.ProxyPassword, this._merchant.ProxyDomain) : (ICredentials)new NetworkCredential(this._merchant.ProxyUser, this._merchant.ProxyPassword);
                WebRequest.DefaultWebProxy = (IWebProxy)webProxy;
            }
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append(this._merchant.GatewayUrl.Trim());
            stringBuilder.Append("version/");
            stringBuilder.Append(this._merchant.Version.Trim());
            stringBuilder.Append("/merchant/");
            stringBuilder.Append(this._merchant.MerchantId.Trim());
            stringBuilder.Append("/order/");
            stringBuilder.Append(OrderId.Trim());
            HttpWebRequest httpWebRequest = WebRequest.Create(stringBuilder.ToString()) as HttpWebRequest;
            httpWebRequest.Method = "GET";
            httpWebRequest.ContentType = "application/json; charset=iso-8859-1";
            string base64String = Convert.ToBase64String(Encoding.ASCII.GetBytes(this._merchant.Username + ":" + this._merchant.Password));
            httpWebRequest.Headers.Add("Authorization", "Basic " + base64String);
            httpWebRequest.ServicePoint.Expect100Continue = false;
            try
            {
                try
                {
                    using (HttpWebResponse response = httpWebRequest.GetResponse() as HttpWebResponse)
                        str = new StreamReader(response.GetResponseStream(), Encoding.GetEncoding("iso-8859-1")).ReadToEnd();
                }
                catch (WebException ex)
                {
                    str = new StreamReader(ex.Response.GetResponseStream(), Encoding.GetEncoding("iso-8859-1")).ReadToEnd();
                }
                return str;
            }
            catch (Exception ex)
            {
                return ex.Message + "\n\naddress:\n" + httpWebRequest.Address.ToString() + "\n\nheader:\n" + httpWebRequest.Headers.ToString();
            }
        }

        public string RetriveSession(string sessionId)
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            string str = string.Empty;
            ServicePointManager.ServerCertificateValidationCallback += (RemoteCertificateValidationCallback)((sender, certificate, chain, sslPolicyErrors) =>
            {
                if (this._merchant.IgnoreSslErrors)
                    return true;
                return sslPolicyErrors == SslPolicyErrors.None;
            });
            if (this._merchant.UseProxy)
            {
                WebProxy webProxy = new WebProxy(this._merchant.ProxyHost, true);
                if (!string.IsNullOrEmpty(this._merchant.ProxyUser))
                    webProxy.Credentials = !string.IsNullOrEmpty(this._merchant.ProxyDomain) ? (ICredentials)new NetworkCredential(this._merchant.ProxyUser, this._merchant.ProxyPassword, this._merchant.ProxyDomain) : (ICredentials)new NetworkCredential(this._merchant.ProxyUser, this._merchant.ProxyPassword);
                WebRequest.DefaultWebProxy = (IWebProxy)webProxy;
            }
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append(this._merchant.GatewayUrl.Trim());
            stringBuilder.Append("version/");
            stringBuilder.Append(this._merchant.Version.Trim());
            stringBuilder.Append("/merchant/");
            stringBuilder.Append(this._merchant.MerchantId.Trim());
            stringBuilder.Append("/session/");
            stringBuilder.Append(sessionId.Trim());
            HttpWebRequest httpWebRequest = WebRequest.Create(stringBuilder.ToString()) as HttpWebRequest;
            httpWebRequest.Method = "GET";
            httpWebRequest.ContentType = "application/json; charset=iso-8859-1";
            string base64String = Convert.ToBase64String(Encoding.ASCII.GetBytes(this._merchant.Username + ":" + this._merchant.Password));
            httpWebRequest.Headers.Add("Authorization", "Basic " + base64String);
            httpWebRequest.ServicePoint.Expect100Continue = false;
            try
            {
                try
                {
                    using (HttpWebResponse response = httpWebRequest.GetResponse() as HttpWebResponse)
                        str = new StreamReader(response.GetResponseStream(), Encoding.GetEncoding("iso-8859-1")).ReadToEnd();
                }
                catch (WebException ex)
                {
                    str = new StreamReader(ex.Response.GetResponseStream(), Encoding.GetEncoding("iso-8859-1")).ReadToEnd();
                }
                return str;
            }
            catch (Exception ex)
            {
                return ex.Message + "\n\naddress:\n" + httpWebRequest.Address.ToString() + "\n\nheader:\n" + httpWebRequest.Headers.ToString();
            }
        }
    }


    public class Merchant
    {
        public bool Debug { get; set; }

        public bool UseSsl { get; set; }

        public bool IgnoreSslErrors { get; set; }

        public string GatewayHost { get; set; }

        public string Version { get; set; }

        public string GatewayUrl { get; set; }

        public string JSCheckOutUrl { get; set; }

        public bool UseProxy { get; set; }

        public string ProxyHost { get; set; }

        public string ProxyUser { get; set; }

        public string ProxyPassword { get; set; }

        public string ProxyDomain { get; set; }

        public string MerchantId { get; set; }

        public string Password { get; set; }

        public string Username { get; set; }

        public Merchant()
        {
            KeyValueConfigurationCollection settings = WebConfigurationManager.OpenWebConfiguration("~/").AppSettings.CurrentConfiguration.AppSettings.Settings;
            this.Debug = Convert.ToBoolean(settings[nameof(Debug)].Value);
            this.UseSsl = Convert.ToBoolean(settings["UseSSL"].Value);
            this.IgnoreSslErrors = Convert.ToBoolean(settings[nameof(IgnoreSslErrors)].Value);
            this.GatewayUrl = this.GatewayHost = settings[nameof(GatewayHost)].Value;
            this.Version = settings[nameof(Version)].Value;
            this.JSCheckOutUrl = string.Format(settings["checkOutUrl"].Value, this.Version);
            this.UseProxy = Convert.ToBoolean(settings[nameof(UseProxy)].Value);
            this.ProxyHost = settings[nameof(ProxyHost)].Value;
            this.ProxyUser = settings[nameof(ProxyUser)].Value;
            this.ProxyPassword = settings[nameof(ProxyPassword)].Value;
            this.ProxyDomain = settings[nameof(ProxyDomain)].Value;
            this.MerchantId = settings[nameof(MerchantId)].Value;
            this.Username = settings[nameof(Username)].Value;
            this.Password = U_Collection.BusinessLogicLayer.Security.DataLogic.Decrypt(settings[nameof(Password)].Value);
        }
    }

    public class Json
    {
        public static string BuildJsonFromNVC(NameValueCollection nvc)
        {
            Dictionary<string, object> dictionary1 = new Dictionary<string, object>();
            foreach (string index1 in (NameObjectCollectionBase)nvc)
            {
                string[] strArray = index1.Split('.');
                int length = strArray.Length;
                Dictionary<string, object> dictionary2 = dictionary1;
                for (int index2 = 0; index2 < length; ++index2)
                {
                    string key = strArray[index2];
                    if (index2 == length - 1)
                    {
                        dictionary2.Add(key, (object)nvc[index1]);
                    }
                    else
                    {
                        if (!dictionary2.ContainsKey(key))
                            dictionary2.Add(key, (object)new Dictionary<string, object>());
                        dictionary2 = (Dictionary<string, object>)dictionary2[key];
                    }
                }
            }
            return new JavaScriptSerializer().Serialize((object)dictionary1);
        }

        public static NameValueCollection BuildNVCFromJson(string json)
        {
            return Json.TraverseDictionary("", new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(json));
        }

        private static NameValueCollection TraverseDictionary(
          string path,
          Dictionary<string, object> dict)
        {
            NameValueCollection nameValueCollection = new NameValueCollection();
            foreach (KeyValuePair<string, object> keyValuePair in dict)
            {
                if (keyValuePair.Value is Dictionary<string, object>)
                    nameValueCollection.Add(Json.TraverseDictionary(path + keyValuePair.Key + ".", (Dictionary<string, object>)keyValuePair.Value));
                else if (keyValuePair.Value is ICollection)
                {
                    int num = 0;
                    foreach (object obj in (IEnumerable)keyValuePair.Value)
                    {
                        if (obj is Dictionary<string, object>)
                            nameValueCollection.Add(Json.TraverseDictionary(path + "." + keyValuePair.Key + "[" + (object)num + "]", (Dictionary<string, object>)obj));
                        else
                            nameValueCollection.Add(path + keyValuePair.Key, keyValuePair.Value.ToString());
                        ++num;
                    }
                }
                else
                    nameValueCollection.Add(path + keyValuePair.Key, keyValuePair.Value.ToString());
            }
            return nameValueCollection;
        }
    }


}