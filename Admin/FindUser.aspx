<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="FindUser.aspx.vb" Inherits="Customer_Portal.FindUser" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <!-- FIND USER ACCOUNT -->
    <div align="center">

        <table width="70%">
            <tr>
                <td colspan="2" align="left" width="20%"><h3>Find User Account</h3></td>
                <td align="right"><asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="SiteAdministration.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back To Site Administration</asp:HyperLink></td>
            </tr>
            <tr><td colspan="3"><p>Find a user by User Name OR Last Name OR Email Address</p></td></tr>
            <tr><td><br /></td></tr>
            <tr>
                <td style="white-space:nowrap">User Name:</td>
                <td style="white-space:nowrap">
                    <asp:TextBox ID="tbUserName" runat="server" width="160px" MaxLength="50"></asp:TextBox>
                </td>
                <td>
                    <asp:RegularExpressionValidator ID="ValidateUserName" runat="server" ControlToValidate = "tbUserName"  Display="Dynamic" ValidationExpression = "^[\s\S]{6,50}$" ErrorMessage="User Name must be between 6 and 50 characters<br>" ForeColor="Red" />
                </td>
            </tr>
            <tr>
                <td>Last Name:</td>
                <td style="white-space:nowrap">
                    <asp:TextBox ID="tbLastName" runat="server" width="160px" MaxLength="50"></asp:TextBox>
                </td>
                <td>
                    <asp:RegularExpressionValidator ID="ValidateLastName" runat="server" ControlToValidate = "tbLastName"  Display="Dynamic" ValidationExpression = "^[\s\S\']{1,50}$" ErrorMessage="Last Name must be between 1 and 50 characters<br>" ForeColor="Red" />
                    Partial last name search allowed.
                </td>
            </tr>
            <tr>
                <td>Email:</td>
                <td style="white-space:nowrap">
                    <asp:TextBox ID="tbEmail" runat="server" width="250px" MaxLength="200"></asp:TextBox>
                </td>
                <td>
                    <asp:RegularExpressionValidator ID="ValidateEmail" runat="server" ControlToValidate="tbEmail" Display="Dynamic" ErrorMessage="Invalid Email Address<br>" ForeColor="Red" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                </td>
            </tr>
            <tr><td><br /></td></tr>
            <tr>
                <td colspan="2">
                    <asp:Button ID="btnFindUser" runat="server" Text="Find User" ValidationGroup="FindUser" />
                </td>
            </tr>
            <tr><td><br /></td></tr>
        </table>
                    <asp:GridView ID="gvUsers" runat="server" 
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
                        <asp:BoundField DataField="UserID" HeaderText="UserID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol"/>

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

                         <asp:TemplateField  HeaderText="Company" >
                            <ItemTemplate>
                                 <asp:Label ID="lbCompanyName" runat="server" Text='<%# Bind("CompanyName")%>' ></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>                       
                        
                         <asp:TemplateField  HeaderText="Security Level" >
                            <ItemTemplate>
                                 <asp:Label ID="lbSecurity" runat="server" Text='<%# Bind("UserTypeDesc")%>' ></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>                       
                        
                        <asp:TemplateField  HeaderText="PasswordLastUpdated" >
                            <ItemTemplate>
                                <asp:Label ID="lbPasswordLastUpdated" runat="server" Text='<%# Bind("PasswordLastUpdated")%>' ></asp:Label>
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
                        
                        <asp:TemplateField  HeaderText="Last Log In" >
                            <ItemTemplate>
                                <asp:Label ID="lbLogInDate" runat="server" Text='<%# Bind("LastLogInDate")%>' ></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>                     

                        <asp:CheckBoxField DataField="IsLockedOut" HeaderText="Is Locked Out" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                        <asp:CheckBoxField DataField="Active" HeaderText="Active" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                        <asp:CheckBoxField DataField="EmailAlertSubscription" HeaderText="Email Alerts" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />

                    </Columns>
                    <FooterStyle BackColor="#CCCCCC" />
                    <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                    <EmptyDataTemplate>No users found for search criteria.</EmptyDataTemplate>
                    <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                    <EditRowStyle BackColor="#ffff99" Font-Size="8pt" />
                    <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" HorizontalAlign="Left" />
                    <AlternatingRowStyle BackColor="#CCCCCC" />
                    </asp:GridView>

    </div>

 </asp:Content>