<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="MaintainCompanyStaffNotification.aspx.vb" Inherits="Customer_Portal.MaintainCompanyStaffNotification" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <!-- MAINTAIN COMPANY STAFF NOTIFICATION -->
    <div align="center">

        <table width="60%">
            <tr>
                <td align="left"><h3>Maintain Company Staff Notification</h3></td>
                <td colspan="2" align="right"><asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="SiteAdministration.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back To Site Administration</asp:HyperLink></td>
            </tr>
            <tr>
                <td colspan="3"><p>Company staff that should receive file upload notifications from Send Run Files and Send Files pages. Allows company staff other than person who uploaded the file to receive notification.</p></td>
            </tr> 
            <tr><td><br /></td></tr>
            <tr>
                <td colspan="3">Company:&nbsp;<asp:DropDownList ID="ddlCompany" runat="server" AutoPostBack="true" Height="24px" /></td>
            </tr>
            <tr><td><br /></td></tr>
            <tr>
                <td colspan="3">
                    <asp:Button ID="btnAdd" Text= "Add Row" runat="server" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnSave" Text= "Save Changes" runat="server" />
                </td>
            </tr>
            <tr><td><br /></td></tr>
            <tr>
                <td colspan="3">
                    <asp:Label ID="lbSaveError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
                    <asp:Label ID="lbSaveSuccess" runat="server" EnableViewState="False" CssClass="SuccessMsg"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="3"><p id="pMsg" runat="server" visible="false">Enter multiple email addresses seperated by a comma (,).</p></td>
            </tr>
            <tr>
                <td colspan="3">
                     <asp:GridView ID="gvUsers" runat="server"  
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
                        BorderWidth="1px">
                        <Columns>
                            <asp:BoundField DataField="Company_ID" HeaderText="x" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:BoundField DataField="OrigFileType" HeaderText="x" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:TemplateField HeaderText = "File Type">
                                <ItemTemplate>
                                    <asp:DropDownList  ID="ddlFileType" runat="server" CssClass="dropdown"></asp:DropDownList>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="OrigEmail" HeaderText="x" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />
                            <asp:TemplateField HeaderText="Email Address">   
                                <ItemTemplate>                           
                                    <asp:TextBox ID="txtEmail" runat="server" Text='<%#Eval("NotificationEmail")%>' Width="500px" />                       
                                </ItemTemplate>   
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Delete">   
                                <ItemTemplate>  
                                    <asp:CheckBox ID="cbDelete" runat="server" />
                                </ItemTemplate>   
                            </asp:TemplateField>
                         </Columns>
                        <FooterStyle BackColor="#CCCCCC" />
                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                        <EmptyDataTemplate>No notifications found for company</EmptyDataTemplate>
                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                        <EditRowStyle BackColor="#ffff99" Font-Size="8pt" />
                        <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" HorizontalAlign="Left" />
                        <AlternatingRowStyle BackColor="#CCCCCC" />
                    </asp:GridView>
                </td>
        </table>
    </div>

 </asp:Content>