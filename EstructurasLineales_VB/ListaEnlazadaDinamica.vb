Public Class ListaEnlazadaDinamica
    Private lista As New LinkedList(Of Integer)

    Public Sub AgregarInicio(valor As Integer)
        lista.AddFirst(valor)
        Console.WriteLine("Elemento agregado al inicio")
    End Sub

    Public Sub AgregarFinal(valor As Integer)
        lista.AddLast(valor)
        Console.WriteLine("Elemento agregado al final")
    End Sub

    Public Sub EliminarInicio()
        If lista.Count = 0 Then
            Console.WriteLine("Lista vacía")
            Return
        End If
        lista.RemoveFirst()
        Console.WriteLine("Elemento eliminado")
    End Sub

    Public Sub Mostrar()
        If lista.Count = 0 Then
            Console.WriteLine("Lista vacía")
            Return
        End If

        For Each x As Integer In lista
            Console.WriteLine(x)
        Next
    End Sub
End Class