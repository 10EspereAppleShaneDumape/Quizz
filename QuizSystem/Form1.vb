Public Class Form1
    ' Questions
    Dim questions() As String = {
        "VB.Net is an object-oriented programming language.",
        "In VB.Net, every statement must end with a semicolon (;).",
        "The keyword Dim is used to declare variables in VB.Net.",
        "In VB.Net, variable names are case-sensitive.",
        "The If...Then...Else statement is used for decision making in VB.Net.",
        "A form in VB.Net can contain multiple controls such as buttons, labels, and textboxes.",
        "MsgBox() is used to display output in the console window.",
        "The Text property of a TextBox control is used to set or get the text inside it.",
        "You cannot handle events like button clicks in VB.Net."
    }

    ' Options (jagged array)
    Dim options()() As String = {
        New String() {"True", "False"},
        New String() {"True", "False"},
        New String() {"True", "False"},
        New String() {"True", "False"},
        New String() {"True", "False"},
        New String() {"True", "False"},
        New String() {"True", "False"},
        New String() {"True", "False"},
        New String() {"True", "False"}
    }

    ' Correct answers for each question
    Dim answers() As String = {
        "True",
        "False",
        "True",
        "False",
        "True",
        "True",
        "False",
        "True",
        "False"
    }

    ' Track current question and score
    Dim currentQuestion As Integer = 0
    Dim score As Integer = 0

    ' Store user answers
    Dim userAnswers(questions.Length - 1) As String

    ' Load question and options
    Private Sub LoadQuestion()
        ' Update question number label (if you added it)
        lblQuestionNumber.Text = "Question " & (currentQuestion + 1) & " of " & questions.Length

        ' Display question and options
        lblQuestion.Text = questions(currentQuestion)
        rdoOption1.Text = options(currentQuestion)(0)
        rdoOption2.Text = options(currentQuestion)(1)

        ' Clear previous selections first
        rdoOption1.Checked = False
        rdoOption2.Checked = False

        ' Load previously saved answer if exists
        If userAnswers(currentQuestion) <> "" Then
            If userAnswers(currentQuestion) = options(currentQuestion)(0) Then
                rdoOption1.Checked = True
            ElseIf userAnswers(currentQuestion) = options(currentQuestion)(1) Then
                rdoOption2.Checked = True
            End If
        End If

        ' Update button states
        UpdateButtons()
    End Sub

    ' Update button visibility and text
    Private Sub UpdateButtons()
        ' Show/Hide Previous button based on current question
        If currentQuestion = 0 Then
            btnPrevious.Enabled = False
        Else
            btnPrevious.Enabled = True
        End If

        ' Change Next button text on last question
        If currentQuestion = questions.Length - 1 Then
            btnNext.Text = "SUBMIT"
        Else
            btnNext.Text = "NEXT →"
        End If
    End Sub

    ' Form Load event
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadQuestion() ' Display the first question
    End Sub

    ' Save current answer before moving
    Private Sub SaveCurrentAnswer()
        Dim selectedAnswer As String = ""

        If rdoOption1.Checked Then
            selectedAnswer = rdoOption1.Text
        ElseIf rdoOption2.Checked Then
            selectedAnswer = rdoOption2.Text
        End If

        userAnswers(currentQuestion) = selectedAnswer
    End Sub

    ' Next button click event
    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        Dim selectedAnswer As String = ""

        ' Check which radio button is selected
        If rdoOption1.Checked Then selectedAnswer = rdoOption1.Text
        If rdoOption2.Checked Then selectedAnswer = rdoOption2.Text

        ' Prevent moving forward if no option selected
        If selectedAnswer = "" Then
            MessageBox.Show("Please select an answer before proceeding.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Save user answer
        userAnswers(currentQuestion) = selectedAnswer

        ' Check if this is the last question (Submit)
        If currentQuestion = questions.Length - 1 Then
            ' Calculate final score
            CalculateScore()
            ShowResults()
            btnNext.Enabled = False
            btnPrevious.Enabled = False
        Else
            ' Move to next question
            currentQuestion += 1
            LoadQuestion()
        End If
    End Sub

    ' Previous button click event
    Private Sub btnPrevious_Click(sender As Object, e As EventArgs) Handles btnPrevious.Click
        ' Save current answer before going back
        SaveCurrentAnswer()

        ' Move to previous question
        If currentQuestion > 0 Then
            currentQuestion -= 1
            LoadQuestion()
        End If
    End Sub

    ' Calculate final score
    Private Sub CalculateScore()
        score = 0
        For i As Integer = 0 To questions.Length - 1
            If userAnswers(i) = answers(i) Then
                score += 1
            End If
        Next
    End Sub

    ' Show final results with correct answers
    Private Sub ShowResults()
        Dim resultText As String = "🎉 Quiz Finished! 🎉" & Environment.NewLine & Environment.NewLine
        resultText &= "Your Score: " & score & "/" & questions.Length & Environment.NewLine
        resultText &= "Percentage: " & Math.Round((score / questions.Length) * 100, 2) & "%" & Environment.NewLine & Environment.NewLine
        resultText &= "═══════════════════════════════════" & Environment.NewLine
        resultText &= "DETAILED RESULTS" & Environment.NewLine
        resultText &= "═══════════════════════════════════" & Environment.NewLine & Environment.NewLine

        For i As Integer = 0 To questions.Length - 1
            resultText &= "Q" & (i + 1) & ": " & questions(i) & Environment.NewLine
            resultText &= "    Your answer: " & userAnswers(i) & Environment.NewLine
            resultText &= "    Correct answer: " & answers(i)

            If userAnswers(i) = answers(i) Then
                resultText &= " ✓ CORRECT" & Environment.NewLine
            Else
                resultText &= " ✗ WRONG" & Environment.NewLine
            End If
            resultText &= Environment.NewLine
        Next

        MessageBox.Show(resultText, "Quiz Results", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class