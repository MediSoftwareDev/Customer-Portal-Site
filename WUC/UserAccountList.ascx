<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="UserAccountList.ascx.vb" Inherits="Customer_Portal.UserAccountList" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<table style="font-size: 8pt">
    <tr>
        <td align="left" colspan="3"><h3>Other Users</h3></td>
    </tr>
    <tr>
        <td>
            <asp:GridView ID="gvUserList" runat="server" 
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
                    <asp:TemplateField  HeaderText="User Name" >
                        <ItemTemplate>
                            <asp:Label ID="lbUserName" runat="server" Text='<%# Bind("UserName")%>' ></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField  HeaderText="First Name" >
                        <ItemTemplate>
                            <asp:Label ID="lbFirstName" runat="server" Text='<%# Bind("FirstName")%>' ></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField  HeaderText="Last Name" >
                        <ItemTemplate>
                            <asp:Label ID="lbLastName" runat="server" Text='<%# Bind("LastName")%>' ></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>                               

                    <asp:TemplateField  HeaderText="Title" >
                        <ItemTemplate>
                            <asp:Label ID="lbTitle" runat="server" Text='<%# Bind("Title")%>' ></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>  
                                            
                    <asp:TemplateField  HeaderText="Email" >
                        <ItemTemplate>
                            <asp:Label ID="lbEmail" runat="server" Text='<%# Bind("Email")%>' ></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>                  
                        
                    <asp:TemplateField  HeaderText="Phone Number" >
                        <ItemTemplate>
                            <asp:Label ID="lbPhone" runat="server" Text='<%# Bind("Phone")%>' ></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>                      
                </Columns>
                <FooterStyle BackColor="#CCCCCC" />
                <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                <EmptyDataTemplate>No other users found for this company.</EmptyDataTemplate>
                <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" HorizontalAlign="Left" />
            </asp:GridView>
        </td>
    </tr>
    <tr>
        <td>
            <p>Contact Medicount to remove a user account that is no longer needed.</p>
        </td>
    </tr>
</table>












