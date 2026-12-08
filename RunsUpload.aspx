<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="RunsUpload.aspx.vb" Inherits="Customer_Portal.RunsUpload" MaintainScrollPositionOnPostback="true" %>


<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <!-- RUNS UPLOAD -->
    <div align="center">

        <table width="75%">
            <tr>
                <td colspan="5" align="left">
                    <h3>Send Run File to Medicount</h3>
                    <p style="color: Red;">Please notify Medicount if run file format has changed. A different format can cause problems when loaded into management system.</p>
                </td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td>Select File To Send:</td>
                <td colspan="3" style="white-space: nowrap">
                    <asp:FileUpload ID="btnFileSelect" AllowMultiple="false" runat="server" BackColor="White" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ValidationGroup="Upload" runat="server" ControlToValidate="btnFileSelect" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" />
                </td>
                <td rowspan="4" valign="top">
                    <asp:Panel ID="Instructions" runat="server" CssClass="Instructions" Width="260px">
                        <p align="center" style="color: #99CC00">Instructions</p>
                        <p style="font-size: 8pt;">&nbsp;&nbsp;&nbsp;1.&nbsp;Select run file to upload.</p>
                        <p style="font-size: 8pt;">&nbsp;&nbsp;&nbsp;2.&nbsp;Select type of file being uploaded.</p>
                        <p style="font-size: 8pt;">&nbsp;&nbsp;&nbsp;3.&nbsp;Select EPCR Type for file begin uploaded.</p>
                        <p style="font-size: 8pt;">&nbsp;&nbsp;&nbsp;4.&nbsp;Enter Total Runs that are in the file.</p>
                        <p style="font-size: 8pt;">&nbsp;&nbsp;&nbsp;5.&nbsp;Click SEND RUN FILE button.</p>
                    </asp:Panel>
                </td>
            </tr>
            <tr>
                <td style="white-space: nowrap">File Type:</td>
                <td style="white-space: nowrap" width="150px">
                    <asp:DropDownList ID="ddlTypeList" runat="server" AutoPostBack="false" ValidationGroup="Upload" Height="24px">
                        <asp:ListItem Value="0">Select File Type</asp:ListItem>
                        <asp:ListItem Value="Billing Export">Billing Export</asp:ListItem>
                        <asp:ListItem Value="PDF">PDF</asp:ListItem>
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" InitialValue="0" ValidationGroup="Upload" runat="server" ControlToValidate="ddlTypeList" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" />
                </td>
                <td></td>
            </tr>
            <tr>
                <td style="white-space: nowrap">EPCR Software:</td>
                <td style="white-space: nowrap" width="150px">
                    <asp:DropDownList ID="ddlEPCRType" runat="server" AutoPostBack="false" ValidationGroup="Upload" Height="24px">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" InitialValue="0" ValidationGroup="Upload" runat="server" ControlToValidate="ddlEPCRType" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" />
                </td>
                <td></td>
            </tr>
            <tr>
                <td style="white-space: nowrap">Total Runs:</td>
                <td style="white-space: nowrap" align="left">
                    <asp:TextBox ID="tbTotalRuns" runat="server" ValidationGroup="Upload" Width="50px" />
                    <asp:RequiredFieldValidator ValidationGroup="Upload" runat="server" ControlToValidate="tbTotalRuns" SetFocusOnError="true" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" /></td>
                <td>Please provide the total number of runs contained in this upload file.</td>
            </tr>
            <tr>
                <td style="white-space: nowrap">Comment:</td>
                <td colspan="2">
                    <asp:TextBox ID="tbComments" runat="server" TextMode="MultiLine" Columns="70" /></td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="btnUpload" runat="server" Text="Send Run File" ValidationGroup="Upload" />
                </td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:Label ID="lbRunsError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:Label ID="lbRunsSuccess" runat="server" EnableViewState="False" CssClass="SuccessMsg"></asp:Label>
                </td>
            </tr>

            <!-- RUNS UPLOAD HISTORY -->

            <tr>
                <td colspan="2" align="left">
                    <h3>File Send History</h3>
                </td>
            </tr>
            <tr>
                <td colspan="3">
                    <asp:GridView ID="gvSendHistory" runat="server"
                        AllowPaging="True"
                        AllowSorting="False"
                        CellPadding="3"
                        ForeColor="Black"
                        GridLines="Vertical"
                        AutoGenerateColumns="False"
                        PageSize="15"
                        BackColor="White"
                        BorderColor="#999999"
                        BorderStyle="Solid" BorderWidth="1px">
                        <Columns>
                            <asp:TemplateField HeaderText="File Name">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnDownload" runat="server" Text='<%#Eval("OriginalFileName")%>' CommandArgument='<%#Eval("FileLoc")%>' OnCommand="Download_Command" />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="DateAdded" DataFormatString="{0:d}" HeaderText="Date Added" />
                        </Columns>
                        <FooterStyle BackColor="#CCCCCC" />
                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                        <EmptyDataTemplate>There are not any unprocessed files.</EmptyDataTemplate>
                        <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" />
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
                    <asp:Label ID="lbDownloadError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
                </td>
            </tr>



            <!-- RUNS PROCESSING HISTORY -->

            <tr>
                <td colspan="3">
                    <table>
                        <tr>
                            <td colspan="3" align="left">
                                <h3>File Processing History</h3>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label runat="server" Font-Bold="True">EPCR Vendor:</asp:Label>&nbsp;<asp:Label ID="lbEPCRVendor" runat="server"></asp:Label></td>
                            <td width="10px"></td>
                            <td>
                                <asp:Label runat="server" Font-Bold="True">File Frequency:</asp:Label>&nbsp;<asp:Label ID="lbFileFrequency" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td colspan="3">
                                <asp:GridView ID="gvProcessingHistory" runat="server"
                                    AllowPaging="False"
                                    AllowSorting="False"
                                    CellPadding="3"
                                    ForeColor="Black"
                                    GridLines="Vertical"
                                    AutoGenerateColumns="False"
                                    PageSize="15"
                                    BackColor="White"
                                    BorderColor="#999999"
                                    BorderStyle="Solid" BorderWidth="1px">
                                    <Columns>
                                        <asp:BoundField DataField="ProcessDate" DataFormatString="{0:d}" HeaderText="Processed Date" />
                                        <asp:BoundField DataField="Call_CNT" HeaderText="Total Calls" />
                                        <asp:BoundField DataField="Transport_CNT" HeaderText="Transport Calls" />
                                        <asp:BoundField DataField="NonTransport_CNT" HeaderText="Non Transport Calls" />
                                    </Columns>
                                    <FooterStyle BackColor="#CCCCCC" />
                                    <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                                    <EmptyDataTemplate>There is not any processing history.</EmptyDataTemplate>
                                    <SelectedRowStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
                                    <HeaderStyle BackColor="#6FC8CC" Font-Bold="True" ForeColor="White" />
                                    <AlternatingRowStyle BackColor="#CCCCCC" />
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>

             <tr>
                <td colspan="4">
                    <p>Files older than 60 days are available upon request from Medicount.</p>
                </td>
            </tr>

        </table>
    </div>

</asp:Content>
