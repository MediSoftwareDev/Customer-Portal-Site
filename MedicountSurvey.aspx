<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="MedicountSurvey.aspx.vb" Inherits="Customer_Portal.MedicountSurvey" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Header" runat="server">
    <style type="text/css">
        .SurveyLbl {
            font-family: Verdana, Geneva, Tahoma, sans-serif;
            font-size: 10pt;
            font-weight: bold;
            color: #109592 !important;
        }

        .radioButtonList input[type="radio"] {
            width: auto;
            float: left;
        }

        .radioButtonList label {
            width: auto;
            display: inline;
            float: left;
            font-size: 10pt !important;
            color: #596770 !important;
            font-style: italic;
            padding: 0px 8px 0px 0px;
        }

        .textboxLogin {
            height: 25px;
            width: 530px;
            background-color: transparent;
            border-style: solid;
            border-width: 0px 0px 2px 0px;
            border-color: #6FC8CC;
            outline: 0;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BodyContent" runat="server">
    <div align="center">
        <table width="85%" style="border-collapse: separate; border-spacing: 5px 10px; margin-top: 0px;">
            <tr>
                <td align="left" colspan="2">
                    <h3>Please take a 5-second survey to help us improve our services.</h3>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Label runat="server" ID="lblQ1" CssClass="SurveyLbl" Text="Q1 - Did you find what you needed on the customer portal?"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="width: 20px;"></td>
                <td>
                    <asp:RadioButtonList ID="rdbtnQ1" runat="server" RepeatDirection="Horizontal" CssClass="radioButtonList" AutoPostBack="false" ValidationGroup="grpSurvey">
                        <asp:ListItem Text="Very Dissatisfied" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Dissatisfied" Value="2"></asp:ListItem>
                        <asp:ListItem Text="Neutral" Value="3"></asp:ListItem>
                        <asp:ListItem Text="Satisfied" Value="4"></asp:ListItem>
                        <asp:ListItem Text="Very Satisfied" Value="5"></asp:ListItem>
                    </asp:RadioButtonList>
                    <asp:RequiredFieldValidator ID="rfvQ1" runat="server" ControlToValidate="rdbtnQ1" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="grpSurvey" />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Label runat="server" ID="lblQ2" CssClass="SurveyLbl" Text="Q2 - Rate your satisfaction with Medicount’s Customer Portal"></asp:Label>
                </td>
            </tr>
            <tr>
                <td style="width: 10px;"></td>
                <td>
                    <asp:RadioButtonList ID="rdbtnQ2" runat="server" RepeatDirection="Horizontal" CssClass="radioButtonList" AutoPostBack="false" ValidationGroup="grpSurvey">
                        <asp:ListItem Text="Very Dissatisfied" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Dissatisfied" Value="2"></asp:ListItem>
                        <asp:ListItem Text="Neutral" Value="3"></asp:ListItem>
                        <asp:ListItem Text="Satisfied" Value="4"></asp:ListItem>
                        <asp:ListItem Text="Very Satisfied" Value="5"></asp:ListItem>
                    </asp:RadioButtonList>
                    <asp:RequiredFieldValidator ID="rfvQ2" runat="server" ControlToValidate="rdbtnQ2" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" ValidationGroup="grpSurvey" />
                </td>
            </tr>

            <tr>
                <td colspan="2">
                    <asp:Label runat="server" ID="lblComments" CssClass="SurveyLbl" Text="If you have an issue or want an added feature, please enter your comment here:"></asp:Label>
                </td>
            </tr>
            <tr>
                <td></td>
                <td>
                    <asp:TextBox ID="tbComments" runat="server" class="textboxLogin" Font-Names="Verdana,Geneva,Tahoma,sans-serif" Font-Size="12px"
                        MaxLength="400"></asp:TextBox>
                </td>
            </tr>

            <tr>
                <td style="width: 10px;"></td>
                <td style="text-align: center;">
                    <asp:Button ID="btnSubmit" runat="server" Text="Submit Survey" ValidationGroup="grpSurvey" />
                    <asp:Button ID="btnLater" runat="server" Text="Maybe Later" />
                </td>
            </tr>

        </table>
    </div>
</asp:Content>
