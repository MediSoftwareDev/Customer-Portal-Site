<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PatientSearchByCall.aspx.vb" Inherits="Customer_Portal.PatientSearchByCall" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <link rel="stylesheet" href="<%=ResolveUrl("~/css/smoothness/jquery-ui-1.9.0.custom.min.css")%>" />
    <link rel="stylesheet" href="<%=ResolveUrl("~/css/CustomerPortal.css")%>" />

</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table>
                 <tr>
                    <td colspan="3">
                        <asp:Label ID="lblSummary" runat="server" Text="Call Summary" Font-Bold="true" Font-Underline="true"></asp:Label>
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
                            <asp:BoundField DataField="CallNumber" HeaderText="CallNumber" ItemStyle-HorizontalAlign="Left" />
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
                        <EmptyDataTemplate>No Call Summary Found</EmptyDataTemplate>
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
                    <td colspan="3">
                        <asp:Label ID="lblChargeHeader" runat="server" Text="Charge Details" Font-Bold="true" Font-Underline="true"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="3">
                        <asp:GridView ID="gvPatientSearchCharges" runat="server" 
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
                                
                                <asp:BoundField DataField="ChargeCode" HeaderText="Charge Code" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="ChargeDescription" HeaderText="Charge Description" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="ChargeModifier" HeaderText="Charge Modifier" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="EnterDate" HeaderText="Enter Date" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="Quantity" HeaderText="Quantity" DataFormatString="{0:0}" ItemStyle-HorizontalAlign="Right" />
                                <asp:BoundField DataField="Charge" HeaderText="Charge" DataFormatString="{0:c}" ItemStyle-HorizontalAlign="Right" />
                                <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:c}" ItemStyle-HorizontalAlign="Right" />
                            </Columns>

                            <FooterStyle BackColor="#CCCCCC" />
                            <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                            <EmptyDataTemplate>No Charge Entries Found</EmptyDataTemplate>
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
                    <td colspan="3">
                        <asp:Label ID="lblARHeader" runat="server" Text="Payment Details" Font-Bold="true" Font-Underline="true"></asp:Label>
                    </td>
                </tr>

                <tr>
                    <td colspan="3">
                        <asp:GridView ID="gvPatientSearchAR" runat="server"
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
                                <asp:BoundField DataField="TransactionCode" HeaderText="Payment Code" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="PaymentDescription" HeaderText="Payment Description" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="TransactionType" HeaderText="Transaction Type" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="PayerCode" HeaderText="Payer Code" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="PayerName" HeaderText="Payer Name" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="TransactionDate" HeaderText="Transaction Date" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="EnterDate" HeaderText="Enter Date" ItemStyle-HorizontalAlign="Left" />
                                <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:c}" ItemStyle-HorizontalAlign="Right" />
                            </Columns>

                            <FooterStyle BackColor="#CCCCCC" />
                            <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                            <EmptyDataTemplate>No Payment Entries Found</EmptyDataTemplate>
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
                        <asp:Label ID="lbldisclaimer" runat="server" EnableViewState="False"  Text="Disclaimer : The term 'invoice' mentioned above is used for internal purposes only. It refers to a specific charge amount and does not imply that statements have been sent to patients."></asp:Label>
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
    </form>
</body>
</html>
