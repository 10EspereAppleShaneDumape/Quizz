Public Class frmQuiz
    Private Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click

        Me.Hide()
        Dim quiz1 As New Form1()
        quiz1.Show()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        ' Return to Visual Studio form
        Me.Close()
        Dim frmQuiz As New frmQuiz()
        frmQuiz.Show()
        Me.Close()
    End Sub
End Class
