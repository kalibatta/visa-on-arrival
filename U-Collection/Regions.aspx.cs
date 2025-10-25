using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using U_Collection.BusinessLogicLayer.DataLogic;
using U_Collection.BusinessLogicLayer.Util;

namespace U_Collection
{
    public partial class Regions : System.Web.UI.Page
    {
        private DataMap dm = new DataMap();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.IsPostBack)
            {
                mBase.LogAudit(Page, "Accessed Page: " + Request.RawUrl, mSession.UserId, eStatus.CREATED);
                loadRegions();
                resetControls();
            }

        }

        private void loadRegions(bool fromDB = false)
        {
            if (fromDB || Session["Regions"] == null)
            {
                Session["Regions"] = dm.getRegions();
            }
            gvRegions.DataSource = Session["Regions"];
            gvRegions.DataBind();
        }


        protected void gvRegions_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            var rowId = Convert.ToInt32(e.CommandArgument);
            int regionid = Convert.ToInt32(gvRegions.DataKeys[rowId].Values[0]);

            switch (e.CommandName)
            {
                case "Select":
                    Session["Selectedregion"] = dm.getRegionId(regionid);
                    var region = Session["Selectedregion"] as REGION;
                    tbRegionName.Text = region.REGIONNAME;
                    tbRegionAbbrev.Text = region.REGIONCODE;
                    btnAdd.Enabled = false;
                    btnReset.Enabled = true;
                    btnUpdate.Enabled = true;
                    btnDelete.Enabled = true;
                    break;
            }

        }

        protected void gvRegions_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                gvRegions.PageIndex = e.NewPageIndex;
                this.loadRegions();

            }
            catch (Exception ex) { }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            resetControls();
        }


        protected void btnDelete_Click(object sender, EventArgs e)
        {
            // save and reset controls
            if (tbRegionName.Text != null || tbRegionName.Text != "")
            {
                mBase.LogAudit(Page, string.Format("Deleted Region:{0}",tbRegionName.Text.Trim()), mSession.UserId, Status.CREATED);
                dm.deleteRegion(this.getRegion(tbRegionName.Text));
                loadRegions(true);
                resetControls();
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
           
                // save and reset controls
                if ((tbRegionName.Text.Trim() != null || tbRegionName.Text.Trim() != "")
                     && (tbRegionAbbrev.Text.Trim() != null || tbRegionAbbrev.Text.Trim() != ""))
                {
                mBase.LogAudit(Page, string.Format("Added Region:{0}",tbRegionName.Text.Trim()), mSession.UserId, Status.CREATED);
                dm.addRegion(new REGION
                    {
                        REGIONNAME = tbRegionName.Text.Trim(),
                        REGIONCODE = tbRegionAbbrev.Text.Trim()
                    ,
                        STATUSID = 1
                    });
                    loadRegions(true);
                    resetControls();
                }
            

        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            // save and reset controls
            if ((tbRegionName.Text.Trim() != null || tbRegionName.Text.Trim() != "")
                    && (tbRegionAbbrev.Text.Trim() != null || tbRegionAbbrev.Text.Trim() != ""))
            {
                mBase.LogAudit(Page, string.Format("Updated Region:{0}",tbRegionName.Text.Trim()), mSession.UserId, Status.CREATED);
                REGION region = this.getRegion(tbRegionName.Text);
                if (region != null)
                {
                    region.REGIONNAME = tbRegionName.Text.Trim().ToUpper();
                    region.REGIONCODE = tbRegionAbbrev.Text.Trim().ToUpper();
                    dm.updateRegion(region);
                    loadRegions(true);
                    resetControls();
                }

            }

        }

        private void resetControls()
        {
            tbRegionName.Text = "";
            tbRegionAbbrev.Text = "";
            Session["Selectedregion"] = null;
            btnAdd.Text = "Add";
            btnAdd.Enabled = true;
            btnReset.Enabled = true;
            btnDelete.Enabled = false;
            btnUpdate.Enabled = false;
        }

        private REGION  getRegion(string regionName)
        {
            return Session["Selectedregion"] != null ? Session["Selectedregion"] as REGION  : null;//dm.getBankName(regionName); 
        }
 
    }
}