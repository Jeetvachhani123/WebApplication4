using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication4.views.admin
{
    public partial class category : System.Web.UI.Page
    {
        Models.function con;
        protected void Page_Load(object sender, EventArgs e)
        {
            con = new Models.function();
            ShowCategories();
        }
        private void ShowCategories()
        {
            string Query = "select * from category_tbl";
            CategoriesList.DataSource = con.GetData(Query);
            CategoriesList.DataBind();
        }

        protected void savebtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (CatIdTb.Value == ""||CatNameTb.Value == "" || DescriptionTb.Value == "")
                {
                    ErrMsg.Text = "Missing Data!!";
                }
                else
                {
                    string cid = CatIdTb.Value;
                    string CName = CatNameTb.Value;
                    string CDesc = DescriptionTb.Value;



                    string Query = "insert into category_tbl values('{0}','{1}','{2}')";
                    Query = string.Format(Query,cid, CName, CDesc);
                    con.SetData(Query);
                    ShowCategories();
                    ErrMsg.Text = " Category Inserted!!";
                    CatNameTb.Value = " ";
                    DescriptionTb.Value = " ";
                }
            }
            catch (Exception ex)
            {
                ErrMsg.Text = ex.Message;
            }
        }
        int key = 0;
        protected void CategoriesList_SelectedIndexChanged(object sender, EventArgs e)
        {
            CatIdTb.Value = CategoriesList.SelectedRow.Cells[1].Text;
            CatNameTb.Value = CategoriesList.SelectedRow.Cells[2].Text;
            DescriptionTb.Value = CategoriesList.SelectedRow.Cells[3].Text;

            if (CatNameTb.Value == "")
            {
                key = 0;
            }
            else
            {
                key = Convert.ToInt32(CategoriesList.SelectedRow.Cells[1].Text);
            }
        }

        protected void EditBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (CatNameTb.Value == "" || DescriptionTb.Value == "")
                {
                    ErrMsg.Text = "Missing Data!!";
                }
                else
                {
                    string CName = CatNameTb.Value;
                    string CDesc = DescriptionTb.Value;



                    string Query = "update category_tbl set catName='{0}',catDescription='{1}' where catId='{2}'";
                    Query = string.Format(Query, CName, CDesc, CategoriesList.SelectedRow.Cells[1].Text);
                    con.SetData(Query);
                    ShowCategories();
                    ErrMsg.Text = " Category Updated!!";
                    CatIdTb.Value = " ";
                    CatNameTb.Value = " ";
                    DescriptionTb.Value = " ";
                }
            }
            catch (Exception ex)
            {
                ErrMsg.Text = ex.Message;
            }
        }

        protected void deleteBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (CatNameTb.Value == "" || DescriptionTb.Value == "")
                {
                    ErrMsg.Text = "Missing Data!!";
                }
                else
                {
                    string CName = CatNameTb.Value;
                    string CDesc = DescriptionTb.Value;



                    string Query = "delete from category_tbl where catId='{0}'";
                    Query = string.Format(Query, CategoriesList.SelectedRow.Cells[1].Text);
                    con.SetData(Query);
                    ShowCategories();
                    ErrMsg.Text = " Category Deleted!!";
                    CatIdTb.Value = "";
                    CatNameTb.Value = " ";
                    DescriptionTb.Value = " ";
                }
            }
            catch (Exception ex)
            {
                ErrMsg.Text = ex.Message;
            }
        }
    }
}