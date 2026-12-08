<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="MaintainCreateUser.ascx.vb" Inherits="Customer_Portal.WUC_MaintainCreateUser" %>

<%@ Reference VirtualPath="~/WUC/UserAccountList.ascx" %>


<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<table style="font-size: 8pt">
    <tr>
        <td align="left" colspan="3"><h3>Create New User Account</h3></td>
    </tr>
    <tr><td></td></tr>
    <tr>
        <td style="white-space:nowrap">User Name:</td>
        <td style="white-space:nowrap">
            <asp:TextBox ID="tbUserName" width="160px" runat="server" MaxLength="50" Font-Size="8pt"></asp:TextBox>
            <asp:RequiredFieldValidator ID="UserNameRequired" runat="server" ControlToValidate="tbUserName" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="CreateUser" />
        </td>
        <td>
            <asp:RegularExpressionValidator ID="ValidateUserName" runat="server" ControlToValidate = "tbUserName"  Display="Dynamic" ValidationExpression = "^[\s\S]{6,50}$" ErrorMessage="User Name must be between 6 and 50 characters<br>" ForeColor="Red" />
        </td>
    </tr>
    <tr>
        <td>First Name:</td>
        <td style="white-space:nowrap">
            <asp:TextBox ID="tbFirstName" width="160px" runat="server" MaxLength="50" Font-Size="8pt"></asp:TextBox>
            <asp:RequiredFieldValidator ID="FirstNameRequired" runat="server" ControlToValidate="tbFirstName" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="CreateUser" />
        </td>
        <td>
            <asp:RegularExpressionValidator ID="ValidateFirstName" runat="server" ControlToValidate = "tbFirstName"  Display="Dynamic" ValidationExpression = "^[\s\S]{1,50}$" ErrorMessage="First Name must be between 1 and 50 characters<br>" ForeColor="Red" />
        </td>
    </tr>
    <tr>
        <td>Last Name:</td>
        <td style="white-space:nowrap">
            <asp:TextBox ID="tbLastName" width="160px" runat="server" MaxLength="50" Font-Size="8pt"></asp:TextBox>
            <asp:RequiredFieldValidator ID="LastNameRequired" runat="server" ControlToValidate="tbLastName" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="CreateUser" />
        </td>
        <td>
            <asp:RegularExpressionValidator ID="ValidateLastName" runat="server" ControlToValidate = "tbLastName"  Display="Dynamic" ValidationExpression = "^[\s\S\']{1,50}$" ErrorMessage="Last Name must be between 1 and 50 characters<br>" ForeColor="Red" />
        </td>
    </tr>
    <tr>
        <td>Title:</td>
        <td style="white-space:nowrap">
            <asp:TextBox ID="tbTitle" width="160px" runat="server" MaxLength="75" Font-Size="8pt"></asp:TextBox>
        </td>
        <td>
            <asp:RegularExpressionValidator ID="ValidateTitle" runat="server" ControlToValidate = "tbTitle"  Display="Dynamic" ValidationExpression = "^[\s\S\']{1,75}$" ErrorMessage="Title must be between 1 and 75 characters<br>" ForeColor="Red" />
        </td>
    </tr>
    <tr>
        <td>Email:</td>
        <td style="white-space:nowrap">
            <asp:TextBox ID="tbEmail" width="250px" runat="server" MaxLength="200" Font-Size="8pt"></asp:TextBox>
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
            <asp:TextBox ID="tbPhone" width="160px" runat="server" MaxLength="15" Font-Size="8pt"></asp:TextBox>
        </td>
        <td>
            <asp:RegularExpressionValidator ID="ValidatePhoneNumber" runat="server" ControlToValidate="tbPhone" Display="Dynamic" ErrorMessage="Please enter phone number in xxx-xxx-xxxx format<br>" ForeColor="Red" ValidationExpression="((\d{3}-?)|(\d{3}-))?\d{3}-\d{4}"></asp:RegularExpressionValidator>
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
