<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="MaintainAccountExecutive.aspx.vb" Inherits="Customer_Portal.MaintainAccountExecutive" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <!-- MAINTAIN ACCOUNT EXECUTIVE -->
    <div align="center">

        <table width="60%">
            <tr>
                <td align="left">
                    <h3>Maintain Account Executive</h3>
                </td>
                <td colspan="2" align="right">
                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="SiteAdministration.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back To Site Administration</asp:HyperLink></td>
            </tr>
            <tr>
                <td colspan="3">
                    <p>Account Executives are Medicount staff responsible for each client company.</p>
                </td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td colspan="3">
                    <table>
                        <tr>
                            <td>
                                <asp:Button ID="btnSave" Text="Save Changes" runat="server" CssClass="button" />
                            </td>
                            <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td>
                            <td>
                                <asp:Label ID="lblSearch" runat="server" Text="Company Name/ Acct.Executive Name/ Acct.Executive EmailID like "></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="txtSearch" runat="server" Text=""></asp:TextBox>
                            </td>
                            <td>
                                <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="button" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="3">
                    <asp:Label ID="lbSaveError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
                    <asp:Label ID="lbSaveSuccess" runat="server" EnableViewState="False" CssClass="SuccessMsg"></asp:Label>
                </td>
            </tr>
            <tr>
                <td></td>
                <td align="left">
                    <asp:LinkButton ID="lbExport" runat="server" CssClass="ExportLink">Export To Excel</asp:LinkButton></td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:GridView ID="gvExecutive" runat="server"
                        AllowPaging="True"
                        AllowSorting="False"
                        AutoGenerateColumns="False"
                        CellPadding="3"
                        CellSpacing="0"
                        ForeColor="Black"
                        GridLines="Vertical"
                        PageSize="50"
                        BackColor="White"
                        BorderColor="#999999"
                        BorderStyle="Solid"
                        BorderWidth="1px"
                        Width="630px">

                        <Columns>
                            <asp:BoundField DataField="Company_ID" HeaderText="x" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="OrigAcctExec" HeaderText="x" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="CompanyName" HeaderText="Company Name" ItemStyle-Wrap="false" />
                            <asp:BoundField DataField="CompanyNumber" HeaderText="Company #" ItemStyle-Wrap="false" ItemStyle-HorizontalAlign="Center" />
                            <asp:TemplateField HeaderText="Acct.Executive">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtAcctExec" runat="server" Text='<%#Eval("AcctExecName")%>' Width="150px" Font-Size="9pt" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="OrigAcctExecPhoneNumber" HeaderText="x" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:TemplateField HeaderText="Phone #">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtAcctExecPhoneNo" runat="server" Text='<%#Eval("AcctExecPhoneNumber")%>' Width="110px" Font-Size="9pt" />
                                </ItemTemplate>
                            </asp:TemplateField>
                             <asp:BoundField DataField="OrigAcctExecEmailID" HeaderText="x" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:TemplateField HeaderText="Email ID">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtAcctExecEmailID" runat="server" Text='<%#Eval("AcctExecEmailID")%>' Width="160px" Font-Size="9pt" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <FooterStyle BackColor="#CCCCCC" />
                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                        <EmptyDataTemplate>No Account Executives found</EmptyDataTemplate>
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
        </table>
    </div>

</asp:Content>
