Imports System.Collections.Generic
Imports System.Linq

Public Class UserManager
    ' Shared list so all forms can access it
    Public Shared Users As New List(Of User)
    Public Shared CurrentUser As User

    ' Add a user
    Public Shared Sub AddUser(u As User)
        Users.Add(u)
    End Sub

    ' Validate user login
    Public Shared Function ValidateUser(username As String, password As String) As User
        ' Trim and ignore case for matching
        username = username.Trim().ToLower()
        Return Users.FirstOrDefault(Function(x) x.Email.Trim().ToLower() = username AndAlso x.Password = password)
    End Function
End Class
