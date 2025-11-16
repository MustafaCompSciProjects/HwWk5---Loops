Imports System
Imports System.Numerics

Module Program
    Sub Main(args As String())
        Console.WriteLine("Hello World!")

        Dim total As Integer = 0

        For i As Integer = 1 To 1000 - 1
            If i Mod 3 = 0 Then
                total += i
            ElseIf i Mod 5 = 0 Then
                total += i

            End If
        Next
        Console.WriteLine(total)
    End Sub
End Module
