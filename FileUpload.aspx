<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="FileUpload.aspx.vb" Inherits="Customer_Portal.FileUpload" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <!-- FILE UPLOAD -->
    <div align="center">

        <table width="80%">
            <tr>
                <td valign="top">
                    <table width="50%">
                        <tr>
                            <td align="left" colspan="2">
                                <h3>Send Files to Medicount</h3>
                                <p style="color: #FF0000; text-decoration: underline;">Do not use this page to send new run files for initial billing.</p>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td style="white-space: nowrap">Select File(s) To Send:</td>
                            <td style="white-space: nowrap">
                                <asp:FileUpload ID="btnFileSelect" AllowMultiple="true" runat="server" BackColor="White" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ValidationGroup="Upload" runat="server" ControlToValidate="btnFileSelect" SetFocusOnError="true" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" />
                            </td>
                            <td></td>

                        </tr>
                        <tr>
                            <td style="white-space: nowrap">File Type:</td>
                            <td style="white-space: nowrap" colspan="3">
                                <asp:DropDownList ID="ddlTypeList" runat="server" Height="24px"></asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" InitialValue="0" ValidationGroup="Upload" runat="server" SetFocusOnError="true" ControlToValidate="ddlTypeList" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" />
                            </td>
                        </tr>
                        <tr>
                            <td style="white-space: nowrap">Comment:</td>
                            <td colspan="2">
                                <asp:TextBox ID="tbComments" runat="server" TextMode="MultiLine" Columns="70" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Button ID="btnUpload" runat="server" Text="Send Files" ValidationGroup="Upload" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <asp:Label ID="lbUploadError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <asp:Label ID="lbUploadSuccess" runat="server" EnableViewState="False" CssClass="SuccessMsg"></asp:Label>
                            </td>
                        </tr>

                        <!-- FILE UPLOAD HISTORY -->

                        <tr>
                            <td colspan="2" align="left">
                                <h3>File Send History</h3>
                            </td>
                        </tr>
                        <tr>
                            <td>Begin Date:</td>
                            <td colspan="2">
                                <asp:TextBox ID="tbBeginDate" runat="server" CssClass="datebox" Width="80px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="tbBeginDate" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Run"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="BeginDateValidator" runat="server" ControlToValidate="tbBeginDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="Run" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                                &nbsp;&nbsp;&nbsp;<asp:Button ID="btnFilter" runat="server" Text="Filter Results" ValidationGroup="Run" />
                            </td>
                        </tr>
                        <tr>
                            <td>End Date:</td>
                            <td>
                                <asp:TextBox ID="tbEndDate" runat="server" CssClass="datebox" Width="80px"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="tbEndDate" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Run"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="EndDateValidator" runat="server" ControlToValidate="tbEndDate" SetFocusOnError="true" Display="Dynamic" ErrorMessage="Enter Date in MM/DD/YYYY format" ForeColor="Red" ValidationGroup="Run" ValidationExpression="^(((0?[1-9]|1[012])/(0?[1-9]|1\d|2[0-8])|(0?[13456789]|1[012])/(29|30)|(0?[13578]|1[02])/31)/(19|[2-9]\d)\d{2}|0?2/29/((19|[2-9]\d)(0[48]|[2468][048]|[13579][26])|(([2468][048]|[3579][26])00)))$"></asp:RegularExpressionValidator>
                            </td>
                            <td></td>
                        </tr>
                        <tr>
                            <td>
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <asp:GridView ID="gvHistory" runat="server"
                                    AllowPaging="True"
                                    AllowSorting="True"
                                    CellPadding="3"
                                    ForeColor="Black"
                                    GridLines="Vertical"
                                    AutoGenerateColumns="False"
                                    PageSize="15"
                                    BackColor="White"
                                    BorderColor="#999999"
                                    BorderStyle="Solid"
                                    BorderWidth="1px">
                                    <Columns>
                                        <asp:TemplateField HeaderText="File Name">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnDownload" runat="server" Text='<%#Eval("OriginalFileName") %>' CommandArgument='<%#Eval("FileLoc")%>' OnCommand="Download_Command" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="DateAdded" DataFormatString="{0:d}" HeaderText="Date Added" SortExpression="DateAdded" HeaderStyle-Wrap="false" />
                                        <asp:BoundField DataField="FileTypeName" HeaderText="File Type" HeaderStyle-Wrap="false" />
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
                            <td colspan="4">
                                <p>Files older than 60 days are available upon request from Medicount.</p>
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
                    </table>
                </td>

                <td width="50%">
                    <table width="100%">
                        <tr>
                            <td>
                                <asp:Panel ID="Instructions" runat="server" CssClass="Instructions">
                                    <p align="center" style="color: #99CC00">Instructions</p>
                                    <p align="left" style="font-size: 8pt;">
                                        &nbsp;&nbsp;&nbsp;1.&nbsp;Select files to send. Multiple files of same file type allowed.<br />
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Hold CTRL key to select multiple files.
                                    </p>
                                    <p align="left" style="font-size: 8pt;">&nbsp;&nbsp;&nbsp;2.&nbsp;Select type of file being sent.</p>
                                    <p align="left" style="font-size: 8pt;">&nbsp;&nbsp;&nbsp;3.&nbsp;Click SEND FILES button.</p>
                                </asp:Panel>
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                        </tr>
                        <tr>
                            <td align="right">

                                <asp:Panel ID="pnlDescription" runat="server" CssClass="Instructions">
                                    <p align="center" style="color: #99CC00">File Type Descriptions</p>
                                    <p align="left" style="font-size: 8pt; font-weight: bold;">&nbsp;&nbsp;&nbsp;Attorney Documents</p>
                                    <p align="left" style="font-size: 8pt; font-style: italic">&nbsp;&nbsp;&nbsp;Legal documents from attorneys related to patient claims or representation (e.g., letters of protection, subpoenas). </p>
                                    <p align="left" style="font-size: 8pt; font-weight: bold;">&nbsp;&nbsp;&nbsp;Charge Rate Form Change</p>
                                    <p align="left" style="font-size: 8pt; font-style: italic">&nbsp;&nbsp;&nbsp;Approved documents outlining changes to EMS billing rates or charges.</p>
                                    <p align="left" style="font-size: 8pt; font-weight: bold;">&nbsp;&nbsp;&nbsp;Crew Signature Form</p>
                                    <p align="left" style="font-size: 8pt; font-style: italic">&nbsp;&nbsp;&nbsp;Signed forms from EMS crew verifying documentation on patient care reports. </p>
                                    <p align="left" style="font-size: 8pt; font-weight: bold;">&nbsp;&nbsp;&nbsp;Documents Requested by Data Entry</p>
                                    <p align="left" style="font-size: 8pt; font-style: italic">&nbsp;&nbsp;&nbsp;Files specifically requested by Medicount’s Data Entry team to complete or clarify a record.</p>
                                    <p align="left" style="font-size: 8pt; font-weight: bold;">&nbsp;&nbsp;&nbsp;Face Sheets</p>
                                    <p align="left" style="font-size: 8pt; font-style: italic">&nbsp;&nbsp;&nbsp;Patient demographic cover sheets from hospitals or facilities, including insurance and contact information.</p>
                                    <p align="left" style="font-size: 8pt; font-weight: bold;">&nbsp;&nbsp;&nbsp;Hardship Application</p>
                                    <p align="left" style="font-size: 8pt; font-style: italic">&nbsp;&nbsp;&nbsp;Forms completed by patients requesting financial hardship assistance on their EMS bills.</p>
                                    <p align="left" style="font-size: 8pt; font-weight: bold;">&nbsp;&nbsp;&nbsp;Insurance Correspondence – Non-Payment</p>
                                    <p align="left" style="font-size: 8pt; font-style: italic">&nbsp;&nbsp;&nbsp;Insurance letters explaining denied claims or reasons for non-payment.</p>
                                    <p align="left" style="font-size: 8pt; font-weight: bold;">&nbsp;&nbsp;&nbsp;Insurance EOB – Payment</p>
                                    <p align="left" style="font-size: 8pt; font-style: italic">&nbsp;&nbsp;&nbsp;Explanation of Benefits (EOB) documents from payers showing payment, adjustments, and patient balance.</p>
                                    <p align="left" style="font-size: 8pt; font-weight: bold;">&nbsp;&nbsp;&nbsp;Invoice To Be Paid – Pass Through</p>
                                    <p align="left" style="font-size: 8pt; font-style: italic">&nbsp;&nbsp;&nbsp;Third-party invoices (e.g., for supplies or services) that are to be reimbursed or passed through for payment.</p>
                                    <p align="left" style="font-size: 8pt; font-weight: bold;">&nbsp;&nbsp;&nbsp;Patient Registration Letter</p>
                                    <p align="left" style="font-size: 8pt; font-style: italic">&nbsp;&nbsp;&nbsp;Letters or forms completed by patients to provide billing, demographic, or insurance information.</p>
                                    <p align="left" style="font-size: 8pt; font-weight: bold;">&nbsp;&nbsp;&nbsp;Patient Signature Form</p>
                                    <p align="left" style="font-size: 8pt; font-style: italic">&nbsp;&nbsp;&nbsp;Signed patient forms such as consent to treat, assignment of benefits, or HIPAA releases.</p>
                                    <p align="left" style="font-size: 8pt; font-weight: bold;">&nbsp;&nbsp;&nbsp;Provider Enrollment / Credentialing</p>
                                    <p align="left" style="font-size: 8pt; font-style: italic">&nbsp;&nbsp;&nbsp;Documents related to provider setup with payers—NPI, CAQH, enrollment packets, etc.</p>

                                </asp:Panel>
                            </td>
                        </tr>
                    </table>
                </td>


            </tr>

        </table>
    </div>

</asp:Content>
