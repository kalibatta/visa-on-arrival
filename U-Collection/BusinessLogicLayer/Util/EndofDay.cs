using System;
using U_Collection.DataAccessLayer;

namespace U_Collection.BusinessLogicLayer.Util
{
    public class EndofDay
    {
        public static string GetNextDate(DateTime today)
        {
            DataAccess da = new DataAccess();

            return da.GetNextDate(today);
        }

        public static void BackupFiles()
        {
           // DataMap _da = new DataMap();
           // var dtProDate = DateTime.Parse(_da.getConfig("CURRENT_LCY_DATE").SYSCONFIGVALUE);
           // -----Get Backup folder
           // var param = _da.getParameterKey("FILES_BACKUP_LOCATION");
           // if (string.IsNullOrEmpty(param.ITEMVALUE))
           //     return;
           // string bakpDir = param.ITEMVALUE.EndsWith("\\") ? param.ITEMVALUE : param.ITEMVALUE + "\\" + dtProDate.ToString("ddMMyyyy") + "\\";
           // if (!System.IO.Directory.Exists(bakpDir))
           // {
           //     System.IO.Directory.CreateDirectory(bakpDir);
           // }
           // string resp = "";
           // string destDir = "";
           // string sourceDir = "";
           // string sDir = "";
           // string localDir = "LOCAL" + "\\" + dtProDate.ToString("ddMMyyyy") + "\\";
           // string forexeDir = "FOREX" + "\\" + dtProDate.ToString("ddMMyyyy") + "\\";

           // -----Backup Inwards files
           // param = _da.getParameterKey("IN_FILES_LOCATION");
           // if (!string.IsNullOrEmpty(param.ITEMVALUE))
           // {
           //     sourceDir = param.ITEMVALUE.EndsWith("\\") ? param.ITEMVALUE : param.Value + "\\";
           //     -----LCY
           //     sDir = sourceDir + "SESSION-1\\";
           //     destDir = bakpDir + "INFILES_LOCAL";
           //     Common.CopyFiles(sDir, destDir, ref resp, true);

           //     sDir = sourceDir + "SESSION-2\\";
           //     Common.CopyFiles(sDir, destDir, ref resp, true);
           //     -----FCY
           //     sDir = sourceDir + "FOREX\\";
           //     destDir = bakpDir + "INFILES_FOREX";
           //     Common.CopyFiles(sDir, destDir, ref resp, true);
           // }

           // -----Backup uploads
           // param = _da.GetSysParamByName("UPLOAD_FILES_LOCATION");
           // if (!string.IsNullOrEmpty(param.Value))
           // {
           //     sourceDir = param.Value.EndsWith("\\") ? param.Value : param.Value + "\\";
           //     sDir = sourceDir + "";
           //     destDir = bakpDir + "";
           //     Common.CopyFiles(sDir, destDir, ref resp, true);
           // }
           // ----Backup Bulk EFTs files
           //param = _da.GetSysParamByName("BULK_EFTS_LOCATION");
           // if (!string.IsNullOrEmpty(param.Value))
           // {
           //     sourceDir = param.Value.EndsWith("\\") ? param.Value : param.Value + "\\";
           //     -----SPS
           //     sDir = sourceDir + "SPS\\";
           //     destDir = bakpDir + "SPS\\";
           //     Common.CopyFiles(sDir, destDir, ref resp, true);
           //     ----School Fees
           //    sDir = sourceDir + "DD\\";
           //     destDir = bakpDir + "DD\\";
           //     Common.CopyFiles(sDir, destDir, ref resp, true);
           //     ----Bulk Credits
           //    sDir = sourceDir + "CREDITS\\";
           //     destDir = bakpDir + "CREDITS\\";
           //     Common.CopyFiles(sDir, destDir, ref resp, true);
           // }


           // ----Backup District EFTs files
           //param = _da.GetSysParamByName("DISTRICT_EFTS_LOCATION");
           // if (!string.IsNullOrEmpty(param.Value))
           // {
           //     sourceDir = param.Value.EndsWith("\\") ? param.Value : param.Value + "\\";
           //     -----DISTRIC EFT SESSION 1
           //     sDir = sourceDir + "SESSION-1\\CREDITS\\";
           //     destDir = bakpDir + "DISTRICTEFTS\\SESSION-1\\CREDITS\\";
           //     Common.CopyFiles(sDir, destDir, ref resp, true);
           //     -----DISTRIC EFT SESSION 2
           //     sDir = sourceDir + "SESSION-2\\CREDITS\\";
           //     destDir = bakpDir + "DISTRICTEFTS\\SESSION-2\\CREDITS\\";
           //     Common.CopyFiles(sDir, destDir, ref resp, true);
           // }

        }
    }
}