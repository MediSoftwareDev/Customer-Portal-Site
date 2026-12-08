<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="EmailAlertSubscribers.aspx.vb" Inherits="Customer_Portal.EmailAlertSubscribers" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Header" runat="server">
    <style type="text/css">
        .button {
            cursor: pointer
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BodyContent" runat="server">

 
            <div id="GridViewDiv" runat="server">
                <!-- gridview here -->
                <asp:SqlDataSource ID="OrderDataSource" runat="server" SelectCommand="spMaint_GetActiveEmailAlertSubscriptions" SelectCommandType="StoredProcedure">
                </asp:SqlDataSource>
                
                <div>
                    
                    <h3 id="header" runat="server">Active Email Alert Subscribers</h3>
                </div>
                <div>
                    <asp:GridView ID="OrderGrid" runat="server" DataSourceID="OrderDataSource" DataKeyNames="UserID" AutoGenerateColumns="false" AllowSorting="true" AllowPaging="true" CellPadding="2" CellSpacing="0" Width="930" EmptyDataText="No data matches the search criteria.">
                        <HeaderStyle BackColor="Gainsboro" />
                        <Columns>
                            <asp:BoundField DataField="Email" HeaderText="Email" SortExpression="email" ItemStyle-Width="150" />
                            <asp:BoundField DataField="FirstName" HeaderText="First Name" SortExpression="FirstName" ItemStyle-Width="30" />
                            <asp:BoundField DataField="Lastname" HeaderText="Last Name" SortExpression="LastName" ItemStyle-Width="30" />
                        </Columns>
                    </asp:GridView>
                </div>
                <br /><br />
                <asp:Button ID="btnExcelExport" runat="server" Text="Download Excel File" OnClick="btnExportToExcel_Click" CssClass="button" /><br /><br />
                <a href="/Admin/SiteAdministration.aspx">Return to Main Administration Menu</a>
               
            </div>
 

</asp:Content>
