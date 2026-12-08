<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="SnapshotProcess.aspx.vb" Inherits="Customer_Portal.SnapshotProcess" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Header" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="BodyContent" runat="server">

    <style type="text/css">
        #CreateUserAccount td {
            position: relative;
        }

        .passwordRequirements {
            position: absolute;
            top: 0;
        }

            .passwordRequirements ul {
                margin-top: 1px;
                font-size: .9em;
            }
    </style>
    <!-- CREATE USER ACCOUNT -->
    <div align="center">

        <table width="70%" id="CreateUserAccount">
            <tr>
                <td colspan="2" align="left" width="20%">
                    <h3>Month End Snapshot</h3>
                </td>
                <td align="right">
                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="SiteAdministration.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back To Site Administration</asp:HyperLink></td>
            </tr>

            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <table>
                        <tr>
                            <td>Select Snapshot Month
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlSnapshotMonth" runat="server" AutoPostBack="True">
                                </asp:DropDownList>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>


            <tr>
                <td colspan="4">
                    <center>
                        <table width="50%">
                            <tr>
                                <td>
                                    <asp:Button ID="btnGetPaymentDetails" runat="server" Text="Sync Payment " ValidationGroup=""
                                        OnClick="btnGetPaymentDetails_Click" />
                                </td>
                                <td>
                                    <asp:Button ID="btnExtraCharge" runat="server" Text="Upload Extra Charge" ValidationGroup=""
                                        OnClick="btnExtraCharge_Click" />
                                </td>
                                <td>
                                    <asp:Button ID="btnBillingNotes" runat="server" Text="Upload Billing Notes" ValidationGroup=""
                                        OnClick="btnBillingNotes_Click" />
                                </td>
                                <td>
                                    <asp:Button ID="btnViewBillingFee" runat="server" Text="View Billing Fee" ValidationGroup=""
                                        OnClick="btnViewBillingFee_Click" />
                                </td>
                            </tr>
                        </table>
                    </center>
                </td>
            </tr>

            <tr>
                <td colspan="4">
                    <center>
                        <table width="40%">
                            <tr>
                                <td>
                                    <asp:Button ID="btnCompleteEOM" runat="server" Text="Complete EOM" ValidationGroup=""
                                        OnClick="btnCompleteEOM_Click" />
                                </td>
                                <td>
                                    <asp:Button ID="btnDownloadReport" runat="server" Text="Download Report" ValidationGroup=""
                                        OnClick="btnDownloadReport_Click" />
                                </td>
                                <td>
                                    <asp:Button ID="btnGenerateSnapshotTop" runat="server" Text="Generate Snapshot" ValidationGroup=""
                                        OnClick="btnGenerateSnapshotTop_Click" />
                                </td>
                            </tr>
                        </table>
                    </center>
                </td>
            </tr>
            <tr>
                <td colspan="4" style="text-align: center;">
                    <asp:Label ID="lbMsg" runat="server" EnableViewState="False" CssClass="SuccessMsg"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <div id="divPaymentDetails" runat="server" visible="false">
                        <table width="100%">
                            <tr>
                                <td style="float: left;">
                                    <h4>Payment Details</h4>
                                </td>
                                <td style="float: right">
                                    <asp:Button ID="btnPaymentDetailsSync" runat="server" Text="Software Sync" ValidationGroup=""
                                        OnClick="btnPaymentDetailsSync_Click" Visible="true" />
                                    <asp:Button ID="btnPaymentDetailsExport" runat="server" Text="Export" ValidationGroup=""
                                        OnClick="btnPaymentDetailsExport_Click" Visible="true" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:GridView ID="gvPaymentDetails" runat="server" AllowPaging="False"
                                        AllowSorting="True"
                                        AutoGenerateColumns="False"
                                        CellPadding="3"
                                        ForeColor="Black"
                                        GridLines="Vertical"
                                        PageSize="20"
                                        BackColor="White"
                                        BorderColor="#999999"
                                        BorderStyle="Solid"
                                        BorderWidth="1px">
                                        <Columns>
                                            <asp:BoundField DataField="Company Code" HeaderText="Company Code" ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField DataField="Company Name" HeaderText="Company Name" ItemStyle-HorizontalAlign="Left" />
                                            <asp:BoundField DataField="Snapshot Customer Name" HeaderText="Snapshot Customer Name" ItemStyle-HorizontalAlign="Left" />
                                            <asp:BoundField DataField="Snapshot Vendor Name" HeaderText="Snapshot Vendor Name" ItemStyle-HorizontalAlign="Left" />
                                            <asp:BoundField DataField="Payments ReceivedBy Medicount MTD" DataFormatString="{0:c}" HeaderText="Payments ReceivedBy Medicount MTD" ItemStyle-HorizontalAlign="Right" />
                                            <asp:BoundField DataField="Payments ReceivedBy Medicount No Fee MTD" DataFormatString="{0:c}" HeaderText="Payments ReceivedBy Medicount No Fee MTD" ItemStyle-HorizontalAlign="Right" />
                                            <asp:BoundField DataField="Payments ReceivedBy Client MTD" DataFormatString="{0:c}" HeaderText="Payments ReceivedBy Client MTD" ItemStyle-HorizontalAlign="Right" />
                                            <asp:BoundField DataField="Refunds MTD" DataFormatString="{0:c}" HeaderText="Refunds MTD" ItemStyle-HorizontalAlign="Right" />
                                            <asp:BoundField DataField="Refunds YTD" DataFormatString="{0:c}" HeaderText="Refunds YTD" ItemStyle-HorizontalAlign="Right" />
                                        </Columns>
                                        <FooterStyle BackColor="#CCCCCC" />
                                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                                        <EmptyDataTemplate>There are no Payment Details for the Selected Month. please do software sync.</EmptyDataTemplate>
                                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                                        <EditRowStyle BackColor="#ffff99" Font-Size="8pt" />
                                        <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" HorizontalAlign="Left" />
                                        <AlternatingRowStyle BackColor="#CCCCCC" />
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <div id="divExtraCharge" runat="server" visible="false">
                        <table>
                            <tr>
                                <td colspan="2">
                                    <h4>Extra Charge</h4>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:FileUpload ID="fuExtraCharge" runat="server" accept=".csv" />
                                            </td>
                                            <td>
                                                <asp:Button ID="btnExtraChargeUpload" runat="server" Text="Upload" ValidationGroup=""
                                                    OnClientClick="UploadExtraChargeValidation()" OnClick="btnExtraChargeUpload_Click" />
                                            </td>
                                            <td>
                                                <asp:Button ID="btnSaveExtraCharge" runat="server" Text="Save" ValidationGroup=""
                                                    OnClick="btnSaveExtraCharge_Click" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:GridView ID="gvExtraCharge" runat="server" AllowPaging="False"
                                        AllowSorting="True"
                                        AutoGenerateColumns="False"
                                        CellPadding="3"
                                        ForeColor="Black"
                                        GridLines="Vertical"
                                        PageSize="20"
                                        BackColor="White"
                                        BorderColor="#999999"
                                        BorderStyle="Solid"
                                        BorderWidth="1px">
                                        <Columns>
                                            <asp:BoundField DataField="CompanyCode" HeaderText="Company Code" ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField DataField="CompanyName" HeaderText="Company Name" ItemStyle-HorizontalAlign="Left" />
                                            <asp:BoundField DataField="Description" HeaderText="Description" ItemStyle-HorizontalAlign="Left" />
                                            <asp:BoundField DataField="Type" HeaderText="Type" ItemStyle-HorizontalAlign="Left" />
                                            <asp:BoundField DataField="Amount" DataFormatString="{0:c}" HeaderText="Amount" ItemStyle-HorizontalAlign="Right" />
                                        </Columns>
                                        <FooterStyle BackColor="#CCCCCC" />
                                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                                        <EmptyDataTemplate>There are no Extra charge for the Selected Month. Please do Upload.</EmptyDataTemplate>
                                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                                        <EditRowStyle BackColor="#ffff99" Font-Size="8pt" />
                                        <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" HorizontalAlign="Left" />
                                        <AlternatingRowStyle BackColor="#CCCCCC" />
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <div id="divBillingNotes" runat="server" visible="false">
                        <table>
                            <tr>
                                <td colspan="2">
                                    <h4>Billing Notes</h4>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:FileUpload ID="fuBillingNotes" runat="server" accept=".csv" />
                                            </td>
                                            <td>
                                                <asp:Button ID="btnBillingNotesUpload" runat="server" Text="Upload" ValidationGroup=""
                                                    OnClientClick="UploadBillingNotesValidation()" OnClick="btnBillingNotesUpload_Click" />
                                            </td>
                                            <td>
                                                <asp:Button ID="btnSaveBillingNotes" runat="server" Text="Save" ValidationGroup=""
                                                    OnClick="btnSaveBillingNotes_Click" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:GridView ID="gvBillingNotes" runat="server" AllowPaging="False"
                                        AllowSorting="True"
                                        AutoGenerateColumns="False"
                                        CellPadding="3"
                                        ForeColor="Black"
                                        GridLines="Vertical"
                                        PageSize="20"
                                        BackColor="White"
                                        BorderColor="#999999"
                                        BorderStyle="Solid"
                                        BorderWidth="1px">
                                        <Columns>
                                            <asp:BoundField DataField="CompanyCode" HeaderText="Company Code" ItemStyle-HorizontalAlign="Center" />
                                            <asp:BoundField DataField="CompanyName" HeaderText="Company Name" ItemStyle-HorizontalAlign="Left" />
                                            <asp:BoundField DataField="BillingNotes" HeaderText="Billing Notes" ItemStyle-HorizontalAlign="Left" />
                                        </Columns>

                                        <FooterStyle BackColor="#CCCCCC" />
                                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                                        <EmptyDataTemplate>There are no Billing Notes for the Selected Month. Please do Upload.</EmptyDataTemplate>
                                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                                        <EditRowStyle BackColor="#ffff99" Font-Size="8pt" />
                                        <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" HorizontalAlign="Left" />
                                        <AlternatingRowStyle BackColor="#CCCCCC" />
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <div id="divViewBillingFee" runat="server" visible="false">
                        <table width="100%">
                            <tr>
                                <td style="float: left;">
                                    <h4>Billing Fee</h4>
                                </td>
                                <td style="float: right">
                                    <asp:Button ID="btnBillingFeeSync" runat="server" Text="Sync CMS Billing Fee" ValidationGroup=""
                                        OnClick="btnBillingFeeSync_Click" Visible="true" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:GridView ID="gvBillingFee" runat="server" AllowPaging="False"
                                        AllowSorting="True"
                                        AutoGenerateColumns="True"
                                        CellPadding="3"
                                        ForeColor="Black"
                                        GridLines="Vertical"
                                        PageSize="20"
                                        BackColor="White"
                                        BorderColor="#999999"
                                        BorderStyle="Solid"
                                        BorderWidth="1px">

                                        <FooterStyle BackColor="#CCCCCC" />
                                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                                        <EmptyDataTemplate>There are no Billing Fee Details for the Selected Month. Please do software sync.</EmptyDataTemplate>
                                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                                        <EditRowStyle BackColor="#ffff99" Font-Size="8pt" />
                                        <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" HorizontalAlign="Left" />
                                        <AlternatingRowStyle BackColor="#CCCCCC" />
                                    </asp:GridView>
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <div id="divCompleteEOM" runat="server" visible="false">
                        <h4>Complete EOM</h4>
                        <table>
                            <tr>
                                <td>Starting Invoice Number
                                </td>
                                <td>
                                    <asp:TextBox ID="txtInvoiceNumber" runat="server" onkeypress="return allowOnlyNumber(event);"></asp:TextBox>


                                </td>
                                <td>
                                    <asp:Button ID="btnInvoiceNumber" runat="server" Text="Submit" ValidationGroup=""
                                        OnClick="btnInvoiceNumber_Click" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <div id="divDownloadReport" runat="server" visible="false">
                        <table>
                            <tr>
                                <td colspan="2">
                                    <h4>Reports</h4>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:DropDownList ID="ddlReport" runat="server">
                                        <asp:ListItem Value="GetPaymentDetails">Payment Details</asp:ListItem>
                                        <asp:ListItem Value="GetBillImportDetails">Bill Import</asp:ListItem>
                                        <asp:ListItem Value="GetInvoiceImportDetails">Invoice Import</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <asp:Button ID="btnDownload" runat="server" Text="Download" ValidationGroup=""
                                        OnClick="btnDownload_Click" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <div id="divGenerateSnapshot" runat="server" visible="false">
                        <table>
                            <tr>
                                <td>
                                    <h4>Snapshot</h4>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Button ID="btnCreateSnapshotFiles" runat="server" Text="Create snapshot files" ValidationGroup=""
                                        OnClick="btnCreateSnapshotFiles_Click" />
                                </td>
                                <td>
                                    <asp:Button ID="btnSyncSnapshot" runat="server" Text="Sync Snapshot file to Customer Portal"
                                        ValidationGroup="" OnClick="btnSyncSnapshot_Click" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </td>
            </tr>
        </table>
    </div>

    <script type="text/javascript">
        function UploadExtraChargeValidation() {
            var fuExtraCharge = document.getElementById("<%=fuExtraCharge.ClientID %>");
            if (fuExtraCharge.value() == "") {
                lbSnapshotError.innerHTML = "Select file to upload";
                return false;
            }
            return true;
        }

        function UploadBillingNotesValidation() {
            var fuBillingNotes = document.getElementById("<%=fuBillingNotes.ClientID %>");
            if (fuBillingNotes.value() == "") {
                lbSnapshotError.innerHTML = "Select file to upload";
                return false;
            }
            return true;
        }
        function allowOnlyNumber(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }
    </script>
</asp:Content>
