using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication4.views.admin
{
    public partial class seller : System.Web.UI.Page
    {
        Models.function con;
        protected void Page_Load(object sender, EventArgs e)
        {
            con = new Models.function();
            ShowSellers();
        }
        private void ShowSellers()
        {
            string Query = "select * from seller_tbl";
            SellerList.DataSource = con.GetData(Query);
            SellerList.DataBind();
        }

        protected void SaveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if ( SIdTb.Value == ""||SNameTb.Value == "" || EmailTb.Value == "" || PhoneTb.Value == "" || PasswordTb.Value == "")
                {
                    ErrMsg.Text = "Missing Data!!";
                }
                else
                {
                    string Sid = SIdTb.Value;
                    string SName = SNameTb.Value;
                    string SEmail = EmailTb.Value;
                    string SPhone = PhoneTb.Value;
                    string Spss = PasswordTb.Value;


                    string Query = "insert into seller_tbl values('{0}','{1}','{2}','{3}','{4}')";
                    Query = string.Format(Query,Sid ,SName, SEmail, SPhone, Spss);
                    con.SetData(Query);
                    ShowSellers();
                    ErrMsg.Text = " Seller Inserted!!";
                    SIdTb.Value = "";
                    SNameTb.Value = "";
                    EmailTb.Value = "";
                    PhoneTb.Value = "";
                    PasswordTb.Value = "";


                }
            }
            catch (Exception ex)
            {
                ErrMsg.Text = ex.Message;
            }
        }

        protected void UpdateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (SNameTb.Value == "" || EmailTb.Value == "" || PhoneTb.Value == "" || PasswordTb.Value == "")
                {
                    ErrMsg.Text = "Missing Data!!";
                }
                else
                {
                    string Sid = SIdTb.Value;
                    string SName = SNameTb.Value;
                    string SEmail = EmailTb.Value;
                    string SPhone = PhoneTb.Value;
                    string SPass = PasswordTb.Value;


                    string Query = "update seller_tbl set SellName ='{0}',SellEmail='{1}',SellPhone='{2}',SellPassword='{3}' where SellId = '{4}'";
                    Query = string.Format(Query, SName, SEmail, SPhone, SPass, SellerList.SelectedRow.Cells[1].Text);
                    con.SetData(Query);
                    ShowSellers();
                    ErrMsg.Text = " Seller Updated!!";
                    SIdTb.Value = "";
                    SNameTb.Value = "";
                    EmailTb.Value = "";
                    PhoneTb.Value = "";
                    PasswordTb.Value = "";


                }
            }catch(Exception ex)
            {
                ErrMsg.Text = ex.Message;
            }
        }
        int key = 0;
        protected void SellerList_SelectedIndexChanged(object sender, EventArgs e)
        {


            SIdTb.Value = SellerList.SelectedRow.Cells[1].Text;
            SNameTb.Value = SellerList.SelectedRow.Cells[2].Text;
            EmailTb.Value = SellerList.SelectedRow.Cells[3].Text;
            PhoneTb.Value = SellerList.SelectedRow.Cells[4].Text;
            PasswordTb.Value = SellerList.SelectedRow.Cells[5].Text;

            if (SNameTb.Value == "")
            {
                key = 0;
            }
            else
            {
                key = Convert.ToInt32(SellerList.SelectedRow.Cells[1].Text);
            }
        }

        protected void DeleteBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (SNameTb.Value == "" || EmailTb.Value == "" || PhoneTb.Value == "" || PasswordTb.Value == "")
                {
                    ErrMsg.Text = "Missing Data!!";
                }
                else
                {
                    string SName = SNameTb.Value;
                    string SEmail = EmailTb.Value;
                    string SPhone = PhoneTb.Value;
                    string SAdd = PasswordTb.Value;


                    string Query = "delete from seller_tbl where Sellid='{0}'";
                    Query = string.Format(Query, SellerList.SelectedRow.Cells[1].Text);
                    con.SetData(Query);
                    ShowSellers();
                    ErrMsg.Text = " Seller Deleted!!";
                    SIdTb.Value = "";
                    SNameTb.Value = "";
                    EmailTb.Value = "";
                    PhoneTb.Value = "";
                    PasswordTb.Value = "";


                }
            }
            catch (Exception ex)
            {
                ErrMsg.Text = ex.Message;
            }
        }
    }
}