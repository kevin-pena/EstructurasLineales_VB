Imports System

Module Program
    Sub Main(args As String())
        Dim pilaE As New PilaEstatica(5)
        Dim colaE As New ColaEstatica(5)
        Dim pilaD As New PilaDinamica()
        Dim colaD As New ColaDinamica()
        Dim lista As New ListaEnlazadaDinamica()

        Dim opcion As Integer

        Do
            Console.Clear()
            Console.WriteLine(" MENU PRINCIPAL ")
            Console.WriteLine("1. Pila Estática")
            Console.WriteLine("2. Cola Estática")
            Console.WriteLine("3. Pila Dinámica")
            Console.WriteLine("4. Cola Dinámica")
            Console.WriteLine("5. Lista Enlazada")
            Console.WriteLine("0. Salir")
            opcion = Integer.Parse(Console.ReadLine())

            Select Case opcion
                Case 1
                    Console.WriteLine("1-Apilar  2-Desapilar  3-Mostrar")
                    Dim op As Integer = Integer.Parse(Console.ReadLine())
                    If op = 1 Then
                        Console.Write("Valor: ")
                        pilaE.Apilar(Integer.Parse(Console.ReadLine()))
                    ElseIf op = 2 Then
                        pilaE.Desapilar()
                    Else
                        pilaE.Mostrar()
                    End If

                Case 2
                    Console.WriteLine("1-Encolar  2-Desencolar  3-Mostrar")
                    Dim op As Integer = Integer.Parse(Console.ReadLine())
                    If op = 1 Then
                        Console.Write("Valor: ")
                        colaE.Encolar(Integer.Parse(Console.ReadLine()))
                    ElseIf op = 2 Then
                        colaE.Desencolar()
                    Else
                        colaE.Mostrar()
                    End If

                Case 3
                    Console.WriteLine("1-Apilar  2-Desapilar  3-Mostrar")
                    Dim op As Integer = Integer.Parse(Console.ReadLine())
                    If op = 1 Then
                        Console.Write("Valor: ")
                        pilaD.Apilar(Integer.Parse(Console.ReadLine()))
                    ElseIf op = 2 Then
                        pilaD.Desapilar()
                    Else
                        pilaD.Mostrar()
                    End If

                Case 4
                    Console.WriteLine("1-Encolar  2-Desencolar  3-Mostrar")
                    Dim op As Integer = Integer.Parse(Console.ReadLine())
                    If op = 1 Then
                        Console.Write("Valor: ")
                        colaD.Encolar(Integer.Parse(Console.ReadLine()))
                    ElseIf op = 2 Then
                        colaD.Desencolar()
                    Else
                        colaD.Mostrar()
                    End If

                Case 5
                    Console.WriteLine("1-Agregar Inicio  2-Agregar Final  3-Eliminar Inicio  4-Mostrar")
                    Dim op As Integer = Integer.Parse(Console.ReadLine())
                    If op = 1 Or op = 2 Then
                        Console.Write("Valor: ")
                        Dim v As Integer = Integer.Parse(Console.ReadLine())
                        If op = 1 Then
                            lista.AgregarInicio(v)
                        Else
                            lista.AgregarFinal(v)
                        End If
                    ElseIf op = 3 Then
                        lista.EliminarInicio()
                    Else
                        lista.Mostrar()
                    End If
            End Select

            Console.WriteLine()
            Console.WriteLine("Presione una tecla para continuar...")
            Console.ReadKey()

        Loop While opcion <> 0
    End Sub
End Module
