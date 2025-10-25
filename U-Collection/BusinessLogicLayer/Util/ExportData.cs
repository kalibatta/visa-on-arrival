using System.Data;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.html.simpleparser;
using NPOI.HSSF.UserModel;

namespace U_Collection.BusinessLogicLayer.Util
{
    public class ExportData
    {

        public static void ExportToWord(DataTable dt,string FileName, Page r)
        { 
             
            GridView gv = new GridView();
            gv.AllowPaging = false;
            gv.DataSource = dt;
            gv.DataBind();

            r.Response.Clear();
            r.Response.Buffer = true;
            r.Response.AddHeader("content-disposition", string.Format("attachment;filename={0}.doc", FileName));
            r.Response.Charset = "";
            r.Response.ContentType = "application/vnd.ms-word ";
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            gv.RenderControl(hw);
            r.Response.Output.Write(sw.ToString());
            r.Response.Flush();
            r.Response.End();
        }


        public static void ExportToExcel(DataTable dt,string FileName, Page r)
        {

            Stream str = RenderDataTableToExcel(dt);
            byte[] buf = new byte[str.Length];   

            str.Read(buf, 0, buf.Length);
            r.Response.AddHeader("Content-Disposition", string.Format("attachment; filename={0}.xls", FileName));
            r.Response.AddHeader("Content-Length", str.Length.ToString());
            r.Response.ContentType = "application/octet-stream";
            r.Response.OutputStream.Write(buf, 0, buf.Length);
            r.Response.End(); 
        }

        public static void ExportToPDF(DataTable dt, string FileName, Page r)
        { 

            GridView gv = new GridView();
            gv.AllowPaging = false;
            gv.Width = new Unit("100%");
            gv.DataSource = dt;
            gv.DataBind();

            r.Response.ContentType = "application/pdf";
            r.Response.AddHeader("content-disposition", string.Format("attachment;filename={0}.pdf", FileName));
            r.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            gv.RenderControl(hw);
            StringReader sr = new StringReader(sw.ToString());
            Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 0f);
            HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
            PdfWriter.GetInstance(pdfDoc, r.Response.OutputStream);
            pdfDoc.Open();
            htmlparser.Parse(sr);
            pdfDoc.Close();
            r.Response.Write(pdfDoc);
            r.Response.End();
        }

        public static void ExportToCSV(DataTable dt, string FileName, Page r)
        { 
            r.Response.Clear();
            r.Response.Buffer = true;
            r.Response.AddHeader("content-disposition", "attachment;filename=" + FileName + ".csv");
            r.Response.Charset = "";
            r.Response.ContentType = "application/text";


            StringBuilder sb = new StringBuilder();
            for (int k = 0; k < dt.Columns.Count; k++)
            {
                //add separator
                sb.Append(dt.Columns[k].ColumnName + ',');
            }
            //append new line
            sb.Append("\r\n");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                for (int k = 0; k < dt.Columns.Count; k++)
                {
                    //add separator
                    sb.Append(dt.Rows[i][k].ToString().Replace(",", ";") + ',');
                }
                //append new line
                sb.Append("\r\n");
            }
            r.Response.Output.Write(sb.ToString());
            r.Response.Flush();
            r.Response.End();
        }

        public static Stream RenderDataTableToExcel(DataTable sourceTable)
        {
            HSSFWorkbook workbook = new HSSFWorkbook();
            MemoryStream memoryStream = new MemoryStream();
            // By default NPOI creates "Sheet0" which is inconsistent with Excel using "Sheet1"
            HSSFSheet sheet = (HSSFSheet)workbook.CreateSheet("Sheet1");
            HSSFRow headerRow = (HSSFRow)sheet.CreateRow(0);

            // Header Row
            foreach (DataColumn column in sourceTable.Columns)
                headerRow.CreateCell(column.Ordinal).SetCellValue(column.ColumnName);

            // Detail Rows
            int rowIndex = 1;

            foreach (DataRow row in sourceTable.Rows)
            {
                HSSFRow dataRow = (HSSFRow)sheet.CreateRow(rowIndex);

                foreach (DataColumn column in sourceTable.Columns)
                {
                    dataRow.CreateCell(column.Ordinal).SetCellValue(row[column].ToString());
                }

                rowIndex++;
            }

            workbook.Write(memoryStream);
            memoryStream.Flush();
            memoryStream.Position = 0;

            return memoryStream;
        }
    }
}