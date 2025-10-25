using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using CrystalDecisions.CrystalReports.Engine;
using System.IO;
using System.Diagnostics;
using U_Collection.DataAccessLayer.Models;
using U_Collection.DataAccessLayer;
using U_Collection.BusinessLogicLayer.DataLogic;
using CrystalDecisions.Shared;
using System.Web;

namespace U_Collection.BusinessLogicLayer.Util
{


    public class ReportEngine
    {
        private readonly string _rptPath = HttpContext.Current.Server.MapPath("~/rpt");
        private readonly string _logo = HttpContext.Current.Server.MapPath("~/img/report.png");

        public string tenantcode { get; set; }

        public string recieptno { get; set; }

        public string reference { get; set; }

        public DateTime minDate { get; set; }

        public DateTime maxDate { get; set; }

        public Decimal minAmount { get; set; }

        public Decimal maxAmount { get; set; }

        public string custName { get; set; }

        public string custPhone { get; set; }

        public int user { get; set; }

        public string MyBank { get; set; }

        public string UserName { get; set; }

        public string ReportsDir { get; set; }

        public string SearchText { get; set; }
        public int branchId { get; set; }
        public REPORT report { get; set; }

        public byte[] ReportLogo { get; set; }

        public ReportEngine()
        {
            if (Directory.Exists(this._rptPath))
                return;
            Directory.CreateDirectory(this._rptPath);
        }

        private string ReportFilters(DataTable dt)
        {
            string str1 = "";
            if (!string.IsNullOrEmpty(this.tenantcode))
            {
                if (this.HasColumn(dt, "TENANTCODE"))
                    str1 += string.Format(" AND TENANTCODE = '{0}'", (object)this.tenantcode);
                else if (this.HasColumn(dt, "PRN"))
                {
                    string str2 = str1 + string.Format(" AND ( PRN = '{0}' ", (object)this.tenantcode);
                    if (this.HasColumn(dt, "PASSPORTNO"))
                        str2 += string.Format(" OR PASSPORTNO = '{0}'", (object)this.tenantcode);
                    str1 = str2 + " )";
                }
            }
            if (!string.IsNullOrEmpty(this.custName) && this.HasColumn(dt, "CUSTNAME"))
                str1 += string.Format(" AND CUSTNAME LIKE '%{0}%'", (object)this.custName);
            if (!string.IsNullOrEmpty(this.custPhone) && this.HasColumn(dt, "PHONE"))
                str1 += string.Format(" AND PHONE LIKE '%{0}%'", (object)this.custPhone);
            if (!string.IsNullOrEmpty(this.reference) && this.HasColumn(dt, "REFERENCE"))
                str1 += string.Format(" AND REFERENCE LIKE '%{0}%'", (object)this.reference);
            if (!string.IsNullOrEmpty(this.recieptno) && this.HasColumn(dt, "RECEIPTNO"))
                str1 += string.Format(" AND RECEIPTNO LIKE '%{0}%'", (object)this.recieptno);
            if (this.user > 0)
            {
                if (this.HasColumn(dt, "MAKER"))
                    str1 = str1 + " AND MAKER = " + (object)this.user;
                else if (this.HasColumn(dt, "USERID"))
                    str1 = str1 + " AND USERID = " + (object)this.user;
            }

            if (!string.IsNullOrEmpty(this.SearchText) && this.HasColumn(dt, "AUDITACTION"))
            {
               str1 = str1 + " AND AUDITACTION LIKE '% " + this.SearchText.Trim() + "%' ";
            }

            if (this.branchId > 0)
            {

                if (this.HasColumn(dt, "BRANCHID"))
                    str1 = str1 + " AND BRANCHID = " + this.branchId;
            }


            if (this.minAmount <= this.maxAmount && this.HasColumn(dt, "AMOUNT"))
                str1 += string.Format(" AND (AMOUNT BETWEEN {0} AND {1})", (object)this.minAmount, (object)this.maxAmount);
            if (this.minDate.ToShortDateString() != this.maxDate.ToShortDateString() && this.HasColumn(dt, "BACKUPDATE"))
                str1 += string.Format(" AND (CAST(BACKUPDATE AS DATE) BETWEEN '{0:yyyy-MM-dd}' AND '{1:yyyy-MM-dd}')", (object)this.minDate, (object)this.maxDate);
            return str1;
        }

        private bool HasColumn(DataTable dt, string colName)
        {
            if (dt == null)
                return true;
            return dt.Columns.Contains(colName.ToUpper());
        }

        private void ClearOldReport()
        {
            try
            {
                foreach (FileSystemInfo fileSystemInfo in ((IEnumerable<FileInfo>)new DirectoryInfo(this._rptPath).GetFiles()).Where<FileInfo>((Func<FileInfo, bool>)(p => p.LastWriteTime.AddMinutes(15.0) < DateTime.Now)))
                    File.Delete(fileSystemInfo.FullName);
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
            }
        }

