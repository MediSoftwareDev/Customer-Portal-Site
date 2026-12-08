<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="MaintainEPCRType.aspx.vb" Inherits="Customer_Portal.MaintainEPCRType" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <!-- MAINTAIN EPCR SOFTWARE TYPE -->
    <div align="center">

        <table width="65%">
            <tr>
                <td colspan="2" align="left"><h3>Maintain EPCR Software Types</h3></td>
                <td colspan="2" align="right"><asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="SiteAdministration.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back To Site Administration</asp:HyperLink></td>
            </tr>
            <tr><td colspan="3">
                <p>EPCR Software is used on the Send Runs Files page.</p></td>
            </tr>
            <tr><td><br /></td></tr>
            <tr>
                <td colspan="4">
                    <asp:Button ID="btnAdd" Text= "Add EPCR Type" runat="server"  CssClass="button" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnSave" Text= "Save Changes" runat="server"  CssClass="button" />
                </td>
            </tr>
            <tr><td><br /></td></tr>
            <tr>
                <td colspan="4">
                    <asp:Label ID="lbError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
                    <asp:Label ID="lbSuccess" runat="server" EnableViewState="False" CssClass="SuccessMsg"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:GridView ID="gvEPCRType" runat="server" 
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
                        <asp:BoundField DataField="EPCRTypeID" HeaderText="EPCRTypeID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol"/>
                        <asp:TemplateField  HeaderText="EPCR Type" >
                            <ItemTemplate>
                                <asp:TextBox ID="tbEPCRType" runat="server" Width="220px" Text='<%# Bind("EPCRType")%>' ></asp:TextBox>
                                <asp:RequiredFieldValidator ID="EPCRTypeRequired" runat="server" ControlToValidate="tbEPCRType" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" />
                                <asp:RegularExpressionValidator ID="ValidateEPCRType" runat="server" ControlToValidate = "tbEPCRType"  Display="Dynamic" ValidationExpression = "^[\s\S]{1,50}$" ErrorMessage="EPCR Type must be between 1 and 50 characters<br>" ForeColor="Red" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField  HeaderText="Category" >
                            <ItemTemplate>
                                <asp:TextBox ID="tbCategory" runat="server" Width="220" Text='<%# Bind("Category")%>' ></asp:TextBox>
                                <asp:RequiredFieldValidator ID="CategoryRequired" runat="server" ControlToValidate="tbCategory" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" />
                                <asp:RegularExpressionValidator ID="ValidateCategory" runat="server" ControlToValidate="tbCategory" Display="Dynamic" ErrorMessage="Category must be between 1 and 50 characters<br>" ForeColor="Red" ValidationExpression="^[\s\S]{1,50}$"></asp:RegularExpressionValidator>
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
                    <EmptyDataTemplate>There are no EPCR types.</EmptyDataTemplate>
                    <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" HorizontalAlign="Left" />
                    <AlternatingRowStyle BackColor="#CCCCCC" />
                    </asp:GridView>
                 </td>
            </tr>
        </table>
    </div>

 </asp:Content>
