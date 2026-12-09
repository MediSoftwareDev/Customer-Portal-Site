<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="CreateUserAccount.aspx.vb" Inherits="Customer_Portal.CreateUserAccount" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <style type="text/css">
        #CreateUserAccount td {
            position: relative;
        }
        .passwordRequirements {
            position: absolute;
            top: 0;
        }

        .passwordRequirements ul {
            margin-top: 1px;
            font-size: .9em;
        }
    </style>
    <!-- CREATE USER ACCOUNT -->
    <div align="center">

        <table width="70%" id="CreateUserAccount">
            <tr>
                <td colspan="2" align="left" width="20%"><h3>Create User Account</h3></td>
                <td align="right"><asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="SiteAdministration.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back To Site Administration</asp:HyperLink></td>
            </tr>
            <tr><td><br /></td></tr>
            <tr>
                <td style="white-space:nowrap">User Name:</td>
                <td style="white-space:nowrap">
                    <asp:TextBox ID="tbUserName" width="160px" runat="server" MaxLength="50"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="UserNameRequired" runat="server" ControlToValidate="tbUserName" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="CreateUser" />
                </td>
                <td>
                    <asp:RegularExpressionValidator ID="ValidateUserName" runat="server" ControlToValidate = "tbUserName"  Display="Dynamic" ValidationExpression = "^[\s\S]{6,50}$" ErrorMessage="User Name must be between 6 and 50 characters<br>" ForeColor="Red" />
                    UserName should be 6-50 characters and use special characters
                </td>
            </tr>
            <tr>
                <td>Company:</td>
                <td style="white-space:nowrap">
                    <asp:DropDownList ID="ddlCompany" runat="server" Height="24px" AutoPostBack="true" />
                    <asp:RequiredFieldValidator ID="CompanyRequired" runat="server" InitialValue="0" ControlToValidate="ddlCompany" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="CreateUser" />
                </td>
                <td>Use Medicount for staff members</td>
            </tr>
            <tr>
                <td  style="white-space:nowrap">Security Level:</td>
                <td>
                    <asp:DropDownList ID="ddlSecurity" runat="server" Height="24px">
                        <asp:ListItem Value="0">-- Select Security Level --</asp:ListItem>
                        <asp:ListItem Value="1">User</asp:ListItem>
                        <asp:ListItem Value="2" Enabled="False">Manager</asp:ListItem>
                        <asp:ListItem Value="3" Enabled="False">Administrator</asp:ListItem>
                        <asp:ListItem Value="4">Auditor</asp:ListItem>
                        <asp:ListItem Value="5" Enabled="False">AE</asp:ListItem>
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="SecurityRequired" runat="server" InitialValue="0" ControlToValidate="ddlSecurity" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="CreateUser" />
                </td>
                <td>Determines level of access in the system. Only Medicount staff can be Manager or Administrator</td>
            </tr>
            <tr>
                <td>Password:</td>
                <td style="white-space:nowrap">
                    <asp:TextBox ID="tbPassword" width="160px" runat="server" TextMode="Password" MaxLength="50"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="PasswordRequired" runat="server" ControlToValidate="tbPassword" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="CreateUser" />
                </td>
                <td>
                 <div class="passwordRequirements">
                      <asp:RegularExpressionValidator id="rePassword" runat="server" ControlToValidate="tbPassword" Display="Dynamic" ErrorMessage="Invalid password format. Please follow the password rules listed to the right.<br />" ForeColor="Red" ValidationExpression="^(?=.{10,})(?=.*[a-z])(?=.*[A-Z])(?=.*[!@#$%^&*])(?!.*(.)\1{2,})(?!.*[~<>=+]).+$"></asp:RegularExpressionValidator>
                      <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="tbPassword" ControlToValidate="tbConfirmPassword" 
                    Display="Dynamic" ErrorMessage="The Password and Confirmation Password must match.<br />" ValidationGroup="CreateUser" ForeColor="Red" />
                     Password Requirements: 
                                <ul>
                                    <li>Minimum length of 10 characters.</li>
                                    <li>At least 1 uppercase letter.</li>
                                    <li>At least 1 lowercase letter.</li>
                                    <li>At least 1 number.</li>
                                    <li>At least 1 of the following special characters: !@#$%^&*</li>
                                    <li>No more than 2 repeating adjacent characters (e.g. 'ee' is ok but 'eee' is not).</li>
                                    <!--^(?=.{10,})(?=.*[a-z])(?=.*[A-Z])(?=.*[!@#$%^&*])(?!.*(.)\1{2,})(?!.*[~<>=+]).+$-->
                                 </ul>
                            </div>
                </td>
            </tr>
            <tr>
                <td style="white-space:nowrap">Confirm Password:</td>
                <td>
                    <asp:TextBox ID="tbConfirmPassword" width="160px" runat="server" TextMode="Password" MaxLength="50"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="ConfirmPasswordRequired" runat="server" ControlToValidate="tbConfirmPassword" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="CreateUser" />
                </td>
                <td style="white-space:nowrap">
                   
                </td>
            </tr>
            <tr>
                <td>First Name:</td>
                <td style="white-space:nowrap">
                    <asp:TextBox ID="tbFirstName" width="160px" runat="server" MaxLength="50"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="FirstNameRequired" runat="server" ControlToValidate="tbFirstName" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="CreateUser" />
                </td>
                <td>
                    <asp:RegularExpressionValidator ID="ValidateFirstName" runat="server" ControlToValidate = "tbFirstName"  Display="Dynamic" ValidationExpression = "^.{2,}$" ErrorMessage="* Valid first name required<br>" ForeColor="Red" />
                </td>
            </tr>
            <tr>
                <td>Last Name:</td>
                <td style="white-space:nowrap">
                    <asp:TextBox ID="tbLastName" width="160px" runat="server" MaxLength="50"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="LastNameRequired" runat="server" ControlToValidate="tbLastName" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="CreateUser" />
                    <asp:RegularExpressionValidator ValidationExpression="^.{2,}$" ID="reLastName" runat="server" ControlToValidate="tbLastName" Display="Dynamic" ErrorMessage="* Valid last name required"></asp:RegularExpressionValidator>
                    
                </td>
                <td>
                    <asp:RegularExpressionValidator ID="ValidateLastName" runat="server" ControlToValidate = "tbLastName"  Display="Dynamic" ValidationExpression = "^[\s\S\']{1,50}$" ErrorMessage="Last Name must be between 1 and 50 characters<br>" ForeColor="Red" />
                </td>
            </tr>
            <tr>
                <td>Title:</td>
                <td style="white-space:nowrap">
                    <asp:TextBox ID="tbTitle" width="160px" runat="server" MaxLength="75"></asp:TextBox>
                </td>
                <td>
                    <asp:RegularExpressionValidator ID="ValidateTitle" runat="server" ControlToValidate = "tbTitle"  Display="Dynamic" ValidationExpression = "^[\s\S\']{1,75}$" ErrorMessage="Title must be between 1 and 75 characters<br>" ForeColor="Red" />
                </td>
            </tr>
            <tr>
                <td>Email:</td>
                <td style="white-space:nowrap">
                    <asp:TextBox ID="tbEmail" width="250px" runat="server" MaxLength="200"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="EmailRequired" runat="server" ControlToValidate="tbEmail" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="CreateUser" />
                </td>
                <td>
                    <asp:RegularExpressionValidator ID="ValidateEmail" runat="server" ControlToValidate="tbEmail" Display="Dynamic" ErrorMessage="Invalid Email Address<br>" ForeColor="Red" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                    Email is required to send user notifications
                </td>
            </tr>
            <tr>
                <td>Phone Number:</td>
                <td style="white-space:nowrap">
                    <asp:TextBox ID="tbPhone" width="160px" runat="server" MaxLength="15"></asp:TextBox>
                </td>
                <td>
                    <asp:RegularExpressionValidator ID="ValidatePhoneNumber" runat="server" ControlToValidate="tbPhone" Display="Dynamic" ErrorMessage="Please enter phone number in xxx-xxx-xxxx format<br>" ForeColor="Red" ValidationExpression="((\d{3}-?)|(\d{3}-))?\d{3}-\d{4}"></asp:RegularExpressionValidator>
                </td>
            </tr>
            <tr>
                <td>Email Alerts:</td>
                <td style="white-space:nowrap">
                    <asp:CheckBox ID="cbEmailAlert" runat="server" /> <asp:Label ID="lblEmailAlert" runat="server" AssociatedControlID="cbEmailAlert">Yes, I'd like to receive an email when a new alert is posted.</asp:Label>
                </td>
                <td>
                   
                </td>
            </tr>
            <tr><td><br /></td></tr>
            <tr>
                <td colspan="2">
                    <asp:Button ID="btnCreateUser" runat="server" Text="Create User Account" ValidationGroup="CreateUser" />
                </td>
            </tr>
            <tr><td><br /></td></tr>
            <tr>
                <td colspan="4">
                    <asp:Label ID="lbCreateError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
                    <asp:Label ID="lbCreateSuccess" runat="server" EnableViewState="False" CssClass="SuccessMsg"></asp:Label>
                </td>
            </tr>

        </table>
    </div>

 </asp:Content>