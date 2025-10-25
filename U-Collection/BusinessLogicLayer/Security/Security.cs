using System;
using System.Configuration;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Xml;

namespace U_Collection.BusinessLogicLayer.Security
{
    public class UraDigitalSign
    {
        public void SignXml(string xmlfullfilename, X509Certificate2 x509Cert_2)
        {
            try
            {
                if (x509Cert_2 == null)
                {
                    throw new Exception("Certificate x509Cert_2 can not be null");
                }
                var privateKey = (RSACryptoServiceProvider)x509Cert_2.PrivateKey;
                var xmlDoc = new XmlDocument
                { PreserveWhitespace = true
                };
                xmlDoc.Load(xmlfullfilename);
                SignXml(xmlDoc, privateKey);
                xmlDoc.Save(xmlfullfilename);
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
        }

        private void SignXml(XmlDocument xmlDoc, RSA Key)
        {
            if (xmlDoc == null)
            {
                throw new ArgumentException("xmlDoc");
            }
            if (Key == null)
            {
                throw new ArgumentException("Key");
            }
            var xml = new SignedXml(xmlDoc)
            { SigningKey = Key
            };
            var reference = new Reference
            { Uri = string.Empty };
            var transform = new XmlDsigEnvelopedSignatureTransform();
            reference.AddTransform(transform);
            xml.AddReference(reference);
            xml.ComputeSignature();
            var node = xml.GetXml();
            xmlDoc.DocumentElement.AppendChild(xmlDoc.ImportNode(node, true));
        }
    }


    public class X509Security
    {
        private static string pfx_path = string.Empty;
        private static string pfx_pass = string.Empty;

        private static string cer_path = string.Empty;


        public static string Encrypt(string toEncrypt )
        {
            string str2;

            try
            {
                var x509Cert_2 = new X509Certificate2(cer_path);
                if (x509Cert_2 == null)
                {
                    throw new Exception("Certificate x509Cert_2 can not be null");
                }
                var bytes = Encoding.ASCII.GetBytes(toEncrypt.Trim());
                var key = (RSACryptoServiceProvider)x509Cert_2.PublicKey.Key;
                str2 = Convert.ToBase64String(key.Encrypt(bytes, false));
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
            return str2;
        }

        public static string Decrypt(string toDecrypt)
        {
            string result = null;
            try
            {
                var x509Cert_2 = new X509Certificate2(pfx_path, pfx_pass);
                if (x509Cert_2 == null)
                {
                    throw new Exception("Certificate x509Cert_2 can not be null");
                }
                var privatekey = (RSACryptoServiceProvider)x509Cert_2.PrivateKey;
                var plainData = privatekey.Decrypt(Convert.FromBase64String(toDecrypt), false);
                result = Encoding.UTF8.GetString(plainData);
            }
            catch (Exception exe)
            {
                throw new Exception(exe.Message);
            }
            return result;
        }
    }



    public class DataLogic
    {
        public static void ResponseLogs(string Msg)
        {
            try
            {
                var spath = string.Empty;
                if (Directory.Exists(spath) != true)
                {
                    Directory.CreateDirectory(spath);
                }
                var Mydate = Convert.ToString(DateTime.Now.ToString("ddMMyyyy"));
                var MyError = spath + "/" + Mydate;
                var fs = new FileStream(MyError, FileMode.Append);
                var wt = new StreamWriter(fs);
                wt.WriteLine(Msg);
                wt.Close();
            }

            catch (Exception ex)
            {
                ResponseLogs("Error in Function LogErrors " + ex);
            }
        }




        public static void ErrorLogs(string Msg)
        {
            try
            {
                var spath = string.Empty;
                if (Directory.Exists(spath) != true)
                {
                    Directory.CreateDirectory(spath);
                }
                var LogTime = (DateTime.Now.Hour + ":" + DateTime.Now.Minute).ToString() + " - ";
                var Mydate = Convert.ToString(DateTime.Now.ToString("ddMMyyyy"));
                var MyError = spath + "/" + Mydate;
                var fs = new FileStream(MyError + ".err", FileMode.Append);
                var wt = new StreamWriter(fs);
                wt.WriteLine(LogTime + Msg);
                wt.Close();
            }

            catch (Exception ex)
            {
                ErrorLogs("Error in Function LogErrors " + ex);
            }
        }




