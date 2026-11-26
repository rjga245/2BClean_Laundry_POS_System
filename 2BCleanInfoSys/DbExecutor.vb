Imports System.CodeDom
Imports MySql.Data.MySqlClient

Public Class DbExecutor
    Private ReadOnly _connectionString As String
    Public errorMessage As String

    ' ==========================
    ' Constructor (requires a connection string)
    ' ==========================
    Public Sub New(connectionString As String)
        _connectionString = connectionString
    End Sub

    ' Expose connection string safely
    Public ReadOnly Property ConnectionString As String
        Get
            Return _connectionString
        End Get
    End Property

    ' Centralized connection getter
    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection(_connectionString)
    End Function

    ' ExecuteNonQuery (INSERT, UPDATE, DELETE)
    Public Function ExecuteNonQuery(query As String, ParamArray parameters() As (String, Object)) As Integer
        Try
            Using cn = GetConnection()
                cn.Open()
                Using cmd As New MySqlCommand(query, cn)
                    If parameters IsNot Nothing AndAlso parameters.Length > 0 Then
                        For Each p In parameters
                            cmd.Parameters.AddWithValue(p.Item1, p.Item2)
                        Next
                    End If
                    Return cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            errorMessage = ex.Message
            Return -1
        End Try
    End Function

    ' ExecuteScalar ( SELECT single value)
    Public Function ExecuteScalar(query As String, ParamArray parameters() As (String, Object)) As Object
        Try
            Using cn = GetConnection()
                cn.Open()
                Using cmd As New MySqlCommand(query, cn)
                    If parameters IsNot Nothing AndAlso parameters.Length > 0 Then
                        For Each p In parameters
                            cmd.Parameters.AddWithValue(p.Item1, p.Item2)
                        Next
                    End If
                    Return cmd.ExecuteScalar()
                End Using
            End Using
        Catch ex As Exception
            errorMessage = ex.Message
            Return Nothing
        End Try
    End Function

    ' ExecuteReader (multiple rows and columns)
    Public Function ExecuteReader(query As String, ParamArray parameters() As (String, Object)) As MySqlDataReader
        Try
            Dim cn = GetConnection()
            cn.Open()
            Dim cmd As New MySqlCommand(query, cn)

            If parameters IsNot Nothing AndAlso parameters.Length > 0 Then
                For Each p In parameters
                    cmd.Parameters.AddWithValue(p.Item1, p.Item2)
                Next
            End If

            Return cmd.ExecuteReader(CommandBehavior.CloseConnection)
        Catch ex As Exception
            errorMessage = ex.Message
            Return Nothing
        End Try
    End Function

    ' ExecuteQuery (DataTable result for dgv or listview)
    Public Function JoinTables(query As String, ParamArray parameters() As (String, Object)) As DataTable
        Dim dt As New DataTable()
        Try
            Using cn = GetConnection()
                cn.Open()
                Using cmd As New MySqlCommand(query, cn)
                    If parameters IsNot Nothing AndAlso parameters.Length > 0 Then
                        For Each p In parameters
                            cmd.Parameters.AddWithValue(p.Item1, p.Item2)
                        Next
                    End If

                    Using da As New MySqlDataAdapter(cmd)
                        da.Fill(dt)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            errorMessage = ex.Message
            Return Nothing
        End Try
        Return dt
    End Function


    ' ExecuteTransaction (Multiple SQL Statements)
    Public Function ExecuteTransaction(action As Func(Of MySqlCommand, Boolean)) As Boolean
        Using cn = GetConnection()
            cn.Open()
            Using tx = cn.BeginTransaction()
                Using cmd As New MySqlCommand("", cn, tx)
                    Try
                        Dim success = action(cmd)
                        If success Then
                            tx.Commit()
                            Return True
                        Else
                            tx.Rollback()
                            Return False
                        End If
                    Catch ex As Exception
                        tx.Rollback()
                        errorMessage = ex.Message
                        Return False
                    End Try
                End Using
            End Using
        End Using
    End Function

End Class
