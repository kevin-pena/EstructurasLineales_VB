Public Class PilaDinamica
    Private pila As New Stack(Of Integer)

    Public Sub Apilar(valor As Integer)
        pila.Push(valor)
        Console.WriteLine("Elemento agregado")
    End Sub

    Public Sub Desapilar()
        If pila.Count = 0 Then
            Console.WriteLine("Pila vacía")
            Return
        End If
        Console.WriteLine("Elemento eliminado: " & pila.Pop())
    End Sub

    Public Sub Mostrar()
        If pila.Count = 0 Then
            Console.WriteLine("Pila vacía")
            Return
        End If

        For Each x As Integer In pila
            Console.WriteLine(x)
        Next
    End Sub
End Class