        public static string Encrypt(string toEncrypt)
        {
            byte[] keyArray;
            var toEncryptArray = UTF8Encoding.UTF8.GetBytes(toEncrypt);

            var settingsReader = new AppSettingsReader();

            var key = "mKey";

            var hashmd5 = new MD5CryptoServiceProvider();
            keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
            hashmd5.Clear();
            var tdes = new TripleDESCryptoServiceProvider();
            tdes.Key = keyArray;
            tdes.Mode = CipherMode.ECB;
            tdes.Padding = PaddingMode.PKCS7;

            var cTransform = tdes.CreateEncryptor();
            var resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            tdes.Clear();
            return Convert.ToBase64String(resultArray, 0, resultArray.Length);
        }

        public class Crypto
        {
            public Crypto()
            {
                var key = "mKey";
                TripleDes.Key = TruncateHash(key, TripleDes.KeySize / 8);
                TripleDes.IV = TruncateHash(string.Empty, TripleDes.BlockSize / 8);
            }



            /// <summary>
            /// Computes a SHA256 hash code for the string parameter provided.
            /// </summary>
            /// <param name="Message">The string for which a SHA256 hash code is to be generated.</param>
            /// <returns>Returns a SHA256 hash code for the string parameter provided.</returns>
            public string SHA256Managed(string Message)
            {
                SHA256 sha256 = new SHA256Managed();
                var sha256Bytes = Encoding.Default.GetBytes(Message);
                var cryString = sha256.ComputeHash(sha256Bytes);
                var sha256Str = string.Empty;
                for (var i = 0; i < cryString.Length; i++)
                {
                    sha256Str += cryString[i].ToString("x");
                }
                return sha256Str;
            }
            public static string SHA1Hash(string Message)
            {
                var sha1 =  SHA1.Create();
                var sha1Bytes = Encoding.Default.GetBytes(Message);
                var cryString = sha1.ComputeHash(sha1Bytes);
                var sha1Str = string.Empty;
                for (var i = 0; i < cryString.Length; i++)
                {
                    sha1Str += cryString[i].ToString("x");
                }
                return sha1Str;
            }



            /// <summary>
            /// Performs a TrippleDES encryption on the provided string.
            /// </summary>
            /// <param name="Message">The string parameter for which a TrippleDES encryption will be returned.</param>
            /// <param name="Passphrase">The optional string key to be used in TrippleDES encryption.</param>
            /// <returns>Returns the TrippleDES representation of the provided string.</returns>
            public static string EncryptString(string Message)
            {
                try
                {
                    var Passphrase = "mKey";
                    byte[] Results;
                    var UTF8 = new System.Text.UTF8Encoding();



                    var HashProvider = new MD5CryptoServiceProvider();
                    var TDESKey = HashProvider.ComputeHash(UTF8.GetBytes(Passphrase));


                    var TDESAlgorithm = new TripleDESCryptoServiceProvider();


                    TDESAlgorithm.Key = TDESKey;
                    TDESAlgorithm.Mode = CipherMode.ECB;
                    TDESAlgorithm.Padding = PaddingMode.PKCS7;


                    var DataToEncrypt = UTF8.GetBytes(Message);


                    try
                    {
                        var Encryptor = TDESAlgorithm.CreateEncryptor();
                        Results = Encryptor.TransformFinalBlock(DataToEncrypt, 0, DataToEncrypt.Length);
                    }
                    finally
                    {
                        TDESAlgorithm.Clear();
                        HashProvider.Clear();
                    }


                    return Convert.ToBase64String(Results);
                }
                catch
                {
                    return string.Empty;
                }
            }

