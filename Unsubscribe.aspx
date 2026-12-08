<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Unsubscribe.aspx.vb" Inherits="Customer_Portal.Unsubscribe" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Unsubscribe from Customer Portal Alerts - Medicount Customer Portal</title>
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
            position:absolute; bottom: 0px; left:50%;
            margin-left: -49%;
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
                    <td class="loginTableHead">Unsubscribe from Customer Portal Alerts</td>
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
                            ControlToValidate="tbEmail" ErrorMessage="Please enter your Email Address." 
                            ToolTip="Email is required." ForeColor="Red">*</asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="ValidateEmail" runat="server" ControlToValidate="tbEmail" Display="Dynamic" ErrorMessage="Invalid Email Address<br />" ForeColor="Red" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr><td class="auto-style1"><br /></td></tr>
                <tr>
                    <td align="center" colspan="2">
                        <asp:Button ID="btnLogin" runat="server" Text="Unsubcribe" OnClick="Unsubscribe"  />
                    </td>
                </tr>
                <tr><td><br /></td></tr>
            </table>
        </div>

        </asp:Panel>
        <asp:Panel ID="ConfirmationPanel" runat="server">
            <div class="loginBox confirm">
                <h2>You have been unsubcribed from customer portal alerts.   If at some point you wish to re-subscribe, please contact us at: 1-800-962-1484.  You may also opt back in under "My Account" in the customer portal. </h2>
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
