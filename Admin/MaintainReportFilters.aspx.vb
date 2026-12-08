
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.UI.WebControls

Public Class MaintainReportFilters
    Inherits System.Web.UI.Page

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
            ddlEditList.SelectedIndex = 1
            ViewState("SortDirectionCode") = ""
            ViewState("SortDirectionCodeDesc") = ""
            ViewState("SortDirectionBilling") = ""
            ViewState("SortDirectionExclude") = ""
            GetEditList()
        End If

    End Sub

    Private Sub ddlEditList_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlEditList.SelectedIndexChanged
        GetEditList()
    End Sub

    Private Sub GetEditList()
        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()
        Dim ListItem As String = ddlEditList.SelectedValue

        Try

            If ListItem = 1 Then  'ESO Charge

                Sql = "SELECT bmc.ChargeCode as Code_PKey,bmc.ChargeCode As Code,bmc.[Description] As Code_Desc,'Medicount Management, Inc' as Directory_Name,bmc.[Description] as Billing_Description,  " &
                    "Case when Exc.bmc_ChargeCode Is NULL Then 0 Else 1 End As Exclude  " &
                    "FROM ESO_MediCount.dbo.bill_m_Charge bmc  " &
                    "left join Rpt_Filter_Charge_Code_ESO Exc ON bmc.ChargeCode collate database_default = exc.bmc_ChargeCode ORDER BY bmc.ChargeCode "
            ElseIf ListItem = 2 Then ' Tritech Charge
                Sql = "SELECT CC.PKey as Code_PKey,CC.ID As Code,CC.[Description] As Code_Desc,SD.Directory_Name,CC.Billing_Description, Case when Exc.Charge_PKey Is NULL Then 0 Else 1 End As Exclude " &
                    "FROM Amazon_CLOUD.dbo.Code_Charges CC " &
                    "inner join Amazon_CLOUD.dbo.System_Directories SD ON CC.Dir_PKey = SD.PKey " &
                    "left join Rpt_Filter_Charge_Code Exc ON CC.PKey = Charge_PKey WHERE CC.TAG = 'A' ORDER BY CC.ID"
            End If

            If ListItem >= 1 And ListItem <= 2 Then
                cmd.CommandType = CommandType.Text
                cmd.CommandText = Sql
                cmd.Connection = SharedFunctions.GetDbConnection()
                adapter.SelectCommand = cmd
                adapter.Fill(dtEditList)
            End If

            Dim dataView As New DataView(dtEditList)
            dataView.Sort = SortExpression

            gvFilter.DataSource = dataView
            gvFilter.DataBind()

        Catch ex As Exception
            LogPageError("GetEditList", ex.Message)
        End Try


    End Sub

    Protected Sub gvFilter_Sorting(ByVal sender As Object, ByVal e As GridViewSortEventArgs) Handles gvFilter.Sorting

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
        ElseIf e.SortExpression = "Exclude" Then
            If ViewState("SortDirectionExclude").ToString = "DESC" Then
                SortExpression = "Exclude ASC"
                ViewState("SortDirectionExclude") = "ASC"
            Else
                SortExpression = "Exclude DESC, Billing_Description ASC"
                ViewState("SortDirectionExclude") = "DESC"
            End If
        End If

        GetEditList()

    End Sub

    Protected Sub btnSave_Click(sender As Object, e As System.EventArgs) Handles btnSave.Click

        Dim Sql As String = ""
        Dim adapter As New SqlDataAdapter
        Dim cmd As New SqlCommand()

        Dim CodePKey As String
        Dim cb As CheckBox

        Dim ListItem As String = ddlEditList.SelectedValue

        Try
            'Clear rpt_find_charge_code table
            If ListItem = 1 Then
                'Sql = "Delete from Rpt_Filter_Charge_Code_ESO"
                Sql = "Select 1"
            Else
                Sql = "Truncate table Rpt_Filter_Charge_Code"
            End If

            'Execute command
            cmd.CommandType = CommandType.Text
            cmd.CommandText = Sql
            cmd.Connection = SharedFunctions.GetDbConnection()
            cmd.Connection.Open()
            cmd.ExecuteNonQuery()
            cmd.Connection.Close()

            'Loop through row and save changes
            For Each row As GridViewRow In gvFilter.Rows

                CodePKey = row.Cells(0).Text
                cb = row.FindControl("cbExclude")

                Sql = ""
                'If record is marked as Exclude, add to table
                If ListItem = 1 Then
                    If cb.Checked = True Then
                        'Sql = "Insert into Rpt_Filter_Charge_Code_ESO Values('" & CodePKey & "')"
                        Sql = "If Not exists (Select bmc_ChargeCode from Rpt_Filter_Charge_Code_ESO where bmc_ChargeCode= '" & CodePKey & "') "
                        Sql = Sql & " Begin "
                        Sql = Sql & "   Insert into Rpt_Filter_Charge_Code_ESO "
                        Sql = Sql & "       Select '" & CodePKey & "' as bmc_ChargeCode "
                        Sql = Sql & "   End "
                    Else
                        Sql = "Delete from Rpt_Filter_Charge_Code_ESO where bmc_ChargeCode= '" & CodePKey & "' "
                    End If

                ElseIf cb.Checked = True And ListItem = 2 Then
                    Sql = "Insert into Rpt_Filter_Charge_Code Values('" & CodePKey & "')"
                End If

                If Sql <> "" Then
                    'Execute command
                    cmd.CommandType = CommandType.Text
                    cmd.CommandText = Sql
                    cmd.Connection = SharedFunctions.GetDbConnection()
                    cmd.Connection.Open()
                    cmd.ExecuteNonQuery()
                    cmd.Connection.Close()
                End If

            Next
        Catch ex As Exception
            LogPageError("btnSave_Click", ex.Message)
        End Try

        GetEditList()

    End Sub


    Public Sub LogPageError(Location As String, ErrorMessage As String)
        SharedFunctions.LogError("MaintainReportFilters.aspx - " & Location, ErrorMessage)
        Response.Redirect("~/Error.aspx")
    End Sub


End Class