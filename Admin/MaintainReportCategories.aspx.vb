
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls

Public Class MaintainReportCategories
    Inherits System.Web.UI.Page

    Dim dtCategory As New DataTable
    Dim dtEditList As New DataTable
    Dim SortExpression As String

    Private Sub Page_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        'If user is not security level Admin then do not allow access to page
        If Session("SecRole") = "Admin" Then
            'Allow Access
        Else
            Response.Redirect("~/ErrorPermissions.aspx")
        End If

        If Page.IsPostBack = "false" Then
            ddlEditList.SelectedIndex = 0
            ViewState("SortDirectionCode") = ""
            ViewState("SortDirectionCodeDesc") = ""
            ViewState("SortDirectionBilling") = ""
        Else
            SortExpression = "SortOrder, Code"
        End If
    End Sub

    Private Sub GetCategoryList(ListItem As Integer)

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()

        Try
            If ListItem = 1 Then  'MEDI Credit
                Sql = "select 0 as Category_PKey, 'Select Category' as Category, 0 as SortOrder " &
                        "UNION ALL " &
                        "select pkey as Category_Pkey, [description] + CASE WHEN PKEY in('18','99') THEN '' ELSE ' (' + Category + ')' END as Category, " &
                        "Case Category When 'Payments' Then 1 When 'Adjustments' Then 2 When 'Writeoffs' Then 3 Else 4 END As [SortOrder] " &
                        "from Rpt_Client_Review_Categories_MEDI " &
                        "where Category in ('Payments','Adjustments','WriteOffs','Exclude') order by sortOrder, Category"

            ElseIf ListItem = 2 Then  'MEDI Charge'
                Sql = "select 0 as Category_PKey, 'Select Category' as Category, 0 as SortOrder " &
                        "UNION ALL " &
                        "select pkey as Category_Pkey, [description] as Category, " &
                        "Case Category When 'Charges' Then 1 Else 2 END As [SortOrder] " &
                        "from Rpt_Client_Review_Categories_MEDI " &
                        "where Category in ('Charges','Exclude') order by sortOrder, Category"

            ElseIf ListItem = 3 Then  'MBI Credit
                Sql = "select 0 as Category_PKey, 'Select Category' as Category, 0 as SortOrder " &
                        "UNION ALL " &
                        "select pkey as Category_Pkey, [description] + CASE WHEN PKEY in('18','99') THEN '' ELSE ' (' + Category + ')' END as Category, " &
                        "Case Category When 'Payments' Then 1 When 'Adjustments' Then 2 When 'Writeoffs' Then 3 Else 4 END As [SortOrder] " &
                        "from Rpt_Client_Review_Categories_MBI " &
                        "where Category in ('Payments','Adjustments','WriteOffs','Exclude') order by sortOrder, Category"

            ElseIf ListItem = 4 Then  'MBI Charge
                Sql = "select 0 as Category_PKey, 'Select Category' as Category, 0 as SortOrder " &
                        "UNION ALL " &
                        "select pkey as Category_Pkey, [description] as Category, " &
                        "Case Category When 'Charges' Then 1 Else 2 END As [SortOrder] " &
                        "from Rpt_Client_Review_Categories_MBI " &
                        "where Category in ('Charges','Exclude') order by sortOrder, Category"

            ElseIf ListItem = 5 Then  'Cloud Credit
                Sql = "select 0 as Category_PKey, 'Select Category' as Category, 0 as SortOrder " &
                       "UNION ALL " &
                       "select pkey as Category_Pkey, [description] + CASE WHEN PKEY in('18','25','99') THEN '' ELSE ' (' + Category + ')' END as Category, " &
                       "Case Category When 'Payments' Then 1 When 'Adjustments' Then 2 When 'Writeoffs' Then 3 When 'Refunds' Then 4 Else 5 END As [SortOrder] " &
                       "from Rpt_Client_Review_Categories_CLOUD " &
                       "where Category in ('Payments','Adjustments','WriteOffs','Refunds','Exclude') order by sortOrder, Category"

            ElseIf ListItem = 6 Then  'Cloud Charge
                Sql = "select 0 as Category_PKey, 'Select Category' as Category, 0 as SortOrder " &
                        "UNION ALL " &
                        "select pkey as Category_Pkey, [description] as Category, " &
                        "Case Category When 'Charges' Then 1 Else 2 END As [SortOrder] " &
                        "from Rpt_Client_Review_Categories_CLOUD " &
                        "where Category in ('Charges','Exclude') order by sortOrder, Category"

            ElseIf ListItem = 7 Then  'ESO Credit
                Sql = "select 0 as Category_PKey, 'Select Category' as Category, 0 as SortOrder Union " &
                      "select 1 as Category_PKey, 'Payments' as Category, 1 as SortOrder Union " &
                      "select 6 as Category_PKey, 'Payments No Fee' as Category, 2 as SortOrder Union " &
                      "select 5 as Category_PKey, 'Refunds' as Category, 3 as SortOrder Union " &
                      "select 2 as Category_PKey, 'Adjustments' as Category, 4 as SortOrder Union " &
                      "select 7 as Category_PKey, 'Adjustments No Fee' as Category, 5 as SortOrder Union " &
                      "select 3 as Category_PKey, 'WriteOffs' as Category, 6 as SortOrder Union " &
                      "select 4 as Category_PKey, 'Exclude' as Category, 7 as SortOrder order by sortOrder"

            ElseIf ListItem = 8 Then  'Cloud Chargeb
                Sql = "select 0 as Category_PKey, 'Select Category' as Category, 0 as SortOrder " &
                        "UNION ALL " &
                        "select pkey as Category_Pkey, [description] as Category, " &
                        "Case Category When 'Charges' Then 1 Else 2 END As [SortOrder] " &
                        "from Rpt_Client_Review_Categories_ESO " &
                        "where Category in ('Charges','Exclude') order by sortOrder, Category"
            End If

            If ListItem >= 1 And ListItem <= 8 Then
                cmd.CommandType = CommandType.Text
                cmd.CommandText = Sql
                cmd.Connection = SharedFunctions.GetDbConnection()
                adapter.SelectCommand = cmd
                adapter.Fill(dtCategory)
            End If
        Catch ex As Exception
            LogPageError("GetCategoryList", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub

    Private Sub GetEditList(ListItem As String)

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()

        gvCategory.Columns(8).Visible = False

        Try
            If ListItem = 1 Then  'MEDI Credit
                Sql = "SELECT CC.PKey as Code_PKey,CC.ID As Code,CC.[Description] As Code_Desc,SD.Directory_Name,CC.Billing_Description," &
                        "0 As OrigCategory,0 As Category_PKey, 0 as OrigNetRevenue, 0 as NetRevenue,0 As SortOrder " &
                        "FROM Amazon_Medicount_Historical.dbo.Code_Credits CC inner join Amazon_Medicount_Historical.dbo.System_Directories SD ON CC.Dir_PKey = SD.PKey " &
                        "WHERE CC.TAG = 'A' AND CC.PKey NOT IN (SELECT Credit_PKey FROM Rpt_Category_Credit_MEDI) " &
                        "UNION ALL " &
                        "SELECT RCC.Credit_PKey As Code_PKey, CC.ID As Code,CC.[Description] As Code_Desc,SD.Directory_Name,CC.Billing_Description,RCC.Category_PKey As OrigCategory, RCC.Category_PKey, 0 as OrigNetRevenue, 0 as NetRevenue, 1 As SortOrder " &
                        "FROM Rpt_Category_Credit_MEDI  RCC inner join Amazon_Medicount_Historical.dbo.code_credits CC on RCC.Credit_Pkey = CC.PKey inner join Rpt_Client_Review_Categories_MEDI CRC ON RCC.Category_PKey = CRC.PKey " &
                        "inner join Amazon_Medicount_Historical.dbo.System_Directories SD ON CC.Dir_PKey = SD.PKey WHERE CRC.Category in ('Payments','Adjustments','WriteOffs','Exclude')"

            ElseIf ListItem = 2 Then  'MEDI Charge'
                Sql = "SELECT CC.PKey as Code_PKey,CC.ID As Code,CC.[Description] As Code_Desc,SD.Directory_Name,CC.Billing_Description," &
                        "0 As OrigCategory,0 As Category_PKey, 0 as OrigNetRevenue, 0 as NetRevenue,0 As SortOrder " &
                        "FROM Amazon_Medicount_Historical.dbo.Code_Charges CC inner join Amazon_Medicount_Historical.dbo.System_Directories SD ON CC.Dir_PKey = SD.PKey " &
                        "WHERE CC.TAG = 'A' AND CC.PKey NOT IN (SELECT Charge_PKey FROM Rpt_Category_Charge_MEDI) " &
                        "UNION ALL " &
                        "SELECT RCC.Charge_PKey As Code_PKey, CC.ID As Code,CC.[Description] As Code_Desc,SD.Directory_Name,CC.Billing_Description,RCC.Category_PKey As OrigCategory, RCC.Category_PKey,  0 as OrigNetRevenue, 0 as NetRevenue,1 As SortOrder " &
                        "FROM Rpt_Category_Charge_MEDI  RCC inner join Amazon_Medicount_Historical.dbo.code_Charges CC on RCC.Charge_Pkey = CC.PKey inner join Rpt_Client_Review_Categories_MEDI CRC ON RCC.Category_PKey = CRC.PKey " &
                        "inner join Amazon_Medicount_Historical.dbo.System_Directories SD ON CC.Dir_PKey = SD.PKey WHERE CRC.Category in ('Charges','Exclude')"

            ElseIf ListItem = 3 Then  'MBI Credit
                Sql = "SELECT CC.PKey as Code_PKey,CC.ID As Code,CC.[Description] As Code_Desc,SD.Directory_Name,CC.Billing_Description," &
                        "0 As OrigCategory,0 As Category_PKey, 0 as OrigNetRevenue, 0 as NetRevenue,0 As SortOrder " &
                        "FROM Amazon.dbo.Code_Credits CC inner join Amazon.dbo.System_Directories SD ON CC.Dir_PKey = SD.PKey " &
                        "WHERE CC.TAG = 'A' AND CC.PKey NOT IN (SELECT Credit_PKey FROM Rpt_Category_Credit_MBI) " &
                        "UNION ALL " &
                        "SELECT RCC.Credit_PKey As Code_PKey, CC.ID As Code,CC.[Description] As Code_Desc,SD.Directory_Name,CC.Billing_Description,RCC.Category_PKey As OrigCategory, RCC.Category_PKey,  0 as OrigNetRevenue, 0 as NetRevenue,1 As SortOrder " &
                        "FROM Rpt_Category_Credit_MBI RCC inner join Amazon.dbo.code_credits CC on RCC.Credit_Pkey = CC.PKey inner join Rpt_Client_Review_Categories_MBI CRC ON RCC.Category_PKey = CRC.PKey " &
                        "inner join Amazon.dbo.System_Directories SD ON CC.Dir_PKey = SD.PKey WHERE CRC.Category in ('Payments','Adjustments','WriteOffs','Exclude')"

            ElseIf ListItem = 4 Then  'MBI Charge
                Sql = "SELECT CC.PKey as Code_PKey,CC.ID As Code,CC.[Description] As Code_Desc,SD.Directory_Name,CC.Billing_Description," &
                        "0 As OrigCategory,0 As Category_PKey, 0 as OrigNetRevenue, 0 as NetRevenue,0 As SortOrder " &
                        "FROM Amazon.dbo.Code_Charges CC inner join Amazon.dbo.System_Directories SD ON CC.Dir_PKey = SD.PKey " &
                        "WHERE CC.TAG = 'A' AND CC.PKey NOT IN (SELECT Charge_PKey FROM Rpt_Category_Charge_MBI) " &
                        "UNION ALL " &
                        "SELECT RCC.Charge_PKey As Code_PKey, CC.ID As Code,CC.[Description] As Code_Desc,SD.Directory_Name,CC.Billing_Description,RCC.Category_PKey As OrigCategory, RCC.Category_PKey, 0 as OrigNetRevenue, 0 as NetRevenue, 1 As SortOrder " &
                        "FROM Rpt_Category_Charge_MBI  RCC inner join Amazon.dbo.code_Charges CC on RCC.Charge_Pkey = CC.PKey inner join Rpt_Client_Review_Categories_MBI CRC ON RCC.Category_PKey = CRC.PKey " &
                        "inner join Amazon.dbo.System_Directories SD ON CC.Dir_PKey = SD.PKey WHERE CRC.Category in ('Charges','Exclude')"

            ElseIf ListItem = 5 Then  'Cloud Credit
                Sql = "SELECT CC.PKey as Code_PKey,CC.ID As Code,CC.[Description] As Code_Desc,SD.Directory_Name,CC.Billing_Description," &
                        "0 As OrigCategory,0 As Category_PKey, 0 as OrigNetRevenue, 0 as NetRevenue,0 As SortOrder " &
                        "FROM Amazon_CLOUD.dbo.Code_Credits CC inner join Amazon_CLOUD.dbo.System_Directories SD ON CC.Dir_PKey = SD.PKey " &
                        "WHERE CC.TAG = 'A' AND CC.PKey NOT IN (SELECT Credit_PKey FROM Rpt_Category_Credit_CLOUD) " &
                        "UNION ALL " &
                        "SELECT RCC.Credit_PKey As Code_PKey, CC.ID As Code,CC.[Description] As Code_Desc,SD.Directory_Name,CC.Billing_Description,RCC.Category_PKey As OrigCategory, RCC.Category_PKey,  0 as OrigNetRevenue, 0 as NetRevenue,1 As SortOrder " &
                        "FROM Rpt_Category_Credit_CLOUD  RCC inner join Amazon_CLOUD.dbo.code_credits CC on RCC.Credit_Pkey = CC.PKey inner join Rpt_Client_Review_Categories_CLOUD CRC ON RCC.Category_PKey = CRC.PKey " &
                        "inner join Amazon_CLOUD.dbo.System_Directories SD ON CC.Dir_PKey = SD.PKey WHERE CRC.Category in ('Payments','Adjustments','WriteOffs','Refunds','Exclude')"

            ElseIf ListItem = 6 Then  'Cloud Charge
                Sql = "SELECT CC.PKey as Code_PKey,CC.ID As Code,CC.[Description] As Code_Desc,SD.Directory_Name,CC.Billing_Description," &
                        "0 As OrigCategory,0 As Category_PKey, 0 as OrigNetRevenue, 0 as NetRevenue,0 As SortOrder " &
                        "FROM Amazon_CLOUD.dbo.Code_Charges CC inner join Amazon_CLOUD.dbo.System_Directories SD ON CC.Dir_PKey = SD.PKey " &
                        "WHERE CC.TAG = 'A' AND CC.PKey NOT IN (SELECT Charge_PKey FROM Rpt_Category_Charge_CLOUD) " &
                        "UNION ALL " &
                        "SELECT RCC.Charge_PKey As Code_PKey, CC.ID As Code,CC.[Description] As Code_Desc,SD.Directory_Name,CC.Billing_Description,RCC.Category_PKey As OrigCategory, RCC.Category_PKey,  0 as OrigNetRevenue, 0 as NetRevenue,1 As SortOrder " &
                        "FROM Rpt_Category_Charge_CLOUD  RCC inner join Amazon_CLOUD.dbo.code_Charges CC on RCC.Charge_Pkey = CC.PKey inner join Rpt_Client_Review_Categories_CLOUD CRC ON RCC.Category_PKey = CRC.PKey " &
                        "inner join Amazon_CLOUD.dbo.System_Directories SD ON CC.Dir_PKey = SD.PKey WHERE CRC.Category in ('Charges','Exclude')"

            ElseIf ListItem = 7 Then  'ESO Credit
                Sql = "SELECT bcttype.TransactionTypeCode as Code_PKey,bcttype.TransactionTypeCode As Code,bcttype.Description As Code_Desc,'Medicount Management, Inc' Directory_Name,bcttype.[Description] as Billing_Description,0 As OrigCategory,0 As Category_PKey,0 as OrigNetRevenue, 0 as NetRevenue,0 As SortOrder " &
                        "FROM ESO_MediCount.dbo.bill_c_TransactionType bcttype " &
                        "WHERE bcttype.TransactionTypeCode collate database_default NOT IN (SELECT bct_TransactionTypeCode FROM Rpt_Category_Credit_ESO) " &
                        " UNION ALL " &
                        "SELECT bcttype.TransactionTypeCode As Code_PKey, bcttype.TransactionTypeCode As Code,bcttype.Description As Code_Desc,'Medicount Management, Inc' as Directory_Name,bcttype.Description as Billing_Description,Credit_As As OrigCategory,Credit_As as Category_PKey, Include_NetRevenue as OrigNetRevenue, Include_NetRevenue as NetRevenue, 1 As SortOrder " &
                        "FROM Rpt_Category_Credit_ESO  RCC inner join ESO_MediCount.dbo.bill_c_TransactionType bcttype on RCC.bct_TransactionTypeCode = bcttype.TransactionTypeCode collate database_default " &
                        "Order by SortOrder"

                gvCategory.Columns(8).Visible = True

            ElseIf ListItem = 8 Then  'ESO Charge
                Sql = "SELECT bmc.ChargeCode as Code_PKey,bmc.ChargeCode As Code,bmc.[Description] As Code_Desc,'Medicount Management, Inc' as Directory_Name,bmc.[Description] as Billing_Description,0 As OrigCategory,0 As Category_PKey, 0 as OrigNetRevenue, 0 as NetRevenue,0 As SortOrder  " &
                        "FROM ESO_MediCount.dbo.bill_m_Charge bmc  " &
                        "WHERE bmc.ChargeCode collate database_default NOT IN (SELECT bmc_ChargeCode FROM Rpt_Category_Charge_ESO)  " &
                        "UNION ALL " &
                        "SELECT bmc.ChargeCode as Code_PKey,bmc.ChargeCode As Code,bmc.[Description] As Code_Desc,'Medicount Management, Inc' as Directory_Name,bmc.[Description] as Billing_Description,RCC.Category_PKey As OrigCategory, RCC.Category_PKey,  0 as OrigNetRevenue, 0 as NetRevenue,1 As SortOrder  " &
                        "FROM Rpt_Category_Charge_ESO  RCC inner join ESO_MediCount.dbo.bill_m_Charge bmc on RCC.bmc_ChargeCode = bmc.ChargeCode collate database_default inner join Rpt_Client_Review_Categories_ESO CRC ON RCC.Category_PKey = CRC.PKey  " &
                        "WHERE CRC.Category in ('Charges','Exclude') "

            End If

            If ListItem >= 1 And ListItem <= 8 Then

                cmd.CommandType = CommandType.Text
                cmd.CommandText = Sql
                cmd.Connection = SharedFunctions.GetDbConnection()
                adapter.SelectCommand = cmd
                adapter.Fill(dtEditList)
            End If
        Catch ex As Exception
            LogPageError("GetEditList", ex.Message)
        Finally
            adapter.Dispose()
        End Try

    End Sub

    Private Sub SetGridviewList()

        Dim dataView As New DataView(dtEditList)
        dataView.Sort = SortExpression

        gvCategory.DataSource = dataView
        gvCategory.DataBind()

    End Sub

    Private Sub gvCategory_RowDataBound(ByVal sender As Object, ByVal e As GridViewRowEventArgs) Handles gvCategory.RowDataBound

        Try
            If e.Row.RowType = DataControlRowType.DataRow Then
                Dim ddl As DropDownList = e.Row.FindControl("ddlCategory")
                ddl.DataSource = dtCategory
                ddl.DataTextField = "Category"
                ddl.DataValueField = "Category_PKey"
                ddl.DataBind()

                Dim dr As DataRowView = e.Row.DataItem
                ddl.SelectedValue = dr("Category_PKey").ToString()
                If ddl.SelectedItem.Text = "Select Category" Then
                    ddl.BackColor = Drawing.Color.YellowGreen
                End If
            End If
        Catch ex As Exception
            LogPageError("gvCategory_RowDataBound", ex.Message)
        End Try

    End Sub

    Protected Sub gvCategory_Sorting(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvCategory.Sorting

        GetCategoryList(ddlEditList.SelectedValue)
        GetEditList(ddlEditList.SelectedValue)

        If e.SortExpression = "Code" Then
            If ViewState("SortDirectionCode").ToString = "ASC" Then
                SortExpression = "Code DESC"
                ViewState("SortDirectionCode") = "DESC"
            Else
                SortExpression = "Code ASC"
                ViewState("SortDirectionCode") = "ASC"
            End If
        ElseIf e.SortExpression = "Code_Desc" Then
            If ViewState("SortDirectionCodeDesc").ToString = "ASC" Then
                SortExpression = "Code_Desc DESC"
                ViewState("SortDirectionCodeDesc") = "DESC"
            Else
                SortExpression = "Code_Desc ASC"
                ViewState("SortDirectionCodeDesc") = "ASC"
            End If
        ElseIf e.SortExpression = "Billing_Description" Then
            If ViewState("SortDirectionBilling").ToString = "ASC" Then
                SortExpression = "Billing_Description DESC"
                ViewState("SortDirectionBilling") = "DESC"
            Else
                SortExpression = "Billing_Description ASC"
                ViewState("SortDirectionBilling") = "ASC"
            End If
        End If

        SetGridviewList()

    End Sub


    Private Sub ddlEditList_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlEditList.SelectedIndexChanged
        GetCategoryList(ddlEditList.SelectedValue)
        GetEditList(ddlEditList.SelectedValue)
        SetGridviewList()
    End Sub

    Protected Sub btnSave_Click(sender As Object, e As System.EventArgs) Handles btnSave.Click

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()

        Dim CodePKey As String, OrigValue As String, NewValue As String, Code As String
        Dim OrigNetRevenue As String, NetRevenue As String
        Dim ddl As DropDownList
        Dim cbRevenue As CheckBox
        Dim ListItem As String = ddlEditList.SelectedValue

        Try
            'Loop through row and save changes for Category
            For Each row As GridViewRow In gvCategory.Rows

                CodePKey = row.Cells(0).Text
                Code = row.Cells(1).Text
                OrigValue = row.Cells(5).Text
                ddl = row.FindControl("ddlCategory")
                NewValue = ddl.SelectedValue

                OrigNetRevenue = row.Cells(7).Text
                cbRevenue = row.FindControl("cbRevenue")
                NetRevenue = IIf(cbRevenue.Checked, "1", "0")

                'Check if category has changed. If so, update category
                If OrigValue <> NewValue Or (ListItem = 7 And OrigNetRevenue <> NetRevenue) Then

                    If ListItem = 1 Then  'MEDI Credit
                        If OrigValue = "0" Then
                            Sql = "INSERT INTO Rpt_Category_Credit_MEDI(Category_PKey,Credit_PKey) VALUES(" & NewValue & "," & CodePKey & ")"
                        ElseIf NewValue = "0" Then
                            Sql = "DELETE FROM Rpt_Category_Credit_MEDI WHERE Credit_PKey= " & CodePKey
                        Else
                            Sql = "UPDATE Rpt_Category_Credit_MEDI SET Category_PKey =" & NewValue & " WHERE Credit_PKey=" & CodePKey
                        End If

                    ElseIf ListItem = 2 Then  'MEDI Charge'
                        If OrigValue = "0" Then
                            Sql = "INSERT INTO Rpt_Category_Charge_MEDI(Category_PKey,Charge_PKey) VALUES(" & NewValue & "," & CodePKey & ")"
                        ElseIf NewValue = "0" Then
                            Sql = "DELETE FROM Rpt_Category_Charge_MEDI WHERE Charge_PKey= " & CodePKey
                        Else
                            Sql = "UPDATE Rpt_Category_Charge_MEDI SET Category_PKey =" & NewValue & " WHERE Charge_PKey=" & CodePKey
                        End If

                    ElseIf ListItem = 3 Then  'MBI Credit
                        If OrigValue = "0" Then
                            Sql = "INSERT INTO Rpt_Category_Credit_MBI(Category_PKey,Credit_PKey) VALUES(" & NewValue & "," & CodePKey & ")"
                        ElseIf NewValue = "0" Then
                            Sql = "DELETE FROM Rpt_Category_Credit_MBI WHERE Credit_PKey= " & CodePKey
                        Else
                            Sql = "UPDATE Rpt_Category_Credit_MBI SET Category_PKey =" & NewValue & " WHERE Credit_PKey=" & CodePKey
                        End If

                    ElseIf ListItem = 4 Then  'MBI Charge
                        If OrigValue = "0" Then
                            Sql = "INSERT INTO Rpt_Category_Charge_MBI(Category_PKey,Charge_PKey) VALUES(" & NewValue & "," & CodePKey & ")"
                        ElseIf NewValue = "0" Then
                            Sql = "DELETE FROM Rpt_Category_Charge_MBI WHERE Charge_PKey= " & CodePKey
                        Else
                            Sql = "UPDATE Rpt_Category_Charge_MBI SET Category_PKey =" & NewValue & " WHERE Charge_PKey=" & CodePKey
                        End If

                    ElseIf ListItem = 5 Then  'Cloud Credit
                        If OrigValue = "0" Then
                            Sql = "INSERT INTO Rpt_Category_Credit_CLOUD(Category_PKey,Credit_PKey) VALUES(" & NewValue & "," & CodePKey & ")"
                        ElseIf NewValue = "0" Then
                            Sql = "DELETE FROM Rpt_Category_Credit_CLOUD WHERE Credit_PKey= " & CodePKey
                        Else
                            Sql = "UPDATE Rpt_Category_Credit_CLOUD SET Category_PKey =" & NewValue & " WHERE Credit_PKey=" & CodePKey
                        End If

                    ElseIf ListItem = 6 Then  'Cloud Charge
                        If OrigValue = "0" Then
                            Sql = "INSERT INTO Rpt_Category_Charge_CLOUD(Category_PKey,Charge_PKey) VALUES(" & NewValue & "," & CodePKey & ")"
                        ElseIf NewValue = "0" Then
                            Sql = "DELETE FROM Rpt_Category_Charge_CLOUD WHERE Charge_PKey= " & CodePKey
                        Else
                            Sql = "UPDATE Rpt_Category_Charge_CLOUD SET Category_PKey =" & NewValue & " WHERE Charge_PKey=" & CodePKey
                        End If

                    ElseIf ListItem = 7 Then  'ESO Credit
                        If OrigValue = "0" Then
                            Sql = "INSERT INTO Rpt_Category_Credit_ESO (bct_TransactionTypeCode,Credit_As,Include_NetRevenue) VALUES('" & CodePKey & "'," & NewValue & "," & NetRevenue & ")"
                        ElseIf NewValue = "0" Then
                            Sql = "DELETE FROM Rpt_Category_Credit_ESO WHERE bct_TransactionTypeCode= '" & CodePKey & "'"
                        Else
                            Sql = "UPDATE Rpt_Category_Credit_ESO SET Credit_As =" & NewValue & ",Include_NetRevenue = " & NetRevenue & " WHERE bct_TransactionTypeCode='" & CodePKey & "'"
                        End If

                    ElseIf ListItem = 8 Then  'ESO Charge
                        If OrigValue = "0" Then
                            Sql = "INSERT INTO Rpt_Category_Charge_ESO(Category_PKey,bmc_ChargeCode) VALUES(" & NewValue & ",'" & CodePKey & "')"
                        ElseIf NewValue = "0" Then
                            Sql = "DELETE FROM Rpt_Category_Charge_ESO WHERE bmc_ChargeCode= '" & CodePKey & "'"
                        Else
                            Sql = "UPDATE Rpt_Category_Charge_ESO SET Category_PKey =" & NewValue & " WHERE bmc_ChargeCode='" & CodePKey & "'"
                        End If

                    End If

                    'Execute command
                    cmd.CommandType = CommandType.Text
                    cmd.CommandText = Sql
                    cmd.Connection = SharedFunctions.GetDbConnection()
                    cmd.Connection.Open()
                    cmd.ExecuteNonQuery()
                    cmd.Connection.Close()

                    'Set OrigValue to NewValue
                    row.Cells(5).Text = NewValue

                End If
            Next
        Catch ex As Exception
            LogPageError("btnSave_Click", ex.Message)
        End Try

        GetCategoryList(ListItem)
        GetEditList(ListItem)
        SetGridviewList()

    End Sub



    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("MaintainReportCategories.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub

End Class