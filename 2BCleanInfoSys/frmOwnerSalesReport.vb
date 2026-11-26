Imports MySql.Data.MySqlClient

Public Class frmOwnerSalesReport

    Private ReadOnly connStr As String = "Server=localhost;Database=db_2bcleanlaundry;Uid=root;Pwd=;"
    Private connection As MySqlConnection

    Private Sub frmOwnerSalesAnalytics_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        connection = New MySqlConnection(connStr)
        LoadSalesAnalytics()
    End Sub

    Private Sub LoadSalesAnalytics()
        Try
            If connection.State = ConnectionState.Closed Then connection.Open()

            ' --- TOTAL ORDERS ---
            Dim totalOrdersQuery As String = "SELECT COUNT(*) FROM tbl_orders;"
            Dim totalOrdersCmd As New MySqlCommand(totalOrdersQuery, connection)
            Dim totalOrders As Integer = Convert.ToInt32(totalOrdersCmd.ExecuteScalar())
            lblTotalOrders.Text = totalOrders.ToString("N0")

            ' --- TOTAL SALES TODAY ---
            Dim totalSalesTodayQuery As String =
                "SELECT IFNULL(SUM(TotalAmount), 0) " &
                "FROM tbl_orders " &
                "WHERE DATE(OrderDate) = CURDATE();"
            Dim totalSalesTodayCmd As New MySqlCommand(totalSalesTodayQuery, connection)
            Dim totalSalesToday As Decimal = Convert.ToDecimal(totalSalesTodayCmd.ExecuteScalar())
            lblTotalSalesToday.Text = totalSalesToday.ToString("N2")

            ' --- TOTAL SALES THIS MONTH ---
            Dim totalSalesThisMonthQuery As String =
                "SELECT IFNULL(SUM(TotalAmount), 0) " &
                "FROM tbl_orders " &
                "WHERE MONTH(OrderDate) = MONTH(CURDATE()) AND YEAR(OrderDate) = YEAR(CURDATE());"
            Dim totalSalesThisMonthCmd As New MySqlCommand(totalSalesThisMonthQuery, connection)
            Dim totalSalesThisMonth As Decimal = Convert.ToDecimal(totalSalesThisMonthCmd.ExecuteScalar())
            lblTotalSalesThisMonth.Text = totalSalesThisMonth.ToString("N2")

        Catch ex As Exception
            MessageBox.Show("Error loading sales analytics: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If connection.State = ConnectionState.Open Then connection.Close()
        End Try
    End Sub

    ' Optional: refresh analytics when labels are clicked
    Private Sub lblTotalOrders_Click(sender As Object, e As EventArgs) Handles lblTotalOrders.Click
        LoadSalesAnalytics()
    End Sub

    Private Sub lblTotalSalesToday_Click(sender As Object, e As EventArgs) Handles lblTotalSalesToday.Click
        LoadSalesAnalytics()
    End Sub

    Private Sub lblTotalSalesThisMonth_Click(sender As Object, e As EventArgs) Handles lblTotalSalesThisMonth.Click
        LoadSalesAnalytics()
    End Sub

End Class
