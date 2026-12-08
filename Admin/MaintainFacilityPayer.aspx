<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="MaintainFacilityPayer.aspx.vb" Inherits="Customer_Portal.MaintainFacilityPayer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <!-- MAINTAIN REPORT CATEGORIES -->
    <div align="center">

        <table width="70%">
            <tr>
                <td colspan="2" align="left">
                    <h3>Maintain Correctional/Non-Correctional Facility Payer</h3>
                </td>
                <td colspan="2" align="right">
                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="SiteAdministration.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back To Site Administration</asp:HyperLink></td>
            </tr>
            <tr>
                <td colspan="3">
                    <p>Facility Payer group are from ESO used for reporting </p>
                </td>
                <td rowspan="5" valign="top">
                    <asp:Panel ID="pnlInstructions" runat="server" CssClass="Notes" Width="200px">
                        <p align="center" style="color: mediumblue">Reports Using Categories</p>
                        <p style="font-size: 8pt;">&nbsp;&nbsp;&nbsp;Facility Summary Report</p>
                        <p style="font-size: 8pt;">&nbsp;&nbsp;&nbsp;Client Review by Facility Payer</p>
                    </asp:Panel>
                </td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td>
                    <table>
                        <tr>
                            <td>
                                <asp:Button ID="btnSave" Text="Save Changes" runat="server" CssClass="button" />
                            </td>
                            <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>
                            <td>
                                <asp:Label ID="lblSearch" runat="server" Text="Payer Name/Code like "></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="txtSearch" runat="server" Width ="300px" Text=""></asp:TextBox>
                            </td>
                            <td>
                                <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="button" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:GridView ID="gvFacilityPayer" runat="server"
                        AllowPaging="False"
                        AllowSorting="True"
                        AutoGenerateColumns="False"
                        CellPadding="3"
                        ForeColor="Black"
                        GridLines="Vertical"
                        PageSize="20"
                        BackColor="White"
                        BorderColor="#999999"
                        BorderStyle="Solid"
                        BorderWidth="1px">
                        <Columns>
                            <asp:BoundField DataField="PayerCode" HeaderText="Payer Code"  />
                            <asp:BoundField DataField="PayerName" HeaderText="Payer Name" />
                            <asp:BoundField DataField="PayerGroupName" HeaderText="Payer Group" />
                            <asp:BoundField DataField="OrgFacilityPayerType" HeaderText="x" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:TemplateField HeaderText="Facility Payer Type">
                                <ItemTemplate>
                                    <asp:DropDownList ID="ddlFacilityPayerType" runat="server" CssClass="dropdown" Font-Size="9pt"></asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <FooterStyle BackColor="#CCCCCC" />
                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                        <EmptyDataTemplate>There are not users for this company.</EmptyDataTemplate>
                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                        <EditRowStyle BackColor="#ffff99" Font-Size="8pt" />
                        <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" HorizontalAlign="Left" />
                        <AlternatingRowStyle BackColor="#CCCCCC" />
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td colspan="3">
                    <asp:Label ID="lbError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
                    <asp:Label ID="lbSuccess" runat="server" EnableViewState="False" CssClass="SucessMsg"></asp:Label>
                </td>
            </tr>
        </table>
    </div>

</asp:Content>
