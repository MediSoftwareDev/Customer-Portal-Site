<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="PatientSafetyPadFiles.aspx.vb" Inherits="Customer_Portal.PatientSafetyPadFiles" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Header" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BodyContent" runat="server">

    <script type="text/javascript">

        function Validation() {
            if (document.getElementById("<%=txtPatientSearch.ClientID %>").value.trim() == "") {
                return false;
            }
            return true;
        }

        $(function () {
            $("[id*=gvlinkHistory]").click(function () {
                var ID = $(this).closest("tr").find("[id*=gvhdnID]").val()
                var w = 1000;
                var h = 450;
                const dualScreenLeft = window.screenLeft !== undefined ? window.screenLeft : window.screenX;
                const dualScreenTop = window.screenTop !== undefined ? window.screenTop : window.screenY;
                const width = window.innerWidth ? window.innerWidth : document.documentElement.clientWidth ? document.documentElement.clientWidth : screen.width;
                const height = window.innerHeight ? window.innerHeight : document.documentElement.clientHeight ? document.documentElement.clientHeight : screen.height;
                const systemZoom = width / window.screen.availWidth;
                const left = (width - w) / 2 / systemZoom + dualScreenLeft
                const top = (height - h) / 2 / systemZoom + dualScreenTop
                window.open("PatientSafetyDataHistory.aspx?ID=" + ID, "Popup", 'resizable=yes, width=' + w + ',height=' + h + ', top=' + top + ', left=' + left);
                return false;
            });
        });
    </script>

    <div align="center">
        <table width="75%">
            <tr>
                <td colspan="2" align="left" width="20%">
                    <h3>Patient Safety Pad Files</h3>
                </td>
                <td align="right">
                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="/Reports.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back To Reports</asp:HyperLink></td>
            </tr>
            <tr>
                <td colspan="3">To find patient details, please use the search bar provided. Please keep in mind that the processing time may take a while, So we appreciate your patience</td>
            </tr>

            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td colspan="3">
                    <table>
                        <tr>
                            <td>
                                <asp:Label ID="lblPatientSearch" runat="server" Text="Incident Search"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="txtPatientSearch" runat="server" Text="" Width="350px" MaxLength="30"></asp:TextBox>
                                <td>
                                    <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="button" OnClientClick="return Validation();" />
                                </td>
                                <td>
                                    <asp:Button ID="btnClear" Text="Clear All" runat="server" CssClass="button" />
                                </td>
                        </tr>
                    </table>
                </td>
            </tr>

            <tr>
                <td colspan="3">
                    <asp:GridView ID="gvPatientSafetyPad" runat="server" AutoGenerateColumns="False" AllowPaging="True" AllowSorting="True"
                        CellPadding="3" ForeColor="Black" GridLines="Vertical" PageSize="10" BackColor="White" BorderColor="#999999" BorderStyle="Solid"
                        BorderWidth="1px">
                        <PagerSettings Mode="NumericFirstLast" FirstPageText="First" LastPageText="Last" PageButtonCount="4" Position="Bottom" />
                        <Columns>
                            <asp:BoundField DataField="FirstName" HeaderText="First Name" ItemStyle-HorizontalAlign="Left" SortExpression="FirstName" />
                            <asp:BoundField DataField="LastName" HeaderText="Last Name" ItemStyle-HorizontalAlign="Left" SortExpression="LastName" />
                            <asp:BoundField DataField="DOS" HeaderText="DOS" ItemStyle-HorizontalAlign="Left" SortExpression="DOS" />
                            <asp:BoundField DataField="SSN" HeaderText="SSN" ItemStyle-HorizontalAlign="Left" SortExpression="SSN" />
                            <asp:BoundField DataField="DOB" HeaderText="DOB" ItemStyle-HorizontalAlign="Left" SortExpression="DOB" />
                            <asp:BoundField DataField="Address" HeaderText="Address" ItemStyle-HorizontalAlign="Left" SortExpression="Address" />
                            <asp:BoundField DataField="ZipCode" HeaderText="ZipCode" ItemStyle-HorizontalAlign="Left" SortExpression="ZipCode" />
                            <asp:BoundField DataField="Incident" HeaderText="Incident" ItemStyle-HorizontalAlign="Left" SortExpression="Incident" />
                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                    <asp:LinkButton ID="gvlnkView" runat="server" CommandName="cmdDownload"
                                        CommandArgument='<%# Bind("CommandArgument") %>'
                                        OnClientClick="window.document.forms[0].target='_blank';">View</asp:LinkButton>
                                    <asp:HyperLink ID="gvlinkHistory" Text="History" NavigateUrl="javascript:;" runat="server" />
                                    <asp:Label ID="lblHistoryID" runat="server" Style="display: none" Text='<%# Bind("ID") %>'></asp:Label>
                                    <asp:HiddenField ID="gvhdnID" runat="server" Value='<%# Eval("ID") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>

                        <FooterStyle BackColor="#CCCCCC" />
                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                        <EditRowStyle BackColor="#ffff99" Font-Size="8pt" />
                        <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" HorizontalAlign="Left" />
                        <AlternatingRowStyle BackColor="#CCCCCC" />
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:Label ID="lbError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
                    <asp:Label ID="lbSuccess" runat="server" EnableViewState="False" CssClass="SuccessMsg"></asp:Label>
                </td>
            </tr>
        </table>
    </div>

</asp:Content>
