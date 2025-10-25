
using U_Collection.DataAccessLayer.Models;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace U_Collection.BusinessLogicLayer.Util
{
    public class FileProcessor
    {
        U_Collection.BusinessLogicLayer.DataLogic.DataMap dm = new U_Collection.BusinessLogicLayer.DataLogic.DataMap();
        public static DataTable ImportExcel(string FileName)
        {
            try
            { 
                string fileExt = Path.GetExtension(FileName); 
                using (FileStream file = new FileStream(FileName, FileMode.Open, FileAccess.Read))
                {
                    DataTable dt = new DataTable();

                    IWorkbook workbook;


                    if (fileExt == ".xlsx")
                    {
                        workbook = new XSSFWorkbook(file);
                    }
                    else if (fileExt == ".xls")
                    {
                        workbook = new HSSFWorkbook(file);
                    }
                    else
                    {
                        throw new Exception("This format is not supported");
                    }


                    ISheet sheet = workbook.GetSheetAt(0);
                    System.Collections.IEnumerator rows = sheet.GetRowEnumerator();

                    IRow headerRow = sheet.GetRow(0);
                    int cellCount = headerRow.LastCellNum;

                    for (int j = 0; j < cellCount; j++)
                    {
                        ICell cell = headerRow.GetCell(j);
                        dt.Columns.Add(cell.ToString());
                    }

                    for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++)
                    {
                        IRow row = sheet.GetRow(i);
                        DataRow dataRow = dt.NewRow();
                        if (row == null)
                        {
                            break;
                        }
                        for (int j = row.FirstCellNum; j < cellCount; j++)
                        {
                            if (row.GetCell(j) != null)
                                dataRow[j] = row.GetCell(j).ToString();
                        }

                        dt.Rows.Add(dataRow);
                    }
                    return dt;

                }


            }
            catch (Exception ex)
            {
                string fx, caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller);
                return null;
            }
        }

        //public static List<IMPORTED_MARKS> getData(DataTable dt)
        //{
        //    U_Collection.BusinessLogicLayer.DataLogic.DataMap dm = new U_Collection.BusinessLogicLayer.DataLogic.DataMap();
        //    List<IMPORTED_MARKS> contrib = new List<IMPORTED_MARKS>();
        //    if (dt.Rows.Count == 0)
        //        return null;
        //    foreach (DataRow row in dt.Rows)
        //    {
        //        if (row.ItemArray[0].ToString().Trim().Contains("/STU/"))
        //        {
        //            decimal score = 0;
        //            var markscored = row.ItemArray[5].ToString().Trim();

        //            if (!decimal.TryParse(markscored, out score))
        //                continue;

        //            DateTime sdate = DateTime.Now;
        //            contrib.Add(new IMPORTED_MARKS
        //            {
        //                STUDENTNO = row.ItemArray[0].ToString().Trim(),
        //                NAME = row.ItemArray[1].ToString().Trim(),
        //                GENDER = row.ItemArray[2].ToString().Trim(),
        //                CLASS = row.ItemArray[3].ToString().Trim(),
        //                STREAM = row.ItemArray[4].ToString().Trim(),
        //                SCORE = score
        //            });
        //        }
        //    }
        //    return contrib;
        //}

        //public List<IMPORTED_FILE> GetDirFiles(string dirName)
        //{  
        //    string sPattern = "*";

        //    var df = new List<IMPORTED_FILE>();
        //    if (Directory.Exists(dirName))
        //    {
        //        string[] files = Directory.GetFiles(dirName, sPattern);
        //        List<IMPORTED_FILE> filelist = (from f in files.AsQueryable()
        //                                       select new IMPORTED_FILE
        //                                       {
        //                                           IMPORTDATE = new FileInfo(f).LastWriteTime,
        //                                           IMPORTED_FILENAME = new FileInfo(f).Name,
        //                                           FILESIZE = (long)((long)(new FileInfo(f).Length / 1024) == 0 ? 1 : new FileInfo(f).Length / 1024),
        //                                           FULLPATH = new FileInfo(f).FullName,
        //                                           NOOFRECORDS = 0,
        //                                           REJECTAMOUNT = 0,
        //                                           NOOFREJECTS = 0,
        //                                           TOTALAMOUNT = 0
        //                                       }).ToList();

        //        df = (from f in filelist
        //              join fl in dm.getImportedFiles() on f.IMPORTED_FILENAME equals fl.IMPORTED_FILENAME into dbf
        //              from flx in dbf.DefaultIfEmpty()
        //              select new IMPORTED_FILE()
        //              {
        //                  IMPORTED_FILENAME  = f.IMPORTED_FILENAME,
        //                  IMPORTDATE = f.IMPORTDATE,
        //                  FILESIZE = f.FILESIZE,
        //                  FULLPATH = f.FULLPATH,   
        //                  NOOFRECORDS = flx == null ? 0 : flx.NOOFRECORDS,
        //                  REJECTAMOUNT = flx == null ? 0 : flx.REJECTAMOUNT,
        //                  NOOFREJECTS = flx == null ? 0 : flx.NOOFREJECTS,
        //                  IMPORTED_FILEID = flx == null ? 0 : flx.IMPORTED_FILEID,
        //                  TOTALAMOUNT = flx == null ? 0 : flx.TOTALAMOUNT
        //              }).ToList();
        //    }
        //    return df;
        //}

        //private FileInfo GetFileInfo(string fileName)
        //{
        //    return new FileInfo(fileName);
        //}


        //public bool SaveImportedMarks(List<IMPORTED_MARKS> marklist, IMPORTED_FILE file, out int rejcount)
        //{
        //    rejcount = 0;
        //    var students = dm.spGetMarkList(file.TERMID, file.ASSIGNMENTID, file.PAPERID, (decimal)file.CLASSID, (decimal)file.STREAMID, "");
        //    try
        //    {
        //        foreach (IMPORTED_MARKS entry in marklist)
        //        {
        //            var student = students.Where(x => x.STUDENTNO == entry.STUDENTNO).FirstOrDefault();
        //            if (student != null)
        //            {
        //                entry.STUDENTID = student.STUDENTID;

        //                if (student.SCORE.HasValue && (int)student.SCORE > 0)
        //                {
        //                    entry.REJECTED = true;
        //                    entry.REASON = "ALREAD HAS MARKS - " + (int)student.SCORE;
        //                }
        //                else
        //                {
        //                    entry.REJECTED = false;
        //                    entry.REASON = "";
        //                }


        //            }

        //            else
        //            {
        //                rejcount += 1;
        //                entry.STUDENTID = 0;
        //                entry.REJECTED = true;
        //                entry.REASON = "STUDENT NO INVALID";
        //            }
        //            entry.CLASSID = (decimal)file.CLASSID;
        //            entry.STREAMID = (decimal)file.STREAMID;
        //            entry.PAPERID = file.PAPERID;
        //            entry.ASSIGNMENTID = file.ASSIGNMENTID;
        //            entry.TERMID = file.TERMID;
        //            entry.BACKUPDATE = file.IMPORTDATE;
        //            entry.IMPORTED_FILEID = file.IMPORTED_FILEID;
        //            dm.addImportedMark(entry);
        //        }
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        string fx, caller;
        //        mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
        //        mBase.LogError(ex.Message, fx, caller);
        //        return false;
        //    }
        //}


    }
}