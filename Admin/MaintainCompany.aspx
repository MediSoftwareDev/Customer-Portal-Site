<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="MaintainCompany.aspx.vb" Inherits="Customer_Portal.MaintainCompany" %>

<asp:Content ID="Content1" ContentPlaceHolderID="BodyContent" runat="server">

    <script type="text/javascript"> 
        function allowOnlyNumbers(evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode; if (charCode < 48 || charCode > 57) {
                evt.preventDefault(); // block non-digits 
            }
        } 

        // Enforce range 0–99
        function validateRange(input) {
            let value = input.value;

            // Remove non-digits (in case of paste)
            value = value.replace(/\D/g, '');

            // Convert to integer
            let num = parseInt(value, 10);

            // If empty, keep blank
            if (isNaN(num)) {
                input.value = '';
                return;
            }

            // Cap at 99
            if (num > 99) {
                num = 99;
            }

            input.value = num;
        }

    </script>
    <!-- MAINTAIN COMPANY -->
    <div align="center">

        <table width="65%">
            <tr>
                <td colspan="2" align="left" width="20%">
                    <h3>Maintain Company</h3>
                </td>
                <td align="right">
                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="SiteAdministration.aspx" onmouseover="ChangePageLinkOn(this.id)" onmouseout="ChangePageLinkOff(this.id)" CssClass="BackToReportLink">Back To Site Administration</asp:HyperLink></td>
            </tr>
            <tr>
                <td colspan="3">
                    <p>
                        &#8226;&nbsp;Making a company inactive will mark all company users inactive and prevent login.<br />
                        &#8226;&nbsp;Making a company active will mark all company users active and allow login.
                    </p>
                </td>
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
                                <asp:Label ID="lblSearch" runat="server" Text="Company Name/Code like "></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="txtSearch" runat="server" Text=""></asp:TextBox>
                            </td>

                            <td>
                                <asp:Label ID="lblVendorGroup" runat="server" Text="Vendor Group: "></asp:Label></td>
                            <td>
                                <asp:DropDownList ID="ddlVendorGroup" runat="server">
                                    <asp:ListItem Value="0">All</asp:ListItem>
                                    <asp:ListItem Value="1">Vendor1</asp:ListItem>
                                    <asp:ListItem Value="2">Vendor2</asp:ListItem>
                                </asp:DropDownList></td>
                            <td>

                                <td>
                                    <asp:Label ID="lblBillType" runat="server" Text="Billing Type: "></asp:Label></td>
                                <td>
                                    <asp:DropDownList ID="ddlBillType" runat="server">
                                        <asp:ListItem Value="0">All</asp:ListItem>
                                        <asp:ListItem Value="1">ACH/Check</asp:ListItem>
                                        <asp:ListItem Value="2">Invoice</asp:ListItem>
                                    </asp:DropDownList></td>
                                <td>
                                    <asp:Label ID="lblBillDeduction" runat="server" Text="Billing Deduction: "></asp:Label></td>
                                <td>
                                    <asp:DropDownList ID="ddlBillDeduction" runat="server">
                                        <asp:ListItem Value="0">All</asp:ListItem>
                                        <asp:ListItem Value="1">Deduction</asp:ListItem>
                                        <asp:ListItem Value="2">No-Deduction</asp:ListItem>
                                    </asp:DropDownList></td>

                                <td>
                                    <asp:Button ID="btnSearch" Text="Search" runat="server" CssClass="button" />
                                </td>
                                <td>
                                    <asp:Button ID="btnClearFilter" Text="Clear All" runat="server" CssClass="button" />
                                </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="3">
                    <asp:GridView ID="gvCompany" runat="server"
                        OnRowEditing="gvCompany_RowEditing"
                        OnRowCancelingEdit="gvCompany_RowCancelEdit"
                        OnRowUpdating="gvCompany_RowUpdating"
                        AutoGenerateDeleteButton="false"
                        AutoGenerateEditButton="true"
                        AllowPaging="True"
                        AllowSorting="True"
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
                            <asp:TemplateField HeaderText="Company Name" SortExpression="CompanyName">
                                <ItemTemplate>
                                    <asp:Label ID="lbCompanyName" runat="server" Text='<%# Bind("CompanyName")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Company Number" ItemStyle-HorizontalAlign="Center" SortExpression="AccessCode">
                                <ItemTemplate>
                                    <asp:Label ID="lbCompanyNumber" runat="server" Text='<%# Bind("AccessCode")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="ID" HeaderText="CompanyID" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" />

                            <asp:TemplateField HeaderText="Vendor Group">
                                <ItemTemplate>
                                    <asp:Label ID="lbVendorGroup" runat="server" Text='<%# Bind("VendorName")%>'></asp:Label>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:DropDownList ID="ddlVendorGroup" runat="server" SelectedValue='<%# Bind("VendorID")%>' Height="20px" Font-Size="8pt">
                                        <asp:ListItem Value="1">Vendor1</asp:ListItem>
                                        <asp:ListItem Value="2">Vendor2</asp:ListItem>
                                    </asp:DropDownList>
                                </EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Display Company Name">
                                <ItemTemplate>
                                    <asp:Label ID="lbDisplayCompanyName" runat="server" Text='<%# Bind("DisplayCompanyName")%>'></asp:Label>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="tbDisplayCompanyName" runat="server" Width="250px" MaxLength="500" Text='<%# Bind("DisplayCompanyName")%>'></asp:TextBox>
                                </EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Snapshot Customer Name">
                                <ItemTemplate>
                                    <asp:Label ID="lbSnapshotCustomerName" runat="server" Text='<%# Bind("SnapshotCustomerName")%>'></asp:Label>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="tbSnapshotCustomerName" runat="server" Width="250px" MaxLength="500" Text='<%# Bind("SnapshotCustomerName")%>'></asp:TextBox>
                                </EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Snapshot Vendor Name">
                                <ItemTemplate>
                                    <asp:Label ID="lbSnapshotVendorName" runat="server" Text='<%# Bind("SnapshotVendorName")%>'></asp:Label>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="tbSnapshotVendorName" runat="server" Width="250px" MaxLength="500" Text='<%# Bind("SnapshotVendorName")%>'></asp:TextBox>
                                </EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Snapshot Billing Type">
                                <ItemTemplate>
                                    <asp:Label ID="lbSnapshotBillingType" runat="server" Text='<%# Bind("BillingType")%>'></asp:Label>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:DropDownList ID="ddlSnapshotBillingType" runat="server" SelectedValue='<%# Bind("SnapshotBillingType")%>' Height="20px" Font-Size="8pt">
                                        <asp:ListItem Value="1">ACH/Check</asp:ListItem>
                                        <asp:ListItem Value="2">Invoice</asp:ListItem>
                                    </asp:DropDownList>
                                </EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Snapshot Billing Deduction">
                                <ItemTemplate>
                                    <asp:Label ID="lbSnapshotBillingDeduction" runat="server" Text='<%# Bind("BillingDeduction")%>'></asp:Label>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:DropDownList ID="ddlSnapshotBillingDeduction" runat="server" SelectedValue='<%# Bind("SnapshotBillingDeduction")%>' Height="20px" Font-Size="8pt">
                                        <asp:ListItem Value="Y">Deduction</asp:ListItem>
                                        <asp:ListItem Value="N">No-Deduction</asp:ListItem>
                                    </asp:DropDownList>
                                </EditItemTemplate>
                            </asp:TemplateField>


                            <asp:TemplateField HeaderText="Active">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkActive" runat="server" Checked='<%# IIf(Eval("Active").ToString().Equals("True"), True, False) %>' />
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:CheckBox ID="chkActiveEdit" runat="server" Checked='<%# IIf(Eval("Active").ToString().Equals("True"), True, False) %>' />
                                </EditItemTemplate>
                            </asp:TemplateField>


                            <asp:TemplateField HeaderText="ES Split">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkESSplit" runat="server" Checked='<%# IIf(Eval("ESSplit").ToString().Equals("1"), True, False) %>' />
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:CheckBox ID="chkESSplitEdit" runat="server" Checked='<%# IIf(Eval("ESSplit").ToString().Equals("1"), True, False) %>' />
                                </EditItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Rec.Coll.Rate">
                                <ItemTemplate>
                                    <asp:Label ID="lbCollectionRate" runat="server" Text='<%# Bind("CollectionRate")%>'></asp:Label>
                                </ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="tbCollectionRate" runat="server" TextMode="Number" Width="50px" MaxLength="2" onkeypress="allowOnlyNumbers(event)" oninput="validateRange(this)" Text='<%# Bind("CollectionRate")%>'></asp:TextBox>

                                </EditItemTemplate>
                            </asp:TemplateField>


                        </Columns>
                        <FooterStyle BackColor="#CCCCCC" />
                        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                        <EmptyDataTemplate>No companies found.</EmptyDataTemplate>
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
