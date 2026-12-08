<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="FileDownload.aspx.vb" Inherits="Customer_Portal.FileDownload" MaintainScrollPositionOnPostBack="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <!-- FILE DOWNLOAD -->
    <div align="center">

        <!-- CREDIT DETAILS -->
        <table width="65%">
            <tr>
                <td align="left" colspan="2"><h3>Get Files from Medicount</h3>
                    <p>Some browsers will not open the generated report file without saving it first. If you have problems opening a file, select download and save the file to your computer. Then open the file from where it was saved.</p>
                </td>
            </tr>
            <tr>
                <td align="left"><asp:Label id="lbDailyCreditDetails" runat="server"><h3>Daily Credit Details</h3></asp:Label></td>
            </tr>
            <tr>
                <td>
                    <asp:GridView ID="grdCreditDetail" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" PageSize="15"
                                    BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3" ForeColor="Black"
                                    GridLines="Vertical">
                        <Columns>
                                <asp:TemplateField HeaderText="File Name">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnCreditDownload" runat="server" Text='<%#Eval("OriginalFileName") %>' CommandArgument='<%#Eval("FileLoc")%>' OnCommand="Download_Command" CommandName='<%#Eval("OriginalFileName") %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="DepositDate"  HeaderText="Deposit Date"  SortExpression="DepositDate" />
                                <asp:BoundField DataField="DateUploaded"  HeaderText="Date Uploaded" />
                        </Columns>
                        <FooterStyle BackColor="#CCCCCC" />
                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                        <EmptyDataTemplate>No Credit Detail files available.</EmptyDataTemplate>
                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" />
                        <AlternatingRowStyle BackColor="#CCCCCC" />
                    </asp:GridView>
                </td>
            </tr>
            <tr><td><br /></td></tr>
            <tr>
                <td><asp:Label ID="lbCreditDetailDownloadError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label></td>
            </tr>
            <tr><td><br /></td></tr>


            <!-- PAYMENT REPORTS -->
            <tr>
                <td align="left"><asp:Label id="lblPaymentReports" runat="server"><h3>Payment Reports</h3></asp:Label></td>
            </tr>
            <tr>
                <td>
                    <asp:GridView ID="grdPaymentReports" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" PageSize="10"
                                        BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3"
                                        ForeColor="Black" GridLines="Vertical">
                        <Columns>
                                <asp:TemplateField HeaderText="File Name">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnPaymentReportsDownload" runat="server" Text='<%#Eval("OriginalFileName") %>' CommandArgument='<%#Eval("FileLoc")%>' OnCommand="Download_Command"/>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="DateUploaded"  HeaderText="Date Uploaded" SortExpression="DateUploaded" />
                        </Columns>
                        <FooterStyle BackColor="#CCCCCC" />
                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                        <EmptyDataTemplate>No Payment Report files available.</EmptyDataTemplate>
                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" />
                        <AlternatingRowStyle BackColor="#CCCCCC" />
                    </asp:GridView>
                </td>
            </tr>
            <tr><td><br /></td></tr>
            <tr>
                <td><asp:Label ID="lbPaymentReportsDownloadError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label></td>
            </tr>
            <tr><td><br /></td></tr>

            <!--Missing Information Requests EMS-->

            <tr>
                <td align="left"><asp:Label id="lblMissingInfoEMS" runat="server"><h3>Missing Information Requests EMS Files</h3></asp:Label></td>
            </tr>
            <tr>
                <td>
                    <asp:GridView ID="grdMissingInfoEMS" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" PageSize="10"
                                        BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3"
                                        ForeColor="Black" GridLines="Vertical">
                        <Columns>
                                <asp:TemplateField HeaderText="File Name">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnMissingInfoEMSDownload" runat="server" Text='<%#Eval("OriginalFileName") %>' CommandArgument='<%#Eval("FileLoc")%>' OnCommand="Download_Command"/>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="DateUploaded"  HeaderText="Date Uploaded" SortExpression="DateUploaded" />
                        </Columns>
                        <FooterStyle BackColor="#CCCCCC" />
                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                        <EmptyDataTemplate>No Missing Information Requests EMS files available.</EmptyDataTemplate>
                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" />
                        <AlternatingRowStyle BackColor="#CCCCCC" />
                    </asp:GridView>
                </td>
            </tr>
            <tr><td><br /></td></tr>
            <tr>
                <td><asp:Label ID="lblMissingInfoEMSDownloadError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label></td>
            </tr>
            <tr><td><br /></td></tr>

            <!--Missing Information Requests Finance-->
            <tr>
                <td align="left"><asp:Label id="lblMissingInfoFinance" runat="server"><h3>Missing Information Requests Finance Files</h3></asp:Label></td>
            </tr>
            <tr>
                <td>
                    <asp:GridView ID="grdMissingInfoFinance" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" PageSize="10"
                                        BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3"
                                        ForeColor="Black" GridLines="Vertical">
                        <Columns>
                                <asp:TemplateField HeaderText="File Name">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnMissingInfoFinanceDownload" runat="server" Text='<%#Eval("OriginalFileName") %>' CommandArgument='<%#Eval("FileLoc")%>' OnCommand="Download_Command"/>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="DateUploaded"  HeaderText="Date Uploaded" SortExpression="DateUploaded" />
                        </Columns>
                        <FooterStyle BackColor="#CCCCCC" />
                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                        <EmptyDataTemplate>No Missing Information Requests Finance files available.</EmptyDataTemplate>
                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" />
                        <AlternatingRowStyle BackColor="#CCCCCC" />
                    </asp:GridView>
                </td>
            </tr>
            <tr><td><br /></td></tr>
            <tr>
                <td><asp:Label ID="lblMissingInfoFinanceDownloadError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label></td>
            </tr>
            <tr><td><br /></td></tr>

            <!--Requested Documents EMS-->
            <tr>
                <td align="left"><asp:Label id="lblRequestedDocsEMS" runat="server"><h3>Requested Documents EMS Files</h3></asp:Label></td>
            </tr>
            <tr>
                <td>
                    <asp:GridView ID="grdRequestedDocsEMS" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" PageSize="10"
                                        BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3"
                                        ForeColor="Black" GridLines="Vertical">
                        <Columns>
                                <asp:TemplateField HeaderText="File Name">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnRequestedDocsEMSDownload" runat="server" Text='<%#Eval("OriginalFileName") %>' CommandArgument='<%#Eval("FileLoc")%>' OnCommand="Download_Command"/>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="DateUploaded"  HeaderText="Date Uploaded" SortExpression="DateUploaded" />
                        </Columns>
                        <FooterStyle BackColor="#CCCCCC" />
                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                        <EmptyDataTemplate>No Requested Documents EMS files available.</EmptyDataTemplate>
                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" />
                        <AlternatingRowStyle BackColor="#CCCCCC" />
                    </asp:GridView>
                </td>
            </tr>
            <tr><td><br /></td></tr>
            <tr>
                <td><asp:Label ID="lblRequestedDocsEMSDownloadError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label></td>
            </tr>
            <tr><td><br /></td></tr>

            <!--Requested Documents Finance-->
            <tr>
                <td align="left"><asp:Label id="lblRequestedDocsFinance" runat="server"><h3>Requested Documents Finance Files</h3></asp:Label></td>
            </tr>
            <tr>
                <td>
                    <asp:GridView ID="grdRequestedDocsFinance" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" PageSize="10"
                                        BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3"
                                        ForeColor="Black" GridLines="Vertical">
                        <Columns>
                                <asp:TemplateField HeaderText="File Name">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnRequestedDocsFinanceDownload" runat="server" Text='<%#Eval("OriginalFileName") %>' CommandArgument='<%#Eval("FileLoc")%>' OnCommand="Download_Command"/>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="DateUploaded"  HeaderText="Date Uploaded" SortExpression="DateUploaded" />
                        </Columns>
                        <FooterStyle BackColor="#CCCCCC" />
                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                        <EmptyDataTemplate>No Missing Information Requests Finance files available.</EmptyDataTemplate>
                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" />
                        <AlternatingRowStyle BackColor="#CCCCCC" />
                    </asp:GridView>
                </td>
            </tr>
            <tr><td><br /></td></tr>
            <tr>
                <td><asp:Label ID="lblRequestedDocsFinanceDownloadError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label></td>
            </tr>
            <tr><td><br /></td></tr>

            <!--Month End Reports-->
            <tr>
                <td align="left"><asp:Label id="lblMonthEndReports" runat="server"><h3>Month End Reports</h3></asp:Label></td>
            </tr>
            <tr>
                <td>
                    <asp:GridView ID="grdMonthEndReports" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" PageSize="10"
                                        BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3"
                                        ForeColor="Black" GridLines="Vertical">
                        <Columns>
                                <asp:TemplateField HeaderText="File Name">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnMonthEndReportsDownload" runat="server" Text='<%#Eval("OriginalFileName") %>' CommandArgument='<%#Eval("FileLoc")%>' OnCommand="Download_Command"/>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="DateUploaded"  HeaderText="Date Uploaded" SortExpression="DateUploaded" />
                        </Columns>
                        <FooterStyle BackColor="#CCCCCC" />
                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                        <EmptyDataTemplate>No Month End Reports files available.</EmptyDataTemplate>
                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" />
                        <AlternatingRowStyle BackColor="#CCCCCC" />
                    </asp:GridView>
                </td>
            </tr>
            <tr><td><br /></td></tr>
            <tr>
                <td><asp:Label ID="lblMonthEndReportsDownloadError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label></td>
            </tr>
            <tr><td><br /></td></tr>

             <!-- LEGACY REPORTS -->
            <tr>
                <td align="left"><asp:Label id="lbReports" runat="server"><h3>Legacy Reports</h3></asp:Label></td>
            </tr>
            <tr>
                <td>
                    <asp:GridView ID="grdReports" runat="server" AllowPaging="True" AllowSorting="False" AutoGenerateColumns="False" PageSize="10"
                                        BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3"
                                        ForeColor="Black" GridLines="Vertical">
                        <Columns>
                                <asp:TemplateField HeaderText="File Name">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnReportsDownload" runat="server" Text='<%#Eval("OriginalFileName") %>' CommandArgument='<%#Eval("FileLoc")%>' OnCommand="Download_Command"/>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="DateUploaded"  HeaderText="Date Uploaded" SortExpression="DateUploaded" />
                        </Columns>
                        <FooterStyle BackColor="#CCCCCC" />
                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                        <EmptyDataTemplate>No Report files available.</EmptyDataTemplate>
                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" />
                        <AlternatingRowStyle BackColor="#CCCCCC" />
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td><asp:Label ID="lbOtherReportsDownloadError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label></td>
            </tr>
            <tr><td><br /></td></tr>

            <!-- Patient Signature Needed for Billing -->
            <tr>
                <td align="left"><asp:Label id="lbPatientSignature" runat="server"><h3>Patient Signature Needed for Billing</h3></asp:Label></td>
            </tr>
            <tr>
                <td>
                    <asp:GridView ID="grdPatientSignature" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" PageSize="10"
                                        BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3"
                                        ForeColor="Black" GridLines="Vertical">
                        <Columns>
                                <asp:TemplateField HeaderText="File Name">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnPatientSignatureDownload" runat="server" Text='<%#Eval("OriginalFileName") %>' CommandArgument='<%#Eval("FileLoc")%>' OnCommand="Download_Command"/>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="DateUploaded"  HeaderText="Date Uploaded" SortExpression="DateUploaded" />
                        </Columns>
                        <FooterStyle BackColor="#CCCCCC" />
                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                        <EmptyDataTemplate>No Other files available.</EmptyDataTemplate>
                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" />
                        <AlternatingRowStyle BackColor="#CCCCCC" />
                    </asp:GridView>
                </td>
            </tr>
            <tr><td><br /></td></tr>

            <!-- OTHER FILES -->
            <tr>
                <td align="left"><asp:Label id="lbOtherFiles" runat="server"><h3>Other Files</h3></asp:Label></td>
            </tr>
            <tr>
                <td>
                    <asp:GridView ID="grdOther" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" PageSize="10"
                                        BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" CellPadding="3"
                                        ForeColor="Black" GridLines="Vertical">
                        <Columns>
                                <asp:TemplateField HeaderText="File Name">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnOtherDownload" runat="server" Text='<%#Eval("OriginalFileName") %>' CommandArgument='<%#Eval("FileLoc")%>' OnCommand="Download_Command"/>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="DateUploaded"  HeaderText="Date Uploaded" SortExpression="DateUploaded" />
                        </Columns>
                        <FooterStyle BackColor="#CCCCCC" />
                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                        <EmptyDataTemplate>No Other files available.</EmptyDataTemplate>
                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" />
                        <AlternatingRowStyle BackColor="#CCCCCC" />
                    </asp:GridView>
                </td>
            </tr>
            <tr><td><br /></td></tr>
            <tr>
                <td><asp:Label ID="lbOtherFilesDownloadError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label></td>
            </tr>
            <tr><td><br /></td></tr>

        </table>
    </div>

 </asp:Content>