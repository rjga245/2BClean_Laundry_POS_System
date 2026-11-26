Imports MySql.Data.MySqlClient

Public Class LogsManager
    Private ReadOnly dbUtil As DbExecutor

    Public Sub New(db As DbExecutor)
        dbUtil = db
    End Sub

    ' Record user login
    Public Function Login(username As String, password As String) As Integer
        Try
            Dim userIdObj = dbUtil.ExecuteScalar(
                "SELECT UserAuthID 
                 FROM user_auth 
                 WHERE Username = @user 
                 AND password_hash = SHA2(@pass, 256) 
                 AND AccStatus = 'ACTIVE'",
                ("@user", username), ("@pass", password)
            )

            If userIdObj Is Nothing OrElse IsDBNull(userIdObj) Then
                Return -1
            End If

            Dim userId = Convert.ToInt32(userIdObj)

            dbUtil.ExecuteNonQuery(
                "INSERT INTO activity_log (UserAuthID, ActionType, EntityType, Description)
                 VALUES (@id, 'LOGIN', 'System', 'User logged in')",
                ("@id", userId)
            )

            Return userId

        Catch ex As Exception
            dbUtil.errorMessage = ex.Message
            Return -1
        End Try
    End Function

    ' Record logout
    Public Sub Logout(userId As Integer)
        dbUtil.ExecuteNonQuery(
            "INSERT INTO activity_log (UserAuthID, ActionType, EntityType, Description)
             VALUES (@id, 'LOGOUT', 'System', 'User logged out'",
            ("@id", userId)
        )
    End Sub

    ' Record custom actions like 'GENERATE_REPORT', 'EXTEND_RENTAL', etc.
    Public Sub RecordAction(userId As Integer, action As String, description As String)
        dbUtil.ExecuteNonQuery(
            "INSERT INTO activity_log (UserAuthID, ActionType, EntityType, Description)
             VALUES (@id, @act, 'Application', @desc)",
            ("@id", userId), ("@act", action), ("@desc", description)
        )
    End Sub
End Class
