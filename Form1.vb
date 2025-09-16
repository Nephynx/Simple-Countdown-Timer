Public Class Form1
    Dim countdownTime As Integer
    Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click
        countdownTime = Convert.ToInt32(txtSeconds.Text)
        lblTimer.Text = countdownTime.ToString() & " seconds remaining"
        Timer1.Start()
    End Sub
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If countdownTime > 0 Then
            countdownTime -= 1
            lblTimer.Text = countdownTime.ToString() & " seconds remaining"
        Else
            lblTimer.Text = "Time's up!"
            Timer1.Stop()
        End If
    End Sub
End Class

