<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Login.aspx.vb" Inherits="Customer_Portal.Login" %>

<%@ Import Namespace="Client_Protal" %>
<%@ Import Namespace="Microsoft.AspNet.Identity" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Medicount Customer Portal Login</title>

    <script type="text/javascript" src="js/jquery-1.11.2.min.js"></script>

    <script type="text/javascript">
        $(function () {
            // Open Popup
            $('[popup-open]').on('click', function () {
                var popup_name = $(this).attr('popup-open');
                $('[popup-name="' + popup_name + '"]').fadeIn(300);
            });

            // Close Popup
            $('[popup-close]').on('click', function () {
                var popup_name = $(this).attr('popup-close');
                $('[popup-name="' + popup_name + '"]').fadeOut(300);
            });

            // Close Popup When Click Outside
            $('.popup').on('click', function () {
                var popup_name = $(this).find('[popup-close]').attr('popup-close');
                $('[popup-name="' + popup_name + '"]').fadeOut(300);
            }).children().click(function () {
                return false;
            });

        });
    </script>

    <style type="text/css">
        .textboxLogin {
            height: 25px;
            width: 290px;
            background-color: transparent;
            border-style: solid;
            border-width: 0px 0px 2px 0px;
            border-color: #6FC8CC;
            outline: 0;
        }

        .textboxOTP {
            height: 25px;
            width: 200px;
            background-color: transparent;
            border-style: solid;
            border-width: 0px 0px 2px 0px;
            border-color: #6FC8CC;
            outline: 0;
        }

        /* Popup Open button */
        .open-button {
            color: #FFF;
            background: #0066CC;
            padding: 10px;
            text-decoration: none;
            border: 1px solid #0157ad;
            border-radius: 3px;
        }

            .open-button:hover {
                background: #01478e;
            }

        .popup {
            position: fixed;
            top: 0px;
            left: 0px;
            background: rgba(0,0,0,0.25);
            width: 100%;
            height: 100%;
            display: none;
        }

        /* Popup inner div */
        .popup-content {
            width: 600px;
            margin: 0 auto;
            box-sizing: border-box;
            padding: 10px;
            margin-top: 30px;
            box-shadow: 0px 2px 6px rgba(0,0,0,1);
            border-radius: 3px;
            background: #fff;
            position: relative;
        }

        /* Popup close button */
        .close-button {
            width: 25px;
            height: 25px;
            position: absolute;
            top: 0px;
            right: 0px;
            border-radius: 0px;
            background: rgba(0,0,0,0.8);
            font-size: 15px;
            text-align: center;
            color: #fff;
            text-decoration: none;
        }

            .close-button:hover {
                background: rgba(0,0,0,1);
            }

        @media screen and (max-width: 720px) {
            .popup-content {
                width: 90%;
            }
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
                        <img alt="" src="~/images/MedicountCPLogo.png" runat="server" />
                    </td>
                </tr>
            </table>
        </div>

        <!-- spacer -->
        <div style="text-align: center; font-family: Verdana, Geneva, Tahoma, sans-serif; font-variant: normal; color: #808080; background-color: #ffffff; font-size: 8px; height: 30px;">
        </div>

        <!-- Login -->
        <div style="font-family: Verdana, Geneva, Tahoma, sans-serif; font-variant: normal; font-size: 12px;" align="center" id="divLogin" runat="server">
            <table style="border: 0px solid #6FC8CC; width: 310px;">
                <tr>
                    <td align="left" >
                        <img alt="" src="~/images/login_green1.png" style="width: 35px; height: 23px" runat="server" />
                        <asp:Label ID="lblLogin" runat="server" Style="font-size: 16px; vertical-align: middle; padding: 0px 0px 20px 10px;" Font-Names="Verdana,Geneva,Tahoma,sans-serif" Text="Log-in"></asp:Label>
                        
                    </td>
                    <td align="right">
                        <img alt="" src="~/images/Blue_question_mark_icon.png" style="width: 23px; height: 23px; margin-right:0px;" popup-open="popup-1" runat="server" />
                    </td>
                    <td></td>
                    
                </tr>
                <tr>
                    <td colspan="3">
                        <br />
                    </td>
                </tr>
                <tr>
                    <td colspan="3" align="left" style="padding-bottom: 5px">
                        <asp:Label ID="lbUserName" runat="server" Style="font-size: 14px;">User Name</asp:Label>
                    </td>

                </tr>
                <tr>
                    <td colspan="2">
                        <asp:TextBox ID="tbUserName" runat="server" class="textboxLogin" Font-Names="Verdana,Geneva,Tahoma,sans-serif" Font-Size="14px"></asp:TextBox>
                    </td>
                    <td>
                        <asp:RequiredFieldValidator ID="UserNameRequired" runat="server"
                            ControlToValidate="tbUserName" ErrorMessage="Please enter a user name."
                            ToolTip="User Name is required." ValidationGroup="Login1" ForeColor="Red">*</asp:RequiredFieldValidator>
                    </td>

                </tr>
                <tr>
                    <td colspan="3">
                        <br />
                    </td>
                </tr>
                <tr>
                    <td colspan="3" align="left">
                        <asp:Label ID="lbPassword" runat="server" Style="font-size: 14px;">Password</asp:Label>
                    </td>

                </tr>
                <tr>
                    <td colspan="2">
                        <asp:TextBox ID="tbPassword" runat="server" TextMode="Password" class="textboxLogin" Font-Names="Verdana,Geneva,Tahoma,sans-serif" Font-Size="14px"></asp:TextBox>
                    </td>
                    <td>
                        <asp:RequiredFieldValidator ID="PasswordRequired" runat="server"
                            ControlToValidate="tbPassword" ErrorMessage="Please enter a password."
                            ToolTip="Password is required." ValidationGroup="Login1" ForeColor="Red">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td colspan="3" class="auto-style1">
                        <br />
                    </td>
                </tr>
                <tr>
                    <td align="center" colspan="2" style="color: Red;">
                        <asp:Label ID="lbError" runat="server" EnableViewState="False"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="3">
                        <table style="border: 0px solid #6FC8CC; width: 305px;">
                            <tr>
                                <td>
                                    <a href="ForgetPassword.aspx" id="forgetpassword">Forgot Password ?</a>
                                </td>
                                <td align="right">
                                    <asp:Button ID="btnLogin" runat="server" CommandName="Login" Text="Log In" Width="100px" Style="margin-right: 5px;"
                                        ValidationGroup="Login1" />
                                </td>
                            </tr>
                        </table>
                    </td>

                </tr>
                <tr>
                    <td colspan="3">
                        <br />
                    </td>
                </tr>
            </table>
        </div>


        <!-- OTP Code -->
        <div align="center" id="divOTP" runat="server">
            <table style="font-family: Verdana, Geneva, Tahoma, sans-serif; font-variant: normal; font-size: 13px; border: 0px solid #6FC8CC; width: 310px;">
                <tr>
                    <td>
                        <img alt="" src="~/images/key.png" style="width: 30px; height: 30px" runat="server" />
                        <asp:Label ID="lblVerify" runat="server" Style="font-size: 16px; vertical-align: middle; padding: 0px 0px 20px 10px;" Font-Names="Verdana,Geneva,Tahoma,sans-serif" Text="Verify Code"></asp:Label>
                        
                    </td>
                    <td align="right">
                        <img alt="" src="~/images/logout_green2.png" style="width: 33px; height: 25px" runat="server" onclick="window.location='Login.aspx'" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <table style="border-radius: 10px; padding: 16px 16px 6px 16px; border: 1px solid #6FC8CC; color: #135484;">
                            <tr>
                                <td colspan="4">
                                    <img alt="" src="~/images/email.png" style="width: 20px; height: 13px" runat="server" />
                                    <asp:Label ID="lblVerifyText" runat="server" Text="A confirmation code has been sent to . This code will expire in five minutes"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="padding: 10px 0 10px 10px;">
                                    <asp:TextBox ID="tbOTPCode" runat="server" class="textboxOTP" MaxLength="6" Font-Names="Verdana,Geneva,Tahoma,sans-serif" Font-Size="14px"></asp:TextBox></td>
                                <td>
                                    <asp:RequiredFieldValidator ID="rfqOTPCode" runat="server"
                                        ControlToValidate="tbOTPCode" ErrorMessage="Please enter a OTP Code."
                                        ToolTip="OTP Code is required." ValidationGroup="OTPLogin" ForeColor="Red">*</asp:RequiredFieldValidator>
                                </td>
                                <td>
                                    <asp:Button ID="btnVerifyOTP" runat="server" CommandName="Login" Text="Verify OTP" Width="100px" Style="margin-right: 5px;"
                                        ValidationGroup="OTPLogin" />
                                </td>
                                <td align="right">
                                    <asp:Button ID="btnResendOTP" runat="server" Text="Resend OTP Code" Width="130px" Style="margin-right: 5px;" />
                                </td>

                            </tr>
                            <tr>
                                <td align="center">
                                    <asp:Label ID="lblErrVerifyOTP" runat="server" Text="" Font-Size="11px" ForeColor="Red"></asp:Label>
                                </td>
                                <td colspan="3"></td>
                            </tr>
                            <tr>
                                <td colspan="4">
                                    <asp:Label ID="lblResend" runat="server" Text="The Resend OTP Code button can be used only one time."></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>

                <tr>
                    <td colspan="2">
                        <table style="border-radius: 10px; padding: 16px 16px 16px 16px; border: 1px solid #6FC8CC; color: #135484;">
                            <tr>
                                <td>
                                    <img alt="" src="~/images/mobile.png" style="width: 10px; height: 12px" runat="server" />
                                    <asp:Label ID="lblSuggestion" runat="server" Text="Suggestion: Add and confirm your number under My Profile to have a backup login method"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </div>

        <div class="popup" popup-name="popup-1">
            <div class="popup-content">
                <h3>Login Help</h3>
                <p>
                    <h4 style="color:orangered;">Security Notice</h4>
                    <p>
                        This website is for authorized client users of Medicount Management, Inc. 
                        This website, its servers and networks utilize software programs to monitor network traffic to identify unauthorized activities. 
                        By accessing this website, you are expressly consenting to these monitoring activities. 
                        Unauthorized attempts to defeat or circumvent security features; to use the system for other than intended purposes; 
                        to deny service to authorized users; to access, obtain, alter, damage, or destroy information; to upload or change information; 
                        to otherwise cause system or information damage; or otherwise, to interfere with the system or its operation, is prohibited. 
                        Evidence of such acts will be disclosed to law enforcement authorities and result in prosecution under the Computer Fraud and Abuse Act of 1986 
                        and the National Information Infrastructure Protection Act of 1996, or other applicable laws. "Bots" or traffic with malicious intent or 
                        harmful impact on the website will be blocked.
                    </p>
                    <h4 style="color:royalblue;">Forgotten Password</h4>
                    <p>
                        If you have forgotten your password, click the forgotten password link. On that page enter the email address you use to login with. 
                        A temporary password will be sent to that email. Medicount staff are prohibited from resetting your password and do not have access to set 
                        or see your password. If you experience trouble changing your password, contact Medicount Inc.
                    </p>

                </p>
                <a class="close-button" popup-close="popup-1" href="javascript:void(0)">x</a>
            </div>
        </div>

        <!-- spacer -->
        <div style="text-align: center; font-family: Verdana, Geneva, Tahoma, sans-serif; font-variant: normal; color: #FFFFFF; background-color: #ffffff; font-size: 12px; height: 50px;">
        </div>


        <!-- copyright -->
        <div style="text-align: center; font-family: Verdana, Geneva, Tahoma, sans-serif; font-variant: normal; color: #FFFFFF; background-color: #6D7886; border: thin solid #FFFFFF;">
            <p style="font-size: 7pt; color: White;">©Medicount | 10361 Spartan Drive Cincinnati, Ohio 45215-1220 | 513-772-4465</p>
        </div>
    </form>
</body>
</html>
