<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="ResetPassword.aspx.vb" Inherits="Customer_Portal.ResetPassword" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Reset Password - Medicount Customer Portal</title>
    <style type="text/css">
        body {
            min-height: 800px;
        }
        .spacer {
            text-align: center; font-family: Verdana, Geneva, Tahoma, sans-serif; font-variant: normal; color: #808080; background-color: #ffffff; font-size: 8px; height: 30px;
        }
        .loginBox {
            font-family: Verdana, Geneva, Tahoma, sans-serif; font-variant: normal; font-size: 12px;
        }
        .loginTable {
            border: 1px solid #6FC8CC; width:400px; margin: auto;
        }
            
        .loginTableHead {
            text-align: center;
            font-size: 14px;
             background-color: #6FC8CC;
        }
        .passwordRequirements {
            font-size: 0.8em;
            color: #666;
        }
        .copyright {
           
            width: 98%;
            text-align: center; font-family: Verdana, Geneva, Tahoma, sans-serif; font-variant: normal; color: #FFFFFF; background-color: #6D7886; border: thin solid #FFFFFF;
        }
            .copyright p {
                font-size: 7pt; color: White;
            }

        #btnLogin {
            cursor: pointer;
        }

         .confirm {
            width: 400px;
            margin: auto;
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <div>
            <table>
                <tr>
                    <td width="20%"></td>
                    <td>
                        <img id="Img1" alt="" src="~/images/MedicountCPLogo.png" runat="server" />
                    </td>
                </tr>
            </table>
        </div>

        <!-- spacer -->
        <div class="spacer">
        </div>

        <!-- Login -->
        <asp:Panel ID="LoginPanel" runat="server">
        <div class="loginBox">
            <table class="loginTable">
                <tr>
                    <td class="loginTableHead">Reset Password</td>
                </tr>
                <tr>
                    <td align="left">
                        <asp:Label ID="lblUsername" runat="server" AssociatedControlID="tbUsername"><b>Username:</b></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:TextBox ID="tbUsername" runat="server" Width="220px" Font-Names="Verdana,Geneva,Tahoma,sans-serif" Font-Size="12px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvUsername" runat="server" 
                            ControlToValidate="tbUsername" ErrorMessage="Please enter your Username."
                            ToolTip="Username is required." ForeColor="Red">*</asp:RequiredFieldValidator>
                    </td>
                </tr>

                
                <tr>
                    <td align="left">
                        <asp:Label ID="lblEmail" runat="server" AssociatedControlID="tbEmail"><b>Email Address:</b></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:TextBox ID="tbEmail" runat="server" Width="220px" Font-Names="Verdana,Geneva,Tahoma,sans-serif" Font-Size="12px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="UserNameRequired" runat="server" 
                            ControlToValidate="tbEmail" ErrorMessage="Please enter a Email Address." 
                            ToolTip="Email is required." ForeColor="Red">*</asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="ValidateEmail" runat="server" ControlToValidate="tbEmail" Display="Dynamic" ErrorMessage="Invalid Email Address<br />" ForeColor="Red" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr style="height: 10px"><td></td></tr>
                 <tr>
                    <td align="left">
                        <asp:Label ID="lbCurrentPassword" runat="server" AssociatedControlID="tbCurrentPassword"><b>Enter Your CURRENT password:</b></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:TextBox ID="tbCurrentPassword" runat="server" TextMode="Password" Width="220px" Font-Names="Verdana,Geneva,Tahoma,sans-serif" Font-Size="12px"></asp:TextBox>
                         <asp:RequiredFieldValidator ID="rfCurrentPassword" runat="server" 
                            ControlToValidate="tbCurrentPassword" ErrorMessage="><br />Please enter your CURRENT password." 
                            ToolTip="Enter Current Password."  ForeColor="Red" Display="Dynamic">*</asp:RequiredFieldValidator>
                        <asp:CustomValidator ID="cvCurrentPassword" runat="server" OnServerValidate="cvCurrentPassword_ServerValidate" ControlToValidate="tbCurrentPassword" ErrorMessage="<br />Either the current password is incorrect or the email was not found.  Please confirm your email and current password fields are correct and try again." Display="Dynamic" ForeColor="Red"></asp:CustomValidator>
                    </td>
                </tr>
                 <tr style="height: 10px"><td></td></tr>
                  <tr>
                    <td align="left">
                        <asp:Label ID="lbPassword" runat="server" AssociatedControlID="tbPassword"><b>Enter Your NEW Password.</b>
                            <div class="passwordRequirements">Password Requirements: 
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
                        </asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:TextBox ID="tbPassword" runat="server" TextMode="Password" Width="220px" Font-Names="Verdana,Geneva,Tahoma,sans-serif" Font-Size="12px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="PasswordRequired" runat="server" 
                            ControlToValidate="tbPassword" ErrorMessage="><br />Please enter a NEW password." 
                            ToolTip="Password is required."  ForeColor="Red">*</asp:RequiredFieldValidator>
                          <asp:RegularExpressionValidator id="rePassword" runat="server" ControlToValidate="tbPassword" Display="Dynamic" ErrorMessage="<br />Invalid password format. Please follow the above password rules." ForeColor="Red" ValidationExpression="^(?=.{10,})(?=.*[a-z])(?=.*[A-Z])(?=.*[!@#$%^&*])(?!.*(.)\1{2,})(?!.*[~<>=+]).+$"></asp:RegularExpressionValidator>
                        <asp:CompareValidator ID="cvNewPassword" runat="server" ControlToCompare="tbCurrentPassword" ControlToValidate="tbPassword" Operator="NotEqual" Display="Dynamic" ErrorMessage="<br >The NEW password cannot be the same as the OLD password." ForeColor="Red" />
                    </td>
                </tr>
                 <tr style="height: 10px"><td></td></tr>
                 <tr>
                    <td align="left">
                        <asp:Label ID="lblRepeatPassword" runat="server" AssociatedControlID="tbRepeatPassword"><b>Confirm by re-typing your NEW password:</b></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:TextBox ID="tbRepeatPassword" runat="server" TextMode="Password" Width="220px" Font-Names="Verdana,Geneva,Tahoma,sans-serif" Font-Size="12px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfRepeatPassword" runat="server" 
                            ControlToValidate="tbRepeatPassword" ErrorMessage="><br />Please confirm your NEW password."
                            ToolTip="Repeating your new password is required."  ForeColor="Red">*</asp:RequiredFieldValidator>
                         <asp:CompareValidator ID="cvRepeatPassword" runat="server" ControlToCompare="tbPassword" ControlToValidate="tbRepeatPassword" 
                    Display="Dynamic" ErrorMessage="The Password and Confirmation Password must match.<br />" ForeColor="Red" />
                    </td>
                </tr>
                <tr><td class="auto-style1"><br /></td></tr>
                <tr>
                    <td align="center" colspan="2">
                        <asp:Label ID="lbResetError" runat="server" ForeColor="Red" EnableViewState="False"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="2">
                        <asp:Button ID="btnLogin" runat="server" Text="Reset Password" OnClick="ResetPassword" />
                        &nbsp;
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="CancelReset" CausesValidation="False" />
                    </td>
                </tr>
                <tr><td><br /></td></tr>
            </table>
        </div>

        </asp:Panel>
        <asp:Panel ID="ConfirmationPanel" runat="server">
            <div class="loginBox confirm">
                <h2>Your password has been reset.  Please <a href="/Login.aspx">Log in.</a> </h2>
            </div>
        </asp:Panel>

        <!-- spacer -->
        <div class="spacer">
        </div>

        <!-- spacer -->
        <div class="spacer">
        </div>

        <!-- copyright -->
        <div class="copyright">
            <p>&copy;Medicount | 10361 Spartan Drive Cincinnati, Ohio 45215-1220 | 513-772-4465</p>
        </div>
    </form>
</body>
</html>