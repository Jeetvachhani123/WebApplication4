<%@ Page Title="" Language="C#" MasterPageFile="~/views/seller/Seller.Master" AutoEventWireup="true" CodeBehind="seller.aspx.cs" Inherits="WebApplication4.views.seller.seller" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function PrintBill() {
            var PGrid = document.getElementById('<%=BillList.ClientID%>')
            PGrid.bordr = 0;
            var PWin = window.open('', 'PrintGrid', 'left=100,top=100,width=1024,height=768,tollbar=0,scrollbars=1,status = 0,resizeable = 1');
            PWin.document.write(PGrid.outerHTML);
            PWin.document.close();
            PWin.focus();
            PWin.print();
            PWin.close();
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
  <div class="container-fluid">
        <div class="row">
        </div>

        <div class="row">
            <div class="col-md-5">
                <h3 class="mt-3 text-dark text-center">Book Details</h3>
                <div class="row ">
                    <div class="col">
                        <div class="mt-3">
                            <label for="" class="form-label text-success ">Product Name</label>
                            <input type="text" placeholder="Product Name" autocomplete="off" runat="server" id="BNameTb" class="form-control mt-1" />
                        </div>
                    </div>
                    <div class="col">
                        <div class="mt-3">
                            <label for="" class="form-label text-success ">Product Price</label>
                            <input type="text" placeholder="Price" autocomplete="off" runat="server" id="BPriceTb" class="form-control mt-1 " />
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col">
                        <div class="mt-3">
                            <label for="" class="form-label text-success ">Quantity</label>
                            <input type="text" placeholder="Quantity" autocomplete="off" runat="server" id="BQtyTb" class="form-control mt-1" />
                        </div>
                    </div>
                    <div class="col">
                        <div class="mt-3">
                            <label for="" class="form-label text-success ">Billing Date</label>
                            <input type="datetime"  runat="server" id="DateTb" class="form-control mt-1" />
                        </div>
                    </div>
                    </div>
                <div class="row">
                    <div class="row mt-3 ">
                        <div class="col d-grid ml-3">
                            <asp:Button  id="AddToBillBtn" Text="Add To Bill" runat="server" class="btn btn-warning btn-block btn" OnClick="AddToBillBtn_Click"  />
                        </div>
                    </div>
                    </div>
                        
               
                <div class="row mt-5 ">
                       <h4 class="mt-3 text-dark text-center">Book List</h4>
                    <div class="col">
                        <asp:GridView ID="SellingList" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" class="table  table-bordered" AutoGenerateSelectButton="True" OnSelectedIndexChanged="SellingList_SelectedIndexChanged" >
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
            <div class="col-md-7">
                 <h4 class="mt-3 text-danger text-center" >Client's Bill</h4>
                    <div class="col">
                        <asp:GridView ID="BillList" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" class="table table table-striped" AutoGenerateSelectButton="True">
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
                    <div class="d-grid">
                                <asp:Label runat="server" ID="GrdTotalTb" class="text-danger text-center"></asp:Label><br />
                          <asp:Label runat="server" ID="TempMsg" class="text-danger text-center"></asp:Label><br />
                            <asp:Button OnClientClick="PrintBill()" Text="Print" runat="server" class="btn btn-warning btn-block btn"  /></div>
                    </div>

            </div>
        </div>
    </div>

   
</asp:Content>