        public DataTable ReportData(string filter = "")
        {
            try
            {
                try
                {
                    this.ClearOldReport();
                }
                catch
                {
                }
                string str1 = string.IsNullOrWhiteSpace(this.report.REPORTFILTER) ? "" : " WHERE " + this.report.REPORTFILTER;
                if (!string.IsNullOrWhiteSpace(filter))
                    str1 = str1 + (string.IsNullOrWhiteSpace(str1) ? " WHERE " : " AND ") + filter;
                DataAccess dataAccess = new DataAccess();
                string str2 = this.ReportFilters(dataAccess.ExecuteQuery("SELECT TOP 0 * FROM " + this.report.REPORTVIEW));
                if (!string.IsNullOrWhiteSpace(str2))
                    str1 += string.IsNullOrWhiteSpace(str1) ? " WHERE " + str2.Substring(4) : str2;
                return dataAccess.ExecuteQuery(string.Format("SELECT {0} FROM {1}{2}", (object)this.report.DISPLAYFIELDS, (object)this.report.REPORTVIEW, (object)str1));
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
                return new DataTable();
            }
        }

        public string ExportReport(string outName, string path, DataTable data = null)
        {
            try
            {
                string filename = Path.Combine(HttpContext.Current.Server.MapPath("~/Reports"), path);
                string path2 = string.Format("{0}.pdf", (object)outName);
                string fileName = Path.Combine(this._rptPath, path2);
                ReportDocument reportDocument = new ReportDocument();
                reportDocument.Load(filename);
                if (data.Rows.Count == 0)
                    return (string)null;
                reportDocument.SetDataSource(data);
                reportDocument.ExportToDisk(ExportFormatType.PortableDocFormat, fileName);
                return "~/rpt/" + path2;
            }
            catch (Exception ex)
            {
                return (string)null;
            }
        }

        public string WriteCrystalReport(int type, DataTable data = null)
        {
            try
            {
                string filename = Path.Combine(this.ReportsDir, this.report.REPORTFILENAME);
                string path2 = Guid.NewGuid().ToString().ToUpper().Replace("-", "") + (type == 0 ? ".pdf" : ".xls");
                string fileName = Path.Combine(this._rptPath, path2);
                ReportDocument rpt = new ReportDocument();
                rpt.Load(filename);
                this.LoadSubreports(ref rpt);
                if ((data == null ? this.ReportData("") : data).Rows.Count == 0)
                    return (string)null;
                rpt.SetDataSource(data);
                rpt.ExportToDisk(type == 0 ? ExportFormatType.PortableDocFormat : ExportFormatType.ExcelWorkbook, fileName);
                return "~/rpt/" + path2;
            }
            catch (Exception ex)
            {
                return (string)null;
            }
        }

        private void LoadSubreports(ref ReportDocument rpt)
        {
            if (rpt.Subreports.Count == 0)
                return;
            cReportHeader cReportHeader = new cReportHeader()
            {
                Title = this.report.REPORTNAME,
                ClientName = this.MyBank,
                User = this.UserName,
                DateFrom = this.minDate.ToString("MMM-dd-yyyy"),
                DateTo = this.maxDate.ToString("MMM-dd-yyyy")
            };
            if (File.Exists(this._logo))
            {
                byte[] numArray = this.LoadImage(this._logo);
                cReportHeader.Logo = numArray;
            }
            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("Report");
            dataTable.Columns.Add("Bank");
            dataTable.Columns.Add("User");
            dataTable.Columns.Add("FromDate");
            dataTable.Columns.Add("ToDate");
            dataTable.Columns.Add("Logo", Type.GetType("System.Byte[]"));
            dataTable.Rows.Add((object)cReportHeader.Title, (object)cReportHeader.ClientName, (object)cReportHeader.User, (object)cReportHeader.DateFrom, (object)cReportHeader.DateTo, (object)cReportHeader.Logo);
            if (rpt.Subreports.Count <= 0)
                return;
            Path.Combine(this.ReportsDir, "Header.rpt");
            rpt.Subreports[0].SetDataSource(dataTable);
        }

        private byte[] LoadImage(string FilePath)
        {
            try
            {
                FileStream fileStream = new FileStream(FilePath, FileMode.Open, FileAccess.Read);
                byte[] buffer = new byte[fileStream.Length];
                fileStream.Read(buffer, 0, Convert.ToInt32(fileStream.Length));
                fileStream.Close();
                return buffer;
            }
            catch (Exception ex)
            {
                return (byte[])null;
            }
        }
    }
    public class cReportHeader
    {
        public byte[] Logo { get; set; }

        public string Title { get; set; }

        public string ClientName { get; set; }

        public string User { get; set; }

        public string DateFrom { get; set; }

        public string DateTo { get; set; }
    }
}