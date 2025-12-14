Public Class ColaDinamica
    Private cola As New Queue(Of Integer)

    Public Sub Encolar(valor As Integer)
        cola.Enqueue(valor)
        Console.WriteLine("Elemento agregado")
    End Sub

    Public Sub Desencolar()
        If cola.Count = 0 Then
            Console.WriteLine("Cola vacía")
            Return
        End If
        Console.WriteLine("Elemento eliminado: " & cola.Dequeue())
    End Sub

    Public Sub Mostrar()
        If cola.Count = 0 Then
            Console.WriteLine("Cola vacía")
            Return
        End If

        For Each x As Integer In cola
            Console.WriteLine(x)
        Next
    End Sub
End Class
