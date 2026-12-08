<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ContactUs.aspx.vb" Inherits="Customer_Portal.ContactUs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <!-- CONTACT US -->
    <div align="center">
        <table width="85%">
            <tr>
                <td align="left" colspan="2">
                    <h3>Contact Us</h3>
                </td>
            </tr>
            <asp:GridView ID="gvAccount" runat="server"
                AllowPaging="False"
                AllowSorting="False"
                AutoGenerateColumns="False"
                CellPadding="3"
                ForeColor="Black"
                GridLines="Vertical"
                BackColor="White"
                BorderColor="#999999"
                BorderStyle="Solid"
                BorderWidth="1px"
                Width="650px">
                <columns>
                    <asp:TemplateField HeaderText="Account Executive">
                        <ItemTemplate>
                            <asp:Label ID="lbName" runat="server" Text='<%# Bind("Name")%>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Phone Number">
                        <ItemTemplate>
                            <asp:Label ID="lbPhone" runat="server" Text='<%# Bind("Phone")%>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Email">
                        <ItemTemplate>
                            <asp:Label ID="lbEmail" runat="server" Text='<%# Bind("Email")%>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </columns>
                <footerstyle backcolor="#CCCCCC" />
                <emptydatatemplate>No Account Executives found.</emptydatatemplate>
                <headerstyle backcolor="#6FC8CC" font-bold="True" forecolor="White" horizontalalign="Left" />
            </asp:GridView>
            <br />
            <br />
            <br />

            <p style="font-weight: bold">If you have an emergency or need to escalate your call please contact the Operations Team:</p>

            <asp:GridView ID="gvOperations" runat="server"
                AllowPaging="False"
                AllowSorting="False"
                AutoGenerateColumns="False"
                CellPadding="3"
                ForeColor="Black"
                GridLines="Vertical"
                BackColor="White"
                BorderColor="#999999"
                BorderStyle="Solid"
                BorderWidth="1px"
                Width="650px">
                <columns>
                    <asp:TemplateField HeaderText="Contact Name">
                        <ItemTemplate>
                            <asp:Label ID="Label1" runat="server" Text='<%# Bind("Name")%>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Phone Number">
                        <ItemTemplate>
                            <asp:Label ID="Label2" runat="server" Text='<%# Bind("Phone")%>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Email">
                        <ItemTemplate>
                            <asp:Label ID="Label3" runat="server" Text='<%# Bind("Email")%>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                </columns>
                <footerstyle backcolor="#CCCCCC" />
                <emptydatatemplate>No Operations staff found.</emptydatatemplate>
                <headerstyle backcolor="#6FC8CC" font-bold="True" forecolor="White" horizontalalign="Left" />
            </asp:GridView>
            </asp:Panel>
                </td>
                <td width="40px"></td>



            <!-- CONTACT FORM -->
            <td valign="top">
                <asp:Panel ID="pnlContactUs" runat="server">
                    <table>
                        <tr>
                            <td colspan="2">
                                <p style="font-weight: bold">
                                    Send a question or comment to your Account Executive (AE) for assistance.
                                    <br />
                                    Your AE will route the questions to the Operations Team and get back to you within one business day.  
                                </p>
                            </td>
                        </tr>
                        <tr>
                            <td width="25%">Name:</td>
                            <td>
                                <asp:TextBox ID="tbName" runat="server" Width="200px" MaxLength="60"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="NameRequired" runat="server" ControlToValidate="tbName" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="Question" />
                                <asp:RegularExpressionValidator ID="ValidateName" runat="server" ControlToValidate="tbName" Display="Dynamic" ValidationExpression="^[\s\S]{1,60}$" ErrorMessage="Name must be between 1 and 60 characters<br>" ForeColor="Red" />
                            </td>
                        </tr>
                        <tr>
                            <td>Email:</td>
                            <td>
                                <asp:TextBox ID="tbEmail" runat="server" Width="200px" MaxLength="200"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="EmailRequired" runat="server" ControlToValidate="tbEmail" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="Question" />
                                <asp:RegularExpressionValidator ID="ValidateEmail" runat="server" ControlToValidate="tbEmail" Display="Dynamic" ErrorMessage="Invalid Email Address<br>" ForeColor="Red" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>Account Executive(AE) Name:</td>
                            <td>
                                <asp:TextBox ID="tbAEName" runat="server" Width="200px" MaxLength="500" ReadOnly="true"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">Comment:</td>
                            <td valign="top">
                                <asp:TextBox ID="tbComments" runat="server" Rows="10" Columns="60" TextMode="MultiLine" MaxLength="500"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="ValidateComments" runat="server" ControlToValidate="tbComments" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="Question" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:Button ID="btnSubmit" runat="server" Text="Send Comment" ValidationGroup="Question" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:Label ID="lbError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
                                <asp:Label ID="lbSuccess" runat="server" EnableViewState="False" CssClass="SuccessMsg"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
            </tr>
        </table>
    </div>

</asp:Content>
