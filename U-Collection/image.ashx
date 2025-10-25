<%@ WebHandler Language="C#" Class="image" %>

using System;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Web;
using System.Drawing;
using System.Drawing.Imaging;
using System.Web.SessionState;  
using U_Collection.BusinessLogicLayer.DataLogic;
using U_Collection.BusinessLogicLayer.Util;
using U_Collection.DataAccessLayer.Models;

public class image : IHttpHandler, IRequiresSessionState
{

    private DataMap dm = new DataMap();

    public void ProcessRequest(HttpContext context)
    {
        byte[] buffer;
        int typeid = 1;
        try
        { 
            var customerid = context.Request.QueryString[0]; 
            var ms = new MemoryStream();
             
             

            buffer = dm.getImage(Convert.ToInt32(customerid)) ?? NoImage(typeid);
            var img = Image.FromStream(new MemoryStream(buffer));
            img.SelectActiveFrame(FrameDimension.Page, 0);
            img.Save(ms, ImageFormat.Bmp);
            buffer = ms.ToArray();
        }
        catch (Exception ex)
        {
            buffer = NoImage(typeid);
            string fx, caller;
            mBase.ErrorFunctions(new StackTrace(), new StackFrame(), out fx, out caller);
            mBase.LogError(ex.Message, fx, caller);
        }
        context.Response.ContentType = "image";
        context.Response.OutputStream.Write(buffer, 0, buffer.Length);
    }

    private byte[] NoImage(int type)
    {
        Image img = new Bitmap(600, 300);
        var f = new Font("Garamond", 60, FontStyle.Bold, GraphicsUnit.Pixel);
        var g = Graphics.FromImage(img);
        g.Clear(Color.White);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAlias;
        g.DrawRectangle(new Pen(Color.Gray), 0, 0, 598, 298);
        g.DrawString( type == 1?"LOGO HERE":"SIGNITURE", f, new SolidBrush(Color.Red), 90, 100);
        g.Flush(); ;
        var ms = new MemoryStream();
        img.Save(ms, ImageFormat.Jpeg);
        return ms.ToArray();
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }
}