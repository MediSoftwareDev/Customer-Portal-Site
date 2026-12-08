<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="MaintainUploadFileType.aspx.vb" Inherits="Customer_Portal.MaintainUploadFileType" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <!-- MAINTAIN UPLOAD FILE TYPE -->
    <div align="center">

        <table width="65%">
            <tr>
                <td colspan="2" align="left">
                    <h3>Maintain Send File Types</h3>
                </td>
                <td colspan="2" align="right">
                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="SiteAdministration.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back To Site Administration</asp:HyperLink></td>
            </tr>
            <tr>
                <td colspan="4">
                    <p>
                        Send File Types are used on the Send Files page. Inactive file types do not appear in drop down lists.<br />
                        The Notification Email address is the Exchange group that receives file upload notification emails.
                    </p>
                </td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:Button ID="btnAdd" Text="Add File Type" runat="server" CssClass="button" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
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
                    <asp:Label ID="lbError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
                    <asp:Label ID="lbSuccess" runat="server" EnableViewState="False" CssClass="SuccessMsg"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:GridView ID="gvUploadType" runat="server"
                        OnRowDataBound="gvUploadType_RowDataBound"
                        AllowPaging="False"
                        AllowSorting="False"
                        AutoGenerateColumns="False"
                        CellPadding="3"
                        ForeColor="Black"
                        GridLines="Vertical"
                        BackColor="White"
                        BorderColor="#999999"
                        BorderStyle="Solid"
                        BorderWidth="1px">
                        <Columns>
                            <asp:BoundField DataField="FileTypeID" HeaderText="FileTypeID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:TemplateField HeaderText="File Type Name">
                                <ItemTemplate>
                                    <asp:TextBox ID="tbFileTypeName" runat="server" Width="220px" Text='<%# Bind("FileTypeName")%>'></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="FileTypeNameRequired" runat="server" ControlToValidate="tbFileTypeName" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" />
                                    <asp:RegularExpressionValidator ID="ValidateFileTypeName" runat="server" ControlToValidate="tbFileTypeName" Display="Dynamic" ValidationExpression="^[\s\S]{1,50}$" ErrorMessage="File Type Name must be between 1 and 50 characters<br>" ForeColor="Red" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Notification Email Group">
                                <ItemTemplate>
                                    <asp:TextBox ID="tbNotificationEmail" runat="server" Width="220" Text='<%# Bind("NotificationEmail")%>'></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="EmailRequired" runat="server" ControlToValidate="tbNotificationEmail" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" />
                                    <asp:RegularExpressionValidator ID="ValidateEmail" runat="server" ControlToValidate="tbNotificationEmail" Display="Dynamic" ErrorMessage="Invalid Email Address<br>" ForeColor="Red" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Admin Only">
                                <ItemTemplate>
                                    <asp:CheckBox ID="cbIsAdminFileType" runat="server" Checked='<%# Bind("IsAdminFileType")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Active">
                                <ItemTemplate>
                                    <asp:CheckBox ID="cbActive" runat="server" Checked='<%# Bind("Active")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Email with Attachment">
                                <ItemTemplate>
                                    <asp:CheckBox ID="cbIsEmailWithAttachment" runat="server" Checked='<%# Bind("IsEmailWithAttachment")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                        <FooterStyle BackColor="#CCCCCC" />
                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                        <EmptyDataTemplate>There are no upload file types.</EmptyDataTemplate>
                        <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" HorizontalAlign="Left" />
                        <AlternatingRowStyle BackColor="#CCCCCC" />
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </div>

</asp:Content>
