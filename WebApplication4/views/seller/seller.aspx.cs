using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;


namespace WebApplication4.views.seller
{
    public partial class seller : System.Web.UI.Page
    {
        Models.function con;
        int Seller = login.User;
        String SName = login.UName;
        protected void Page_Load(object sender, EventArgs e)
        {
            con = new Models.function();
            if (!IsPostBack)
            {
                ShowBooks();
                DataTable dt = new DataTable();
                dt.Columns.AddRange(new DataColumn[5]
                {

                    new DataColumn("ID"),
                    new DataColumn("Book"),
                    new DataColumn("Price"),
                    new DataColumn("Quantity"),
                    new DataColumn("Total")
                }


            );
                ViewState["Bill"] = dt;
                this.BindGrid();
            }
        }
        protected void BindGrid()
        {
            BillList.DataSource = ViewState["Bill"];
            BillList.DataBind();

        }
        private void ShowBooks()
        {
            string Query = "select Pid as id,Pname as name,Pcategory as category,Product_price as price,Pqty as Quantity from product_tbl";
            // "select Pid as id,Pname as name,Pcategory as category,Product_price as price,Pqty as Quantity from product_tbl"
            SellingList.DataSource = con.GetData(Query);
            SellingList.DataBind();
        }
        int key = 0;
        int stock = 0;
        private void UpdateStock()
        {
            int NewQty;
            NewQty = Convert.ToInt32(SellingList.SelectedRow.Cells[3].Text);
            string Query = "update product_tbl set pqty='{0}' where pid = '{1}'";
            Query = string.Format(Query, NewQty, SellingList.SelectedRow.Cells[1].Text);
            con.SetData(Query);
            ShowBooks();
        }
        int Grdtotal = 0;
        int Amount;
        protected void AddToBillBtn_Click(object sender, EventArgs e)
        {
            if (BQtyTb.Value == "" || BPriceTb.Value == "" || BNameTb.Value == "")
            {

            }
            else
            {
                int total = Convert.ToInt32(BQtyTb.Value) * Convert.ToInt32(BPriceTb.Value);
                DataTable dt = (DataTable)ViewState["Bill"];
                dt.Rows.Add(BillList.Rows.Count + 1,
                BNameTb.Value.Trim(),
                BPriceTb.Value.Trim(),
                BQtyTb.Value.Trim(),
                total);
                ViewState["Bill"] = dt;

                this.BindGrid();
                UpdateStock();

                for (int i = 0; i < BillList.Rows.Count - 1; i++)
                {
                    Grdtotal = Grdtotal + Convert.ToInt32(BillList.Rows[i].Cells[5].Text);
                }
                Amount = Grdtotal;
                //GrdTotalTb.Text = "Rs" + Grdtotal; 
                BNameTb.Value = "";
                BPriceTb.Value = "";
                BQtyTb.Value = "";
                Grdtotal = 0;

            }

        }

        protected void SellingList_SelectedIndexChanged(object sender, EventArgs e)
        {
            BNameTb.Value = SellingList.SelectedRow.Cells[2].Text;
            stock = Convert.ToInt32(SellingList.SelectedRow.Cells[3].Text);
            BPriceTb.Value = SellingList.SelectedRow.Cells[4].Text;

            if (BNameTb.Value == "")
            {
                key = 0;
            }
            else
            {
                key = Convert.ToInt32(SellingList.SelectedRow.Cells[1].Text);
            }
        }
    }
}