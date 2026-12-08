<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="FileUpload.aspx.vb" Inherits="Customer_Portal.FileUploadAdmin" EnableViewState="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <!-- FILE UPLOAD FOR ADMINS-->
    <div align="center">

        <table width="70%">
            <tr>
                <td align="left" colspan="2">
                    <h3>Medicount Admin File Upload</h3>
                    <p style="color: #FF0000; text-decoration: underline;">DO NOT SEND RUN FILES FROM THIS PAGE</p>
                </td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td style="white-space: nowrap">Select File(s) To Upload to Client:
                    <asp:Literal ID="litCompany" runat="server"></asp:Literal></td>
                <td style="white-space: nowrap">
                    <asp:FileUpload ID="btnFileSelect" AllowMultiple="true" runat="server" BackColor="White" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ValidationGroup="Upload" runat="server" ControlToValidate="btnFileSelect" SetFocusOnError="true" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" />
                </td>
                <td></td>
                <td rowspan="4" valign="top" align="right">
                    <asp:Panel ID="Instructions" runat="server" CssClass="Instructions" Width="360px">
                        <p align="center" style="color: #99CC00">Instructions</p>
                        <p align="left" style="font-size: 8pt;">&nbsp;&nbsp;&nbsp;1.&nbsp;Select files to send. Multiple files of same file type allowed.<br />
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Hold CTRL key to select multiple files.</p>
                        <p align="left" style="font-size: 8pt;">&nbsp;&nbsp;&nbsp;2.&nbsp;Select type of file being sent.</p>
                        <p align="left" style="font-size: 8pt;">&nbsp;&nbsp;&nbsp;3.&nbsp;Click UPLOAD FILES button.</p>
                    </asp:Panel>
                </td>
            </tr>
            <tr>
                <td style="white-space: nowrap">File Type:</td>
                <td style="white-space: nowrap" colspan="3">
                    <asp:DropDownList ID="ddlTypeList" runat="server" Height="24px" AutoPostBack="false"></asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" InitialValue="0" ValidationGroup="Upload" runat="server" SetFocusOnError="true" ControlToValidate="ddlTypeList" Display="Dynamic" ErrorMessage="* Required" ForeColor="Red" />
                </td>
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
                    <asp:CustomValidator runat="server" ID="CVCompanyContact" Display="Dynamic" OnServerValidate="cvCustom_CompanyContactValidate" ControlToValidate="ddlTypeList"
                        ValidationGroup="Upload" CssClass="ErrorMsg" ErrorMessage="There is no designated company contact email on file to be notified of this file type. <b><a href='/Admin/MaintainCompanyStaffNotification.aspx' target='_blank'>Add a company contact for this file type.</a></b><br /><br />" />
                    <asp:Button ID="btnUpload" runat="server" Text="Upload Files" ValidationGroup="Upload" />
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
                    <h3>File Upload History</h3>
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
    </div>

</asp:Content>
