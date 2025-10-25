using U_Collection.DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace U_Collection.BusinessLogicLayer.DataLogic
{
    public class WebUtil
    {
        /// <summary>
        /// Resets all controls within the suplied control collection.
        /// </summary>
        /// <param name="cc">The collection of controls that are to be reset.</param>
        public static void ResetControls(ControlCollection cc)
        {
            foreach (Control c in cc)
            {
                string t = (c.GetType()).Name;
                switch (t)
                {
                    case "TextBox":
                        (c as TextBox).Text = "";
                        (c as TextBox).BackColor = System.Drawing.Color.MintCream;

                        break;
                    case "RadioButtonList":
                        if ((c as RadioButtonList).SelectedIndex > 0)
                            (c as RadioButtonList).SelectedIndex = 0;
                        break;
                    case "DropDownList":
                        (c as DropDownList).BackColor = System.Drawing.Color.MintCream;
                        if ((c as DropDownList).SelectedIndex > 0)
                            (c as DropDownList).SelectedIndex = 0;
                        break;
                    case "CheckBox":
                        (c as CheckBox).Checked = false;
                        break;
                    case "HtmlInputCheckBox":
                        (c as HtmlInputCheckBox).Checked = false;
                        break;
                }
                ResetControls(c.Controls);
            }
        }

        /// <summary>
        /// Validates that all controls in the collection have their values set.
        /// </summary>
        /// <param name="cc">The collection of controls that are to be validated.</param>
        /// <returns></returns>
        public static bool ValidateInput(ControlCollection cc)
        {
            bool valid = false;
            foreach (Control c in cc)
            {
                string t = (c.GetType()).Name;
                switch (t)
                {
                    case "TextBox":
                        valid = (c as TextBox).Text.Trim() != "";
                        break;
                    case "RadioButtonList":
                        valid = (c as RadioButtonList).SelectedIndex > -1;
                        break;
                    case "DropDownList":
                        valid = (c as DropDownList).SelectedIndex > 0;
                        break;
                }
                ValidateInput(c.Controls);
            }
            return valid;
        }
    }




    public enum eStatus
    {
         CREATED = 1,    
         EDITED = 2,
         APPROVED = 3,
         REJECTED = 4,
         DELETED = 5,
         LOCKED = 6,
         SUSPENDED = 7,
         ACTIVE = 8
    }
    public enum eThirdParty
    {
        URA = 1,
        KCCA = 2,
        UMEME = 3,
        NWSC = 4,
        NSSF = 5,
        PAYWAY = 6,
        LOCGOV = 7
    }
    public enum eDataTypes
    {
        QUALIFICATION = 1,
        CRIME = 2,
        MEDICAL = 3,
        DISABILITY = 4,
        WORKER = 5
    }
     
    public  enum eOwnerTypes
    {
        STUDENT = 1,
        WORKER =  2,
        TEACHER = 3
    }

    public enum eFileTypes
    {
        PHOTO = 1,
        CRIME_ATTACHMENT = 2,
        MEDICAL_ATTACHMENT = 3,
        DISABILITY_ATTACHMENT = 4, 
        QUALIFICATION_ATTACHMENT = 5
    }

    public enum eReportType
    {
        PDF = 1,
        EXCEL = 2
    }
      
    public class SearchParam
    {
        public string Column { get; set; }
        public string Operand { get; set; }
        public object Value { get; set; }
    }



    public class Operands
    {
        public string Operator { get; set; }
        public string Label { get; set; }
    }

    public class ItemList
    {
        public string Text { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
    }

    public class Common
    {
        public static List<Operands> Operators()
        {
            List<Operands> Ops = new List<Operands>();
            Ops.Add(new Operands() { Operator = "=", Label = "Equals" });
            Ops.Add(new Operands() { Operator = "!=", Label = "Not Equal" });
            Ops.Add(new Operands() { Operator = ">=", Label = "Greater Than Or Equal" });
            Ops.Add(new Operands() { Operator = "<=", Label = "Lesser Than Or Equal" });
            Ops.Add(new Operands() { Operator = ">", Label = "Greater Than" });
            Ops.Add(new Operands() { Operator = "<", Label = "Lesser Than" });
            Ops.Add(new Operands() { Operator = "in", Label = "Contains" });
            Ops.Add(new Operands() { Operator = "ot", Label = "Not Contains" });
            Ops.Add(new Operands() { Operator = "lk", Label = "Like" });
            Ops.Add(new Operands() { Operator = "nl", Label = "Not Like" });
            Ops.Add(new Operands() { Operator = "sw", Label = "Starts With" });
            Ops.Add(new Operands() { Operator = "ew", Label = "Ends With" });
            return Ops;
        }

        public static List<ItemList> Instrument()
        {
            List<ItemList> Inst = new List<ItemList>();
            Inst.Add(new ItemList() { Text = "CASH", Value = "CASH", Description="1" });
            Inst.Add(new ItemList() { Text = "EFT", Value = "EFT", Description = "1" });
            Inst.Add(new ItemList() { Text = "RTGS", Value = "RTGS", Description = "1" });
            Inst.Add(new ItemList() { Text = "CHEQUE", Value = "CHEQUE", Description = "1" });
            Inst.Add(new ItemList() { Text = "TRANSFER", Value = "TRANSFER", Description = "1" });
            Inst.Add(new ItemList() { Text = "IN-HOUSE", Value = "INHOUSE", Description = "2" });
            Inst.Add(new ItemList() { Text = "CLEARING", Value = "CLEARING", Description = "2" });
            Inst.Add(new ItemList() { Text = "OTHERS", Value = "OTHERS", Description = "2" });
            return Inst;
        }
    }
    public class SessionDetail
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string FullNames { get; set; }
        public int ProfileId { get; set; }
        public string ProfileName { get; set; }
        public int UserBranchId { get; set; } 
        public string UserBranchCode { get; set; }
        public string ClearingCode { get; set; }
        public string UserBranch { get; set; } 
        public int UserBankId { get; set; } 
        public string UserBankCode { get; set; }
        public string UserBank { get; set; }
        public DateTime LcyDate { get; set; }
        public string SOLID { get; set; } 

    }


    public class RESULT
    {
        public bool SUCCESS { get; set; }
        public string MESSAGE { get; set; }
        public string DESCRIPTION { get; set; }
    }

    public class UPLOADSTATUS
    {
        public bool SUCCESS { get; set; }
        public bool AUTHORISED { get; set; }
        public string CODE { get; set; }
        public string MESSAGE { get; set; }
        public UPLOADTYPE TYPE { get; set; }

    }

    public enum UPLOADTYPE
    {
        DEFAULT = 0,
        PRINCIPLE = 1,
        BANKCOMMISSION,
        VENDORCOMMISSION,
        URACOMMISSION,
    }
    public class ImportedFile
    {
        public decimal Id { get; set; }
        public string FileName { get; set; }
        public string FullPath { get; set; }
        public long FileSize { get; set; }
        public DateTime DateModified { get; set; }
        public DateTime DateImported { get; set; }
        public bool Imported { get; set; }
        public int NoOfRecords { get; set; } 
        public int RejectCount { get; set; }  

        public ImportedFile()
        {
        }
    }
     
}