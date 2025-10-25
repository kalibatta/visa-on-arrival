using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web.UI.WebControls;
using U_Collection.BusinessLogicLayer.DataLogic;
using U_Collection.BusinessLogicLayer.Util;
using U_Collection.DataAccessLayer.Models;

namespace U_Collection
{
    public partial class Access : System.Web.UI.Page
    {
        private DataMap _da;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                this._da = new DataMap();
                if (this.IsPostBack)
                    return;
                mBase.LogAudit(this.Page, "Accessed Page: " + this.Request.RawUrl, mSession.UserId, eStatus.CREATED);
                this.chkDeleted.Enabled = false;
                this.pnlDetails.Visible = false;
                this.pnlRights.Visible = false;
                this.LoadData();
                this._da.LoadLisItems(this.cboProfile, this._da.getProfiles().Select<PROFILE, ItemList>((Func<PROFILE, ItemList>)(p => new ItemList()
                {
                    Text = p.PROFILENAME,
                    Value = p.PROFILEID.ToString()
                })).ToList<ItemList>(), true);
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
            }
        }

        private void LoadData()
        {
            this.gv.DataSource = (object)this._da.getProfiles();
            this.gv.DataBind();
        }

        protected void gv_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                this.gv.PageIndex = e.NewPageIndex;
                this.LoadData();
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
            }
        }

        protected void gv_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                this.LoadData();
                int int32 = Convert.ToInt32(e.CommandArgument);
                HiddenField control = (HiddenField)((GridView)e.CommandSource).Rows[int32].FindControl("hfKey");
                int num = int.Parse(control.Value);
                if (e.CommandName == "Select")
                {
                    PROFILE profileId = this._da.getProfileId(num);
                    if (profileId == null)
                        return;
                    this.hfId.Value = control.Value;
                    this.txtCode.Text = profileId.PROFILECODE;
                    this.txtCode.ReadOnly = true;
                    this.txtName.Text = profileId.PROFILENAME;
                    this.txtDesc.Text = profileId.PROFILEDESC;
                    this.chkDeleted.Checked = profileId.STATUSID == 5;
                    this.chkDeleted.Enabled = true;
                    this.pnlDetails.Visible = true;
                    mBase.LogAudit(this.Page, string.Format("Viewed Profile {0}", (object)profileId.PROFILENAME), mSession.UserId, eStatus.CREATED);
                }
                else
                {
                    if (!(e.CommandName == "rights"))
                        return;
                    this._da.AccessRights(num, mSession.UserId);
                    this.cboProfile.SelectedIndex = this.cboProfile.Items.IndexOf(this.cboProfile.Items.FindByValue(num.ToString()));
                    this.cboProfile_SelectedIndexChanged((object)this.cboProfile, (EventArgs)e);
                    this.pnlDetails.Visible = false;
                    this.pnlList.Visible = false;
                    this.pnlRights.Visible = true;
                    mBase.LogAudit(this.Page, string.Format("Viewed access rights for Profile {0}", (object)this.cboProfile.SelectedItem.Text), mSession.UserId, eStatus.CREATED);
                }
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(this.hfId.Value);
                string str1 = this.txtCode.Text.ToUpper().Trim();
                string str2 = this.txtName.Text.ToUpper().Trim();
                string str3 = this.txtDesc.Text.ToUpper().Trim();
                eStatus s = eStatus.CREATED;
                int num = this.chkDeleted.Checked ? 5 : 3;
                if (id != 0)
                {
                    eStatus eStatus = this.chkDeleted.Checked ? eStatus.DELETED : eStatus.EDITED;
                    string Message = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.EncryptString("UPDATE [PROFILE] SET PROFILENAME = '" + str2 + "', PROFILEDESC = '" + str3 + "', STATUSID = " + (object)num + " WHERE PROFILEID = " + (object)id);
                    string str4 = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.MD5Hash(Message);
                    this._da.add(new MAKERCHECKER()
                    {
                        OBJECTCATEGORY = 2,
                        ACTIONDESCRIPTION = "PROFILE",
                        HASHCODE = str4,
                        MAKERID = mSession.UserId,
                        OBJECTNAME = eStatus.ToString().ToUpper() + " PROFILE: " + str2,
                        QUERYSTRING = Message,
                        STATUSID = (int)eStatus
                    });
                    this.btnReset_Click((object)this.btnReset, e);
                    mBase.LogAudit(this.Page, "Edited Profile " + str2, mSession.UserId, eStatus.CREATED);
                    mBase.ShowMsgBox(this.Page, "Request saved pending authorization", MsgBoxType.Info);
                }
                else
                {
                    if (this._da.getUserId(id) != null)
                        return;
                    string Message = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.EncryptString("INSERT INTO [PROFILE](PROFILECODE, PROFILENAME, PROFILEDESC, STATUSID) VALUES('" + str1 + "', '" + str2 + "', '" + str3 + "', " + (object)3 + ")");
                    string str4 = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.MD5Hash(Message);
                    this._da.add(new MAKERCHECKER()
                    {
                        OBJECTCATEGORY = 2,
                        ACTIONDESCRIPTION = "PROFILE",
                        HASHCODE = str4,
                        MAKERID = mSession.UserId,
                        OBJECTNAME = s.ToString().ToUpper() + " PROFILE: " + str2,
                        QUERYSTRING = Message,
                        STATUSID = (int)s
                    });
                    this.btnReset_Click((object)this.btnReset, e);
                    mBase.LogAudit(this.Page, "Added Profile " + str2, mSession.UserId, s);
                    mBase.ShowMsgBox(this.Page, "Request saved pending authorization", MsgBoxType.Info);
                }
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                WebUtil.ResetControls(this.pnlDetails.Controls);
                this.hfId.Value = "0";
                this.pnlDetails.Visible = false;
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                this.btnReset_Click((object)this.btnReset, e);
                this.chkDeleted.Enabled = false;
                this.pnlDetails.Visible = true;
                this.chkDeleted.Enabled = false;
                this.txtCode.Text = this.GetProfileCode();
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
            }
        }

        private string GetProfileCode()
        {
            GENERALPARAM parameterKey = this._da.getParameterKey("PROFILECODE_SEQ");
            string itemvalue = parameterKey.ITEMVALUE;
            while (this.CodeUsed(itemvalue))
                itemvalue = (int.Parse(itemvalue) + 1).ToString();
            parameterKey.ITEMVALUE = (int.Parse(itemvalue) + 1).ToString();
            this._da.update(parameterKey);
            return itemvalue;
        }

        private bool CodeUsed(string code)
        {
            return this._da.getProfiles().Any<PROFILE>((Func<PROFILE, bool>)(p => p.PROFILECODE == code));
        }

        protected void cboProfile_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                this.LoadRights();
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
            }
        }

        private void LoadRights()
        {
            this.gvRights.DataSource = (object)this._da.ProfileMenus(int.Parse(this.cboProfile.SelectedValue), int.Parse(this.cboCategory.SelectedValue));
            this.gvRights.DataBind();
        }

        protected void cboCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                this.LoadRights();
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
            }
        }

        protected void btnRights_Click(object sender, EventArgs e)
        {
            try
            {
                string str1 = "";
                string str2 = "";
                List<int> intList = new List<int>();

                foreach (GridViewRow row in this.gvRights.Rows)
                {
                    if ((row.FindControl("chkAuthorize") as CheckBox).Checked)
                        intList.Add(row.RowIndex);
                }
                this.LoadRights();
                foreach (GridViewRow row in this.gvRights.Rows)
                {
                    HiddenField control = row.FindControl("hfId") as HiddenField;
                    if (intList.Contains(row.RowIndex))
                        str1 = str1 + "," + control.Value;
                    else
                        str2 = str2 + "," + control.Value;
                }
                if (str1.Trim().Length > 1)
                {
                    string Message1 = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.EncryptString("UPDATE ACCESSRIGHT SET ACTIVE = 1 WHERE ACCESSRIGHTID IN (" + str1.Substring(1) + ")");
                    string str3 = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.MD5Hash(Message1);
                    this._da.add(new MAKERCHECKER()
                    {
                        OBJECTCATEGORY = 2,
                        OBJECTNAME = "ACCESSRIGHT",
                        HASHCODE = str3,
                        MAKERID = mSession.UserId,
                        ACTIONDESCRIPTION = "ADDED ACCESS RIGHTS TO PROFILE PROFILE: " + this.cboProfile.SelectedItem.Text,
                        QUERYSTRING = Message1,
                        STATUSID = 2
                    });                   
                }
                if (str2.Trim().Length > 1)
                {
                    string Message2 = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.EncryptString("UPDATE ACCESSRIGHT SET ACTIVE = 0 WHERE ACCESSRIGHTID IN (" + str2.Substring(1) + ")");
                    string str4 = U_Collection.BusinessLogicLayer.Security.DataLogic.Crypto.MD5Hash(Message2);
                    this._da.add(new MAKERCHECKER()
                    {
                        OBJECTCATEGORY = 2,
                        OBJECTNAME = "ACCESSRIGHT",
                        HASHCODE = str4,
                        MAKERID = mSession.UserId,
                        ACTIONDESCRIPTION = "REMOVED ACCESS RIGHTS PROFILE PROFILE: " + this.cboProfile.SelectedItem.Text,
                        QUERYSTRING = Message2,
                        STATUSID = 2
                    });
                }
                this.btnReset_Click((object)this.btnReset, e);
                mBase.LogAudit(this.Page, "Edited Rights For Profile " + this.cboProfile.SelectedItem.Text, mSession.UserId, eStatus.EDITED);
                mBase.ShowMsgBox(this.Page, "Request saved pending authorization", MsgBoxType.Info);
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                this.pnlDetails.Visible = true;
                this.pnlList.Visible = true;
                this.pnlRights.Visible = false;
            }
            catch (Exception ex)
            {
                string fx;
                string caller;
                mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
                mBase.LogError(ex.Message, fx, caller, "");
            }
        }

    }
}