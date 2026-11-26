Imports System.Drawing.Drawing2D

Module DesignHelper
    Public Sub MakeTextBoxRounded(tb As TextBox, radius As Integer)
        Dim path As New GraphicsPath()
        Dim rect As Rectangle = tb.ClientRectangle
        Dim d As Integer = radius * 2

        path.StartFigure()
        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
        path.CloseFigure()

        tb.Region = New Region(path)
    End Sub

    Public Sub ApplyTransparentRoundedButtonStyle(btn As Button, borderColor As Color, borderWidth As Integer, radius As Integer)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.BackColor = Color.Transparent
        btn.ForeColor = Color.White

        ' Apply rounded region
        Dim path As New Drawing2D.GraphicsPath()
        path.AddArc(0, 0, radius, radius, 180, 90)
        path.AddArc(btn.Width - radius, 0, radius, radius, 270, 90)
        path.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90)
        path.AddArc(0, btn.Height - radius, radius, radius, 90, 90)
        path.CloseAllFigures()
        btn.Region = New Region(path)

        ' Add Paint handler to draw border + text
        AddHandler btn.Paint, Sub(sender As Object, e As PaintEventArgs)
                                  Dim g As Graphics = e.Graphics
                                  g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

                                  ' Draw rounded border
                                  Using pen As New Pen(borderColor, borderWidth)
                                      pen.Alignment = Drawing2D.PenAlignment.Inset
                                      g.DrawPath(pen, path)
                                  End Using

                                  ' Draw text
                                  Dim rect As Rectangle = btn.ClientRectangle
                                  TextRenderer.DrawText(g, btn.Text, btn.Font, rect, btn.ForeColor,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
                              End Sub
    End Sub

    Public Sub MakeRoundedButton(btn As Button, radius As Integer)
        'Reusable Function for Applying Rounded Edges to Buttons
        Dim path As New Drawing2D.GraphicsPath()

        path.AddArc(0, 0, radius, radius, 180, 90)
        path.AddArc(btn.Width - radius, 0, radius, radius, 270, 90)
        path.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90)
        path.AddArc(0, btn.Height - radius, radius, radius, 90, 90)
        path.CloseAllFigures()

        btn.Region = New Region(path)

    End Sub

    Public Sub MakePanelRounded(panel As Panel, radius As Integer)
        Dim path As New GraphicsPath()
        path.StartFigure()

        ' Top-left arc
        path.AddArc(New Rectangle(0, 0, radius, radius), 180, 90)
        ' Top edge
        path.AddLine(radius, 0, panel.Width - radius, 0)
        ' Top-right arc
        path.AddArc(New Rectangle(panel.Width - radius, 0, radius, radius), -90, 90)
        ' Right edge
        path.AddLine(panel.Width, radius, panel.Width, panel.Height - radius)
        ' Bottom-right arc
        path.AddArc(New Rectangle(panel.Width - radius, panel.Height - radius, radius, radius), 0, 90)
        ' Bottom edge
        path.AddLine(panel.Width - radius, panel.Height, radius, panel.Height)
        ' Bottom-left arc
        path.AddArc(New Rectangle(0, panel.Height - radius, radius, radius), 90, 90)
        ' Left edge
        path.AddLine(0, panel.Height - radius, 0, radius)

        path.CloseFigure()
        panel.Region = New Region(path)
    End Sub

    Public Sub ApplyGradientButtonStyle(btn As Button, colorTop As Color, colorBottom As Color, borderColor As Color, borderWidth As Integer, radius As Integer)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.BackColor = Color.Transparent
        btn.ForeColor = Color.Black

        ' Create rounded path for button
        Dim path As New Drawing2D.GraphicsPath()
        path.AddArc(0, 0, radius, radius, 180, 90)
        path.AddArc(btn.Width - radius, 0, radius, radius, 270, 90)
        path.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90)
        path.AddArc(0, btn.Height - radius, radius, radius, 90, 90)
        path.CloseAllFigures()
        btn.Region = New Region(path)

        ' Paint event handler
        AddHandler btn.Paint, Sub(sender As Object, e As PaintEventArgs)
                                  Dim g As Graphics = e.Graphics
                                  g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

                                  ' Gradient fill
                                  Using brush As New LinearGradientBrush(btn.ClientRectangle, colorTop, colorBottom, LinearGradientMode.BackwardDiagonal)
                                      g.FillPath(brush, path)
                                  End Using

                                  'Border
                                  Using pen As New Pen(borderColor, borderWidth)
                                      pen.Alignment = Drawing2D.PenAlignment.Inset
                                      g.DrawPath(pen, path)
                                  End Using

                                  ' Draw button text
                                  Dim rect As Rectangle = btn.ClientRectangle
                                  TextRenderer.DrawText(g, btn.Text, btn.Font, rect, btn.ForeColor,
                                  TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
                              End Sub
    End Sub
    Public Sub RoundFormEdges(form As Form, radius As Integer)
        Dim path As New GraphicsPath()

        path.StartFigure()
        path.AddArc(New Rectangle(0, 0, radius, radius), 180, 90)
        path.AddLine(radius, 0, form.Width - radius, 0)
        path.AddArc(New Rectangle(form.Width - radius, 0, radius, radius), -90, 90)
        path.AddLine(form.Width, radius, form.Width, form.Height - radius)
        path.AddArc(New Rectangle(form.Width - radius, form.Height - radius, radius, radius), 0, 90)
        path.AddLine(form.Width - radius, form.Height, radius, form.Height)
        path.AddArc(New Rectangle(0, form.Height - radius, radius, radius), 90, 90)
        path.CloseFigure()

        form.Region = New Region(path)
    End Sub

End Module

