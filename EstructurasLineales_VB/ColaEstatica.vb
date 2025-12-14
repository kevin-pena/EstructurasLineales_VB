Public Class ColaEstatica
    Private cola() As Integer
    Private frente As Integer
    Private fin As Integer

    Public Sub New(tamaño As Integer)
        ReDim cola(tamaño - 1)
        frente = 0
        fin = -1
    End Sub

    Public Sub Encolar(valor As Integer)
        If fin = cola.Length - 1 Then
            Console.WriteLine("Cola llena")
            Return
        End If
        fin += 1
        cola(fin) = valor
        Console.WriteLine("Elemento agregado")
    End Sub

    Public Sub Desencolar()
        If frente > fin Then
            Console.WriteLine("Cola vacía")
            Return
        End If
        Console.WriteLine("Elemento eliminado: " & cola(frente))
        frente += 1
    End Sub

    Public Sub Mostrar()
        If frente > fin Then
            Console.WriteLine("Cola vacía")
            Return
        End If

        For i As Integer = frente To fin
            Console.WriteLine(cola(i))
        Next
    End Sub
End Class

