<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Dashboard.aspx.vb" Inherits="Customer_Portal.Dashboard" MaintainScrollPositionOnPostBack="true"%>

<%@ Register assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" namespace="System.Web.UI.DataVisualization.Charting" tagprefix="asp" %>


<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">
  
     <!-- LEVEL OF SERVICE --> 
     <div align="center">

         <!-- Level Of Service months 1-12 -->
         <!-- Green color = #99CC00 -->
        <table width="70%">
            <tr>
                <td align="right" colspan="2" style="white-space:nowrap; font-weight: bold;">Select Date Period To View:&nbsp;&nbsp;
                    <asp:DropDownList ID="ddlVersion" runat="server" AutoPostBack="true" Height="24px">
                        <asp:ListItem Value="DOE">Date of Entry</asp:ListItem>
                        <asp:ListItem Value="DOS">Date of Service</asp:ListItem>
                    </asp:DropDownList>
                    <asp:LinkButton ID="lnkExportAllToPDF" runat="server" CssClass="ExportLink">Export All to PDF</asp:LinkButton>
                </td>
            </tr>
            <tr>
                <td align="left" style="white-space:nowrap"><h3><asp:Label ID="lbLevelOfService" runat="server" /></h3></td>
                <td align="right" valign="bottom"><asp:LinkButton ID="lbExportLevelOfService" runat="server" CssClass="ExportLink">Export To Excel</asp:LinkButton></td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Label ID="lblevelOfService12" Text="Level of Service records are not available" runat="server" Visible="false" CssClass="NoRecords"></asp:Label>
                    <asp:GridView ID="gvLevelOfService12" runat="server" width="100%"
                        BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3" 
                        ForeColor="Black" GridLines="Vertical">
                        <FooterStyle BackColor="#CCCCCC" />
                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" />
                        <AlternatingRowStyle BackColor="#CCCCCC" />
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left">
                    <p style="font-size: 10px">* Current month totals include through prior day.</p>
                </td>
            </tr>

            <!-- Level of Service months 13-24 -->
            <tr>
            <td colspan="2">
                <asp:GridView ID="gvLevelOfService24" runat="server" width="100%"
                    BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3" 
                    ForeColor="Black" GridLines="Vertical">
                    <FooterStyle BackColor="#CCCCCC" />
                    <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                    <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" />
                    <AlternatingRowStyle BackColor="#CCCCCC" />
                </asp:GridView>
            </td>
        </tr>
        <tr><td><br /></td></tr>


         <!-- EMS Billing months 1-12 -->
        <tr>
            <td align="left" style="white-space:nowrap"><h3><asp:Label ID="lbEMSBilling" runat="server" /></h3></td>
            <td align="right" valign="bottom"><asp:LinkButton ID="lbExportEMSBilling" runat="server" CssClass="ExportLink">Export To Excel</asp:LinkButton></td>
        </tr>
        <tr>
            <td colspan="2">
                      <asp:Label ID="lbEMSBilling12" Text="EMS Billing records are not available" runat="server" Visible="false" CssClass="NoRecords"></asp:Label>
                <asp:GridView ID="gvEMSBilling12" runat="server" width="100%"
                    BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3" 
                    ForeColor="Black" GridLines="Vertical">
                    <FooterStyle BackColor="#CCCCCC" />
                    <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                    <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" />
                    <AlternatingRowStyle BackColor="#CCCCCC" />
                </asp:GridView>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left">
                <p style="font-size: 10px">* Current month totals include through prior day.</p>
            </td>
        </tr>


         <!-- EMS Billing months 13-24 -->
         <tr >
            <td colspan="2">
                <asp:GridView ID="gvEMSBilling24" runat="server" width="100%"
                    BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3" 
                    ForeColor="Black" GridLines="Vertical">
                    <FooterStyle BackColor="#CCCCCC" />
                    <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                    <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" />
                    <AlternatingRowStyle BackColor="#CCCCCC" />
                </asp:GridView>
            </td>
        </tr>
        <tr><td><br /></td></tr>


        <!-- EMS Billing Charting -->
        <tr><td><br /></td></tr>
        <tr>
            <td></td>
            <td align="right" valign="bottom"><asp:LinkButton ID="lbExportChart" runat="server" CssClass="ExportLink">Export To PDF</asp:LinkButton></td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:Chart ID="EMSBillingChart" runat="server" Width="975px" Height="500px" BorderlineColor="Black" BorderlineDashStyle="Solid" BorderlineWidth="1" >
                    <series>
                         <asp:Series Name="Charge" ChartArea="ChartArea1" ChartType="Line" Legend="Legend1" LegendText="Charge">                
                         </asp:Series>
                         <asp:Series Name="Revenue" ChartArea="ChartArea1" ChartType="Line" Legend="Legend1" LegendText="Revenue">                
                         </asp:Series>
                    </series>
                    <chartareas>
                        <asp:ChartArea Name="ChartArea1">
                        </asp:ChartArea>
                    </chartareas>
                    <Legends>
                        <asp:Legend BackColor="White" Name="Legend1" LegendStyle="Row" Alignment="Center" Docking="Bottom" >                
                        </asp:Legend>            
                    </Legends>
                    <Titles>
                        <asp:Title Alignment="TopLeft" Font="Verdana, 11pt, style=Bold" Name="Title1" Text="EMS Billing - 12 Month Activity">
                        </asp:Title>
                    </Titles>
                </asp:Chart>
            </td>
        </tr>
    </table>
    </div>

</asp:Content>
