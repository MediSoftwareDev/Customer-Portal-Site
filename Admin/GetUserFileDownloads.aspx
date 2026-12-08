<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="GetUserFileDownloads.aspx.vb" Inherits="Customer_Portal.GetUserFileDownloads" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Header" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BodyContent" runat="server">

    <!-- Set Download search parameters -->
    <div align="center">

        <table width="70%">
            <tr>
                <td colspan="2" align="left" width="20%">
                    <h3>User File Download History</h3>
                </td>
                <td align="right">
                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="SiteAdministration.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back To Site Administration</asp:HyperLink></td>
            </tr>
            <tr>
                <td colspan="3">
                    <p>Get File Download History by Date Range (required), or User Name, Company (optional)</p>
                </td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td width="10%">Begin Date:</td>
                <td>
                    <asp:TextBox ID="tbBeginDate" runat="server" CssClass="datebox" />
                    <asp:RequiredFieldValidator ID="RequiredBeginDate" runat="server" ControlToValidate="tbBeginDate" SetFocusOnError="True" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="GetHistory"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="BeginDateValidator" runat="server" ControlToValidate="tbBeginDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="GetHistory" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                </td>
            </tr>
            <tr>
                <td>End Date:</td>
                <td>
                    <asp:TextBox ID="tbEndDate" runat="server" CssClass="datebox" />
                    <asp:RequiredFieldValidator ID="RequiredEndDate" runat="server" ControlToValidate="tbEndDate" SetFocusOnError="True" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="GetHistory"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="EndDateValidator" runat="server" ControlToValidate="tbEndDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="GetHistory" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                </td>
            </tr>
            <tr>
                <td style="white-space: nowrap">User Name:</td>
                <td style="white-space: nowrap">
                    <asp:TextBox ID="tbUserName" runat="server" Width="160px" MaxLength="50"></asp:TextBox>
                </td>
                <td>
                    <asp:RegularExpressionValidator ID="ValidateUserName" runat="server" ControlToValidate="tbUserName" Display="Dynamic" ValidationExpression="^[\s\S]{6,50}$" ErrorMessage="User Name must be between 6 and 50 characters<br>" ForeColor="Red" ValidationGroup="GetHistory" />
                </td>
            </tr>

            <tr>
                <td>Company:</td>
                <td style="white-space: nowrap">
                    <asp:DropDownList ID="ddlCompany" runat="server" Height="24px" />
                </td>
            </tr>

            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Button ID="btnGetHistory" runat="server" Text="Get Download History" ValidationGroup="GetHistory" Style="cursor: pointer" />
                </td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>
        </table>
    </div>

    <div>

        <asp:GridView ID="gvDownloads" runat="server"
            AllowPaging="False"
            AllowSorting="False"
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
                <asp:BoundField DataField="DownloadID" HeaderText="DownloadID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />

                <asp:TemplateField HeaderText="Download Date">
                    <ItemTemplate>
                        <asp:Label ID="lbDownloadDate" runat="server" Text='<%# Bind("DownloadDate")%>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Company">
                    <ItemTemplate>
                        <asp:Label ID="lbCompany" runat="server" Text='<%# Bind("Company")%>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="User Name">
                    <ItemTemplate>
                        <asp:Label ID="lbUserName" runat="server" Text='<%# Bind("UserName")%>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="File Name">
                    <ItemTemplate>
                        <asp:Label ID="lbFileName" runat="server" Text='<%# Bind("FileName")%>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Display Name">
                    <ItemTemplate>
                        <asp:Label ID="lbDisplayName" runat="server" Text='<%# Bind("DisplayName")%>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="File Location">
                    <ItemTemplate>
                        <asp:Label ID="lbFileLocation" runat="server" Text='<%# Bind("FileLocation")%>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Download Page">
                    <ItemTemplate>
                        <asp:Label ID="lbDownloadPage" runat="server" Text='<%# Bind("DownloadPage")%>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Browser">
                    <ItemTemplate>
                        <asp:Label ID="lbBrowser" runat="server" Text='<%# Bind("Browser")%>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>


            </Columns>
            <FooterStyle BackColor="#CCCCCC" />
            <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
            <EmptyDataTemplate>No download data found for search criteria.</EmptyDataTemplate>
            <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
            <EditRowStyle BackColor="#ffff99" Font-Size="8pt" />
            <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" HorizontalAlign="Left" />
            <AlternatingRowStyle BackColor="#CCCCCC" />
        </asp:GridView>
    </div>
</asp:Content>
