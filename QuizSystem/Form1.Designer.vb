<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblQuestion = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.rdoOption2 = New System.Windows.Forms.RadioButton()
        Me.rdoOption1 = New System.Windows.Forms.RadioButton()
        Me.btnNext = New System.Windows.Forms.Button()
        Me.btnPrevious = New System.Windows.Forms.Button()
        Me.lblQuestionNumber = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblQuestion
        '
        Me.lblQuestion.AutoSize = True
        Me.lblQuestion.Location = New System.Drawing.Point(30, 62)
        Me.lblQuestion.Name = "lblQuestion"
        Me.lblQuestion.Size = New System.Drawing.Size(52, 13)
        Me.lblQuestion.TabIndex = 0
        Me.lblQuestion.Text = "Question:"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.rdoOption2)
        Me.GroupBox1.Controls.Add(Me.rdoOption1)
        Me.GroupBox1.Location = New System.Drawing.Point(100, 156)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(200, 100)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Select Answer"
        '
        'rdoOption2
        '
        Me.rdoOption2.AutoSize = True
        Me.rdoOption2.Location = New System.Drawing.Point(26, 54)
        Me.rdoOption2.Name = "rdoOption2"
        Me.rdoOption2.Size = New System.Drawing.Size(50, 17)
        Me.rdoOption2.TabIndex = 1
        Me.rdoOption2.TabStop = True
        Me.rdoOption2.Text = "False"
        Me.rdoOption2.UseVisualStyleBackColor = True
        '
        'rdoOption1
        '
        Me.rdoOption1.AutoSize = True
        Me.rdoOption1.Location = New System.Drawing.Point(26, 31)
        Me.rdoOption1.Name = "rdoOption1"
        Me.rdoOption1.Size = New System.Drawing.Size(47, 17)
        Me.rdoOption1.TabIndex = 0
        Me.rdoOption1.TabStop = True
        Me.rdoOption1.Text = "True"
        Me.rdoOption1.UseVisualStyleBackColor = True
        '
        'btnNext
        '
        Me.btnNext.Location = New System.Drawing.Point(325, 294)
        Me.btnNext.Name = "btnNext"
        Me.btnNext.Size = New System.Drawing.Size(75, 23)
        Me.btnNext.TabIndex = 2
        Me.btnNext.Text = "Next"
        Me.btnNext.UseVisualStyleBackColor = True
        '
        'btnPrevious
        '
        Me.btnPrevious.Location = New System.Drawing.Point(225, 294)
        Me.btnPrevious.Name = "btnPrevious"
        Me.btnPrevious.Size = New System.Drawing.Size(75, 23)
        Me.btnPrevious.TabIndex = 3
        Me.btnPrevious.Text = "← Previous"
        Me.btnPrevious.UseVisualStyleBackColor = True
        '
        'lblQuestionNumber
        '
        Me.lblQuestionNumber.AutoSize = True
        Me.lblQuestionNumber.Location = New System.Drawing.Point(30, 37)
        Me.lblQuestionNumber.Name = "lblQuestionNumber"
        Me.lblQuestionNumber.Size = New System.Drawing.Size(0, 13)
        Me.lblQuestionNumber.TabIndex = 4
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(518, 450)
        Me.Controls.Add(Me.lblQuestionNumber)
        Me.Controls.Add(Me.btnPrevious)
        Me.Controls.Add(Me.btnNext)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.lblQuestion)
        Me.Name = "Form1"
        Me.Text = "Quizz"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblQuestion As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btnNext As Button
    Friend WithEvents rdoOption2 As RadioButton
    Friend WithEvents rdoOption1 As RadioButton
    Friend WithEvents btnPrevious As Button
    Friend WithEvents lblQuestionNumber As Label
End Class
