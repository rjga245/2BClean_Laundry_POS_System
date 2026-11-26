Imports MySql.Data.MySqlClient
Imports System.Drawing

Public Class frmStaffMachineManagement
    Private ReadOnly connStr As String = "Server=localhost;Database=db_2bcleanlaundry;Uid=root;Pwd=;"

    Private Sub frmStaffMachineManagement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadMachineStatuses()
    End Sub

    Public Sub LoadMachineStatuses()
        Try
            Using conn As New MySqlConnection(connStr)
                conn.Open()

                Dim query As String = "SELECT MachineName, Status FROM tbl_laundry_machine"
                Using cmd As New MySqlCommand(query, conn)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim machineName As String = reader("MachineName").ToString()
                            Dim status As String = reader("Status").ToString()
                            UpdateMachineDisplay(machineName, status)
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading machine statuses: " & ex.Message)
        End Try
    End Sub

    Private Sub UpdateMachineDisplay(machineName As String, status As String)

        ' Logic to find the CONTAINER CONTROL (Panel): 
        Dim pnlName As String = "pnl" & machineName.Replace("Machine ", "").Replace(" ", "").Replace("&", "")
        Dim pnl As Panel = TryCast(Me.Controls(pnlName), Panel)

        ' Fallback: If the Panel is not found by direct name, check if the PictureBox exists and get its parent
        If pnl Is Nothing Then
            Dim pbName As String = "pb" & machineName.Replace("Machine ", "").Replace(" ", "").Replace("&", "")
            Dim pb As PictureBox = TryCast(Me.Controls(pbName), PictureBox)
            If pb IsNot Nothing Then
                pnl = TryCast(pb.Parent, Panel)
            End If
        End If

        If pnl Is Nothing Then Return ' Exit if the container (Panel) is not found

        Dim statusColor As Color = Color.LightGray ' Default color

        ' Match colors per Status
        Select Case status.Trim().ToLower()
            Case "available"
                statusColor = Color.Green

            Case "in use"
                statusColor = Color.Red

            Case "under maintenance"
                statusColor = Color.Yellow

            Case Else
                statusColor = Color.LightGray
        End Select

        ' Set the Panel's BackColor (the visible color)
        pnl.BackColor = statusColor

        ' ----------------------------------------------------
        ' CRITICAL CHANGE: DISABLE ALL CONTROLS FOR VIEW-ONLY MODE
        ' ----------------------------------------------------
        pnl.Enabled = False

        ' Ensure the PictureBox inside is also explicitly disabled
        For Each ctrl As Control In pnl.Controls
            If TypeOf ctrl Is PictureBox Then
                ctrl.Enabled = False
            End If
        Next

    End Sub

    ' -------------------------------------------------------------------
    ' ALL CLICK HANDLERS HAVE BEEN REMOVED TO PREVENT INTERACTION/CLICKING
    ' -------------------------------------------------------------------

End Class