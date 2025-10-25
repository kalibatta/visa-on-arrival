using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using U_Collection.BusinessLogicLayer.DataLogic;
using U_Collection.BusinessLogicLayer.Util;
using U_Collection.DataAccessLayer.Models;

namespace Web
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        private DataMap da = new DataMap();

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (this.Session["usersession"] == null | mSession.UserId == 0)
                {
                    if (this.Response.Cookies["UserId"].Value != null & this.Response.Cookies["conn"].Value != null)
                    {
                        USER userId = this.da.getUserId(Convert.ToInt32(this.Response.Cookies["UserId"].Value));
                        userId.STATUSID = 8;
                        this.da.updateUser(userId);
                    }
                    this.Response.Redirect(this.ResolveUrl("~/login.aspx?id=ses"));
                }
                int days = 0;
                string sysconfigvalue1 = this.da.GetSysConfigByName("LICENCE").SYSCONFIGVALUE;
                string sysconfigvalue2 = this.da.GetSysConfigByName("CLIENTCODE").SYSCONFIGVALUE;
                string sysconfigvalue3 = this.da.GetSysConfigByName("PRODUCTCODE").SYSCONFIGVALUE;
                string msg = "";
                //LicManager licManager = new LicManager();
                if (this.da.getValueDate(0).ToString("ddMMyy") != mSession.LcyDate.ToString("ddMMyy"))
                {
                    this.Response.Redirect(this.ResolveUrl("~/login.aspx?id=eod"));
                }
                else
                {
                    if (this.da.getUserId(mSession.UserId).LOGGEDINSESSION != this.Session.SessionID)
                        this.Response.Redirect(this.ResolveUrl("~/login.aspx?id=end"));
                    if (this.da.getUserId(mSession.UserId).CHANGEPASS)
                        this.PassChangeRedirect();
                    if (!this.CanAccess())
                        this.Response.Redirect(this.ResolveUrl("~/default.aspx?id=access"));
                    string str = "OK";// licManager.CheckLicense(sysconfigvalue1.Trim(), sysconfigvalue2, sysconfigvalue3, DateTime.Now, out msg, out days);
                    if (!str.ToUpper().Equals("OK".ToUpper()))
                    {
                        this.lbllicense.Text = "Your License is " + str.ToString() + " !!";
                        this.lbllicense.ForeColor = Color.Red;
                        this.LoadlockedMenus();
                        this.hyplicense.Visible = true;
                    }
                    else if (days < 10 & days > 0)
                    {
                        this.lbllicense.Text = "Your License is Remaining " + (object)days + " day(s) To Expire";
                        this.lbllicense.ForeColor = Color.Plum;
                        if (!this.CanAccess())
                            this.Response.Redirect(this.ResolveUrl("~/default.aspx?id=access"));
                        this.LoadMenus(false);
                        this.hyplicense.Visible = true;
                    }
                    else
                        this.LoadMenus(true);
                    this.lblUserName.Text = string.Format("{0} [ {1} ] ", (object)mSession.FullNames, (object)mSession.ProfileName);
                    this.lblUserStatus.Text = this.Session["usermessage"].ToString() ?? "";
                    this.lblProcDate.Text = mSession.LcyDate.ToString("dd-MMM-yyyy");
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

        private void LoadlockedMenus()
        {
            this.NavigationMenu.Items.Clear();
            MenuItem child1 = new MenuItem()
            {
                NavigateUrl = "~/default.aspx",
                Text = "Home",
                Value = "Home"
            };
            MenuItem child2 = new MenuItem()
            {
                NavigateUrl = "#",
                Text = "Profile",
                Value = "Profile"
            };
            MenuItem child3 = new MenuItem()
            {
                NavigateUrl = "~/changepass.aspx",
                Text = "Change Password",
                Value = "ChangePass"
            };
            child2.ChildItems.Add(child3);
            MenuItem menuItem = new MenuItem()
            {
                NavigateUrl = "~/logout.aspx",
                Text = "Logout",
                Value = "Logout"
            };
            MenuItem child4 = new MenuItem()
            {
                NavigateUrl = "~/license.aspx",
                Text = "Update License"
            };
            child2.ChildItems.Add(child4);
            this.NavigationMenu.Items.Add(child1);
            this.NavigationMenu.Items.Add(child2);
        }

        private void LoadMenus(bool fromDB = false)
        {
            this.NavigationMenu.Items.Clear();
            this.NavigationMenu.Items.Add(new MenuItem()
            {
                NavigateUrl = "~/default.aspx",
                Text = "HOME",
                Value = "HOME"
            });
            List<ACCESSRIGHT> accessRightsActive = this.da.getAccessRightsActive(mSession.ProfileId);
            if (!this.da.getUserId(mSession.UserId).CHANGEPASS)
            {
                foreach (ACCESSRIGHT accessright1 in (IEnumerable<ACCESSRIGHT>)accessRightsActive.GroupBy<ACCESSRIGHT, int>((Func<ACCESSRIGHT, int>)(p => p.MENU.MENUCATEGORY.MENUCATEGORYID)).Select<IGrouping<int, ACCESSRIGHT>, ACCESSRIGHT>((Func<IGrouping<int, ACCESSRIGHT>, ACCESSRIGHT>)(grp => grp.First<ACCESSRIGHT>())).Distinct<ACCESSRIGHT>().OrderBy<ACCESSRIGHT, int>((Func<ACCESSRIGHT, int>)(o => o.MENU.MENUCATEGORY.MENUCATEGORYID)))
                {
                    ACCESSRIGHT c = accessright1;
                    if (accessRightsActive.Any<ACCESSRIGHT>((Func<ACCESSRIGHT, bool>)(p => p.MENU.MENUCATEGORYID == c.MENU.MENUCATEGORYID & p.MENU.FUNCTIONAL)))
                    {
                        MenuItem child1 = new MenuItem()
                        {
                            NavigateUrl = "#",
                            Text = c.MENU.MENUCATEGORY.MENUCATEGORYNAME.ToString(),
                            Value = c.MENU.MENUCATEGORY.MENUCATEGORYNAME.ToString()
                        };
                        foreach (ACCESSRIGHT accessright2 in (IEnumerable<ACCESSRIGHT>)accessRightsActive.FindAll((Predicate<ACCESSRIGHT>)(p =>
                        {
                            if (p.MENU.MENUCATEGORYID == c.MENU.MENUCATEGORYID)
                                return p.MENU.MENULEVEL == 1;
                            return false;
                        })).OrderBy<ACCESSRIGHT, string>((Func<ACCESSRIGHT, string>)(o => o.MENU.MENUCODE)))
                        {
                            ACCESSRIGHT s = accessright2;
                            if (!s.MENU.MAINMENU && accessRightsActive.Any<ACCESSRIGHT>((Func<ACCESSRIGHT, bool>)(p => p.MENU.MENUCODE.StartsWith(s.MENU.MENUCODE.Substring(0, 2)) & p.MENU.FUNCTIONAL)))
                            {
                                MenuItem child2 = new MenuItem()
                                {
                                    NavigateUrl = s.MENU.MENUURL,
                                    Text = s.MENU.MENUNAME,
                                    Value = s.MENU.MENUNAME
                                };
                                foreach (ACCESSRIGHT accessright3 in (IEnumerable<ACCESSRIGHT>)accessRightsActive.FindAll((Predicate<ACCESSRIGHT>)(p =>
                                {
                                    if (p.MENU.MENUCODE.StartsWith(s.MENU.MENUCODE.Substring(0, 2)))
                                        return p.MENU.MENULEVEL == 2;
                                    return false;
                                })).OrderBy<ACCESSRIGHT, string>((Func<ACCESSRIGHT, string>)(o => o.MENU.MENUCODE)))
                                {
                                    if (!accessright3.MENU.MAINMENU)
                                    {
                                        MenuItem child3 = new MenuItem()
                                        {
                                            NavigateUrl = accessright3.MENU.MENUURL,
                                            Text = accessright3.MENU.MENUNAME,
                                            Value = accessright3.MENU.MENUNAME
                                        };
                                        child2.ChildItems.Add(child3);
                                    }
                                }
                                child1.ChildItems.Add(child2);
                            }
                        }
                        this.NavigationMenu.Items.Add(child1);
                    }
                }
            }
            MenuItem child4 = new MenuItem()
            {
                NavigateUrl = "#",
                Text = "PROFILE",
                Value = "PROFILE"
            };
            MenuItem child5 = new MenuItem()
            {
                NavigateUrl = "~/changepass.aspx",
                Text = "Change Password",
                Value = "ChangePass"
            };
            child4.ChildItems.Add(child5);
            MenuItem child6 = new MenuItem()
            {
                NavigateUrl = "~/logout.aspx",
                Text = "Logout",
                Value = "Logout"
            };
            child4.ChildItems.Add(child6);
            this.NavigationMenu.Items.Add(child4);
        }

        private bool CanAccess()
        {
            string page = this.Page.ToString().Replace("ASP.", "").Replace("_", "/").Replace("/aspx", ".aspx");
            if (page == "default.aspx" | page == "changepass.aspx")
                return true;
            return this.da.HasAccess(mSession.ProfileId, page);
        }

        private void PassChangeRedirect()
        {
            mBase.ShowMsgBox(this.Page, "You are required to change your password.", MsgBoxType.Alert);
            if (!(this.Page.ToString().Replace("ASP.", "").Replace("_", ".") != "changepass.aspx"))
                return;
            this.Response.Redirect(this.ResolveUrl("~/changepass.aspx"));
        }
    }
}
