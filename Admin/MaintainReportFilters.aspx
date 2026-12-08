<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="MaintainReportFilters.aspx.vb" Inherits="Customer_Portal.MaintainReportFilters" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <!-- MAINTAIN REPORT FILTERS -->
    <div align="center">

        <table width="75%">
            <tr>
                <td colspan="2" align="left">
                    <h3>Maintain Report Charge Code Filters</h3>
                </td>
                <td colspan="2" align="right">
                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="SiteAdministration.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back To Site Administration</asp:HyperLink></td>
            </tr>
            <tr>
                <td colspan="3">
                    <p>Report Charge Code filters are used to exclude charge codes from reporting.</p>
                </td>
                <td rowspan="7" valign="top">
                    <asp:Panel ID="pnlInstructions" runat="server" CssClass="Notes" Width="280px">
                        <p align="center" style="color: mediumblue">Reports Using Filters</p>
                        <p style="font-size: 8pt;">&nbsp;&nbsp;&nbsp;Charges by Date of Entry / Date of Service</p>
                        <p style="font-size: 8pt;">&nbsp;&nbsp;&nbsp;Payments by Date of Service / Date of Service</p>
                        <p style="font-size: 8pt;">&nbsp;&nbsp;&nbsp;Payment Detail by Date of Entry</p>
                        <p style="font-size: 8pt;">&nbsp;&nbsp;&nbsp;Payment Summary by Date of Entry</p>
                        <p style="font-size: 8pt;">&nbsp;&nbsp;&nbsp;Adjustments by Date of Entry / Date of Service</p>
                        <p style="font-size: 8pt;">&nbsp;&nbsp;&nbsp;Adjustment Detail by Date of Entry</p>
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
                        <asp:ListItem Value="0">SELECT Charge Group</asp:ListItem>
                        <asp:ListItem Value="1">ESO Charge Codes</asp:ListItem>
                        <asp:ListItem Value="2">Tritech Charge Codes</asp:ListItem>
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
                <td colspan="3">
                    <asp:GridView ID="gvFilter" runat="server"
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
                            <asp:TemplateField HeaderText="Exclude" SortExpression="Exclude">
                                <ItemTemplate>
                                    <asp:CheckBox ID="cbExclude" runat="server" Checked='<%# IIF(Eval("Exclude").ToString().Equals("1"), True, False) %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <FooterStyle BackColor="#CCCCCC" />
                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                        <EmptyDataTemplate>There are no charge codes to display.</EmptyDataTemplate>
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

