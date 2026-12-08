<%@ Control Language="vb" AutoEventWireup="false" CodeBehind="MaintainUserAccount.ascx.vb" Inherits="Customer_Portal.WUC_MaintainUserAccount" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<!-- MAINTAIN USER ACCOUNT -->
<table style="font-size: 8pt">
    <tr>
        <td align="left" colspan="3"><h3>Account Management</h3></td>
    </tr>
    <tr>
        <td>
            <asp:Label ID="lbUserID" runat="server" CssClass="hiddencol"></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="white-space:nowrap">User Name:</td>
        <td><asp:Label ID="lbUserName" runat="server"></asp:Label></td>
        <td></td>
    </tr>
    <tr>
        <td width="10%">First Name:</td>
        <td style="white-space:nowrap" width="25%">
            <asp:TextBox ID="tbFirstName" width="160px" runat="server" MaxLength="50" Font-Size="8pt"></asp:TextBox>
            <asp:RequiredFieldValidator ID="FirstNameRequired" runat="server" ControlToValidate="tbFirstName" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="UpdateUser" />
        </td>
        <td>
            <asp:RegularExpressionValidator ID="ValidateFirstName" runat="server" ControlToValidate = "tbFirstName"  Display="Dynamic" ValidationExpression = "^[\s\S]{1,50}$" ErrorMessage="First Name must be between 1 and 50 characters<br>" ForeColor="Red" />
        </td>
    </tr>
    <tr>
        <td>Last Name:</td>
        <td style="white-space:nowrap">
            <asp:TextBox ID="tbLastName" width="160px" runat="server" MaxLength="50" Font-Size="8pt"></asp:TextBox>
            <asp:RequiredFieldValidator ID="LastNameRequired" runat="server" ControlToValidate="tbLastName" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="UpdateUser" />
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
            <asp:RequiredFieldValidator ID="EmailRequired" runat="server" ControlToValidate="tbEmail" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="UpdateUser" />
        </td>
        <td>
            <asp:RegularExpressionValidator ID="ValidateEmail" runat="server" ControlToValidate="tbEmail" Display="Dynamic" ErrorMessage="Invalid Email Address<br>" ForeColor="Red" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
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
        <td align="left" colspan="3"><h3>Change Password</h3></td>
    </tr>
    <tr>
        <td>Password:</td>
        <td style="white-space:nowrap">
            <asp:TextBox ID="tbPassword" width="160px" runat="server" TextMode="Password" MaxLength="50" Font-Size="8pt"></asp:TextBox>
        </td>
        <td>
             <asp:RegularExpressionValidator ID="rePassword" runat="server" ControlToValidate="tbPassword" Display="Dynamic" ErrorMessage="<br />Invalid password format. Please follow the following password rules: <ul><li>Minimum length of 10 characters.</li><li>At least 1 uppercase letter.</li><li>At least 1 lowercase letter.</li><li>At least 1 number.</li><li>At least 1 of the following special characters: !@#$%^&*</li><li>No more than 2 repeating adjacent characters (e.g. 'ee' is ok but 'eee' is not).</li></ul>" ForeColor="Red" ValidationExpression="^(?=.{10,})(?=.*[a-z])(?=.*[A-Z])(?=.*[!@#$%^&*])(?!.*(.)\1{2,})(?!.*[~<>=+]).+$" ValidationGroup="UpdateUser"></asp:RegularExpressionValidator>
        </td>
    </tr>
    <tr>
        <td style="white-space:nowrap">Confirm Password:</td>
        <td>
            <asp:TextBox ID="tbConfirmPassword" width="160px" runat="server" TextMode="Password" MaxLength="50" Font-Size="8pt"></asp:TextBox>
        </td>
        <td style="white-space:nowrap">
            <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="tbPassword" ControlToValidate="tbConfirmPassword" 
            Display="Dynamic" ErrorMessage="The Password and Confirmation Password must match." ValidationGroup="UpdateUser" ForeColor="Red" />
        </td>
    </tr>
    <tr><td><br /></td></tr>
    <tr>
        <td colspan="3">
            <asp:Button ID="btnUpdateUser" runat="server" Text="Update Account" ValidationGroup="UpdateUser" />
        </td>
    </tr>
    <tr><td><br /></td></tr>
    <tr>
        <td colspan="3">
            <asp:Label ID="lbUpdateError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
            <asp:Label ID="lbUpdateSuccess" runat="server" EnableViewState="False" CssClass="SuccessMsg"></asp:Label>
        </td>
    </tr>
</table>




