<%@ Page Title="" Language="C#" MasterPageFile="~/views/admin/AdminMaster.Master" AutoEventWireup="true" CodeBehind="seller.aspx.cs" Inherits="WebApplication4.views.admin.seller" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MyContent" runat="server">
    <div class="container-fluid">
        <div class="row">

            <div class="col">
                <h3 class="text-center mt-4">Manage Sellers</h3>
            </div>
        </div>

        <div class="row">
            <div class="col-md-4 mt-5 pl-3">
                <div class="mb-3">
                    <label for="" class="form-label text-success ">Seller Id</label>
                    <input type="number" placeholder="Seller id" autocomplete="off" runat="server" id="SIdTb" class="form-control mt-1" />
                </div>
                <div class="mb-3">
                    <label for="" class="form-label text-success ">Seller Name</label>
                    <input type="text" placeholder="Seller Name" autocomplete="off" runat="server" id="SNameTb" class="form-control mt-1" />
                </div>
                <div class="mb-3">
                    <label for="" class="form-label text-success ">Seller Email</label>
                    <input type="email" placeholder="Seller's Email" runat="server" id="EmailTb" autocomplete="off" class="form-control mt-1" />
                </div>
                <div class="mb-3">
                    <label for="" class="form-label text-success ">Seller Phone</label>
                    <input type="text" placeholder="Contact Number" runat="server" id="PhoneTb" autocomplete="off" class="form-control mt-1" />
                </div>
                <div class="mb-3">
                    <label for="" class="form-label text-success ">Seller Password</label>
                    <input type="text" placeholder="Password" runat="server" id="PasswordTb" autocomplete="off" class="form-control mt-1" />
                </div>

      

                 <asp:Label runat="server" ID="ErrMsg" class="text-danger mt-3 mb-3 justify-content-center align-items-center"></asp:Label>

                <div class="row">
                  
                    <div class="col d-grid">
                        <asp:Button Text="Update" ID="UpdateBtn" runat="server" class="btn btn-warning btn-block btn" OnClick="UpdateBtn_Click"  />
                    </div>
                    <div class="col d-grid">
                        <asp:Button Text="Save" ID="SaveBtn" runat="server" class="btn btn-success btn-block btn" OnClick="SaveBtn_Click"  />
                    </div>
                    <div class="col d-grid">
                        <asp:Button Text="Delete" ID="DeleteBtn" runat="server" class="btn btn-danger btn-block btn" OnClick="DeleteBtn_Click" />
                    </div>
                </div>
                    </div>
            
            <div class="col-md-8">
                <asp:GridView ID="SellerList" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" class="table table table-striped" AutoGenerateSelectButton="True" OnSelectedIndexChanged="SellerList_SelectedIndexChanged" >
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
