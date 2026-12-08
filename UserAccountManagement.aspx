<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="UserAccountManagement.aspx.vb" Inherits="Customer_Portal.UserAccountManagement" %>

<%@ Register Src="~/WUC/MaintainUserAccount.ascx" TagPrefix="uc1" TagName="MaintainUserAccount" %>
<%@ Register src="WUC/MaintainCreateUser.ascx" tagname="MaintainCreateUser" tagprefix="uc2" %>
<%@ Register src="WUC/UserAccountList.ascx" tagname="UserAccountList" tagprefix="uc3" %>


<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <!-- USER ACCOUNT MANAGEMENT -->
    <div align="center">

      <table width="75%" >
          <tr>
              <td>
                   <uc1:MaintainUserAccount ID="WUC_MaintainUserAccount" runat="server" />
              </td>
              <td>&nbsp;&nbsp;&nbsp;</td>
              <td valign="top">
                  <uc3:UserAccountList ID="WUC_UserAccountList" runat="server" />
                 
              </td>
          </tr>
          <tr>
              <td colspan="3">
                   <uc2:MaintainCreateUser ID="WUC_MaintainCreateUser" runat="server" />
              </td>
          </tr>
      </table>

    </div>

 </asp:Content>
