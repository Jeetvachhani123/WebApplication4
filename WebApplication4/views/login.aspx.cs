using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
namespace WebApplication4
{
    public partial class login : System.Web.UI.Page
    {
        Models.function con;
        protected void Page_Load(object sender, EventArgs e)
        {
            con = new Models.function();
        }
        public static string UName = "";
        public static int User;

        protected void loginbtn_Click(object sender, EventArgs e)
        {
            if (UnameTb.Value == "" || PasswordTb.Value == "")
            {
                ErrMsg.Text = "Missing Data!!";
            }
            else if (UnameTb.Value == "Admin@gmail.com" && PasswordTb.Value == "Passsword")
            {
                Response.Redirect("admin/seller.aspx");
            }
            else
            {
                string Query = "select * from seller_tbl where SellEmail = '{0}' and SellPassword = '{1}'";
                Query = string.Format(Query, UnameTb.Value, PasswordTb.Value);
                DataTable dt = con.GetData(Query);
                if (dt.Rows.Count == 0)
                {
                    Response.Redirect("admin/products.aspx");
                }
                else
                {
                    UName = UnameTb.Value;
                    User = Convert.ToInt32(dt.Rows[0][0].ToString());
                    Response.Redirect("seller/seller.aspx");
                }


            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("forget_password.aspx");
        }
    }
}