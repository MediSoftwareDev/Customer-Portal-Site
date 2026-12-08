<%@ Page Language="vb" MasterPageFile="~/Site.Master" AutoEventWireup="false" CodeBehind="Home.aspx.vb" Inherits="Customer_Portal.Home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <!-- HOME -->
    <div align="center">

        <table width="90%">
           
          
            <tr>
                <td>
                    <br />
                </td>
            </tr>


            <tr valign="top">
                <td width="55%">
                    <!-- Left Side -->
                    <table>
                        <tr>
                            <td>
                                <img alt="" src="~/images/HomeHeader_IndustryNews.png" runat="server" /></td>
                        </tr>
                        <tr>
                            <td style="font-family: Verdana, Geneva, Tahoma, sans-serif; font-size: 12pt; font-weight: bold; color: #000000; text-align: left;">
                                <asp:Label ID="lbNotice" runat="server" Text="IMPORTANT NOTICE"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Repeater ID="rptrNews" runat="server" OnItemDataBound="rptrNews_ItemDataBound">
                                    <HeaderTemplate>
                                        <table width="100%">
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <tr>
                                            <td colspan="2" style="font-family: Verdana, Geneva, Tahoma, sans-serif; font-size: 12pt; font-weight: bold; color: #000000">
                                                <asp:Label ID="lbTitle" runat="server" Text='<%# Bind("Title")%>'></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lbBeginDate" runat="server" Text='<%# Convert.ToDateTime(Eval("BeginDate")).ToString("d") %>'></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td valign="top" width="10%">
                                                <asp:Image ID="imgPicture" Width="90px" ImageUrl='<%# Bind("PicturePath")%>' runat="server" />
                                            </td>
                                            <td valign="top" width="90%">
                                                <asp:Label ID="lbSummary" Style="font-size: 10pt;" runat="server" Text='<%# Bind("Summary")%>'></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">
                                                <asp:LinkButton ID="btnDocument" Text="Read more >>" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu" CommandArgument='<%#Eval("DocumentPath")%>' OnCommand="Download_Command" runat="server"></asp:LinkButton>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">
                                                <asp:LinkButton ID="btnppt" Text="See Attached Resume >>" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu" CommandArgument='<%#Eval("PowerPointPath")%>' OnCommand="Download_Command" runat="server"></asp:LinkButton>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>&nbsp;</td>
                                        </tr>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </table>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <br />
                                <br />
                            </td>
                        </tr>

                    </table>

                </td>

                <!-- End Left Side -->

                <!-- Middle -->

                <td valign="top" width="5%">
                    <br />
                </td>

                <!-- End Middle -->

                <!-- Right Side -->
                <td valign="top" width="40%">

                    <table>
                        <tr>
                            <td>
                                <table>
                                    <tr>
                                        <td>
                                            <img alt="" src="~/images/Home_verify.png" runat="server" />
                                        </td>

                                        <td>
                                            <table>
                                                <tr>
                                                    <td><b>Verify Comply:<a href="https://www.verifycomply.com/">https://www.verifycomply.com/</a></b></td>
                                                </tr>
                                                <tr>
                                                    <td><b>Failure to Check the OIG List Isn’t Just a Mistake—It’s a Violation.</b></td>
                                                </tr>
                                                <tr>
                                                    <td><b>Federal and State Exclusion Screening</b></td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <h3>News and Information from the EMS Billing Experts</h3>
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <img alt="" src="~/images/HomeHeader_Alerts.png" runat="server"/></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Repeater ID="rptrAlerts" runat="server" OnItemDataBound="rptrAlerts_ItemDataBound">
                                    <HeaderTemplate>
                                        <table width="100%">
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <tr>
                                            <td colspan="2" style="font-family: Verdana, Geneva, Tahoma, sans-serif; font-size: 12pt; font-weight: bold; color: #000000">
                                                <asp:Label ID="lbTitle" runat="server" Text='<%# Bind("Title")%>'></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lbBeginDate" runat="server" Text='<%# Convert.ToDateTime(Eval("BeginDate")).ToString("d") %>'></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td valign="top" width="10%">
                                                <asp:Image ID="imgPicture" Width="90px" ImageUrl='<%# Bind("PicturePath")%>' runat="server" />
                                            </td>
                                            <td valign="top">
                                                <asp:Label ID="lbSummary" runat="server" Text='<%# Bind("Summary")%>' Font-Size="12px"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">
                                                <asp:LinkButton ID="btnDocument" Text="Read More >>" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu" CommandArgument='<%#Eval("DocumentPath")%>' OnCommand="Download_Command" runat="server"></asp:LinkButton>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">
                                                <asp:LinkButton ID="btnppt" Text="Read More ppt>>" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" class="SubMenu" CommandArgument='<%#Eval("PowerPointPath")%>' OnCommand="Download_Command" runat="server"></asp:LinkButton>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>&nbsp;</td>
                                        </tr>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </table>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </td>
                        </tr>
                    </table>
                    <asp:Panel ID="pnlCertification" runat="server">
                        <img alt="" src="~/images/HomeHeader_FormsLibrary.png" runat="server" /><br />
                        <asp:GridView ID="grdCertification" runat="server"
                            AllowPaging="False"
                            AllowSorting="False"
                            AutoGenerateColumns="False"
                            BackColor="#F7F7F7"
                            BorderColor="#F7F7F7"
                            BorderStyle="Solid"
                            BorderWidth="0px"
                            CellPadding="3"
                            ForeColor="Black"
                            GridLines="None"
                            ShowHeader="False">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnCertificationDownload" runat="server" Text='<%#Eval("FileName")%>' CommandArgument='<%#Eval("FileLoc")%>' OnCommand="Download_Command" Font-Size="9pt" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" CssClass="SubMenu" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <FooterStyle BackColor="#CCCCCC" />
                            <EmptyDataTemplate>No files available.</EmptyDataTemplate>
                        </asp:GridView>
                        <asp:Label ID="Label2" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
                    </asp:Panel>
                    <br />
                    <br />
                    <asp:Panel ID="pnlForms" runat="server">
                        <img alt="" src="~/images/HomeHeader_FormsLibrary.png" runat="server" /><br />
                        <asp:GridView ID="grdFormsLibrary" runat="server"
                            AllowPaging="False"
                            AllowSorting="False"
                            AutoGenerateColumns="False"
                            BackColor="#F7F7F7"
                            BorderColor="#F7F7F7"
                            BorderStyle="Solid"
                            BorderWidth="0px"
                            CellPadding="3"
                            ForeColor="Black"
                            GridLines="None"
                            ShowHeader="False">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnFormDownload" runat="server" Text='<%#Eval("FileName")%>' CommandArgument='<%#Eval("FileLoc")%>' OnCommand="Download_Command" Font-Size="9pt" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" CssClass="SubMenu" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <FooterStyle BackColor="#CCCCCC" />
                            <EmptyDataTemplate>No files available.</EmptyDataTemplate>
                        </asp:GridView>
                        <asp:Label ID="lbFormDownloadError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
                    </asp:Panel>
                    <br />
                    <br />
                    <asp:Panel ID="pnlWebinars" runat="server">
                        <img alt="" src="~/images/HomeHeader_WebinarsLibrary.png" runat="server" /><br />
                        <asp:GridView ID="grdWebinarsLibrary" runat="server"
                            AllowPaging="False"
                            AllowSorting="False"
                            AutoGenerateColumns="False"
                            BackColor="#F7F7F7"
                            BorderColor="#F7F7F7"
                            BorderStyle="Solid"
                            BorderWidth="0px"
                            CellPadding="3"
                            ForeColor="Black"
                            GridLines="None"
                            ShowHeader="False">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnReferenceDownload" runat="server" Text='<%#Eval("FileName")%>' CommandArgument='<%#Eval("FileLoc")%>' OnCommand="Download_Command" Font-Size="9pt" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" CssClass="SubMenu" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <FooterStyle BackColor="#CCCCCC" />
                            <EmptyDataTemplate>No files available.</EmptyDataTemplate>
                        </asp:GridView>
                        <asp:Label ID="lbWebinarDownloadError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
                    </asp:Panel>
                    <br />
                    <br />
                    <asp:Panel ID="pnlRefernce" runat="server">
                        <img alt="" src="~/images/HomeHeader_ReferenceLibrary.png" runat="server" /><br />
                        <asp:GridView ID="grdReferenceLibrary" runat="server"
                            AllowPaging="False"
                            AllowSorting="False"
                            AutoGenerateColumns="False"
                            BackColor="#F7F7F7"
                            BorderColor="#F7F7F7"
                            BorderStyle="Solid"
                            BorderWidth="0px"
                            CellPadding="3"
                            ForeColor="Black"
                            GridLines="None"
                            ShowHeader="False">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnReferenceDownload" runat="server" Text='<%#Eval("FileName")%>' CommandArgument='<%#Eval("FileLoc")%>' OnCommand="Download_Command" Font-Size="9pt" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" CssClass="SubMenu" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <FooterStyle BackColor="#CCCCCC" />
                            <EmptyDataTemplate>No files available.</EmptyDataTemplate>
                        </asp:GridView>
                        <asp:Label ID="lbReferenceDownloadError" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
                    </asp:Panel>
                    <br />
                    <br />
                    <asp:Panel ID="pnlSignature" runat="server">
                        <img alt="" src="~/images/HomeHeader_SignatureLibrary.png" runat="server" /><br />
                        <asp:GridView ID="grdSignatureLibrary" runat="server"
                            AllowPaging="False"
                            AllowSorting="False"
                            AutoGenerateColumns="False"
                            BackColor="#F7F7F7"
                            BorderColor="#F7F7F7"
                            BorderStyle="Solid"
                            BorderWidth="0px"
                            CellPadding="3"
                            ForeColor="Black"
                            GridLines="None"
                            ShowHeader="False">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnSignatureDownload" runat="server" Text='<%#Eval("FileName")%>' CommandArgument='<%#Eval("FileLoc")%>' OnCommand="Download_Command" Font-Size="9pt" onmouseover="ChangeSubMenuOn(this.id)" onmouseout="ChangeSubMenuOff(this.id)" CssClass="SubMenu" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <FooterStyle BackColor="#CCCCCC" />
                            <EmptyDataTemplate>No files available.</EmptyDataTemplate>
                        </asp:GridView>
                        <asp:Label ID="Label1" runat="server" EnableViewState="False" CssClass="ErrorMsg"></asp:Label>
                    </asp:Panel>
                    <asp:Panel ID="pnlUnPaidPatients" runat="server">
                        <table>
                            <tr>
                                <td>
                                    <table>
                                       
                                        <tr>
                                            <td>
                                                <h2 style="font-size: 13px;"><b>Ohio Attorney General Collection of Unpaid Patient Accounts</b></h2>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="font-size: 13px;">Contact: Jennifer L. Zap</td>
                                        </tr>
                                        <tr>
                                            <td style="font-size: 13px;">Associate Attorney General/Collections Manager</td>
                                        </tr>
                                        <tr>
                                            <td style="font-size: 13px;">Office of Ohio Attorney General Dave Yost</td>
                                        </tr>
                                        <tr>
                                            <td style="font-size: 13px;">Phone: 330-884-7519</td>
                                        </tr>
                                        <tr>
                                            <td style="font-size: 13px;">Fax: 866-452-9893</td>
                                        </tr>
                                        <tr>
                                            <td style="font-size: 13px;"><a href="Jennifer.Zap@OhioAGO.gov">Jennifer.Zap@OhioAGO.gov</a></td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
                <!-- End Right Side -->

            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>


            <!-- Footer -->
            <tr>
                <td colspan="3">
                    <a id="lnkTheHub" title="The HUB is your go to spot for Newletters, Advisory Bulletins, training videos, documentation, HIPPA, the lastest industry news and much more ..." onclick="javascript:w= window.open('https://medicount.com/the-hub/','TheHub');" style="cursor: pointer; font-family: Verdana, Geneva, Tahoma, sans-serif; font-size: 10pt; color: #000000;">
                        <img alt="" src="~/images/hub_logo_sm.png" runat="server" />&nbsp;&nbsp;For more on Industry Topics, Newsletters, Training and more visit THE HUB!</a>
                </td>
            </tr>

        </table>
    </div>

</asp:Content>
