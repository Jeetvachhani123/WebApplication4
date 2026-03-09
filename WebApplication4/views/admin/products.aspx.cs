using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication4.views.admin
{
    public partial class products : System.Web.UI.Page
    {
        Models.function con;
        protected void Page_Load(object sender, EventArgs e)
        {
            con = new Models.function();
            if (!IsPostBack)
            {
                ShowProducts();
                GetCategories();

            }
        }
        private void GetCategories()
        {
            string Query = "select * from category_tbl";
            pcatCb.DataTextField = con.GetData(Query).Columns["catName"].ToString();
            pcatCb.DataValueField = con.GetData(Query).Columns["catId"].ToString();
            pcatCb.DataSource = con.GetData(Query);
            pcatCb.DataBind();
        }
        private void ShowProducts()
        {
            string Query = "select * from product_tbl";
            ProductList.DataSource = con.GetData(Query);
            ProductList.DataBind();
            
        }

        protected void SaveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (pIdTb.Value == "" || pNameTb.Value == "" || pcatCb.SelectedIndex == -1 || QtyTb.Value == "" || PriceTb.Value == "" || date.Value == "")
                {
                    ErrMsg.Text = "Missing Data!!";
                }
                else
                {
                    string Bid = pIdTb.Value;
                    string BName = pNameTb.Value;

                    string BCategory = pcatCb.SelectedValue.ToString();
                    int Quantity = Convert.ToInt32(QtyTb.Value);
                    int Price = Convert.ToInt32(PriceTb.Value);
                    string date1 = Convert.ToString(date.Value);

                    string Query = "insert into product_tbl values('{0}','{1}','{2}','{3}','{4}','{5}')";
                    Query = string.Format(Query, Bid, BName, BCategory, Quantity, Price, date1);
                    con.SetData(Query);
                    ShowProducts();
                    pIdTb.Value = "";
                    pNameTb.Value = "";
                    pcatCb.SelectedIndex = -1;
                    QtyTb.Value = "";
                    PriceTb.Value = "";
                    date.Value = "";
                }

            } catch (Exception ae)
            {
                ErrMsg.Text = ae.Message;
            }
        }

        protected void UpdateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (pIdTb.Value == "" || pNameTb.Value == "" || pcatCb.SelectedIndex == -1 || QtyTb.Value == "" || PriceTb.Value == "" || date.Value == "")
                {
                    ErrMsg.Text = "Missing Data!!";
                }
                else
                {
                    string Bid = pIdTb.Value;
                    string BName = pNameTb.Value;

                    string BCategory = pcatCb.SelectedValue.ToString();
                    int Quantity = Convert.ToInt32(QtyTb.Value);
                    int Price = Convert.ToInt32(PriceTb.Value);
                    string date1 = Convert.ToString(date.Value);
                    string Query = "update product_tbl set Pname = '{0}', Pcategory = '{1}', Product_price = '{2}', Pqty = '{3}', Edate = '{4}' where Pid = '{5}'";
                    Query = string.Format(Query, Bid, BName, BCategory, Quantity, Price, date1);
                    con.SetData(Query);
                    ShowProducts();
                    pIdTb.Value = "";
                    pNameTb.Value = "";
                    pcatCb.SelectedIndex = -1;
                    QtyTb.Value = "";
                    PriceTb.Value = "";
                    date.Value = "";
                }

            }
            catch (Exception ae)
            {
                ErrMsg.Text = ae.Message;
            }
        }

        protected void DeleteBtn_Click(object sender, EventArgs e)
        {

            try
            {
                if (pIdTb.Value == "" || pNameTb.Value == "" || pcatCb.SelectedIndex == -1 || QtyTb.Value == "" || PriceTb.Value == "" || date.Value == "")
                {
                    ErrMsg.Text = "Missing Data!!";
                }
                else
                {
                    string Bid = pIdTb.Value;
                    string BName = pNameTb.Value;

                    string BCategory = pcatCb.SelectedValue.ToString();
                    int Quantity = Convert.ToInt32(QtyTb.Value);
                    int Price = Convert.ToInt32(PriceTb.Value);
                    string date1 = Convert.ToString(date.Value);
                    string Query = "delete from  product_tbl where Pid = '{0}'";
                    Query = string.Format(Query, Bid);
                    con.SetData(Query);
                    ShowProducts();
                    pIdTb.Value = "";
                    pNameTb.Value = "";
                    pcatCb.SelectedIndex = -1;
                    QtyTb.Value = "";
                    PriceTb.Value = "";
                    date.Value = "";
                }

            }
            catch (Exception ae)
            {
                ErrMsg.Text = ae.Message;
            }
        }

        int key = 0;
        protected void ProductList_SelectedIndexChanged(object sender, EventArgs e)
        {

            pIdTb.Value = ProductList.SelectedRow.Cells[1].Text;
            pNameTb.Value = ProductList.SelectedRow.Cells[2].Text;
            pcatCb.SelectedValue = ProductList.SelectedRow.Cells[3].Text;
            QtyTb.Value = ProductList.SelectedRow.Cells[4].Text;
            PriceTb.Value = ProductList.SelectedRow.Cells[5].Text;
            date.Value = ProductList.SelectedRow.Cells[6].Text;


            if (pNameTb.Value == "")
            {
                key = 0;
            }
            else
            {
                key = Convert.ToInt32(ProductList.SelectedRow.Cells[1].Text);
            }
        }
    }
}