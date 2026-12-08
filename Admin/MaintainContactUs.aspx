<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master"  CodeBehind="MaintainContactUs.aspx.vb" Inherits="Customer_Portal.MaintainContactUs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <!-- MAINTAIN CONTACT US -->
    <div align="center">

        <table width="70%">
            <tr>
                <td align="left"><h3>Maintain Contact Us Page Contacts</h3></td>
                <td colspan="2" align="right"><asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="SiteAdministration.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back To Site Administration</asp:HyperLink></td>
            </tr>
            <tr><td colspan="3"><p>Maintain Account Executives and Operations contacts shown on the Contact Us page.</p></td></tr>
            <tr><td><br /></td></tr>
            <tr>
                <td colspan="3">
                    <asp:Button ID="btnAdd" Text= "Add Contact" runat="server"  CssClass="button" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnSave" Text= "Save Changes" runat="server"  CssClass="button" />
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
                <td colspan="3">
                    <asp:GridView ID="gvContacts" runat="server"  
                        AllowPaging="False" 
                        AllowSorting="False" 
                        AutoGenerateColumns="False" 
                        CellPadding="3" 
                        CellSpacing="0"
                        ForeColor="Black" 
                        GridLines="Vertical" 
                        BackColor="White" 
                        BorderColor="#999999" 
                        BorderStyle="Solid" 
                        BorderWidth="1px"
                        width="500px">

                        <Columns>
                            <asp:BoundField DataField="ContactID" HeaderText="x" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />

                            <asp:TemplateField  HeaderText="Contact Type" >
                                <ItemTemplate>
                                    <asp:DropDownList ID="ddlContactType" runat="server" SelectedValue='<%# Bind("ContactType")%>'  Height="20px" Font-Size="8pt">
                                        <asp:ListItem Value="0">Select Contact Type</asp:ListItem>
                                        <asp:ListItem Value="Account">Account Executive</asp:ListItem>
                                        <asp:ListItem Value="Operations">Operations</asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="ContactTypeRequired" runat="server" InitialValue="0" ControlToValidate="ddlContactType" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" />
                                </ItemTemplate>
                            </asp:TemplateField> 
                            
                            <asp:TemplateField HeaderText="Contact Name">   
                                <ItemTemplate>                           
                                    <asp:TextBox ID="tbName" runat="server" Text='<%#Eval("Name")%>' Width="150px" />                       
                                    <asp:RequiredFieldValidator ID="NameRequired" runat="server" ControlToValidate="tbName" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" />
                                    <asp:RegularExpressionValidator ID="ValidateName" runat="server" ControlToValidate = "tbName"  Display="Dynamic" ValidationExpression = "^[\s\S]{1,50}$" ErrorMessage="Name must be between 1 and 50 characters<br>" ForeColor="Red" />
                                </ItemTemplate>   
                            </asp:TemplateField>

                            <asp:TemplateField  HeaderText="Title" >
                                <ItemTemplate>
                                    <asp:TextBox ID="tbTitle" width="300px" runat="server" MaxLength="75" Text='<%# Bind("Title")%>'></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="ValidateTitle" runat="server" ControlToValidate = "tbTitle"  Display="Dynamic" ValidationExpression = "^[\s\S]{1,75}$" ErrorMessage="Title must be between 1 and 50 characters<br>" ForeColor="Red" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField  HeaderText="Phone Number" >
                                <ItemTemplate>
                                    <asp:TextBox ID="tbPhone" width="100px" runat="server" MaxLength="15" Text='<%# Bind("Phone")%>'></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="ValidatePhoneNumber" runat="server" ControlToValidate="tbPhone" Display="Dynamic" ErrorMessage="Please enter phone number in xxx-xxx-xxxx format<br>" ForeColor="Red" ValidationExpression="((\d{3}-?)|(\d{3}-))?\d{3}-\d{4}"></asp:RegularExpressionValidator>
                                </ItemTemplate>
                            </asp:TemplateField>   

                            <asp:TemplateField  HeaderText="Email" >
                                <ItemTemplate>
                                    <asp:TextBox ID="tbEmail" width="250px" runat="server" MaxLength="50" Text='<%# Bind("Email")%>'></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="EmailRequired" runat="server" ControlToValidate="tbEmail" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" />
                                    <asp:RegularExpressionValidator ID="ValidateEmail" runat="server" ControlToValidate="tbEmail" Display="Dynamic" ErrorMessage="Invalid Email Address<br>" ForeColor="Red" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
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
                        <EmptyDataTemplate>No Contacts found</EmptyDataTemplate>
                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                        <EditRowStyle BackColor="#ffff99" Font-Size="8pt" />
                        <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" HorizontalAlign="Left" />
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </div>

 </asp:Content>
