Public Class PilaEstatica
    Private pila() As Integer
    Private tope As Integer

    Public Sub New(tamaño As Integer)
        ReDim pila(tamaño - 1)
        tope = -1
    End Sub

    Public Sub Apilar(valor As Integer)
        If tope = pila.Length - 1 Then
            Console.WriteLine("Pila llena")
            Return
        End If
        tope += 1
        pila(tope) = valor
        Console.WriteLine("Elemento agregado")
    End Sub

    Public Sub Desapilar()
        If tope = -1 Then
            Console.WriteLine("Pila vacía")
            Return
        End If
        Console.WriteLine("Elemento eliminado: " & pila(tope))
        tope -= 1
    End Sub

    Public Sub Mostrar()
        If tope = -1 Then
            Console.WriteLine("Pila vacía")
            Return
        End If

        For i As Integer = tope To 0 Step -1
            Console.WriteLine(pila(i))
        Next
    End Sub
End Class