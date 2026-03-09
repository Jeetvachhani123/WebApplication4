using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace WebApplication4.views
{
    public partial class forget_password : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {


        }

        protected void loginbtn_Click(object sender, EventArgs e)
        {
            try
            {
                if(UnameTb.Value == "")
                {
                 
                    Label1.Text = "please enter email address";

                }
                else
                {
                    SqlConnection con = new SqlConnection(@"Data Source=GHOSTKINGS\SQLEXPRESS;Initial Catalog=jeetDatabase;Integrated Security=True");
                    con.Open();
                    SqlCommand cmd = new SqlCommand("select * from seller_tbl where SellEmail='"+UnameTb.Value+"'",con);
                    SqlDataReader dr;
                    dr = cmd.ExecuteReader();

                    if(dr.Read())
                    {
                        String Password = dr["SellPassword"].ToString();
                        Label1.Text = Password;
                        

                    }
                    else
                    {

                        Label1.Text = "Sorry we cannot find this email";

                    }


                }

            }catch(Exception ae)
            {

            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("login.aspx");
        }
    }
}