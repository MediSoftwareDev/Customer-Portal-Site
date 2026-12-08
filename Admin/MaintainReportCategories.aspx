<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="MaintainReportCategories.aspx.vb" Inherits="Customer_Portal.MaintainReportCategories" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <!-- MAINTAIN REPORT CATEGORIES -->
    <div align="center">

        <table width="70%">
            <tr>
                <td colspan="2" align="left">
                    <h3>Maintain Report Categories</h3>
                </td>
                <td colspan="2" align="right">
                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="SiteAdministration.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back To Site Administration</asp:HyperLink></td>
            </tr>
            <tr>
                <td colspan="3">
                    <p>Report Categories are custom Medicount categories used for reporting in place of ESO categories.</p>
                </td>
                <td rowspan="5" valign="top">
                    <asp:Panel ID="pnlInstructions" runat="server" CssClass="Notes" Width="200px">
                        <p align="center" style="color: mediumblue">Reports Using Categories</p>
                        <p style="font-size: 8pt;">&nbsp;&nbsp;&nbsp;Dashboard</p>
                        <p style="font-size: 8pt;">&nbsp;&nbsp;&nbsp;Client Review</p>
                        <p style="font-size: 8pt;">&nbsp;&nbsp;&nbsp;Client Review Consolidated</p>
                        <p style="font-size: 8pt;">&nbsp;&nbsp;&nbsp;High Low Count</p>
                        <p style="font-size: 8pt;">&nbsp;&nbsp;&nbsp;For ESO, It will affect all Reports</p>
                    </asp:Panel>
                </td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td colspan="3">
                    <asp:DropDownList ID="ddlEditList" runat="server" AutoPostBack="true">
                        <asp:ListItem Value="0">SELECT Code Group</asp:ListItem>
                        <asp:ListItem Value="7">ESO Credit Codes</asp:ListItem>
                        <asp:ListItem Value="8">ESO Charge Codes</asp:ListItem>
                        <asp:ListItem Value="5">Tritech Credit Codes</asp:ListItem>
                        <asp:ListItem Value="6">Tritech Charge Codes</asp:ListItem>
                        <asp:ListItem Value="1">MEDI History Credit Codes</asp:ListItem>
                        <asp:ListItem Value="2">MEDI History Charge Codes</asp:ListItem>
                        <asp:ListItem Value="3">MBI History Credit Codes</asp:ListItem>
                        <asp:ListItem Value="4">MBI History Charge Codes</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="btnSave" Text="Save Changes" runat="server" CssClass="button" />
                </td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:GridView ID="gvCategory" runat="server"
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
                            <asp:BoundField DataField="Code_PKey" HeaderText="x" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="Code" HeaderText="Code" SortExpression="Code" />
                            <asp:BoundField DataField="Code_Desc" HeaderText="Code Desc" SortExpression="Code_Desc" />
                            <asp:BoundField DataField="Directory_Name" HeaderText="Directory" />
                            <asp:BoundField DataField="Billing_Description" HeaderText="Billing Desc" SortExpression="Billing_Description" />
                            <asp:BoundField DataField="OrigCategory" HeaderText="x" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:TemplateField HeaderText="Category">
                                <ItemTemplate>
                                    <asp:DropDownList ID="ddlCategory" runat="server" CssClass="dropdown" Font-Size="9pt"></asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="OrigNetRevenue" HeaderText="x" ItemStyle-CssClass="hiddencol"
                                HeaderStyle-CssClass="hiddencol" />
                            <asp:TemplateField HeaderText="Incl.NetRevenue">
                                <ItemTemplate>
                                    <asp:CheckBox ID="cbRevenue" runat="server" Checked='<%# IIf(Eval("NetRevenue").ToString().Equals("1"), True, False) %>' />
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

