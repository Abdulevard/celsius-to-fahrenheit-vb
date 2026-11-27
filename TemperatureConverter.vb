Module Module1

    Sub Main()

        Dim Celsius As Double
        Dim Fahrenheit As Double

        Console.Write("Enter temperature in Celsius: ")
        Celsius = Convert.ToDouble(Console.ReadLine())

        Fahrenheit = (Celsius * 1.8) + 32

        Console.WriteLine("Temperature in Fahrenheit is: " & Fahrenheit)

        Console.ReadLine()

    End Sub

End Module
