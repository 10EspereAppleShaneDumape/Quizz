Public Class Models
    Public Class User
        Public Property FirstName As String
        Public Property LastName As String
        Public Property Email As String
        Public Property Phone As String
        Public Property DateOfBirth As DateTime
        Public Property Gender As String
        Public Property Password As String
    End Class

    ' Quiz Question Model
    Public Class QuizQuestion
        Public Property Question As String
        Public Property Options As String()
        Public Property CorrectAnswer As Integer
    End Class

    ' User Manager - Handles user storage and validation
    Public Class UserManager
        Private Shared users As New List(Of User)()
        Public Shared Property CurrentUser As User

        Public Shared Sub AddUser(user As User)
            users.Add(user)
        End Sub

        Public Shared Function ValidateUser(username As String, password As String) As User
            ' Check by email
            For Each user In users
                If user.Email.Equals(username, StringComparison.OrdinalIgnoreCase) AndAlso user.Password = password Then
                    Return user
                End If
            Next
            Return Nothing
        End Function

        Public Shared Function GetAllUsers() As List(Of User)
            Return users
        End Function
    End Class
End Class
