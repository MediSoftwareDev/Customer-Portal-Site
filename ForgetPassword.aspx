<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ForgetPassword.aspx.vb" Inherits="Customer_Portal.ForgetPassword" %>

<%@ Import Namespace="Client_Protal" %>
<%@ Import Namespace="Microsoft.AspNet.Identity" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Medicount Customer Portal Login</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table>
                <tr>
                    <td width="20%"></td>
                    <td>
                        <img alt="" src="~/images/MedicountCPLogo.png" runat="server" />
                    </td>
                </tr>
            </table>
        </div>

        <!-- spacer -->
        <div style="text-align: center; font-family: Verdana, Geneva, Tahoma, sans-serif; font-variant: normal; color: #808080; background-color: #ffffff; font-size: 8px; height: 30px;">
        </div>

        <!-- Forgot password -->
        <div style="font-family: Verdana, Geneva, Tahoma, sans-serif; font-variant: normal; font-size: 12px;" align="center">
            <table style="border: 1px solid #6FC8CC; width: 420px;">
                <tr style="background-color: #6FC8CC">
                    <td align="center" colspan="2" style="font-size: 14px">Forgot Your Password?</td>
                </tr>
                <tr>
                    <td align="center" colspan="2">Enter User Name to generate a temporary password.</td>
                </tr>
                <tr>
                    <td>
                        <br />
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        <asp:Label ID="UserNameLabel" runat="server">User Name:</asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="tbPwUserName" runat="server" Width="300px" Font-Names="Verdana, Geneva, Tahoma, sans-serif" Font-Size="12px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                            ControlToValidate="tbPwUserName" ErrorMessage="User Name is required."
                            ToolTip="User Name is required." ValidationGroup="PasswordRecovery1" ForeColor="Red">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="2" style="color: Red;">
                        <asp:Label ID="lbPwError" runat="server" EnableViewState="False"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <br />
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="2">
                        <asp:Button ID="btnPWSubmit" runat="server" CommandName="Submit" Text="Submit" ValidationGroup="PasswordRecovery1" />
                        <asp:Button ID="btnLoginBack" runat="server"  Text="Back to Login" />
                    </td>
                    
                </tr>
                <tr>
                    <td>
                        <br />
                    </td>
                </tr>
            </table>
        </div>

        <!-- spacer -->
        <div style="text-align: center; font-family: Verdana, Geneva, Tahoma, sans-serif; font-variant: normal; color: #FFFFFF; background-color: #ffffff; font-size: 12px; height: 30px;">
        </div>

        <!-- copyright -->
        <div style="text-align: center; font-family: Verdana, Geneva, Tahoma, sans-serif; font-variant: normal; color: #FFFFFF; background-color: #6D7886; border: thin solid #FFFFFF;">
            <p style="font-size: 7pt; color: White;">©Medicount | 10361 Spartan Drive Cincinnati, Ohio 45215-1220 | 513-772-4465</p>
        </div>

    </form>
</body>
</html>
