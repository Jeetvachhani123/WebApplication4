<%@ Page Title="" Language="C#" MasterPageFile="~/views/admin/AdminMaster.Master" AutoEventWireup="true" CodeBehind="category.aspx.cs" Inherits="WebApplication4.views.admin.category" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MyContent" runat="server">
    <div class="container-fluid">
        <div class="row">

            <div class="col">
                <h3 class="text-center mt-4">Manage Categories</h3>
            </div>
        </div>

        <div class="row">
            <div class="col-md-4 mt-5 pl-3">
                <div class="mb-3">
                    <label for="" class="form-label text-success ">Category id</label>
                    <input type="number" placeholder="id" autocomplete="off" class="form-control mt-1" runat="server" id="CatIdTb" />
                </div>
                <div class="mb-3">
                    <label for="" class="form-label text-success ">Category Name</label>
                    <input type="text" placeholder="Name" autocomplete="off" class="form-control mt-1" runat="server" id="CatNameTb" />
                </div>
                <div class="mb-3">
                    <label for="" class="form-label text-success ">Category Description</label>
                    <input type="text" placeholder="Description" autocomplete="off" class="form-control mt-1" runat="server" id="DescriptionTb" />
                </div>




                <asp:Label runat="server" ID="ErrMsg" class="text-danger mt-3 mb-3 justify-content-center align-items-center"></asp:Label>
                <div class="row">
                  
                    <div class="col d-grid">
                          
                        <asp:Button ID="EditBtn" Text="Update" runat="server" class="btn btn-warning btn-block btn" OnClick="EditBtn_Click" />
                    </div>
                    <div class="col d-grid">
                        <asp:Button ID="savebtn" Text="Save" runat="server" class="btn btn-success btn-block btn" OnClick="savebtn_Click" />
                    </div>
                    <div class="col d-grid">
                        <asp:Button ID="deleteBtn" Text="Delete" runat="server" class="btn btn-danger btn-block btn" OnClick="deleteBtn_Click" />
                    </div>
                </div>
            </div>


            <div class="col-md-8">
                <asp:GridView ID="CategoriesList" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" class="table table-striped" AutoGenerateSelectButton="True" OnSelectedIndexChanged="CategoriesList_SelectedIndexChanged">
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
