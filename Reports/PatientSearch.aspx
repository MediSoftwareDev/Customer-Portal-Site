<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="PatientSearch.aspx.vb" Inherits="Customer_Portal.PatientSearch" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Header" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BodyContent" runat="server">

    <script type="text/javascript">
        $(function () {
            $("[id*=lnkCallNumber]").click(function () {
                var row = $(this).closest("tr");
                var callNumber = row.find('a[id$=BodyContent_gvPatientSearch_lnkCallNumber_' + (row[0].rowIndex - 1) + ']').html();
                var w = 1000;
                var h = 450;
                const dualScreenLeft = window.screenLeft !== undefined ? window.screenLeft : window.screenX;
                const dualScreenTop = window.screenTop !== undefined ? window.screenTop : window.screenY;
                const width = window.innerWidth ? window.innerWidth : document.documentElement.clientWidth ? document.documentElement.clientWidth : screen.width;
                const height = window.innerHeight ? window.innerHeight : document.documentElement.clientHeight ? document.documentElement.clientHeight : screen.height;
                const systemZoom = width / window.screen.availWidth;
                const left = (width - w) / 2 / systemZoom + dualScreenLeft
                const top = (height - h) / 2 / systemZoom + dualScreenTop
                window.open("PatientSearchByCall.aspx?CallNumber=" + callNumber, "Popup", 'resizable=yes, width=' + w + ',height=' + h + ', top=' + top + ', left=' + left);
                return false;
            });
        });
    </script>

    <div align="center">
        <table width="75%">
            <tr>
                <td colspan="2" align="left" width="20%">
                    <h3>Individual Patient Search</h3>
                </td>
                <td align="right">
                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="/Reports.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back To Reports</asp:HyperLink></td>
            </tr>
            <tr>
                <td colspan="3">Please search the Patient Details using Patient Name/Patient ID/Call Number. Processing may take a little while so please be patient.</td>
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
                                <asp:Label ID="lblPatientName" runat="server" Text="Patient Name like :"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="txtpatientName" runat="server" Text="" MaxLength="30"></asp:TextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblPatientID" runat="server" Text="Patient ID"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="txtPatientID" runat="server" Text="" MaxLength="20"></asp:TextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCallNumber" runat="server" Text="Call Number :"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="txtCallNumber" runat="server" Text="" MaxLength="20"></asp:TextBox>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td></td>
                <td colspan="2">
                    <table>
                        <tr>
                            <td>
                                <asp:Label ID="lblSoftware" runat="server" Text="Software : "></asp:Label></td>
                            <td>
                                <asp:DropDownList ID="ddlSoftware" runat="server">
                                    <asp:ListItem Value="All">All</asp:ListItem>
                                    <asp:ListItem Value="ESO">ESO</asp:ListItem>
                                    <asp:ListItem Value="Tritech">Tritech</asp:ListItem>
                                </asp:DropDownList></td>
                            <td>
                                <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="button" />
                            </td>
                            <td>
                                <asp:Button ID="btnClearFilter" Text="Clear All" runat="server" CssClass="button" />
                            </td>
                            <td>
                                <asp:Button ID="btnExport" Text="Export with Details" runat="server" CssClass="button" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="3">
                    <asp:GridView ID="gvPatientSearch" runat="server"
                        AutoGenerateColumns="False"
                        CellPadding="3"
                        ForeColor="Black"
                        GridLines="Vertical"
                        PageSize="50"
                        BackColor="White"
                        BorderColor="#999999"
                        BorderStyle="Solid"
                        BorderWidth="1px">

                        <Columns>
                            <asp:BoundField DataField="PatientID" HeaderText="PatientID" ItemStyle-HorizontalAlign="Left" />
                            <asp:TemplateField  HeaderText="Call Number" ItemStyle-HorizontalAlign="Left">
                                <ItemTemplate>
                                    <asp:HyperLink ID="lnkCallNumber" Text='<%# Bind("CallNumber") %>' NavigateUrl="javascript:;" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="CallDate" HeaderText="Call Date" ItemStyle-HorizontalAlign="Left" />
                            <asp:BoundField DataField="PatientName" HeaderText="Patient Name" ItemStyle-HorizontalAlign="Left" />
                            <asp:BoundField DataField="ChargeDesc" HeaderText="Charge Description" ItemStyle-HorizontalAlign="Left" />
                            <asp:BoundField DataField="TotalCharges" HeaderText="Charges" DataFormatString="{0:c}" ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField DataField="Payment" HeaderText="Payment" DataFormatString="{0:c}" ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField DataField="Adjustment" HeaderText="Adjustment" DataFormatString="{0:c}" ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField DataField="WriteOff" HeaderText="WriteOff" DataFormatString="{0:c}" ItemStyle-HorizontalAlign="Right" />
                            <asp:BoundField DataField="Balance" HeaderText="Balance" DataFormatString="{0:c}" ItemStyle-HorizontalAlign="Right" />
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