            /// <summary>
            /// Performs a TrippleDES decryption on the provided encrypted string.
            /// </summary>
            /// <param name="Message">The TrippleDES string parameter for which a decryption will be returned.</param>
            /// <param name="Passphrase">The optional string key to be used in TrippleDES decryption.</param>
            /// <returns>Returns the plain text of the TrippleDES string provided.</returns>
            public static string DecryptString(string Message)
            {
                try
                {
                    var Passphrase = "mKey";
                    byte[] Results;
                    var UTF8 = new System.Text.UTF8Encoding();



                    var HashProvider = new MD5CryptoServiceProvider();
                    var TDESKey = HashProvider.ComputeHash(UTF8.GetBytes(Passphrase));


                    var TDESAlgorithm = new TripleDESCryptoServiceProvider();


                    TDESAlgorithm.Key = TDESKey;
                    TDESAlgorithm.Mode = CipherMode.ECB;
                    TDESAlgorithm.Padding = PaddingMode.PKCS7;


                    var DataToDecrypt = Convert.FromBase64String(Message);


                    try
                    {
                        var Decryptor = TDESAlgorithm.CreateDecryptor();
                        Results = Decryptor.TransformFinalBlock(DataToDecrypt, 0, DataToDecrypt.Length);
                    }
                    finally
                    {
                        TDESAlgorithm.Clear();
                        HashProvider.Clear();
                    }


                    return UTF8.GetString(Results);
                }
                catch
                {
                    return string.Empty;
                }
            }

            private TripleDESCryptoServiceProvider TripleDes = new TripleDESCryptoServiceProvider();
            private byte[] TruncateHash(string key, int length)
            {
                var sha1 = new SHA1CryptoServiceProvider();


                var keyBytes = System.Text.Encoding.Unicode.GetBytes(key);
                var hash = sha1.ComputeHash(keyBytes);


                Array.Resize(ref hash, length);
                return hash;
            }

            public string EncryptData(string Plaintext)
            {
                try
                {
                    var plaintextBytes = System.Text.Encoding.Unicode.GetBytes(Plaintext);


                    var ms = new System.IO.MemoryStream();

                    var encStream = new CryptoStream(ms, TripleDes.CreateEncryptor(), System.Security.Cryptography.CryptoStreamMode.Write);


                    encStream.Write(plaintextBytes, 0, plaintextBytes.Length);
                    encStream.FlushFinalBlock();


                    return Convert.ToBase64String(ms.ToArray());
                }
                catch
                {
                    return string.Empty;
                }
            }

            public string DecryptData(string encryptedtext)
            {
                var encryptedBytes = Convert.FromBase64String(encryptedtext);


                var ms = new System.IO.MemoryStream();

                var decStream = new CryptoStream(ms, TripleDes.CreateDecryptor(), System.Security.Cryptography.CryptoStreamMode.Write);


                decStream.Write(encryptedBytes, 0, encryptedBytes.Length);
                decStream.FlushFinalBlock();


                return System.Text.Encoding.Unicode.GetString(ms.ToArray());
            }



            /// <summary>
            /// Computes an MD5 hash code for the string parameter provided.
            /// </summary>
            /// <param name="Message">The string for which an MD5 hash code is to be generated.</param>
            /// <returns>Returns an MD5 hash code for the string parameter provided.</returns>
            public static string MD5Hash(string Message)
            {
                var md5Hasher = MD5.Create();


                var data = md5Hasher.ComputeHash(Encoding.Default.GetBytes(Message));


                var sBuilder = new StringBuilder();


                for (var i = 0; i < data.Length; i++)
                {
                    sBuilder.Append(data[i].ToString("x2"));
                }
                return sBuilder.ToString();
            }

            /// <summary>
            /// Verifies a generated MD5 hash against the input.
            /// </summary>
            /// <param name="input">The input string.</param>
            /// <param name="hash">The input string's MD5 hash</param>
            /// <returns>Return true if the MD5 checks out, false otherwise.</returns>
            private static bool verifyMd5Hash(string input, string hash)
            {
                var hashOfInput = MD5Hash(input);


                var comparer = StringComparer.OrdinalIgnoreCase;
                if (0 == comparer.Compare(hashOfInput, hash))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }


        public static string Decrypt(string cipherString)
        {
            byte[] keyArray;
            var toEncryptArray = Convert.FromBase64String(cipherString);

            var settingsReader = new AppSettingsReader();

            var key = "mKey";
            var hashmd5 = new MD5CryptoServiceProvider();
            keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
            hashmd5.Clear();
            var tdes = new TripleDESCryptoServiceProvider();
            tdes.Key = keyArray;
            tdes.Mode = CipherMode.ECB;
            tdes.Padding = PaddingMode.PKCS7;

            var cTransform = tdes.CreateDecryptor();
            var resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);

            tdes.Clear();
            tdes.Clear();
            return UTF8Encoding.UTF8.GetString(resultArray);
        }
    }
}
