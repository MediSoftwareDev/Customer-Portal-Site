<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="MonthEndReportDownload.aspx.vb" Inherits="Customer_Portal.MonthEndReportDownload" MaintainScrollPositionOnPostBack="true"%>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <!-- MONTH END REPORT DOWNLOAD -->
    <div align="center">

        <table width="65%">
            <tr>
                <td align="left"><h3>Month End Reports</h3></td>
                <td align="right"><asp:HyperLink ID="hypLinkReport" runat="server" Visible="false" NavigateUrl="~/Reports.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back to Reports</asp:HyperLink></td>
                <td align="right"><asp:HyperLink ID="hypLinkAuditRepor" runat="server" Visible="false" NavigateUrl="~/Reports.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back to Audit Reports</asp:HyperLink></td>
            </tr>
            <tr>
                <td colspan="2">
                    <p>The Month End Activity report lists charges and payments separately as well as showing a combined total.</p>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:GridView ID="gvReports" runat="server" AllowPaging="True" AllowSorting="False" CellPadding="3" ForeColor="Black" GridLines="Vertical"
                            AutoGenerateColumns="False" PageSize="15" BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px">
                        <Columns>
                                <asp:TemplateField HeaderText="File Name">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnDownload" runat="server" Text='<%#Eval("OriginalFileName") %>' CommandArgument='<%#Eval("FileLoc")%>' OnCommand="Download_Command" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="DateUploaded"  HeaderText="Date Uploaded" SortExpression="DateUploaded" />
                        </Columns>
                        <FooterStyle BackColor="#CCCCCC" />
                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                        <EmptyDataTemplate>There are not any files uploaded for period selected.</EmptyDataTemplate>
                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" />
                        <AlternatingRowStyle BackColor="#CCCCCC" />
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td colspan="3"><asp:Label ID="lbDownloadError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label></td>
            </tr>
            <tr>
                <td colspan="2">
                    <p>Some browsers will not open the generated report file without saving it first. If you have problems opening a file, select download and save the file to your computer. Then open the file from where it was saved.</p>
                </td>
            </tr>
            <tr><td><br /></td></tr>
            <tr><td><br /></td></tr>
            <tr>
                <td colspan="2" align="left"><h3>Do you have a question regarding the Month End Statement or reconciling your account?</h3></td>
            </tr>
            <tr>
                <td valign="top"><asp:Label ID="Label5" runat="server" Text="Send us your question or explain your issue here -->"></asp:Label></td>
                <td>
                    <asp:TextBox ID="tbMailMsg" runat="server" BorderColor="#3399FF" MaxLength="500" TextMode="MultiLine" Height="100px" Width="380px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ValidationGroup="Upload" runat="server" ControlToValidate="tbMailMsg" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" />
                </td>     
            </tr>
            <tr>
                <td width="45%"><asp:Label ID="Label7" runat="server" Text="Attach up to 5 documents that will assist in understanding the issue. Select multiple documents by holding the CTRL button."></asp:Label></td>
                <td style="white-space:nowrap">
                    <asp:FileUpload ID="btnFileSelect" AllowMultiple="true" runat="server" BackColor="White" />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <p style="color: #FF0000">Make sure all documents are closed on computer before uploading to Medicount.</p>
                </td>
            </tr>
            <tr><td><br /></td></tr>
            <tr>
                <td colspan="2"><asp:Button ID="btnSubmit" runat="server" Text="Send Message" Width="124px" ValidationGroup="Upload"/></td>
            </tr>
            <tr><td><br /></td></tr>
            <tr>
                <td colspan="2">
                    <asp:Label ID="lbMailError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
                    <asp:Label ID="lbMailSuccess" runat="server" EnableViewState="False" CssClass="SuccessMsg"></asp:Label>
                </td>
            </tr>
        </table>

    </div>

 </asp:Content>