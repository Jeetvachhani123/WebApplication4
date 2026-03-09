<%@ Page Title="" Language="C#" MasterPageFile="~/views/admin/AdminMaster.Master" AutoEventWireup="true" CodeBehind="products.aspx.cs" Inherits="WebApplication4.views.admin.products" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MyContent" runat="server">
      <div class="container-fluid">
        <div class="row">

            <div class="col">
                <h3 class="text-center mt-4">Products details</h3>
            </div>
        </div>

        <div class="row">
            <div class="col-md-4 mt-5 pl-3">
                <div class="mb-3">
                    <label for="" class="form-label text-success ">Product Id</label>
                    <input type="text" placeholder="Title" autocomplete="off" class="form-control mt-1" id="pIdTb" runat="server" />
                </div>
                <div class="mb-3">
                    <label for="" class="form-label text-success ">Product Name</label>
                    <input type="text" placeholder="Name" autocomplete="off" class="form-control mt-1" id="pNameTb" runat="server" />
                </div>
                <div class="mb-3">
                    <label for="" class="form-label text-success ">Product Category</label>
                    <asp:DropDownList ID="pcatCb" runat="server" class="form-control"></asp:DropDownList>
                </div>
                <div class="mb-3">
                    <label for="" class="form-label text-success ">Product Price</label>
                    <input id="PriceTb" runat="server" type="text" placeholder="Price" autocomplete="off" class="form-control mt-1" />
                </div>
                <div class="mb-3">
                    <label for="" class="form-label text-success ">Product Quantity</label>
                    <input id="QtyTb" runat="server" type="text" placeholder="Quantity" autocomplete="off" class="form-control mt-1" />
                </div>
                <div class="mb-3">
                    <label for="" class="form-label text-success ">Expiry Date</label>
                    <input id="date" runat="server" type="date" placeholder="expiry date" autocomplete="off" class="form-control mt-1" />
                </div>
                <div>
                    <div class="row">
                          <asp:Label runat="server" ID="ErrMsg" class="text-danger"></asp:Label>
                        <div class="col d-grid">
                            <asp:Button id="UpdateBtn" Text="Update" runat="server" class="btn btn-warning btn-block btn" OnClick="UpdateBtn_Click"  /></div>
                        <div class="col d-grid">
                            <asp:Button  id="SaveBtn" Text="Save" runat="server" class="btn btn-success btn-block btn" OnClick="SaveBtn_Click" /></div>
                        <div class="col d-grid">
                            <asp:Button id="DeleteBtn" Text="Delete" runat="server" class="btn btn-danger btn-block btn" OnClick="DeleteBtn_Click"  /></div>
                    </div>
                </div>
            </div>
            <div class="col-md-8">
                <asp:GridView ID="ProductList" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" class="table table table-striped" AutoGenerateSelectButton="True" OnSelectedIndexChanged="ProductList_SelectedIndexChanged">
                    <AlternatingRowStyle BackColor="White" />
                    <EditRowStyle BackColor="#7C6F57" />
                    <FooterStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="#666666" ForeColor="White" HorizontalAlign="Center" />
                    <RowStyle BackColor="#E3EAEB" />
                    <SelectedRowStyle BackColor="#C5BBAF" Font-Bold="True" ForeColor="#333333" />
                    <SortedAscendingCellStyle BackColor="#F8FAFA" />
                    <SortedAscendingHeaderStyle BackColor="#246B61" />
                    <SortedDescendingCellStyle BackColor="#D4DFE1" />
                    <SortedDescendingHeaderStyle BackColor="#15524A" />
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>
