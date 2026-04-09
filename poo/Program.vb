Imports System

public class gato

'atributos = caracteristicas
public cor As String
public raca As String

'metodos =  ações

public sub miar()

    Console.WriteLine("miau miau")

end sub

end class





Module Program
    Sub Main(args As String())
        
        Dim felino As new gato()

        felino.cor = "branca"

        felino.raca = "vira lata"

        console.WriteLine(felino.cor)
        Console.WriteLine(felino.raca)

        felino.miar()



    End Sub
End Module
